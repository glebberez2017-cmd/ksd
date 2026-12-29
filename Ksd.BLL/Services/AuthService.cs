using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.DTO;
using Ksd.BLL.Enums;
using Ksd.DAL;
using Ksd.DAL.Entities;

namespace Ksd.BLL.Services
{
    public class AuthService
    {
        private readonly IUnitOfWork _uow;

        public AuthService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public LoginResultDto? Login(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password)) return null;

            var user = _uow.Users.GetByLogin(login.Trim());
            if (user == null || !user.Active || user.Password != password) return null;

            return new LoginResultDto
            {
                UserId = user.Id,
                Login = user.Login,
                FullName = user.Fullname,
                Role = StatusMap.ToRole(user.Role.Code)
            };
        }

        public string? Register(RegisterDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Password) || string.IsNullOrWhiteSpace(dto.FullName)) return "Заполните логин, пароль и ФИО.";

            if (_uow.Users.GetByLogin(dto.Login.Trim()) != null) return "Такой логин уже занят";

            var role = _uow.Users.GetRoleByCode(StatusMap.ToRoleCode(UserRole.Client));
            if (role == null)
            {
                return "В базе нет роли клиента";
            }

            var user = new User
            {
                Login = dto.Login.Trim(),
                Password = dto.Password,
                Fullname = dto.FullName.Trim(),
                Active = true,
                Role = role
            };

            var client = new Client
            {
                User = user,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                DiscountPercent = 0
            };
            _uow.Users.Add(user);
            _uow.Clients.Add(client);
            _uow.SaveChanges();
            return null;
        }
    }
}
