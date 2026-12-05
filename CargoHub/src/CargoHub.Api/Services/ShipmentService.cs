
using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;

namespace CargoHub.Api.Services;

public class ShipmentService : IShipmentService
{
    private readonly IRepository<Shipment> _shipments;
    private readonly IRepository<ShipmentItem> _shipmentItems;
    private readonly IRepository<Inventory> _inventories;
    private readonly IRepository<Order> _orders;
    private readonly IRepository<Item> _items;

    public ShipmentService(
        IRepository<Shipment> shipments,
        IRepository<ShipmentItem> shipmentItems,
        IRepository<Inventory> inventories,
        IRepository<Order> orders,
        IRepository<Item> items)
    {
        _shipments = shipments;
        _shipmentItems = shipmentItems;
        _inventories = inventories;
        _orders = orders;
        _items = items;
    }

    public async Task<List<ShipmentDto>> GetAllAsync()
    {
        var shipments = await _shipments.GetAllAsync();
        return shipments.Select(ToDto).ToList();
    }

    public async Task<ShipmentDto?> GetByIdAsync(int id)
    {
        var shipment = await _shipments.GetByIdAsync(id);
        return shipment is null ? null : ToDto(shipment);
    }

    public async Task<List<ShipmentItemDto>> GetShipmentItemsInShipmentAsync(int id)
    {
        var items = await _shipmentItems.GetAllAsync();

        var shipmentItems = items
            .Where(i => i.ShipmentId == id)
            .ToList();

        var result = new List<ShipmentItemDto>();

        foreach (var shipmentItem in shipmentItems)
        {
            var shipment = await _shipments.GetByIdAsync(shipmentItem.ShipmentId);
            var item = await _items.GetByIdAsync(shipmentItem.ItemId);

            if (shipment is null || item is null)
                continue;

            result.Add(new ShipmentItemDto
            {
                Id = shipmentItem.Id,

                Shipment = new ShipmentShipmentItemDto
                {
                    Id = shipment.Id,
                    Reference = shipment.Reference,
                    OrderId = shipment.OrderId,
                    ShipmentDate = shipment.ShipmentDate,
                    ShipmentType = shipment.ShipmentType,
                    ShipmentStatus = shipment.ShipmentStatus,
                    CarrierName = shipment.CarrierName,
                    ShippingMethod = shipment.ShippingMethod,
                    PaymentType = shipment.PaymentType
                },

                Item = new ItemShimpentDto
                {
                    Id = item.Id,
                    Code = item.Code,
                    Description = item.Description,
                    BarCode = item.BarCode,
                    ModeNumber = item.ModeNumber,
                    CommodityCode = item.CommodityCode,
                    UnitWeight = item.UnitWeight,
                    CaseSize = item.CaseSize,
                    PackagingType = item.PackagingType,
                    OrderMultiple = item.OrderMultiple
                },

                Amount = shipmentItem.Amount
            });
        }

        return result;
    }

    public async Task<List<int>> GetOrderIdsInShipmentAsync(int id)
    {
        var shipment = await _shipments.GetByIdAsync(id);

        if (shipment is null)
            return new List<int>();

        return new List<int> { shipment.OrderId };
    }

    public async Task<ShipmentDto> CreateAsync(CreateShipmentDto dto)
    {
        await DoesOrderExistAsync(dto.OrderId);

        var shipment = new Shipment
        {
            Reference = dto.Reference,
            OrderId = dto.OrderId,
            ShipmentDate = dto.ShipmentDate,
            ShipmentType = dto.ShipmentType,
            ShipmentStatus = dto.ShipmentStatus,
            CarrierName = dto.CarrierName,
            ShippingMethod = dto.ShippingMethod,
            PaymentType = dto.PaymentType
        };

        _shipments.Add(shipment);
        await _shipments.SaveChangesAsync();

        return ToDto(shipment);
    }

