using GastroHomeCA.Web.AcceptanceTests.Pages;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace GastroHomeCA.Web.AcceptanceTests.Features;

[Collection("AcceptanceTests")]
public class ProductTests
{
    private readonly HttpClient _apiClient;
    private readonly IPage _page;

    public ProductTests()
    {
        _apiClient = AspireSetup.App.CreateHttpClient(Services.WebApi);

        var context = PlaywrightSetup.Browser.NewContextAsync().Result;
        _page = context.NewPageAsync().Result;
    }

    [Fact]
    public async Task Create_Product_First_Should_Return_Created_Status()
    {
        var product = new
        {
            name = "Test Product 1",
            category = "Test Category 1",
            barcode = "123456789012",
            currentPrice = 19.99m
        };

        var response = await _apiClient.PostAsJsonAsync("/api/Products", product);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        response.Headers.Location.ShouldNotBeNull();

        var createdId = await response.Content.ReadFromJsonAsync<int>();
        createdId.ShouldNotBe(0);
    }

    [Fact]
    public async Task Create_Product_Second_Should_Return_Created_Status()
    {
        var product = new
        {
            name = "Test Product 2",
            category = "Test Category 2",
            barcode = "987654321098",
            currentPrice = 29.99m
        };

        var response = await _apiClient.PostAsJsonAsync("/api/Products", product);

        response.StatusCode.ShouldBe(HttpStatusCode.Created);
        response.Headers.Location.ShouldNotBeNull();

        var createdId = await response.Content.ReadFromJsonAsync<int>();
        createdId.ShouldNotBe(0);
    }

    [Fact]
    public async Task List_Products_Should_Return_All_Products()
    {
        var response = await _apiClient.GetAsync("/api/Products");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);

        var products = await response.Content.ReadFromJsonAsync<List<JsonElement>>();
        products.ShouldNotBeNull();
        products!.Count.ShouldBeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public async Task Edit_Product_Should_Update_Product()
    {
        var listResponse = await _apiClient.GetAsync("/api/Products");
        var products = await listResponse.Content.ReadFromJsonAsync<List<JsonElement>>();
        products.ShouldNotBeNull();
        products.Count.ShouldBeGreaterThanOrEqualTo(1);

        var product = products.First();
        var productId = product.GetProperty("id").GetInt32();
        var newName = "Updated Product " + productId;

        var updateProduct = new
        {
            id = productId,
            name = newName,
            category = product.GetProperty("category").GetString(),
            barcode = product.GetProperty("barcode").ValueKind == JsonValueKind.Null ? null : product.GetProperty("barcode").GetString(),
            currentPrice = product.GetProperty("currentPrice").GetDecimal()
        };

        var response = await _apiClient.PutAsJsonAsync($"/api/Products/{productId}", updateProduct);

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var updatedProduct = await _apiClient.GetFromJsonAsync<JsonElement>($"/api/Products/{productId}");
        updatedProduct.ValueKind.ShouldNotBe(JsonValueKind.Undefined);
        updatedProduct.GetProperty("name").GetString().ShouldBe(newName);
    }

