using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.DTO;
using Ksd.BLL.Enums;
using Ksd.DAL;
using Ksd.DAL.Entities;


namespace Ksd.BLL.Services
{
    public class OrderService
    {
        private readonly IUnitOfWork _uow;
        private readonly ContractMailService _mail;
        private static readonly string[] BusyCodes =
{
    StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.Assigned),
    StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.InTransit)
};

        public OrderService(IUnitOfWork uow, ContractMailService mail)
        {
            _uow = uow;
            _mail = mail;
        }

        public List<OrderListItemDto> GetForClient(long clientId)
        {
            return _uow.Orders.GetByClient(clientId).Select(order => new OrderListItemDto
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt.ToLocalTime(),
                StatusName = order.Status.Name,
                DeliveryAddress = order.DeliveryAddress ?? "",
                TotalSum = order.TotalSum,
                Status = StatusMap.ToStatus(order.Status.Code),
            })
            .ToList();
        }

        public string? Cancel(long orderId, long clientId)
        {
            var order = _uow.Orders.GetById(orderId);
            if (order == null || order.ClientId != clientId)
            {
                return "Заказ не найден";
            }

            if (StatusMap.ToStatus(order.Status.Code) != Ksd.BLL.Enums.OrderStatus.New)
            {
                return "Отменить можно только новый заказ";
            }

            var status = _uow.OrderStatuses.GetByCode(StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.Cancelled));
            if (status == null)
            {
                return "Не найден статус";
            }

            order.StatusId = status.Id;
            order.Status = status;
            _uow.SaveChanges();
            return null;
        }

        public List<CargoTypeDto> GetCargoTypes()
        {
            return _uow.CargoTypes.GetAll().Select(c => new CargoTypeDto { Id = c.Id, Name = c.Name, Markup = c.Markup }).ToList();
        }

        public decimal GetDiscountPercent(long clientId)
        {
            return _uow.Clients.GetById(clientId)?.DiscountPercent ?? 0;
        }

        public decimal GetKmRate()
        {
            return _uow.Settings.GetKmRate();
        }
        public string? Create(long clientId, CreateOrderDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.PickupAddress) || string.IsNullOrWhiteSpace(dto.DeliveryAddress))
                return "Укажите адрес забора и адрес доставки";

            if (dto.Lines.Count == 0)
                return "Добавьте хотя бы один груз";

            var client = _uow.Clients.GetById(clientId);
            if (client == null)
                return "Клиент не найден";

            var status = _uow.OrderStatuses.GetByCode(StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.New));
            if (status == null)
            {
                return "В базе нет статуса нового заказа";
            }

            var kmRate = _uow.Settings.GetKmRate();
            decimal markupTotal = 0;
            var order = new Ksd.DAL.Entities.Order
            {
                ClientId = clientId,
                Status = status,
                PickupAddress = dto.PickupAddress.Trim(),
                DeliveryAddress = dto.DeliveryAddress.Trim(),
                DesiredTime = dto.DesiredTime?.ToUniversalTime(),
                DistanceKm = dto.DistanceKm,
                Comment = dto.Comment,
                DiscountPercent = client.DiscountPercent,
                CreatedAt = DateTime.UtcNow,
                Lines = new List<Ksd.DAL.Entities.OrderLine>()
            };

            foreach (var line in dto.Lines)
            {
                var type = _uow.CargoTypes.GetById(line.CargoTypeId);
                if (type == null)
                    return "Не найден тип груза";

                var markup = type.Markup * line.Quantity;
                markupTotal += markup;
                order.Lines.Add(new Ksd.DAL.Entities.OrderLine
                {
                    Name = line.Name.Trim(),
                    CargoTypeId = line.CargoTypeId,
                    Quantity = line.Quantity,
                    Price = line.Price,
                    LineSum = line.Price * line.Quantity,
                    Markup = markup,
                    Description = line.Description.Trim(),
                });
            }
            var kmCost = Math.Round(dto.DistanceKm * kmRate, 2);
            var discount = Math.Round((markupTotal + kmCost) * client.DiscountPercent / 100m, 2);
            order.Markup = markupTotal;
            order.TotalSum = Math.Max(0, markupTotal + kmCost - discount);

            _uow.Orders.Add(order);
            _uow.SaveChanges();
            return null;
        }

        public OrderDetailsDto? GetDetails(long orderId, long userId)
        {
            var order = _uow.Orders.GetByIdForClient(orderId, userId);
            if (order == null) return null;

            return new OrderDetailsDto
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                StatusName = order.Status.Name,
                Status = StatusMap.ToStatus(order.Status.Code),
                PickupAddress = order.PickupAddress,
                DeliveryAddress = order.DeliveryAddress,
                DesiredTime = order.DesiredTime,
                DistanceKm = order.DistanceKm,
                Comment = order.Comment,
                Markup = order.Markup,
                DiscountPercent = order.DiscountPercent,
                TotalSum = order.TotalSum,
                Lines = order.Lines.Select(l => new OrderDetailsLineDto
                {
                    Name = l.Name,
                    CargoTypeName = l.CargoType.Name,
                    Quantity = l.Quantity,
                    Price = l.Price,
                    Markup = l.Markup
                }).ToList()
            };
        }

        public string? Pay(long orderId, long clientId)
        {
            var order = _uow.Orders.GetById(orderId);
            if (order == null || order.ClientId != clientId)
            {
                return "Заказ не найден";
            }

            if (StatusMap.ToStatus(order.Status.Code) != Ksd.BLL.Enums.OrderStatus.New)
            {
                return "Оплатить можно только новый заказ";
            }

            var status = _uow.OrderStatuses.GetByCode(StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.Paid));
            if (status == null)
            {
                return "Не найден статус";
            }

            order.StatusId = status.Id;
            order.Status = status;
            _uow.SaveChanges();
            return null;
        }

        public string? Assign(long orderId, long courierId, long transportId)
        {
            var order = _uow.Orders.GetById(orderId);
            if (order == null)
            {
                return "Заказ не найден";
            }

            var current = StatusMap.ToStatus(order.Status.Code);
            if (current != Ksd.BLL.Enums.OrderStatus.Paid && current != Ksd.BLL.Enums.OrderStatus.Assigned)
            {
                return "Назначить можно только оплаченный или уже назначенный заказ";
            }

            var status = _uow.OrderStatuses.GetByCode(StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.Assigned));
            if (status == null)
            {
                return "Статус назначения не найден";
            }

            order.CourierId = courierId;
            order.TransportId = transportId;
            order.StatusId = status.Id;
            order.Status = status;
            _uow.SaveChanges();
            return null;
        }

        public List<OrderListItemDto> GetForOperator()
        {
            var paid = _uow.Orders.GetByStatusCode(StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.Paid));
            var assigned = _uow.Orders.GetByStatusCode(StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.Assigned));

            return paid.Concat(assigned).OrderBy(o => o.CreatedAt).Select(o => new OrderListItemDto
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                StatusName = o.Status.Name,
                Status = StatusMap.ToStatus(o.Status.Code),
                DeliveryAddress = o.DeliveryAddress,
                PickupAddress = o.PickupAddress ?? "",
                DistanceKm = o.DistanceKm,
                DesiredTime = o.DesiredTime?.ToLocalTime(),
                ClientPhone = o.Client?.Phone ?? "",
                TotalSum = o.TotalSum,
                CourierName = o.Courier?.User?.Fullname ?? "",
                TransportName = o.Transport == null
                    ? ""
                    : o.Transport.PlateNumber + " · " + (o.Transport.TransportType?.Name ?? ""),
                Lines = o.Lines.Select(l =>
                    l.Name
                    + (string.IsNullOrWhiteSpace(l.Description) ? "" : " — " + l.Description)
                    + ", " + l.Quantity + " шт.").ToList()
            }).ToList();
        }

        public List<CourierPickDto> GetCouriers()
        {
            var busy = BusyCourierIds();

            return _uow.Couriers.GetAll().Where(c => !busy.Contains(c.UserId)).Select(c => new CourierPickDto
            {
                Id = c.UserId,
                Name = c.User.Fullname
            })
                .ToList();
        }

        public List<TransportPickDto> GetTransports()
        {
            var busy = BusyTransportIds();

            return _uow.Transports.GetAll().Where(t => !busy.Contains(t.Id)).Select(t => new TransportPickDto
            {
                Id = t.Id,
                Name = t.PlateNumber + " · " + t.TransportType.Name
            })
                .ToList();
        }

        private HashSet<long> BusyCourierIds()
        {
            return BusyCodes.SelectMany(code => _uow.Orders.GetByStatusCode(code)).Where(o => o.CourierId != null).Select(o => o.CourierId!.Value).ToHashSet();
        }

        private HashSet<long> BusyTransportIds()
        {
            return BusyCodes.SelectMany(code => _uow.Orders.GetByStatusCode(code)).Where(o => o.TransportId != null).Select(o => o.TransportId!.Value).ToHashSet();
        }

        public List<OrderListItemDto> GetForCourier(long courierId)
        {
            var codes = new[]
            {
        StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.Assigned),
        StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.InTransit)
    };

            return codes
                .SelectMany(code => _uow.Orders.GetByStatusCode(code))
                .Where(o => o.CourierId == courierId)
                .OrderBy(o => o.CreatedAt)
                .Select(o => new OrderListItemDto
                {
                    Id = o.Id,
                    CreatedAt = o.CreatedAt,
                    StatusName = o.Status.Name,
                    Status = StatusMap.ToStatus(o.Status.Code),
                    DeliveryAddress = o.DeliveryAddress,
                    PickupAddress = o.PickupAddress ?? "",
                    DistanceKm = o.DistanceKm,
                    DesiredTime = o.DesiredTime?.ToLocalTime(),
                    ClientPhone = o.Client?.Phone ?? "",
                    Comment = o.Comment ?? "",
                    TotalSum = o.TotalSum,
                    Lines = o.Lines.Select(l =>
                        l.Name
                        + (string.IsNullOrWhiteSpace(l.Description) ? "" : " — " + l.Description)
                        + ", " + l.Quantity + " шт.").ToList()
                })
                .ToList();
        }

        public string? SetCourierStatus(long orderId, long courierId, Ksd.BLL.Enums.OrderStatus next)
        {
            var order = _uow.Orders.GetById(orderId);
            if (order == null || order.CourierId != courierId)
            {
                return "Заказ не найден";
            }

            var current = StatusMap.ToStatus(order.Status.Code);

            var allowed = current == Ksd.BLL.Enums.OrderStatus.Assigned && next == Ksd.BLL.Enums.OrderStatus.InTransit
                || current == Ksd.BLL.Enums.OrderStatus.InTransit
                    && (next == Ksd.BLL.Enums.OrderStatus.Delivered || next == Ksd.BLL.Enums.OrderStatus.NotDelivered);

            if (!allowed)
            {
                return "Такой переход статуса нельзя";
            }

            var status = _uow.OrderStatuses.GetByCode(StatusMap.ToCode(next));
            if (status == null)
            {
                return "Не найден статус";
            }

            order.StatusId = status.Id;
            order.Status = status;

            if (next == Ksd.BLL.Enums.OrderStatus.Delivered && order.Contract == null)
            {
                order.Contract = new Contract
                {
                    OrderId = order.Id,
                    Number = "Д-" + order.Id,
                    IssueDate = DateTime.UtcNow,
                    TotalSum = order.TotalSum,
                    Issued = true,
                    HandDate = DateTime.UtcNow
                };
            }

            _uow.SaveChanges();

            if (next == Ksd.BLL.Enums.OrderStatus.Delivered)
            {
                try
                {
                    _mail.CreateAndSend(order);
                }
                catch (Exception ex)
                {
                    return "Договор записан, письмо не отправлено: " + ex.Message;
                }
            }

            return null;
        }
    }
    }
