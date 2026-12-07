using CargoHub.Api.Dtos;
using CargoHub.Api.Models;
using CargoHub.Api.Repositories;
namespace CargoHub.Api.Services
{
    public class ShipmentItemService : IShipmentItemService
    {
        private readonly IRepository<ShipmentItem> _shipmentItemRepository;
        public ShipmentItemService(IRepository<ShipmentItem> shipmentItemRepository)
        {
            _shipmentItemRepository = shipmentItemRepository;
        }
        public async Task<List<ShipmentItemDto>> GetAllAsync()
        {
            var shipmentItems = await _shipmentItemRepository.GetAllWithIncludesAsync(
                si => si.Shipment,
                si => si.Item
            );

            return shipmentItems.Select(ToDto).ToList();
        }
        public async Task<ShipmentItemDto?> GetByIdAsync(int id)
        {
            var shipmentItem = await _shipmentItemRepository.GetByIdWithIncludesAsync(
                id,
                si => si.Shipment,
                si => si.Item
            );

            return shipmentItem is null ? null : ToDto(shipmentItem);
        }
        public async Task<ShipmentItemDto?> CreateAsync(CreateShipmentItemDto dto)
        {
            var shipmentItem = new ShipmentItem
            {
                ShipmentId = dto.ShipmentId,
                ItemId = dto.ItemId,
                Amount = dto.Amount
            };

            _shipmentItemRepository.Add(shipmentItem);
            await _shipmentItemRepository.SaveChangesAsync();

            var createdItem = await _shipmentItemRepository.GetByIdWithIncludesAsync(
                shipmentItem.Id,
                si => si.Shipment,
                si => si.Item
            );

            return createdItem is null ? null : ToDto(createdItem);
        }
        public async Task<ShipmentItemDto?> UpdateAsync(int id, UpdateShipmentItemDto dto)
        {
            var existingShipmentItem =
                await _shipmentItemRepository.GetByIdAsync(id);

            if (existingShipmentItem is null)
                return null;

            existingShipmentItem.ShipmentId = dto.ShipmentId;
            existingShipmentItem.ItemId = dto.ItemId;
            existingShipmentItem.Amount = dto.Amount;

            await _shipmentItemRepository.SaveChangesAsync();

            var updatedShipmentItem =
                await _shipmentItemRepository.GetByIdWithIncludesAsync(
                    id,
                    si => si.Shipment,
                    si => si.Item
                );

            return updatedShipmentItem is null ? null : ToDto(updatedShipmentItem);
        }

        public async Task<bool?> DeleteAsync(int id)
        {
            var existingShipmentItem =
                await _shipmentItemRepository.GetByIdAsync(id);

            if (existingShipmentItem is null)
                return null;

            _shipmentItemRepository.Delete(existingShipmentItem);
            await _shipmentItemRepository.SaveChangesAsync();

            return true;
        }
        private static ShipmentItemDto ToDto(ShipmentItem shipmentItem)
        {
            return new ShipmentItemDto
            {
                Id = shipmentItem.Id,
                Shipment = new ShipmentShipmentItemDto
                {
                    Id = shipmentItem.Shipment.Id,
                    Reference = shipmentItem.Shipment.Reference,
                    ShipmentDate = shipmentItem.Shipment.ShipmentDate,
                    ShipmentType = shipmentItem.Shipment.ShipmentType,
                    ShipmentStatus = shipmentItem.Shipment.ShipmentStatus,
                    CarrierName = shipmentItem.Shipment.CarrierName,
                    ShippingMethod = shipmentItem.Shipment.ShippingMethod,
                    PaymentType = shipmentItem.Shipment.PaymentType
                },
                Item = new ItemShipmentItemDto
                {
                    Code = shipmentItem.Item.Code,
                    Description = shipmentItem.Item.Description,
                    BarCode = shipmentItem.Item.BarCode,
                    ModeNumber = shipmentItem.Item.ModeNumber,
                    CommodityCode = shipmentItem.Item.CommodityCode,
                    UnitWeight = shipmentItem.Item.UnitWeight,
                    ItemLineId = shipmentItem.Item.ItemLineId,
                    ItemGroupId = shipmentItem.Item.ItemGroupId,
                    ItemTypeId = shipmentItem.Item.ItemTypeId,
                    MinPurchaseQty = shipmentItem.Item.MinPurchaseQty,
                    CaseSize = shipmentItem.Item.CaseSize,
                    PackagingType = shipmentItem.Item.PackagingType,
                    OrderMultiple = shipmentItem.Item.OrderMultiple,
                    SupplierId = shipmentItem.Item.SupplierId,
                    SupplierSku = shipmentItem.Item.SupplierSku,
                    CreatedAt = shipmentItem.Item.CreatedAt,
                    UpdatedAt = shipmentItem.Item.UpdatedAt
                },
                Amount = shipmentItem.Amount
            };
        }


    }
}
