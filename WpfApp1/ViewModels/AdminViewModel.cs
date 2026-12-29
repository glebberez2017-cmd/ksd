using System.Collections.ObjectModel;
using System.Linq;
using Ksd.BLL.DTO;
using Ksd.BLL.Enums;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;

namespace Ksd.PL.ViewModels
{
    public class AdminViewModel : ViewModelBase
    {
        private readonly AdminService _admin;
        private decimal _kmRate;
        private decimal _cargoRate;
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
        private UserRole _staffRole = UserRole.Courier;

        private string _plate = "";
        private TransportTypeDto? _transportType;
        private TransportAdminDto? _selectedTransport;

        private CourierPickDto? _reportCourier;
        private DateTime? _from = DateTime.Today.AddMonths(-1);
        private DateTime? _to = DateTime.Today;
        private decimal _reportTotal;
        private decimal _typeCoefficient = 1;

        private StaffDto? _selectedStaff;
        private string _editName = "";
        private string _editPhone = "";
        private string _editPassword = "";

        public AdminViewModel(AdminService admin)
        {
            _admin = admin;
            KmRate = _admin.GetKmRate();
            CargoRate = _admin.GetCargoRate();

            SaveRateCommand = new RelayCommand(_ => SaveRate());
            SaveCargoRateCommand = new RelayCommand(_ => SaveCargoRate());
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

            AddTransportCommand = new RelayCommand(_ => AddTransport());
            SaveTransportCommand = new RelayCommand(_ => SaveTransport());
            DeleteTransportCommand = new RelayCommand(_ => DeleteTransport());

            BuildReportCommand = new RelayCommand(_ => BuildReport());

            SaveStaffCommand = new RelayCommand(_ => SaveStaff());

            LoadTransports();
            LoadTypes();
            LoadCouriers();
            LoadStaff();
        }

        public ObservableCollection<CargoTypeDto> CargoTypes { get; } = new();
        public ObservableCollection<TransportAdminDto> Transports { get; } = new();
        public ObservableCollection<TransportTypeDto> TransportTypes { get; } = new();
        public ObservableCollection<CourierPickDto> Couriers { get; } = new();
        public ObservableCollection<PayrollRowDto> ReportRows { get; } = new();
        public ObservableCollection<StaffDto> Staff { get; } = new();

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

        public decimal CargoRate
        {
            get => _cargoRate;
            set => Set(ref _cargoRate, value);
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
        public UserRole StaffRole
        {
            get => _staffRole;
            set => Set(ref _staffRole, value);
        }

        public UserRole[] StaffRoles { get; } = { UserRole.Courier, UserRole.Operator };

        public decimal TypeCoefficient
        {
            get => _typeCoefficient;
            set => Set(ref _typeCoefficient, value);
        }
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
                TypeCoefficient = value.PayCoefficient;
            }
        }

        public string Plate
        {
            get => _plate;
            set => Set(ref _plate, value);
        }

        public TransportTypeDto? TransportType
        {
            get => _transportType;
            set => Set(ref _transportType, value);
        }

        public TransportAdminDto? SelectedTransport
        {
            get => _selectedTransport;
            set
            {
                if (!Set(ref _selectedTransport, value) || value == null)
                {
                    return;
                }

                Plate = value.PlateNumber;
                TransportType = TransportTypes.FirstOrDefault(t => t.Id == value.TypeId);
            }
        }

        public CourierPickDto? ReportCourier
        {
            get => _reportCourier;
            set => Set(ref _reportCourier, value);
        }

        public DateTime? From
        {
            get => _from;
            set => Set(ref _from, value);
        }

        public DateTime? To
        {
            get => _to;
            set => Set(ref _to, value);
        }

        public decimal ReportTotal
        {
            get => _reportTotal;
            set => Set(ref _reportTotal, value);
        }

        public StaffDto? SelectedStaff
        {
            get => _selectedStaff;
            set
            {
                if (!Set(ref _selectedStaff, value) || value == null) return;
                EditName = value.FullName;
                EditPhone = value.Phone;
                EditPassword = "";
            }
        }

