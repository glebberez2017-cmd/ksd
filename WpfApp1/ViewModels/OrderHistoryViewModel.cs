using Ksd.BLL.DTO;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfApp1.Views;

namespace Ksd.PL.ViewModels
{
    public class OrderHistoryViewModel : ViewModelBase
    {
        private readonly Action _create;
        private readonly OrderService _orders;
        private OrderListItemDto _selected;
        private string _error = "";
        private readonly Action<OrderDetailsDto> _showDetails;

        public OrderHistoryViewModel(OrderService orders, Action create, Action<OrderDetailsDto> showDetails)
        {

            _orders = orders;
            _create = create;
            _showDetails = showDetails;
            Orders = new ObservableCollection<OrderListItemDto>();
            CreateCommand = new RelayCommand(_ => _create());
            OpenCommand = new RelayCommand(Open);
            CancelCommand = new RelayCommand(Cancel);
            PayCommand = new RelayCommand(Pay);
            Load();
        }
        public ObservableCollection<OrderListItemDto> Orders { get; }

        public OrderListItemDto? Selected
        {
            get => _selected;
            set => Set(ref _selected, value);
        }

        public string Error
        {
            get => _error;
            set => Set(ref _error, value);
        }
        public RelayCommand CreateCommand { get; }
        public RelayCommand OpenCommand { get; }
        public RelayCommand CancelCommand { get; }
        public RelayCommand PayCommand { get; }

        public void Load()
        {
            Orders.Clear();
            var clientId = AppSession.Current?.UserId ?? 0;
            foreach (var order in _orders.GetForClient(clientId))
            {
                Orders.Add(order);
            }
        }

        public void Cancel(object parameter)
        {
            var answer = MessageBox.Show(
                "Вы уверены, что хотите отменить заказ?",
                "Отмена заказа",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

                if (answer != MessageBoxResult.Yes) return;

           if (parameter is not OrderListItemDto order)
            {
                return;
            }

            var message = _orders.Cancel(order.Id, AppSession.Current?.UserId ?? 0);
            if (message != null)
            {
                Error=message;
                return;
            }
            Error = "";
            Load();
        }
        public void Open(object? parameter)
        {
            if (parameter is not OrderListItemDto item)
            {
                Error = "Кнопка не передала заказ";
                return;
            }

            try
            {
                var userId = AppSession.Current?.UserId ?? 0;
                var details = _orders.GetDetails(item.Id, userId);
                if (details == null)
                {
                    Error = "Заказ не найден";
                    return;
                }

                Error = "";
                _showDetails(details);
            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }
        }

        public void Pay(object? parameter)
        {
            if (parameter is not OrderListItemDto order)
            {
                return;
            }

            var dialog = new PaymentWindow(order.Id, order.TotalSum);
            if (dialog.ShowDialog() != true)
            {
                return;
            }

            var message = _orders.Pay(order.Id, AppSession.Current?.UserId ?? 0);
            if (message != null)
            {
                Error = message;
                return;
            }

            Error = "";
            Load();
        }
    }
}
