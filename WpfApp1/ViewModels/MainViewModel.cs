using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1;
using Microsoft.Extensions.DependencyInjection;
using Ksd.BLL.DTO;

namespace Ksd.PL.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private object? _currentPage;

        public MainViewModel()
        {
            ShowClientCommand = new RelayCommand(_=>ShowClient());
            ShowCourierCommand = new RelayCommand(_ => ShowCourier());
            ShowOperatorCommand = new RelayCommand(_ => ShowOperator());
            ShowAdminCommand = new RelayCommand(_ => ShowAdmin());
            ShowClient();
        }

        public string UserName => AppSession.Current?.FullName ?? "";

        public object? CurrentPage
        {
            get => _currentPage;
            set => Set(ref _currentPage, value);
        }

        public RelayCommand ShowClientCommand { get; }
        public RelayCommand ShowCourierCommand { get; }
        public RelayCommand ShowOperatorCommand { get; }
        public RelayCommand ShowAdminCommand { get; }

        private void ShowClient()
        {
            var orders = App.Services.GetRequiredService<OrderService>();
            CurrentPage = new OrderHistoryViewModel(orders, ShowCreate, ShowDetails);
        }
        private void ShowCreate()
        {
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
            var orders=App.Services.GetRequiredService<OrderService>();
            CurrentPage = new OperatorViewModel(orders);
        }

        private void ShowCourier()
        {
            var orders = App.Services.GetRequiredService<OrderService>();
            CurrentPage = new CourierViewModel(orders,2);
        }

        private void ShowAdmin()
        {
            var orders = App.Services.GetRequiredService<OrderService>();
            CurrentPage = new AdminViewModel(orders);
        }
    }
}
