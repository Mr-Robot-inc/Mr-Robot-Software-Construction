
using System.Net;
using System.Net.Http.Json;
using CargoHub.Api.Dtos;

namespace CargoHub.Tests.Integration;

public class ShipmentItemsApiTests : IClassFixture<CargohubApiFactory>
{
    private readonly HttpClient _client;

    public ShipmentItemsApiTests(CargohubApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    // Helper method: create an Item for ShipmentItem tests
    private async Task<int> CreateTestItem()
    {
        var code = $"IT{Guid.NewGuid():N}"[..8];

        var dto = new
        {
            Code = code,
            Description = "Test Item",
            BarCode = $"BC{Guid.NewGuid():N}"[..12],
            ModeNumber = "MOD001",
            CommodityCode = "COM001",
            UnitWeight = 2.5,
            CaseSize = 10,
            PackagingType = "Box",
            OrderMultiple = 5
        };

        var response = await _client.PostAsJsonAsync(
            "/api/items", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var item = await response.Content.ReadFromJsonAsync<ItemDto>();

        Assert.NotNull(item);

        return item.Id;
    }

    // Helper method: create a Shipment for ShipmentItem tests
    private async Task<int> CreateTestShipment()
    {
        var dto = new
        {
            Reference = $"SH{Guid.NewGuid():N}"[..10],
            OrderId = 1,
            ShipmentType = "I",
            ShipmentStatus = "Pending",
            CarrierName = "Test Carrier",
            ShippingMethod = "Road",
            PaymentType = "Prepaid"
        };

        var response = await _client.PostAsJsonAsync(
            "/api/shipments", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var shipment = await response.Content
            .ReadFromJsonAsync<ShipmentDto>();

        Assert.NotNull(shipment);

        return shipment.Id;
    }

    // Helper method: create a ShipmentItem
    private async Task<ShipmentItemDto> CreateTestShipmentItem()
    {
        var shipmentId = await CreateTestShipment();
        var itemId = await CreateTestItem();

        var dto = new
        {
            ShipmentId = shipmentId,
            ItemId = itemId,
            Amount = 10
        };

        var response = await _client.PostAsJsonAsync(
            "/api/shipmentitems", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var shipmentItem = await response.Content
            .ReadFromJsonAsync<ShipmentItemDto>();

        Assert.NotNull(shipmentItem);

        return shipmentItem;
    }

    [Fact]
    public async Task Create_ValidShipmentItem_Returns201_AndDataMatches()
    {
        // Arrange
        var shipmentId = await CreateTestShipment();
        var itemId = await CreateTestItem();

        var dto = new
        {
            ShipmentId = shipmentId,
            ItemId = itemId,
            Amount = 10
        };

        // Act
        var post = await _client.PostAsJsonAsync(
            "/api/shipmentitems", dto);

        // Assert creation response
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content
            .ReadFromJsonAsync<ShipmentItemDto>();

        Assert.NotNull(created);

        // Check the returned Shipment
        Assert.Equal(shipmentId, created.Shipment.Id);

        // Check the returned Item
        Assert.Equal(itemId, created.Item.Id);

        // Check the amount
        Assert.Equal(dto.Amount, created.Amount);

        // Retrieve the ShipmentItem from the API
        var get = await _client.GetAsync(
            $"/api/shipmentitems/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var retrieved = await get.Content
            .ReadFromJsonAsync<ShipmentItemDto>();

        Assert.NotNull(retrieved);

        // Check retrieved data
        Assert.Equal(created.Id, retrieved.Id);
        Assert.Equal(shipmentId, retrieved.Shipment.Id);
        Assert.Equal(itemId, retrieved.Item.Id);
        Assert.Equal(dto.Amount, retrieved.Amount);
    }

    [Fact]
    public async Task GetAll_Returns200()
    {
        // Act
        var response = await _client.GetAsync("/api/shipmentitems");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_UnknownId_Returns404()
    {
        // Act
        var response = await _client.GetAsync(
            "/api/shipmentitems/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ValidShipmentItem_Returns200_AndDataMatches()
    {
        // Arrange
        var shipmentId = await CreateTestShipment();
        var itemId = await CreateTestItem();

        var createDto = new
        {
            ShipmentId = shipmentId,
            ItemId = itemId,
            Amount = 10
        };

        var post = await _client.PostAsJsonAsync(
            "/api/shipmentitems", createDto);

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var created = await post.Content
            .ReadFromJsonAsync<ShipmentItemDto>();

        Assert.NotNull(created);

        // New amount
        var updateDto = new
        {
            ShipmentId = shipmentId,
            ItemId = itemId,
            Amount = 25
        };

        // Act
        var put = await _client.PutAsJsonAsync(
            $"/api/shipmentitems/{created.Id}", updateDto);

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);

        // Retrieve updated ShipmentItem
        var get = await _client.GetAsync(
            $"/api/shipmentitems/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);

        var shipmentItem = await get.Content
            .ReadFromJsonAsync<ShipmentItemDto>();

        Assert.NotNull(shipmentItem);

        // Assert
        Assert.Equal(created.Id, shipmentItem.Id);
        Assert.Equal(shipmentId, shipmentItem.Shipment.Id);
        Assert.Equal(itemId, shipmentItem.Item.Id);
        Assert.Equal(updateDto.Amount, shipmentItem.Amount);
    }

    [Fact]
    public async Task Update_UnknownId_Returns404()
    {
        // Arrange
        var shipmentId = await CreateTestShipment();
        var itemId = await CreateTestItem();

        var dto = new
        {
            ShipmentId = shipmentId,
            ItemId = itemId,
            Amount = 10
        };

        // Act
        var put = await _client.PutAsJsonAsync(
            "/api/shipmentitems/99999", dto);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingShipmentItem_Returns204_AndGetReturns404()
    {
        // Arrange
        var shipmentItem = await CreateTestShipmentItem();

        // Act
        var delete = await _client.DeleteAsync(
            $"/api/shipmentitems/{shipmentItem.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);

        var get = await _client.GetAsync(
            $"/api/shipmentitems/{shipmentItem.Id}");

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404()
    {
        // Act
        var response = await _client.DeleteAsync(
            "/api/shipmentitems/99999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
