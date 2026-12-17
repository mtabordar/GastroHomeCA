using GastroHomeCA.Web.AcceptanceTests.Pages;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace GastroHomeCA.Web.AcceptanceTests.Features;

[Collection("AcceptanceTests")]
public class PriceHistoryTests
{
    private readonly HttpClient _apiClient;

    public PriceHistoryTests()
    {
        _apiClient = AspireSetup.App.CreateHttpClient(Services.WebApi);
    }

    private static string UniqueBarcode() => Random.Shared.NextInt64(100000000000, 999999999999).ToString();

    private async Task<(int productId, int tripId)> CreateProductAndTrip(decimal initialPrice)
    {
        var barcode = UniqueBarcode();
        var createResponse = await _apiClient.PostAsJsonAsync("/api/Products", new
        {
            name = "Price History " + barcode,
            category = "Test Category",
            barcode,
            currentPrice = initialPrice
        });
        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var productId = await createResponse.Content.ReadFromJsonAsync<int>();

        var tripResponse = await _apiClient.PostAsJsonAsync("/api/ShoppingTrips", new
        {
            tripDate = DateTime.UtcNow,
            note = (string?)null
        });
        tripResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var tripId = await tripResponse.Content.ReadFromJsonAsync<int>();

        return (productId, tripId);
    }

    [Fact]
    public async Task Create_Product_Should_Not_Record_Price_History()
    {
        var (productId, _) = await CreateProductAndTrip(10.0m);

        var history = await _apiClient.GetFromJsonAsync<List<JsonElement>>($"/api/PriceHistory/{productId}");
        history.ShouldNotBeNull();
        history!.Count.ShouldBe(0);
    }

    [Fact]
    public async Task Edit_Product_Price_Should_Not_Record_Price_History()
    {
        var (productId, tripId) = await CreateProductAndTrip(10.0m);

        var updateResponse = await _apiClient.PutAsJsonAsync($"/api/Products/{productId}", new
        {
            id = productId,
            name = "Renamed Product",
            category = "Test Category",
            barcode = (string?)null,
            currentPrice = 12.5m
        });
        updateResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var history = await _apiClient.GetFromJsonAsync<List<JsonElement>>($"/api/PriceHistory/{productId}");
        history.ShouldNotBeNull();
        history!.Count.ShouldBe(0);
        _ = tripId;
    }

    [Fact]
    public async Task Purchase_Product_Should_Record_Price_History()
    {
        var (productId, tripId) = await CreateProductAndTrip(10.0m);

        var itemResponse = await _apiClient.PostAsJsonAsync($"/api/ShoppingTrips/{tripId}/items", new
        {
            productId,
            quantity = 2,
            pricePaid = 12.5m
        });
        itemResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        var history = await _apiClient.GetFromJsonAsync<List<JsonElement>>($"/api/PriceHistory/{productId}");
        history.ShouldNotBeNull();
        history!.Count.ShouldBe(1);
        history[0].GetProperty("price").GetDecimal().ShouldBe(12.5m);
        history[0].GetProperty("productId").GetInt32().ShouldBe(productId);
    }

    [Fact]
    public async Task Get_Price_History_For_Unknown_Product_Should_Return_Empty_List()
    {
        var response = await _apiClient.GetAsync("/api/PriceHistory/999999");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var history = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
        history.ShouldNotBeNull();
        history!.Count.ShouldBe(0);
    }
}