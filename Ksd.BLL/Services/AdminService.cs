using DocumentFormat.OpenXml.Spreadsheet;
using Ksd.BLL.DTO;
using Ksd.BLL.Enums;
using Ksd.DAL;
using Ksd.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.BLL.Services
{
    public class AdminService
    {
        private readonly IUnitOfWork _uow;

        public AdminService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public decimal GetKmRate()
        {
            return _uow.Settings.GetKmRate();
        }

        public void SetKmRate(decimal rate)
        {
            _uow.Settings.SetKmRate(rate);
            _uow.SaveChanges();
        }

        public List<CargoTypeDto> GetCargoTypes()
        {
            return _uow.CargoTypes.GetAll().Select(t => new CargoTypeDto
            {
                Id = t.Id,
                Name = t.Name,
                Markup = t.Markup,
                PayCoefficient = t.PayCoefficient
            }).ToList();
        }

        public void AddCargoType(string name, decimal markup, decimal coefficient)
        {
            _uow.CargoTypes.Add(new CargoType
            {
                Name = name,
                Markup = markup,
                PayCoefficient = coefficient
            });
            _uow.SaveChanges();
        }

        public void UpdateCargoType(short id, string name, decimal markup, decimal coefficient)
        {
            var type = _uow.CargoTypes.GetById(id);
            if (type == null)
            {
                return;
            }

            type.Name = name;
            type.Markup = markup;
            type.PayCoefficient = coefficient;
            _uow.SaveChanges();
        }

        public string? DeleteCargoType(short id)
        {
            var type = _uow.CargoTypes.GetById(id);
            if (type == null)
            {
                return "Тип не найден";
            }

            _uow.CargoTypes.Remove(type);
            _uow.SaveChanges();
            return null;
        }

        public string? RegisterStaff(string login, string password, string fullName, UserRole role, string? phone)
        {
            if (role is not (UserRole.Courier or UserRole.Operator))
            {
                return "Можно создать только курьера или оператора";
            }

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(fullName))
            {
                return "Заполните логин, пароль и ФИО";
            }

            if (_uow.Users.GetByLogin(login) != null)
            {
                return "Такой логин уже есть";
            }

            var dbRole = _uow.Roles.GetByCode(StatusMap.ToRoleCode(role));
            if (dbRole == null)
            {
                return "Роль не найдена";
            }

            var user = new User
            {
                Login = login.Trim(),
                Password = password,
                Fullname = fullName.Trim(),
                RoleId = dbRole.Id
            };
            _uow.Users.Add(user);
            _uow.SaveChanges();

            if (role == UserRole.Courier)
            {
                _uow.Couriers.Add(new Courier
                {
                    UserId = user.Id,
                    Phone = phone ?? ""
                });
                _uow.SaveChanges();
            }

            return null;
        }

        public List<TransportAdminDto> GetTransports()
        {
            return _uow.Transports.GetAll()
                .Select(t => new TransportAdminDto
                {
                    Id = t.Id,
                    PlateNumber = t.PlateNumber,
                    TypeId = t.TransportTypeId,
                    TypeName = t.TransportType.Name
                })
                .ToList();
        }

        public List<TransportTypeDto> GetTransportTypes()
        {
            return _uow.TransportTypes.GetAll()
                .Select(t => new TransportTypeDto { Id = t.Id, Name = t.Name })
                .ToList();
        }

        public void AddTransport(string plate, short typeId)
        {
            _uow.Transports.Add(new Transport
            {
                PlateNumber = plate,
                TransportTypeId = typeId
            });
            _uow.SaveChanges();
        }

        public void UpdateTransport(long id, string plate, short typeId)
        {
            var transport = _uow.Transports.GetById(id);
            if (transport == null)
            {
                return;
            }

            transport.PlateNumber = plate;
            transport.TransportTypeId = typeId;
            _uow.SaveChanges();
        }

        public string? DeleteTransport(long id)
        {
            var transport = _uow.Transports.GetById(id);
            if (transport == null)
            {
                return "Транспорт не найден";
            }

            _uow.Transports.Remove(transport);
            _uow.SaveChanges();
            return null;
        }

        public decimal GetCargoRate() => _uow.Settings.GetCargoRate();

        public void SetCargoRate(decimal rate)
        {
            _uow.Settings.SetCargoRate(rate);
            _uow.SaveChanges();
        }

        public List<CourierPickDto> GetCouriers()
        {
            return _uow.Couriers.GetAll()
                .Select(c => new CourierPickDto { Id = c.UserId, Name = c.User.Fullname })
                .ToList();
        }

        public PayrollDto GetPayroll(long courierId, DateTime from, DateTime to)
        {
            var kmRate = _uow.Settings.GetKmRate();
            var cargoRate = _uow.Settings.GetCargoRate();
            var courier = _uow.Couriers.GetById(courierId);

            var orders = _uow.Orders.GetByStatusCode(StatusMap.ToCode(Ksd.BLL.Enums.OrderStatus.Delivered))
                .Where(o => o.CourierId == courierId)
                .Where(o => o.Contract != null
                    && o.Contract.IssueDate >= from
                    && o.Contract.IssueDate < to.Date.AddDays(1))
                .OrderBy(o => o.Contract!.IssueDate);

            var rows = orders.Select(o =>
            {
                var count = o.Lines.Sum(l => l.Quantity);
                var coef = o.Lines.Count == 0 ? 1m : o.Lines.Max(l => l.CargoType.PayCoefficient);
                var pay = count * cargoRate * coef + o.DistanceKm * kmRate;
                return new PayrollRowDto
                {
                    OrderId = o.Id,
                    DeliveredAt = o.Contract!.IssueDate,
                    Address = o.DeliveryAddress,
                    CargoCount = count,
                    DistanceKm = (decimal)o.DistanceKm,
                    Coefficient = coef,
                    Pay = (decimal)pay
                };
            }).ToList();

            return new PayrollDto
            {
                CourierName = courier?.User.Fullname ?? "",
                Rows = rows
            };
        }

        public List<StaffDto> GetStaff()
        {
            return _uow.Users.GetAll()
                .Where(u => u.Role.Code == StatusMap.ToRoleCode(UserRole.Courier)
                         || u.Role.Code == StatusMap.ToRoleCode(UserRole.Operator))
                .Select(u => new StaffDto
                {
                    Id = u.Id,
                    Login = u.Login,
                    FullName = u.Fullname,
                    Role = StatusMap.ToRole(u.Role.Code),
                    Phone = u.Courier?.Phone ?? ""
                })
                .ToList();
        }

        public void UpdateStaff(long id, string name, string phone, string? password)
        {
            var user = _uow.Users.GetById(id);
            if (user == null)
            {
                return;
            }

            user.Fullname = name.Trim();
            if (!string.IsNullOrWhiteSpace(password))
            {
                user.Password = password;
            }

            if (user.Courier != null)
            {
                user.Courier.Phone = phone.Trim();
            }

            _uow.SaveChanges();
        }
    }
}
