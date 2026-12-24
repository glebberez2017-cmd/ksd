using DocumentFormat.OpenXml.Spreadsheet;
using Ksd.BLL.DTO;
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

        public List<CargoTypeDto> GetCargoTypes() { 
        return _uow.CargoTypes.GetAll().Select(t=> new CargoTypeDto { 
        Id = t.Id,
        Name = t.Name,
        Markup=t.Markup
        }).ToList();
        }

        public void AddCargoType(string name, decimal markup)
        {
            _uow.CargoTypes.Add(new CargoType { Name = name, Markup = markup });
            _uow.SaveChanges();
        }

        public void UpdateCargoType(short id, string name, decimal markup)
        {
            var type = _uow.CargoTypes.GetById(id);
            if (type == null)
            {
                return;
            }

            type.Name = name;
            type.Markup = markup;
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

        public string? RegisterStaff(string login, string password, string fullName, string roleCode, string? phone)
        {
            if (roleCode is not ("courier" or "operator"))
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

            var role = _uow.Roles.GetByCode(roleCode);
            if (role == null)
            {
                return "Роль не найдена";
            }

            var user = new User
            {
                Login = login.Trim(),
                Password = password,
                Fullname = fullName.Trim(),
                RoleId = role.Id
            };
            _uow.Users.Add(user);
            _uow.SaveChanges();

            if (roleCode == "courier")
            {
                _uow.Couriers.Add(new Courier
                {
                    UserId = user.Id,
                    Phone = phone ?? "",
                });
                _uow.SaveChanges();
            }

            return null;
        }
    }
}
