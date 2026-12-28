using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Drawing.Charts;
using Ksd.BLL.DTO;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;

namespace Ksd.PL.ViewModels
{
    public class ClientProfileViewModel : ViewModelBase
    {
        private readonly Action<string> _nameChanged;
        private readonly ClientService _clients;
        private readonly long _userId;
        private readonly Action _back;
        private string _fullName = "";
        private string _phone = "";
        private string _email = "";
        private string _address = "";
        private decimal _discount;
        private string _message = "";
        private int _deliveredCount;

        public ClientProfileViewModel(ClientService clients, long userId, Action back, Action<string> nameChanged)
        {
            _clients = clients;
            _userId = userId;
            _back = back;
            _nameChanged = nameChanged;
            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _back());
            Load();
        }

        public string FullName { get => _fullName; set => Set(ref _fullName, value); }
        public string Phone { get => _phone; set => Set(ref _phone, value); }
        public string Email { get => _email; set => Set(ref _email, value); }
        public string Address { get => _address; set => Set(ref _address, value); }
        public decimal Discount { get => _discount; private set => Set(ref _discount, value); }
        public string Message { get => _message; private set => Set(ref _message, value); }
        public int DeliveredCount
        {
            get => _deliveredCount;
            private set => Set(ref _deliveredCount, value);
        }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        private void Load()
        {
            var profile = _clients.GetProfile(_userId);
            if(profile== null)
            {
                Message = "Профиль не найден";
                return;
            }
            FullName=profile.FullName;
            Phone=profile.Phone;
            Email=profile.Email;
            Address=profile.Address;
            Discount = profile.DiscountPercent;
            DeliveredCount = profile.DeliveredCount;
        }

        private void Save()
        {
            var error = _clients.UpdateProfile(_userId, new ClientProfileDto
            {
                FullName = FullName,
                Phone = Phone,
                Email = Email,
                Address = Address,
            });

            Message = error ?? "Сохранено";
            if (error == null && AppSession.Current != null)
            {
                var name = FullName.Trim();
                AppSession.Current.FullName = name;
                _nameChanged(name);
            }
        }
    }
}
