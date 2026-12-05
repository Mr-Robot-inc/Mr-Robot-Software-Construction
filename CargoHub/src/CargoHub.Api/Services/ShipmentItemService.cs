
using CargoHub.Api.Models;
using CargoHub.Api.Dtos;
using CargoHub.Api.Repositories;

namespace CargoHub.Api.Services;

public class ShipmentItemService : IShipmentItemService
{
    private readonly IRepository<ShipmentItem> _repository;
    private readonly IRepository<Shipment> _shipments;
    private readonly IRepository<Item> _items;

    public ShipmentItemService(
        IRepository<ShipmentItem> repository,
        IRepository<Shipment> shipments,
        IRepository<Item> items)
    {
        _repository = repository;
        _shipments = shipments;
        _items = items;
    }

    public async Task<List<ShipmentItemDto>> GetAllAsync()
    {
        var shipmentItems = await _repository.GetAllAsync();

        var result = new List<ShipmentItemDto>();

        foreach (var shipmentItem in shipmentItems)
        {
            var dto = await ToDto(shipmentItem);
            result.Add(dto);
        }

        return result;
    }

    public async Task<ShipmentItemDto?> GetByIdAsync(int id)
    {
        var shipmentItem = await _repository.GetByIdAsync(id);

        return shipmentItem is null ? null : await ToDto(shipmentItem);
    }

    public async Task<ShipmentItemDto> CreateAsync(CreateShipmentItemDto dto)
    {
        var shipment = await _shipments.GetByIdAsync(dto.ShipmentId);

        if (shipment is null)
            throw new ArgumentException($"Shipment {dto.ShipmentId} does not exist.");

        var item = await _items.GetByIdAsync(dto.ItemId);

        if (item is null)
            throw new ArgumentException($"Item {dto.ItemId} does not exist.");

        var newShipmentItem = new ShipmentItem
        {
            ShipmentId = dto.ShipmentId,
            ItemId = dto.ItemId,
            Amount = dto.Amount
        };

        _repository.Add(newShipmentItem);
        await _repository.SaveChangesAsync();

        return await ToDto(newShipmentItem);
    }

    public async Task<ShipmentItemDto?> UpdateAsync(
        int id,
        UpdateShipmentItemDto dto)
    {
        var shipmentItem = await _repository.GetByIdAsync(id);

        if (shipmentItem is null)
            return null;

        var shipment = await _shipments.GetByIdAsync(dto.ShipmentId);

        if (shipment is null)
            throw new ArgumentException($"Shipment {dto.ShipmentId} does not exist.");

        var item = await _items.GetByIdAsync(dto.ItemId);

        if (item is null)
            throw new ArgumentException($"Item {dto.ItemId} does not exist.");

        shipmentItem.ShipmentId = dto.ShipmentId;
        shipmentItem.ItemId = dto.ItemId;
        shipmentItem.Amount = dto.Amount;

        await _repository.SaveChangesAsync();

        return await ToDto(shipmentItem);
    }

    public async Task<bool?> DeleteAsync(int id)
    {
        var shipmentItem = await _repository.GetByIdAsync(id);

        if (shipmentItem is null)
            return false;

        _repository.Delete(shipmentItem);
        await _repository.SaveChangesAsync();

        return true;
    }

    private async Task<ShipmentItemDto> ToDto(ShipmentItem shipmentItem)
    {
        var shipment = await _shipments.GetByIdAsync(shipmentItem.ShipmentId);
        var item = await _items.GetByIdAsync(shipmentItem.ItemId);

        if (shipment is null || item is null)
        {
            throw new InvalidOperationException(
                "ShipmentItem must have a valid Shipment and Item."
            );
        }

        return new ShipmentItemDto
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
        };
    }
}
