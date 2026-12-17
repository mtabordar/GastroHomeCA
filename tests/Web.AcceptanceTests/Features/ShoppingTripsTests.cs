using GastroHomeCA.Web.AcceptanceTests.Pages;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace GastroHomeCA.Web.AcceptanceTests.Features;

[Collection("AcceptanceTests")]
public class ShoppingTripsTests
{
    private readonly HttpClient _apiClient;

    public ShoppingTripsTests()
    {
        _apiClient = AspireSetup.App.CreateHttpClient(Services.WebApi);
    }

    private static string UniqueBarcode() => Random.Shared.NextInt64(100000000000, 999999999999).ToString();

    [Fact]
    public async Task Create_ShoppingTrip_Should_Return_Created_Status()
    {
        var response = await _apiClient.PostAsJsonAsync("/api/ShoppingTrips", new
        {
            tripDate = DateTime.UtcNow,
            note = "Weekly shop"
        });

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        response.Headers.Location.ShouldNotBeNull();

        var createdId = await response.Content.ReadFromJsonAsync<int>();
        createdId.ShouldNotBe(0);
    }

    [Fact]
    public async Task Add_Item_Should_Return_Created_With_Subtotal_And_Total()
    {
        var barcode = UniqueBarcode();
        var productResponse = await _apiClient.PostAsJsonAsync("/api/Products", new
        {
            name = "Trip Item " + barcode,
            category = "Test Category",
            barcode,
            currentPrice = 5.0m
        });
        productResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var productId = await productResponse.Content.ReadFromJsonAsync<int>();

        var tripResponse = await _apiClient.PostAsJsonAsync("/api/ShoppingTrips", new
        {
            tripDate = DateTime.UtcNow,
            note = (string?)null
        });
        var tripId = await tripResponse.Content.ReadFromJsonAsync<int>();

        var itemResponse = await _apiClient.PostAsJsonAsync($"/api/ShoppingTrips/{tripId}/items", new
        {
            productId,
            quantity = 3,
            pricePaid = 2.0m
        });
        itemResponse.StatusCode.ShouldBe(HttpStatusCode.Created);

        var trip = await _apiClient.GetFromJsonAsync<JsonElement>($"/api/ShoppingTrips/{tripId}");
        trip.GetProperty("items").GetArrayLength().ShouldBe(1);

        var item = trip.GetProperty("items")[0];
        item.GetProperty("productName").GetString().ShouldBe("Trip Item " + barcode);
        item.GetProperty("quantity").GetInt32().ShouldBe(3);
        item.GetProperty("subtotal").GetDecimal().ShouldBe(6.0m);
        trip.GetProperty("total").GetDecimal().ShouldBe(6.0m);
    }

    [Fact]
    public async Task Add_Item_To_Unknown_Trip_Should_Return_NotFound()
    {
        var response = await _apiClient.PostAsJsonAsync("/api/ShoppingTrips/999999/items", new
        {
            productId = 1,
            quantity = 1,
            pricePaid = 1.0m
        });

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Add_Item_With_Unknown_Product_Should_Return_NotFound()
    {
        var tripResponse = await _apiClient.PostAsJsonAsync("/api/ShoppingTrips", new
        {
            tripDate = DateTime.UtcNow,
            note = (string?)null
        });
        var tripId = await tripResponse.Content.ReadFromJsonAsync<int>();

        var response = await _apiClient.PostAsJsonAsync($"/api/ShoppingTrips/{tripId}/items", new
        {
            productId = 999999,
            quantity = 1,
            pricePaid = 1.0m
        });

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task List_ShoppingTrips_Should_Include_Summary()
    {
        var tripResponse = await _apiClient.PostAsJsonAsync("/api/ShoppingTrips", new
        {
            tripDate = DateTime.UtcNow,
            note = "Summary trip"
        });
        var tripId = await tripResponse.Content.ReadFromJsonAsync<int>();

        var response = await _apiClient.GetAsync("/api/ShoppingTrips");
        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var trips = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
        trips.ShouldNotBeNull();

        var trip = trips!.FirstOrDefault(t => t.GetProperty("id").GetInt32() == tripId);
        trip.ValueKind.ShouldNotBe(JsonValueKind.Undefined);
        trip.GetProperty("note").GetString().ShouldBe("Summary trip");
    }

    [Fact]
    public async Task Get_Unknown_ShoppingTrip_Should_Return_NotFound()
    {
        var response = await _apiClient.GetAsync("/api/ShoppingTrips/999999");

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}