namespace CargoHub.Api.Models;

public class ShipmentItem : IEntity
{
    public int Id { get; set; }
    public Shipment Shipment { get; set; }
    public int ShipmentId { get; set; }
    public Item Item { get; set; }
    public int ItemId { get; set; }
    public int Amount { get; set; }
}