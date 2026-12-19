using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace GastroHomeCA.Web.AcceptanceTests.Features;

[Collection("AcceptanceTests")]
public class PurchaseHistoryTests
{
    private readonly HttpClient _apiClient;

    public PurchaseHistoryTests()
    {
        _apiClient = AspireSetup.App.CreateHttpClient(Services.WebApi);
    }

    private static string UniqueBarcode() => Random.Shared.NextInt64(100000000000, 999999999999).ToString();

    private async Task<int> CreateProduct(string name)
    {
        var response = await _apiClient.PostAsJsonAsync("/api/Products", new
        {
            name,
            category = "Test Category",
            barcode = UniqueBarcode(),
            currentPrice = 5.0m
        });
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        return await response.Content.ReadFromJsonAsync<int>();
    }

    private async Task<int> CreateTrip(DateTime tripDate, string? note = null)
    {
        var response = await _apiClient.PostAsJsonAsync("/api/ShoppingTrips", new
        {
            tripDate,
            note
        });
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        return await response.Content.ReadFromJsonAsync<int>();
    }

    private async Task AddItem(int tripId, int productId, int quantity, decimal pricePaid)
    {
        var response = await _apiClient.PostAsJsonAsync($"/api/ShoppingTrips/{tripId}/items", new
        {
            productId,
            quantity,
            pricePaid
        });
        response.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Get_Purchase_History_Should_Return_Entries_With_Product_Trip_And_Subtotal()
    {
        var productId = await CreateProduct("History Bread " + UniqueBarcode());
        var tripId = await CreateTrip(DateTime.UtcNow, "History trip");
        await AddItem(tripId, productId, 3, 2.5m);

        var response = await _apiClient.GetAsync($"/api/PurchaseHistory?productId={productId}");
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var entries = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
        entries.ShouldNotBeNull();

        entries.ShouldContain(e => e.GetProperty("shoppingTripId").GetInt32() == tripId);
        var entry = entries.First(e => e.GetProperty("shoppingTripId").GetInt32() == tripId);
        entry.GetProperty("productName").GetString().ShouldStartWith("History Bread");
        entry.GetProperty("quantity").GetInt32().ShouldBe(3);
        entry.GetProperty("pricePaid").GetDecimal().ShouldBe(2.5m);
        entry.GetProperty("subtotal").GetDecimal().ShouldBe(7.5m);
        entry.GetProperty("shoppingTripItemId").GetInt32().ShouldBeGreaterThan(0);
    }

    [Fact]
    public async Task Get_Purchase_History_Should_Filter_By_Trip()
    {
        var productId = await CreateProduct("History Filter " + UniqueBarcode());
        var tripOne = await CreateTrip(DateTime.UtcNow);
        var tripTwo = await CreateTrip(DateTime.UtcNow.AddDays(-1));
        await AddItem(tripOne, productId, 1, 1.0m);
        await AddItem(tripTwo, productId, 2, 1.0m);

        var response = await _apiClient.GetAsync($"/api/PurchaseHistory?tripId={tripOne}");
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var entries = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
        entries.ShouldNotBeNull();
        entries!.ShouldNotBeEmpty();
        entries.ShouldAllBe(e => e.GetProperty("shoppingTripId").GetInt32() == tripOne);
        entries.Count.ShouldBe(1);
    }

    [Fact]
    public async Task Get_Purchase_History_Should_Filter_By_Date_Range()
    {
        var productId = await CreateProduct("History Dates " + UniqueBarcode());
        var oldTrip = await CreateTrip(DateTime.UtcNow.AddDays(-30));
        var newTrip = await CreateTrip(DateTime.UtcNow);
        await AddItem(oldTrip, productId, 1, 1.0m);
        await AddItem(newTrip, productId, 1, 1.0m);

        var from = DateTime.UtcNow.AddDays(-7).ToString("yyyy-MM-dd");
        var response = await _apiClient.GetAsync($"/api/PurchaseHistory?productId={productId}&from={from}");
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var entries = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
        entries.ShouldNotBeNull();
        entries!.ShouldNotBeEmpty();
        entries.ShouldAllBe(e => e.GetProperty("shoppingTripId").GetInt32() == newTrip);
    }

    [Fact]
    public async Task Get_Purchase_History_With_Invalid_Date_Range_Should_Return_Bad_Request()
    {
        var response = await _apiClient.GetAsync("/api/PurchaseHistory?from=2026-02-01&to=2026-01-01");

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_Purchase_Summary_Should_Return_Totals_And_Frequencies()
    {
        var productId = await CreateProduct("Summary Milk " + UniqueBarcode());
        var tripOne = await CreateTrip(DateTime.UtcNow.AddDays(-2));
        var tripTwo = await CreateTrip(DateTime.UtcNow.AddDays(-1));
        await AddItem(tripOne, productId, 2, 3.0m);
        await AddItem(tripTwo, productId, 1, 4.0m);

        var response = await _apiClient.GetAsync("/api/PurchaseHistory/summary");
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var summary = await response.Content.ReadFromJsonAsync<JsonElement>();

        summary.GetProperty("totalSpent").GetDecimal().ShouldBeGreaterThanOrEqualTo(10.0m);
        summary.GetProperty("itemCount").GetInt32().ShouldBeGreaterThanOrEqualTo(2);
        summary.GetProperty("tripCount").GetInt32().ShouldBeGreaterThanOrEqualTo(2);
        summary.GetProperty("productCount").GetInt32().ShouldBeGreaterThanOrEqualTo(1);

        var topProducts = summary.GetProperty("topProducts");
        topProducts.GetArrayLength().ShouldBeGreaterThan(0);

        var milk = topProducts.EnumerateArray()
            .FirstOrDefault(p => p.GetProperty("productName").GetString()?.StartsWith("Summary Milk") == true);
        milk.ValueKind.ShouldNotBe(JsonValueKind.Undefined);
        milk.GetProperty("timesPurchased").GetInt32().ShouldBeGreaterThanOrEqualTo(2);
        milk.GetProperty("totalQuantity").GetInt32().ShouldBeGreaterThanOrEqualTo(3);
        milk.GetProperty("totalSpent").GetDecimal().ShouldBeGreaterThanOrEqualTo(10.0m);
    }

    [Fact]
    public async Task Get_Purchase_Summary_Should_Filter_By_Product()
    {
        var productId = await CreateProduct("Summary Filtered " + UniqueBarcode());
        var tripId = await CreateTrip(DateTime.UtcNow);
        await AddItem(tripId, productId, 1, 2.0m);

        var response = await _apiClient.GetAsync($"/api/PurchaseHistory/summary?productId={productId}");
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var summary = await response.Content.ReadFromJsonAsync<JsonElement>();
        summary.GetProperty("totalSpent").GetDecimal().ShouldBe(2.0m);
        summary.GetProperty("itemCount").GetInt32().ShouldBe(1);
        summary.GetProperty("productCount").GetInt32().ShouldBe(1);

        var topProducts = summary.GetProperty("topProducts");
        topProducts.GetArrayLength().ShouldBe(1);
        topProducts[0].GetProperty("productId").GetInt32().ShouldBe(productId);
    }
}