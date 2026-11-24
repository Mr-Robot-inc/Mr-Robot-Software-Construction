
using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

public class LocationsApiTests : IClassFixture<CargohubApiFactory>
{
    private readonly HttpClient _client;

    public LocationsApiTests(CargohubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    // Helper method: create a Warehouse for Location tests
    private async Task<int> CreateTestWarehouse()
    {
        var code = $"WH{Guid.NewGuid():N}"[..8];

        var dto = new
        {
            Code = code,
            Name = "Test Warehouse",
            Address = "Nieuwe Haven 20",
            City = "Amsterdam",
            ZipCode = "1011AA",
            Province = "Noord-Holland",
            Country = "Netherlands",
            ContactName = "Test Contact",
            ContactPhone = "123456789",
            ContactEmail = "test@example.com"
        };

        var response = await _client.PostAsJsonAsync(
            "/api/warehouses", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var warehouse = await response.Content
            .ReadFromJsonAsync<WarehouseDto>();

        Assert.NotNull(warehouse);

        return warehouse.Id;
    }

    [Fact]
    public async Task Create_ValidLocation_Returns201_AndDataMatches()
    {
        // Arrange
        var warehouseId = await CreateTestWarehouse();

        var code = $"LOC{Guid.NewGuid():N}"[..8];

        var dto = new
        {
            WarehouseId = warehouseId,
            Code = code,
            Name = "Storage Location A"
        };

        // Act
        var post = await _client.PostAsJsonAsync(
            "/api/locations", dto);

        // Assert creation response
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content
            .ReadFromJsonAsync<LocationDto>();

        Assert.NotNull(created);

        // Check that the created response matches submitted data
        Assert.Equal(warehouseId, created.WarehouseId);
        Assert.Equal(dto.Code, created.Code);
        Assert.Equal(dto.Name, created.Name);

        // Retrieve the location from the API
        var get = await _client.GetAsync(
            $"/api/locations/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var retrieved = await get.Content
            .ReadFromJsonAsync<LocationDto>();

        Assert.NotNull(retrieved);

        // Check that retrieved data matches created data
        Assert.Equal(created.Id, retrieved.Id);
        Assert.Equal(warehouseId, retrieved.WarehouseId);
        Assert.Equal(dto.Code, retrieved.Code);
        Assert.Equal(dto.Name, retrieved.Name);
    }

    [Fact]
    public async Task GetAll_Returns200()
    {
        // Act
        var response = await _client.GetAsync("/api/locations");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_UnknownId_Returns404()
    {
        // Act
        var response = await _client.GetAsync(
            "/api/locations/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ValidLocation_Returns200_AndDataMatches()
    {
        // Arrange: create a Warehouse first
        var warehouseId = await CreateTestWarehouse();

        var code = $"LOC{Guid.NewGuid():N}"[..8];

        var createDto = new
        {
            WarehouseId = warehouseId,
            Code = code,
            Name = "Old Location"
        };

        var post = await _client.PostAsJsonAsync(
            "/api/locations", createDto);

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content
            .ReadFromJsonAsync<LocationDto>();

        Assert.NotNull(created);

        // New information
        var updateDto = new
        {
            WarehouseId = warehouseId,
            Code = code,
            Name = "Updated Location"
        };

        // Act: update the Location
        var put = await _client.PutAsJsonAsync(
            $"/api/locations/{created.Id}", updateDto);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        // Retrieve the updated Location
        var get = await _client.GetAsync(
            $"/api/locations/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var location = await get.Content
            .ReadFromJsonAsync<LocationDto>();

        Assert.NotNull(location);

        // Assert: compare retrieved data with update data
        Assert.Equal(created.Id, location.Id);
        Assert.Equal(updateDto.WarehouseId, location.WarehouseId);
        Assert.Equal(updateDto.Code, location.Code);
        Assert.Equal(updateDto.Name, location.Name);
    }

    [Fact]
    public async Task Update_UnknownId_Returns404()
    {
        // Arrange
        var warehouseId = await CreateTestWarehouse();

        var dto = new
        {
            WarehouseId = warehouseId,
            Code = "LOC999",
            Name = "Unknown Location"
        };

        // Act
        var put = await _client.PutAsJsonAsync(
            "/api/locations/99999", dto);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingLocation_Returns200_AndGetReturns404()
    {
        // Arrange
        var warehouseId = await CreateTestWarehouse();

        var code = $"LOC{Guid.NewGuid():N}"[..8];

        var dto = new
        {
            WarehouseId = warehouseId,
            Code = code,
            Name = "Location To Delete"
        };

        var post = await _client.PostAsJsonAsync(
            "/api/locations", dto);

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content
            .ReadFromJsonAsync<LocationDto>();

        Assert.NotNull(created);

        // Act
        var delete = await _client.DeleteAsync(
            $"/api/locations/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);

        var get = await _client.GetAsync(
            $"/api/locations/{created.Id}");

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }
}
