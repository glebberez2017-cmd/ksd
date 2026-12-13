using Ksd.PL.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.DTO;
using Ksd.BLL.Services;
using System.Transactions;
namespace Ksd.PL.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private readonly AuthService _auth;
        private string _login = "";
        private string _password = "";
        private string _fullName = "";
        private string _phone = "";
        private string _email = "";
        private string _address = "";
        private string _error = "";
        private bool _isRegisterMode;

        public LoginViewModel(AuthService auth)
        {
            _auth = auth;
            LoginCommand = new RelayCommand(_ => Enter());
            RegisterCommand = new RelayCommand(_ => Register());
        }
        public string Login { get => _login; set => Set(ref _login, value); }
        public string Password { get => _password; set => Set(ref _password, value); }
        public string FullName { get => _fullName; set => Set(ref _fullName, value); }
        public string Phone { get => _phone; set => Set(ref _phone, value); }
        public string Email { get => _email; set => Set(ref _email, value); }
        public string Address { get => _address; set => Set(ref _address, value); }
        public string Error { get => _error; set => Set(ref _error, value); }

        public bool IsRegisterMode
        {
            get => _isRegisterMode;
            set
            {
                if (Set(ref _isRegisterMode, value))
                    OnPropertyChanged(nameof(RegisterButtonText));
            }
        }

        public string RegisterButtonText => IsRegisterMode ? "Создать аккаунт" : "Зарегистрироваться";

        public RelayCommand LoginCommand { get; }
        public RelayCommand RegisterCommand { get; }
        public event Action<LoginResultDto>? LoggedIn;

        private void Enter()
        {
            try
            {
                var user = _auth.Login(Login, Password);
                if (user == null)
                {
                    Error = "Неверный логин или пароль";
                    return;
                }
                Error = "";
                LoggedIn?.Invoke(user);
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }

        private void Register()
        {
            if (!IsRegisterMode)
            {
                IsRegisterMode = true;
                Error = "";
                return;
            }

            try
            {
                var message = _auth.Register(new RegisterDto
                {
                    Login = Login,
                    Password = Password,
                    FullName = FullName,
                    Phone = Phone,
                    Email = Email,
                    Address = Address
                });

                if (message != null)
                {
                    Error = message;
                    return;
                }

                Error = "";
                IsRegisterMode = false;
                FullName = "";
                Phone = "";
                Email = "";
                Address = "";
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }
    }
}
