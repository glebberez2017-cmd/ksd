using Castle.DynamicProxy.Generators;
using Ksd.BLL.DTO;
using Ksd.BLL.Services;
using Ksd.DAL;
using Ksd.DAL.Entities;
using Ksd.DAL.Repositories.Interfaces;
using Moq;
using NUnit.Framework;

namespace Ksd.BLL.Tests
{
   public class OrderServiceTests
    {
        [Test]
        public void Create_MarkUpAndKmWithDiscount_Total360AndSaved()
        {
            //arrange
            var client = new Client { UserId = 1, DiscountPercent = 10m };
            var status = new OrderStatus { Id = 1, Code = "new" };
            var cargoType = new CargoType { Id = 5, Markup = 100 };

            var clients=new Mock<IClientRepository>();
            clients.Setup(r=>r.GetById(1)).Returns(client);

            var statuses= new Mock<IOrderStatusRepository>();
            statuses.Setup(r=>r.GetByCode("new")).Returns(status);

            var settings = new Mock<ISettingsRepository>();
            settings.Setup(r => r.GetKmRate()).Returns(20m);

            var cargoTypes = new Mock<ICargoTypeRepository>();
            cargoTypes.Setup(r => r.GetById(5)).Returns(cargoType);

            Order? saved = null;
            var orders = new Mock<IOrderRepository>();
            orders.Setup(r => r.Add(It.IsAny<Order>())).Callback<Order>(o => saved = o);

            var uow = new Mock<IUnitOfWork>();
            uow.Setup(u => u.Clients).Returns(clients.Object);
            uow.Setup(u => u.OrderStatuses).Returns(statuses.Object);
            uow.Setup(u => u.Settings).Returns(settings.Object);
            uow.Setup(u => u.CargoTypes).Returns(cargoTypes.Object);
            uow.Setup(u => u.Orders).Returns(orders.Object);
            var service = new OrderService(uow.Object);

            var dto = new CreateOrderDto
            {
                PickupAddress = "Склад",
                DeliveryAddress = "Клиент",
                DistanceKm = 10m,
                DesiredTime = new DateTime(2026, 12, 20, 12, 0, 0),
                Comment = "тест",
                Lines = new List<CreateOrderLineDto>
            {
                new()
                {
                    Name = "Коробка",
                    CargoTypeId = 5,
                    Quantity = 2,
                    Price = 999m
                }
            }
            };

            //act

           var error=service.Create(1,dto);

            //assert
            Assert.That(error, Is.Null);
            Assert.That(saved, Is.Not.Null);
            Assert.That(saved!.Markup, Is.EqualTo(200m));
            Assert.That(saved.DiscountPercent, Is.EqualTo(10m));
            Assert.That(saved.TotalSum, Is.EqualTo(360m));
            Assert.That(saved.Lines.Single().Price, Is.EqualTo(999m));

            uow.Verify(u => u.SaveChanges(), Times.Once);
        }
    }
}