    public async Task<ShipmentDto?> UpdateAsync(int id, UpdateShipmentDto dto)
    {
        var shipment = await _shipments.GetByIdAsync(id);

        if (shipment is null)
            return null;

        await DoesOrderExistAsync(dto.OrderId);

        shipment.Reference = dto.Reference;
        shipment.OrderId = dto.OrderId;
        shipment.ShipmentDate = dto.ShipmentDate;
        shipment.ShipmentType = dto.ShipmentType;
        shipment.ShipmentStatus = dto.ShipmentStatus;
        shipment.CarrierName = dto.CarrierName;
        shipment.ShippingMethod = dto.ShippingMethod;
        shipment.PaymentType = dto.PaymentType;

        await _shipments.SaveChangesAsync();

        return ToDto(shipment);
    }

    public async Task UpdateShipmentItemsInShipmentAsync(
        int id,
        List<UpdateShipmentItemDto> shipmentItems)
    {
        var shipment = await _shipments.GetByIdAsync(id);

        if (shipment is null)
            throw new KeyNotFoundException($"Shipment {id} was not found.");

        var allItems = await _shipmentItems.GetAllAsync();

        var currentItems = allItems
            .Where(i => i.ShipmentId == id)
            .ToList();

        var currentByItem = currentItems
            .GroupBy(i => i.ItemId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Amount));

        var newByItem = shipmentItems
            .GroupBy(i => i.ItemId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Amount));

        foreach (var itemId in currentByItem.Keys.Union(newByItem.Keys))
        {
            var oldAmount = currentByItem.GetValueOrDefault(itemId, 0);
            var newAmount = newByItem.GetValueOrDefault(itemId, 0);

            var delta = newAmount - oldAmount;

            if (delta != 0)
                await ApplyOrderedDelta(itemId, delta);
        }

        foreach (var item in currentItems)
            _shipmentItems.Delete(item);

        foreach (var item in shipmentItems)
        {
            _shipmentItems.Add(new ShipmentItem
            {
                ShipmentId = shipment.Id,
                ItemId = item.ItemId,
                Amount = item.Amount
            });
        }

        await _shipmentItems.SaveChangesAsync();
    }

    public async Task<bool?> DeleteAsync(int id)
    {
        var shipment = await _shipments.GetByIdAsync(id);

        if (shipment is null)
            return null;

        var items = await _shipmentItems.GetAllAsync();

        foreach (var item in items.Where(i => i.ShipmentId == id).ToList())
            _shipmentItems.Delete(item);

        await _shipmentItems.SaveChangesAsync();

        _shipments.Delete(shipment);
        await _shipments.SaveChangesAsync();

        return true;
    }

    private async Task DoesOrderExistAsync(int orderId)
    {
        var order = await _orders.GetByIdAsync(orderId);

        if (order is null)
            throw new ArgumentException(
                $"Order {orderId} does not exist.",
                nameof(orderId));
    }

    private static ShipmentDto ToDto(Shipment shipment)
    {
        return new ShipmentDto
        {
            Id = shipment.Id,
            Reference = shipment.Reference,
            OrderId = shipment.OrderId,
            ShipmentDate = shipment.ShipmentDate,
            ShipmentType = shipment.ShipmentType,
            ShipmentStatus = shipment.ShipmentStatus,
            CarrierName = shipment.CarrierName,
            ShippingMethod = shipment.ShippingMethod,
            PaymentType = shipment.PaymentType,
            CreatedAt = shipment.CreatedAt,
            UpdatedAt = shipment.UpdatedAt
        };
    }

    private async Task ApplyOrderedDelta(int itemId, double delta)
    {
        var inventories = await _inventories.GetAllAsync();

        var inventoriesForItem = inventories
            .Where(i => i.ItemId == itemId)
            .ToList();

        if (!inventoriesForItem.Any())
            return;

        var target = inventoriesForItem.MaxBy(i => i.QuantityOnHand)!;

        target.QuantityOrdered = Math.Max(
            0,
            (int)Math.Round(target.QuantityOrdered + delta));

        await _inventories.SaveChangesAsync();
    }
}