        public string EditName { get => _editName; set => Set(ref _editName, value); }
        public string EditPhone { get => _editPhone; set => Set(ref _editPhone, value); }
        public string EditPassword { get => _editPassword; set => Set(ref _editPassword, value); }

        public RelayCommand SaveRateCommand { get; }
        public RelayCommand SaveCargoRateCommand { get; }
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
        public RelayCommand AddTransportCommand { get; }
        public RelayCommand SaveTransportCommand { get; }
        public RelayCommand DeleteTransportCommand { get; }
        public RelayCommand BuildReportCommand { get; }

        public RelayCommand SaveStaffCommand { get; }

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

        private void SaveCargoRate()
        {
            if (CargoRate <= 0)
            {
                Message = "Ставка за груз должна быть больше нуля";
                return;
            }

            _admin.SetCargoRate(CargoRate);
            Message = "Ставка за груз сохранена";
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
            _admin.AddCargoType(TypeName.Trim(), TypeMarkup, TypeCoefficient);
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

            _admin.UpdateCargoType(SelectedType.Id, TypeName.Trim(), TypeMarkup, TypeCoefficient);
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
            var error = _admin.RegisterStaff(
                StaffLogin, StaffPassword, StaffName, StaffRole, StaffPhone);

            if (error != null)
            {
                Message = error;
                return;
            }

            StaffLogin = "";
            StaffPassword = "";
            StaffName = "";
            StaffPhone = "";
            Message = StaffRole == UserRole.Courier? "Курьер зарегистрирован": "Оператор зарегистрирован";
        }

        private void LoadTransports()
        {
            TransportTypes.Clear();
            foreach (var type in _admin.GetTransportTypes())
            {
                TransportTypes.Add(type);
            }

            Transports.Clear();
            foreach (var transport in _admin.GetTransports())
            {
                Transports.Add(transport);
            }
        }

        private void AddTransport()
        {
            if (string.IsNullOrWhiteSpace(Plate) || TransportType == null)
            {
                Message = "Укажите номер и тип";
                return;
            }

            _admin.AddTransport(Plate.Trim(), TransportType.Id);
            Plate = "";
            Message = "Транспорт добавлен";
            LoadTransports();
        }

        private void SaveTransport()
        {
            if (SelectedTransport == null || TransportType == null)
            {
                Message = "Выберите транспорт и тип";
                return;
            }

            _admin.UpdateTransport(SelectedTransport.Id, Plate.Trim(), TransportType.Id);
            Message = "Транспорт сохранён";
            LoadTransports();
        }

        private void DeleteTransport()
        {
            if (SelectedTransport == null)
            {
                return;
            }

            try
            {
                var error = _admin.DeleteTransport(SelectedTransport.Id);
                Message = error ?? "Транспорт удалён";
                LoadTransports();
            }
            catch
            {
                Message = "Транспорт назначен на заказ, удалить нельзя";
            }
        }

        private void LoadCouriers()
        {
            Couriers.Clear();
            foreach (var courier in _admin.GetCouriers())
            {
                Couriers.Add(courier);
            }
        }

        private void BuildReport()
        {
            if (ReportCourier == null || From == null || To == null)
            {
                Message = "Выберите курьера и период";
                return;
            }

            var report = _admin.GetPayroll(ReportCourier.Id, From.Value, To.Value);
            ReportRows.Clear();
            foreach (var row in report.Rows)
            {
                ReportRows.Add(row);
            }

            ReportTotal = report.Total;
            var path = PayrollPdf.Save(report, From.Value, To.Value);
            Message = "Отчёт сохранён: " + path;
        }

        private void LoadStaff()
        {
            Staff.Clear();
            foreach (var item in _admin.GetStaff())
                Staff.Add(item);
        }

        private void SaveStaff()
        {
            if (SelectedStaff == null)
            {
                Message = "Выберите сотрудника";
                return;
            }

            _admin.UpdateStaff(SelectedStaff.Id, EditName, EditPhone, EditPassword);
            EditPassword = "";
            Message = "Сохранено";
            LoadStaff();
        }
    }
}