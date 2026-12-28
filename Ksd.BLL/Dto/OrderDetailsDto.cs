using Ksd.BLL.Enums;

namespace Ksd.BLL.DTO;

public class OrderDetailsLineDto
{
    public string Name { get; set; } = "";
    public string CargoTypeName { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Markup { get; set; }
}

public class OrderDetailsDto
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string StatusName { get; set; } = "";
    public OrderStatus Status { get; set; }
    public string PickupAddress { get; set; } = "";
    public string DeliveryAddress { get; set; } = "";
    public DateTime? DesiredTime { get; set; }
    public decimal? DistanceKm { get; set; }
    public string? Comment { get; set; }
    public decimal Markup { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal TotalSum { get; set; }
    public List<OrderDetailsLineDto> Lines { get; set; } = new();

    public bool CanCancel => Status == OrderStatus.New;
}