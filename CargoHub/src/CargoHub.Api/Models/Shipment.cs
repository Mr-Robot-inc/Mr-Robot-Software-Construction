namespace CargoHub.Api.Models;

public class Shipment : BaseEntity
{
    public string Reference { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public DateTime ShipmentDate { get; set; }
    public string ShipmentType { get; set; }
    public string ShipmentStatus { get; set; }
    public string CarrierName { get; set; }
    public string ShippingMethod { get; set; }
    public string PaymentType { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<ShipmentItem> ShipmentItems { get; set; } = new List<ShipmentItem>();
}
