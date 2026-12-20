using System.Collections.ObjectModel;
using Ksd.BLL.DTO;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;
using WpfApp1.Views;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ksd.PL.ViewModels
{
    public class OperatorViewModel : ViewModelBase
    {
        private readonly OrderService _orders;
        private string _error = "";
        private List<CourierPickDto> _couriers = new();
        private List<TransportPickDto> _transports = new();

        public OperatorViewModel(OrderService orders)
        {
            _orders = orders;
            AssignCommand = new RelayCommand(Assign);
            Load();
        }
        public ObservableCollection<OrderListItemDto> Orders { get; } = new();
        public RelayCommand AssignCommand { get; }

        public string Error
        {
            get => _error;
            private set => Set(ref _error, value);
        }

        private void Load()
        {
            _couriers=_orders.GetCouriers();
            _transports=_orders.GetTransports();

            Orders.Clear();
            foreach(var order in _orders.GetForOperator())
            {
                Orders.Add(order);
            }
        }

        private void Assign(object? parameter)
        {
            if(parameter is not OrderListItemDto order)
            {
                return;
            }

            var dialog = new AssignWindow(order.Id, _couriers, _transports);
            if (dialog.ShowDialog() != true) return;

            var message = _orders.Assign(order.Id, dialog.CourierId, dialog.TransportId);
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
