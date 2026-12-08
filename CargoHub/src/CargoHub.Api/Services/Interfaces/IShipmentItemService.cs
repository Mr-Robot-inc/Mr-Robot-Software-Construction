using CargoHub.Api.Dtos;

namespace CargoHub.Api.Services
{
    public interface IShipmentItemService
    {
        Task<List<ShipmentItemDto>> GetAllAsync();
        Task<ShipmentItemDto?> GetByIdAsync(int id);
        Task<ShipmentItemDto> CreateAsync(CreateShipmentItemDto   dto);
        Task<ShipmentItemDto?> UpdateAsync(int id, UpdateShipmentItemDto dto);
        Task<bool?> DeleteAsync(int id);
    }
}

    

