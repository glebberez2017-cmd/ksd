using System.Collections.ObjectModel;
using Ksd.BLL.DTO;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;

namespace Ksd.PL.ViewModels
{
    class CourierViewModel : ViewModelBase
    {
        private readonly OrderService _orders;
        private readonly long _courierId;

        public CourierViewModel(OrderService orders, long courierId)
        {
            _orders = orders;
            _courierId = courierId;
            Load();
        }

        public ObservableCollection<OrderListItemDto> Orders { get; } = new();
        public string UserName = AppSession.Current?.FullName ?? "";

        private void Load()
        {
            Orders.Clear();
            foreach (var order in _orders.GetForCourier(_courierId))
            {
                Orders.Add(order);
            }
        }
    }
}
