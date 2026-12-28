using Ksd.BLL.Enums;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;
using System.Linq;
using WpfApp1;
using Microsoft.Extensions.DependencyInjection;
using Ksd.BLL.DTO;

namespace Ksd.PL.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private object? _currentPage;
        private string _userName = "";

        public MainViewModel()
        {
            LogoutCommand = new RelayCommand(_ => Logout());
            OpenProfileCommand = new RelayCommand(_ => ShowProfile());
            UserName = AppSession.Current?.FullName ?? "";
            OpenByRole();
        }
        public bool IsClient => AppSession.Current?.Role == UserRole.Client;

        public object? CurrentPage
        {
            get => _currentPage;
            set => Set(ref _currentPage, value);
        }

        public string UserName
        {
            get => _userName;
            private set => Set(ref _userName, value);
        }

        public RelayCommand LogoutCommand { get; }
        public RelayCommand OpenProfileCommand { get; }

        private void OpenByRole()
        {
            var session = AppSession.Current;
            if (session == null)
            {
                return;
            }

            switch (session.Role)
            {
                case UserRole.Client:
                    ShowClient();
                    break;
                case UserRole.Courier:
                    ShowCourier();
                    break;
                case UserRole.Operator:
                    ShowOperator();
                    break;
                case UserRole.Admin:
                    ShowAdmin();
                    break;
            }
        }

        private void ShowClient()
        {
            var orders = App.Services.GetRequiredService<OrderService>();
            CurrentPage = new OrderHistoryViewModel(orders, ShowCreate, ShowDetails);
        }

        private void ShowCreate()
        {
            var clients = App.Services.GetRequiredService<ClientService>();
            clients.RecalculateDiscount(AppSession.Current?.UserId ?? 0);

            var orders = App.Services.GetRequiredService<OrderService>();
            var distance = App.Services.GetRequiredService<IDistanceService>();
            CurrentPage = new CreateOrderViewModel(orders, distance, ShowClient);
        }
        private void ShowDetails(OrderDetailsDto details)
        {
            var orders = App.Services.GetRequiredService<OrderService>();
            CurrentPage = new OrderDetailsViewModel(orders, details, ShowClient);
        }

        private void ShowOperator()
        {
            var orders = App.Services.GetRequiredService<OrderService>();
            CurrentPage = new OperatorViewModel(orders);
        }

        private void ShowCourier()
        {
            var orders = App.Services.GetRequiredService<OrderService>();
            var courierId = AppSession.Current?.UserId ?? 0;
            CurrentPage = new CourierViewModel(orders, courierId);
        }

        private void ShowAdmin()
        {
            var admin = App.Services.GetRequiredService<AdminService>();
            CurrentPage = new AdminViewModel(admin);
        }

        private void Logout()
        {
            AppSession.Current = null;
            var login = new LoginWindow();
            login.Show();
            System.Windows.Application.Current.Windows.OfType<MainWindow>().FirstOrDefault()?.Close();
        }
        private void ShowProfile()
        {
            var clients = App.Services.GetRequiredService<ClientService>();
            var userId = AppSession.Current?.UserId ?? 0;
            CurrentPage = new ClientProfileViewModel(clients, userId, ShowClient, name => UserName = name);
        }
    }
}