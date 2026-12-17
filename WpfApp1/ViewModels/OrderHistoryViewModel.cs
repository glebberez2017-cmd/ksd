using Ksd.BLL.DTO;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.PL.ViewModels
{
    public class OrderHistoryViewModel : ViewModelBase
    {
        private readonly Action _create;
        private readonly OrderService _orders;
        private OrderListItemDto _selected;
        private string _error = "";

        public OrderHistoryViewModel(OrderService orders, Action create)
        {

            _orders = orders;
            _create = create;
            Orders = new ObservableCollection<OrderListItemDto>();
            CreateCommand = new RelayCommand(_ => _create());
            OpenCommand = new RelayCommand(_ => { }, _ => Selected != null);
            CancelCommand = new RelayCommand(_ => Cancel(), _ => Selected?.CanCancel == true);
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

        public void Load()
        {
            Orders.Clear();
            var clientId = AppSession.Current?.UserId ?? 0;
            foreach (var order in _orders.GetForClient(clientId))
            {
                Orders.Add(order);
            }
        }

        public void Cancel()
        {
            if (Selected == null)
            {
                return;
            }
            var message = _orders.Cancel(Selected.Id, AppSession.Current?.UserId ?? 0);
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
