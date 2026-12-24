using System.Collections.ObjectModel;
using Ksd.BLL.DTO;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;

namespace Ksd.PL.ViewModels
{
    public class AdminViewModel : ViewModelBase
    {
        private readonly AdminService _admin;
        private decimal _kmRate;
        private string _message = "";
        private string _section = "cargo";
        private string _typeName = "";
        private decimal _typeMarkup;
        private CargoTypeDto? _selectedType;

        private string _staffLogin = "";
        private string _staffPassword = "";
        private string _staffName = "";
        private string _staffPhone = "";
        private string _staffEmail = "";
        private string _staffRole = "courier";

        public AdminViewModel(AdminService admin)
        {
            _admin = admin;
            KmRate = _admin.GetKmRate();

            SaveRateCommand = new RelayCommand(_ => SaveRate());
            ShowCargoCommand = new RelayCommand(_ => Show("cargo"));
            ShowClientsCommand = new RelayCommand(_ => Show("clients"));
            ShowCouriersCommand = new RelayCommand(_ => Show("couriers"));
            ShowTransportCommand = new RelayCommand(_ => Show("transport"));
            ShowReportCommand = new RelayCommand(_ => Show("report"));
            ShowRateCommand = new RelayCommand(_ => Show("rate"));

            AddTypeCommand = new RelayCommand(_ => AddType());
            SaveTypeCommand = new RelayCommand(_ => SaveType());
            DeleteTypeCommand = new RelayCommand(_ => DeleteType());

            RegisterStaffCommand = new RelayCommand(_ => RegisterStaff());
            LoadTypes();
        }

        public ObservableCollection<CargoTypeDto> CargoTypes { get; } = new();

        public bool IsCargo => _section == "cargo";
        public bool IsClients => _section == "clients";
        public bool IsCouriers => _section == "couriers";
        public bool IsTransport => _section == "transport";
        public bool IsReport => _section == "report";
        public bool IsRate => _section == "rate";

        public decimal KmRate
        {
            get => _kmRate;
            set => Set(ref _kmRate, value);
        }

        public string Message
        {
            get => _message;
            set => Set(ref _message, value);
        }

        public string TypeName
        {
            get => _typeName;
            set => Set(ref _typeName, value);
        }

        public decimal TypeMarkup
        {
            get => _typeMarkup;
            set => Set(ref _typeMarkup, value);
        }

        public string StaffLogin { get => _staffLogin; set => Set(ref _staffLogin, value); }
        public string StaffPassword { get => _staffPassword; set => Set(ref _staffPassword, value); }
        public string StaffName { get => _staffName; set => Set(ref _staffName, value); }
        public string StaffPhone { get => _staffPhone; set => Set(ref _staffPhone, value); }
        public string StaffEmail { get => _staffEmail; set => Set(ref _staffEmail, value); }
        public string StaffRole { get => _staffRole; set => Set(ref _staffRole, value); }
        public string[] StaffRoles { get; } = { "courier", "operator" };


        public CargoTypeDto? SelectedType
        {
            get => _selectedType;
            set
            {
                if (!Set(ref _selectedType, value) || value == null)
                {
                    return;
                }

                TypeName = value.Name;
                TypeMarkup = value.Markup;
            }
        }

        public RelayCommand SaveRateCommand { get; }
        public RelayCommand ShowCargoCommand { get; }
        public RelayCommand ShowClientsCommand { get; }
        public RelayCommand ShowCouriersCommand { get; }
        public RelayCommand ShowTransportCommand { get; }
        public RelayCommand ShowReportCommand { get; }
        public RelayCommand ShowRateCommand { get; }
        public RelayCommand AddTypeCommand { get; }
        public RelayCommand SaveTypeCommand { get; }
        public RelayCommand DeleteTypeCommand { get; }

        public RelayCommand RegisterStaffCommand { get; }

        private void Show(string section)
        {
            _section = section;
            OnPropertyChanged(nameof(IsCargo));
            OnPropertyChanged(nameof(IsClients));
            OnPropertyChanged(nameof(IsCouriers));
            OnPropertyChanged(nameof(IsTransport));
            OnPropertyChanged(nameof(IsReport));
            OnPropertyChanged(nameof(IsRate));
        }

        private void SaveRate()
        {
            if (KmRate <= 0)
            {
                Message = "Ставка должна быть больше нуля";
                return;
            }

            _admin.SetKmRate(KmRate);
            Message = "Ставка сохранена";
        }

        private void LoadTypes()
        {
            CargoTypes.Clear();
            foreach (var type in _admin.GetCargoTypes())
            {
                CargoTypes.Add(type);
            }
        }

        private void AddType()
        {
            if (string.IsNullOrWhiteSpace(TypeName) || TypeMarkup < 0)
            {
                Message = "Укажите название и наценку";
                return;
            }

            _admin.AddCargoType(TypeName.Trim(), TypeMarkup);
            TypeName = "";
            TypeMarkup = 0;
            Message = "Тип добавлен";
            LoadTypes();
        }

        private void SaveType()
        {
            if (SelectedType == null)
            {
                Message = "Выберите тип";
                return;
            }

            _admin.UpdateCargoType(SelectedType.Id, TypeName.Trim(), TypeMarkup);
            Message = "Тип сохранён";
            LoadTypes();
        }

        private void DeleteType()
        {
            if (SelectedType == null)
            {
                return;
            }

            try
            {
                var error = _admin.DeleteCargoType(SelectedType.Id);
                Message = error ?? "Тип удалён";
                LoadTypes();
            }
            catch
            {
                Message = "Тип используется в заказах, удалить нельзя";
            }
        }

        private void RegisterStaff()
        {
            var error = _admin.RegisterStaff(StaffLogin, StaffPassword, StaffName, StaffRole, StaffPhone);

            if (error != null)
            {
                Message = error;
                return;
            }

            StaffLogin = "";
            StaffPassword = "";
            StaffName = "";
            StaffPhone = "";
            Message = StaffRole == "courier" ? "Курьер зарегистрирован" : "Оператор зарегистрирован";
        }
    }
}