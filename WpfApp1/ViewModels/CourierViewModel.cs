using System.Collections.ObjectModel;
using Ksd.BLL.DTO;
using Ksd.BLL.Enums;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;

namespace Ksd.PL.ViewModels;

public class CourierViewModel : ViewModelBase
{
    private readonly OrderService _orders;
    private readonly long _courierId;
    private string _error = "";

    public CourierViewModel(OrderService orders, long courierId)
    {
        _orders = orders;
        _courierId = courierId;
        StartCommand = new RelayCommand(p => Change(p, OrderStatus.InTransit));
        DeliveredCommand = new RelayCommand(p => Change(p, OrderStatus.Delivered));
        NotDeliveredCommand = new RelayCommand(p => Change(p, OrderStatus.NotDelivered));
        Load();
    }

    public ObservableCollection<OrderListItemDto> Orders { get; } = new();
    public RelayCommand StartCommand { get; }
    public RelayCommand DeliveredCommand { get; }
    public RelayCommand NotDeliveredCommand { get; }

    public string Error
    {
        get => _error;
        private set => Set(ref _error, value);
    }

    private void Load()
    {
        Orders.Clear();
        foreach (var order in _orders.GetForCourier(_courierId))
        {
            Orders.Add(order);
        }
    }

    private void Change(object? parameter, OrderStatus next)
    {
        if (parameter is not OrderListItemDto order)
        {
            return;
        }

        var message = _orders.SetCourierStatus(order.Id, _courierId, next);
        if (message != null)
        {
            Error = message;
            return;
        }

        Error = "";
        Load();
    }
}