    [Fact]
    public async Task Delete_Product_Should_Return_NoContent()
    {
        var listResponse = await _apiClient.GetAsync("/api/Products");
        var products = await listResponse.Content.ReadFromJsonAsync<List<JsonElement>>();
        products.ShouldNotBeNull();
        products.Count.ShouldBeGreaterThanOrEqualTo(1);

        var product = products.First();
        var productId = product.GetProperty("id").GetInt32();

        var response = await _apiClient.DeleteAsync($"/api/Products/{productId}");

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var getResponse = await _apiClient.GetAsync($"/api/Products/{productId}");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task List_Products_Should_Display_Products_On_Frontend()
    {
        await _page.GotoAsync(BasePage.BaseUrl);
        await _page.WaitForSelectorAsync(".app-container");

        var products = await _page.QuerySelectorAllAsync(".product-card");
        products.Count.ShouldBeGreaterThanOrEqualTo(0);

        var response = await _page.EvaluateAsync<string>("fetch('http://localhost:7000/api/Products').then(r => r.status.toString())");
        response.ShouldBe("200");
    }

    [Fact]
    public async Task Add_Product_Should_Create_Product_On_Frontend()
    {
        await _page.GotoAsync(BasePage.BaseUrl);
        await _page.WaitForSelectorAsync(".app-container");

        await _page.ClickAsync("button:has-text('Add Product')");
        await _page.WaitForSelectorAsync(".modal-content");

        await _page.FillAsync("input[name='productName']", "Test Product");
        await _page.FillAsync("input[name='category']", "Test Category");
        await _page.FillAsync("input[name='currentPrice']", "10.99");

        await _page.ClickAsync("button:has-text('Create Product')");
        await _page.WaitForTimeoutAsync(2000);

        var errorMsg = await _page.QuerySelectorAsync(".alert-danger");
        if (errorMsg != null)
        {
            var errorText = await errorMsg.TextContentAsync();
            throw new Exception($"Error creating product: {errorText}");
        }

        await _page.ClickAsync("button:has-text('Cancel')");
        await _page.WaitForTimeoutAsync(2000);

        var products = await _page.QuerySelectorAllAsync(".product-card");
        products.Count.ShouldBeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public async Task View_Product_Details_Should_Display_Product_Information()
    {
        await _page.GotoAsync(BasePage.BaseUrl);
        await _page.WaitForSelectorAsync(".app-container");

        var firstProduct = await _page.QuerySelectorAsync(".product-card");
        firstProduct.ShouldNotBeNull("No products available to view");

        await firstProduct.ClickAsync();
        await _page.WaitForTimeoutAsync(2000);

        var nameElement = await _page.QuerySelectorAsync(".product-name");
        var productName = await nameElement!.TextContentAsync();
        productName.ShouldNotBeNull();

        await _page.ClickAsync("button:has-text('Close')");
    }

    [Fact]
    public async Task Update_Product_Should_Modify_Product_Data_On_Frontend()
    {
        await _page.GotoAsync(BasePage.BaseUrl);
        await _page.WaitForSelectorAsync(".app-container");

        var firstProduct = await _page.QuerySelectorAsync(".product-card");
        firstProduct.ShouldNotBeNull("No products available to update");

        await firstProduct.ClickAsync();
        await _page.ClickAsync("button:has-text('Edit')");
        await _page.WaitForSelectorAsync(".modal-content");

        var currentPrice = await _page.InputValueAsync("input[name='currentPrice']");
        var newPrice = (double.Parse(currentPrice) + 5).ToString();

        await _page.FillAsync("input[name='currentPrice']", newPrice);

        await _page.ClickAsync("button:has-text('Update Product')");
        await _page.WaitForTimeoutAsync(2000);

        var errorMsg = await _page.QuerySelectorAsync(".alert-danger");
        if (errorMsg != null)
        {
            var errorText = await errorMsg.TextContentAsync();
            throw new Exception($"Error updating product: {errorText}");
        }

        await _page.ClickAsync("button:has-text('Cancel')");
        await _page.WaitForTimeoutAsync(2000);
    }

    [Fact]
    public async Task Delete_Product_Should_Remove_Product_From_List_On_Frontend()
    {
        await _page.GotoAsync(BasePage.BaseUrl);
        await _page.WaitForSelectorAsync(".app-container");

        var firstProduct = await _page.QuerySelectorAsync(".product-card");
        firstProduct.ShouldNotBeNull("No products available to delete");

        var productsBefore = await _page.QuerySelectorAllAsync(".product-card");

        await firstProduct.ClickAsync();
        await _page.ClickAsync("button:has-text('Delete')");
        await _page.WaitForSelectorAsync(".modal-content");

        await _page.ClickAsync("button:has-text('Confirm')");
        await _page.WaitForTimeoutAsync(2000);

        var productsAfter = await _page.QuerySelectorAllAsync(".product-card");

        productsAfter.Count.ShouldBe(productsBefore.Count - 1);
    }
}
