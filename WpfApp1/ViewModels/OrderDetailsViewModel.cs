using Ksd.PL.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.Services;
using Ksd.BLL.DTO;

namespace Ksd.PL.ViewModels
{
    public class OrderDetailsViewModel : ViewModelBase
    {
        private readonly OrderService _orders;
        private readonly Action _back;
        private string _error = "";

        public OrderDetailsViewModel(OrderService orders, OrderDetailsDto order, Action back)
        {
            _orders = orders;
            Order = order;
            _back = back;
            BackCommand = new RelayCommand(back);
            CancelCommand = new RelayCommand(Cancel);
        }

        public OrderDetailsDto Order { get; }
        public RelayCommand BackCommand { get; }
        public RelayCommand CancelCommand { get; }
        public string Error
        {
            get => _error; private set { _error = value; OnPropertyChanged(); }
        }

        private void Cancel()
        {
            var message = _orders.Cancel(Order.Id, AppSession.Current?.UserId ?? 0);
            if (message != null)
            {
                Error = message;
                return;
            }
            _back();
        }
    }
}
