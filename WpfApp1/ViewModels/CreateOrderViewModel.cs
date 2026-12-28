using System.Collections.ObjectModel;
using System.Globalization;
using Ksd.BLL.DTO;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;

namespace Ksd.PL.ViewModels;

public class CreateOrderViewModel : ViewModelBase
{
    private readonly OrderService _orders;
    private readonly IDistanceService _distance;
    private readonly Action _back;
    private readonly long _clientId;
    private string _pickupAddress = "";
    private string _deliveryAddress = "";
    private string _comment = "";
    private string _cargoName = "";
    private string _quantity = "1";
    private string _price = "";
    private string _error = "";
    private DateTime? _date = DateTime.Today;
    private string _hour = "10";
    private string _minute = "00";
    private decimal? _distanceKm;
    private string _lineDescription = "";
    private CargoTypeDto? _selectedType;

    public CreateOrderViewModel(OrderService orders, IDistanceService distance, Action back)
    {
        _orders = orders;
        _distance = distance;
        _back = back;
        _clientId = AppSession.Current?.UserId ?? 0;
        DiscountPercent = orders.GetDiscountPercent(_clientId);
        KmRate = orders.GetKmRate();
        CargoTypes = new ObservableCollection<CargoTypeDto>(orders.GetCargoTypes());
        Lines = new ObservableCollection<OrderDraftLine>();
        Hours = Enumerable.Range(8, 13).Select(h => h.ToString("00")).ToList();
        Minutes = new List<string> { "00", "15", "30", "45" };
        AddLineCommand = new RelayCommand(_ => AddLine());
        CreateCommand = new RelayCommand(_ => Create());
        BackCommand = new RelayCommand(_ => _back());
    }

    public ObservableCollection<CargoTypeDto> CargoTypes { get; }
    public ObservableCollection<OrderDraftLine> Lines { get; }
    public List<string> Hours { get; }
    public List<string> Minutes { get; }
    public decimal DiscountPercent { get; }
    public decimal KmRate { get; }
    public decimal GoodsTotal => Lines.Sum(l => l.LineSum);
    public decimal MarkupTotal => Lines.Sum(l => l.Markup);
    public decimal DistanceCost => Math.Round((_distanceKm ?? 0) * KmRate, 2);
    public decimal DiscountAmount => Math.Round((MarkupTotal + DistanceCost) * DiscountPercent / 100m, 2);
    public decimal TotalSum => Math.Max(0, MarkupTotal + DistanceCost - DiscountAmount);
    public string DistanceText => _distanceKm == null ? "не рассчитан" : $"{_distanceKm:0.#} км";

    public string PickupAddress
    {
        get => _pickupAddress;
        set { if (Set(ref _pickupAddress, value)) CalculateDistance(); }
    }

    public string DeliveryAddress
    {
        get => _deliveryAddress;
        set { if (Set(ref _deliveryAddress, value)) CalculateDistance(); }
    }

    public string Comment { get => _comment; set => Set(ref _comment, value); }
    public string CargoName { get => _cargoName; set => Set(ref _cargoName, value); }
    public string Quantity { get => _quantity; set => Set(ref _quantity, value); }
    public string Price { get => _price; set => Set(ref _price, value); }
    public string Error { get => _error; set => Set(ref _error, value); }
    public DateTime? Date { get => _date; set => Set(ref _date, value); }
    public string Hour { get => _hour; set => Set(ref _hour, value); }
    public string Minute { get => _minute; set => Set(ref _minute, value); }
    public CargoTypeDto? SelectedCargoType { get => _selectedType; set => Set(ref _selectedType, value); }
    public string LineDescription
    {
        get => _lineDescription;
        set => Set(ref _lineDescription, value);
    }

    public RelayCommand AddLineCommand { get; }
    public RelayCommand CreateCommand { get; }
    public RelayCommand BackCommand { get; }

    private void CalculateDistance()
    {
        if (string.IsNullOrWhiteSpace(PickupAddress) || string.IsNullOrWhiteSpace(DeliveryAddress))
        {
            _distanceKm = null;
            NotifyMoney();
            return;
        }

        try
        {
            _distanceKm = _distance.GetDistanceKm(PickupAddress.Trim(), DeliveryAddress.Trim());
            Error = _distanceKm == null ? "Адреса не найдены. Укажите город и улицу." : "";
        }
        catch (Exception ex)
        {
            _distanceKm = null;
            Error = ex.Message;
        }

        NotifyMoney();
    }

    private void AddLine()
    {
        if (string.IsNullOrWhiteSpace(CargoName) || SelectedCargoType == null)
        {
            Error = "Укажите название и тип груза.";
            return;
        }
        if (!int.TryParse(Quantity, out var quantity) || quantity <= 0)
        {
            Error = "Количество должно быть больше нуля.";
            return;
        }
        if (!decimal.TryParse(Price.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out var price) || price < 0)
        {
            Error = "Цена товара указана неверно.";
            return;
        }

        Lines.Add(new OrderDraftLine
        {
            Name = CargoName.Trim(),
            CargoTypeId = SelectedCargoType.Id,
            CargoTypeName = SelectedCargoType.Name,
            Quantity = quantity,
            Price = price,
            LineSum = price * quantity,
            Markup = SelectedCargoType.Markup * quantity,
            Description = LineDescription.Trim(),

        });
        CargoName = "";
        Price = "";
        Error = "";
        LineDescription = "";
        NotifyMoney();
    }

    private void Create()
    {
        if (_distanceKm == null)
        {
            Error = "Сначала должен рассчитаться километраж по адресам.";
            return;
        }

        DateTime? desired = null;
        if (Date != null && int.TryParse(Hour, out var hour) && int.TryParse(Minute, out var minute))
            desired = Date.Value.Date.AddHours(hour).AddMinutes(minute);

        var message = _orders.Create(_clientId, new CreateOrderDto
        {
            PickupAddress = PickupAddress,
            DeliveryAddress = DeliveryAddress,
            DesiredTime = desired,
            DistanceKm = _distanceKm.Value,
            Comment = Comment,
            Lines = Lines.Select(l => new CreateOrderLineDto
            {
                Name = l.Name,
                CargoTypeId = l.CargoTypeId,
                Quantity = l.Quantity,
                Price = l.Price,
                Description = l.Description
            }).ToList()
        });

        if (message != null)
        {
            Error = message;
            return;
        }

        _back();
    }

    private void NotifyMoney()
    {
        OnPropertyChanged(nameof(DistanceText));
        OnPropertyChanged(nameof(GoodsTotal));
        OnPropertyChanged(nameof(MarkupTotal));
        OnPropertyChanged(nameof(DistanceCost));
        OnPropertyChanged(nameof(DiscountAmount));
        OnPropertyChanged(nameof(TotalSum));
    }
}

public class OrderDraftLine
{
    public string Name { get; set; } = "";
    public short CargoTypeId { get; set; }
    public string CargoTypeName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal LineSum { get; set; }
    public decimal Markup { get; set; }
    public string Description { get; set; } = "";
}