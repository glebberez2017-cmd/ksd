using Ksd.BLL.DTO;
using Ksd.BLL.Enums;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;
using System.Collections.ObjectModel;
using System.Windows;
using WpfApp1.Views;

namespace Ksd.PL.ViewModels
{
    public record StatusFilter(string Title, OrderStatus? Status);

    public class OrderHistoryViewModel : ViewModelBase
    {
        private readonly Action _create;
        private readonly OrderService _orders;
        private OrderListItemDto? _selected;
        private string _error = "";
        private readonly Action<OrderDetailsDto> _showDetails;
        private readonly List<OrderListItemDto> _all = new();
        private StatusFilter _filter = null!;

        public OrderHistoryViewModel(OrderService orders, Action create, Action<OrderDetailsDto> showDetails)
        {
            _orders = orders;
            _create = create;
            _showDetails = showDetails;
            Orders = new ObservableCollection<OrderListItemDto>();
            _filter = Filters[0];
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

        public StatusFilter Filter
        {
            get => _filter;
            set
            {
                if (Set(ref _filter, value))
                {
                    ApplyFilter();
                }
            }
        }

        public IReadOnlyList<StatusFilter> Filters { get; } = new[]
        {
            new StatusFilter("Все", null),
            new StatusFilter("Новые", OrderStatus.New),
            new StatusFilter("Оплаченные", OrderStatus.Paid),
            new StatusFilter("Назначенные", OrderStatus.Assigned),
            new StatusFilter("В пути", OrderStatus.InTransit),
            new StatusFilter("Доставленные", OrderStatus.Delivered),
            new StatusFilter("Отменённые", OrderStatus.Cancelled)
        };

        public RelayCommand CreateCommand { get; }
        public RelayCommand OpenCommand { get; }
        public RelayCommand CancelCommand { get; }
        public RelayCommand PayCommand { get; }

        private void Load()
        {
            _all.Clear();
            _all.AddRange(_orders.GetForClient(AppSession.Current?.UserId ?? 0));
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            Orders.Clear();
            var items = _filter.Status == null ? _all : _all.Where(o => o.Status == _filter.Status);
            foreach (var order in items)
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

            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            if (parameter is not OrderListItemDto order)
            {
                return;
            }

            var message = _orders.Cancel(order.Id, AppSession.Current?.UserId ?? 0);
            if (message != null)
            {
                Error = message;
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