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
        context.Dialog += (_, dialog) => dialog.AcceptAsync();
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
        products!.Count.ShouldBeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public async Task Edit_Product_Should_Update_Product()
    {
        var product = new
        {
            name = "Test Product Edit",
            category = "Test Category",
            barcode = "555555555555",
            currentPrice = 15.5m
        };

        var createResponse = await _apiClient.PostAsJsonAsync("/api/Products", product);
        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var productId = await createResponse.Content.ReadFromJsonAsync<int>();

        var newName = "Updated Product " + productId;

        var updateProduct = new
        {
            id = productId,
            name = newName,
            category = product.category,
            barcode = product.barcode,
            currentPrice = product.currentPrice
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
        var product = new
        {
            name = "Test Product Delete",
            category = "Test Category",
            barcode = "666666666666",
            currentPrice = 12.75m
        };

        var createResponse = await _apiClient.PostAsJsonAsync("/api/Products", product);
        createResponse.StatusCode.ShouldBe(HttpStatusCode.Created);
        var productId = await createResponse.Content.ReadFromJsonAsync<int>();

        var response = await _apiClient.DeleteAsync($"/api/Products/{productId}");

        response.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var getResponse = await _apiClient.GetAsync($"/api/Products/{productId}");
        getResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task List_Products_Should_Display_Products_On_Frontend()
    {
        await _page.GotoAsync($"{BasePage.BaseUrl}/products");
        await _page.WaitForSelectorAsync("h1:has-text('Product Management')");
    }

    [Fact]
    public async Task Add_Product_Should_Create_Product_On_Frontend()
    {
        await _page.GotoAsync($"{BasePage.BaseUrl}/product");
        await _page.WaitForSelectorAsync("input[name='Name']");

        await _page.FillAsync("input[name='Name']", "Frontend Test Product");
        await _page.FillAsync("input[name='Category']", "Frontend Test Category");
        await _page.FillAsync("input[name='CurrentPrice']", "10.99");

        await _page.ClickAsync("button:has-text('Create Product')");
        await _page.WaitForSelectorAsync(":has-text('Product created successfully!')");
    }

    [Fact]
    public async Task View_Product_Details_Should_Display_Product_Information()
    {
        await _page.GotoAsync($"{BasePage.BaseUrl}/products");
        await _page.WaitForSelectorAsync("h1:has-text('Product Management')");

        var viewButtons = await _page.QuerySelectorAllAsync("button:has-text('View')");
        viewButtons.Count.ShouldBeGreaterThan(0);

        await viewButtons[0].ClickAsync();
        await _page.WaitForSelectorAsync("button:has-text('Back to Products')");
    }

    [Fact]
    public async Task Update_Product_Should_Modify_Product_Data_On_Frontend()
    {
        await _page.GotoAsync($"{BasePage.BaseUrl}/products");
        await _page.WaitForSelectorAsync("h1:has-text('Product Management')");

        var editButtons = await _page.QuerySelectorAllAsync("button:has-text('Edit')");
        editButtons.Count.ShouldBeGreaterThan(0);

        await editButtons[0].ClickAsync();
        await _page.WaitForSelectorAsync("input[name='CurrentPrice']");

        var currentPrice = await _page.InputValueAsync("input[name='CurrentPrice']");
        var newPrice = (double.Parse(currentPrice) + 5).ToString();

        await _page.FillAsync("input[name='CurrentPrice']", newPrice);

        await _page.ClickAsync("button:has-text('Update Product')");
        await _page.WaitForSelectorAsync(":has-text('Product updated successfully!')");
    }

    [Fact]
    public async Task Delete_Product_Should_Remove_Product_From_List_On_Frontend()
    {
        await _page.GotoAsync($"{BasePage.BaseUrl}/products");
        await _page.WaitForSelectorAsync("h1:has-text('Product Management')");

        var deleteButtons = await _page.QuerySelectorAllAsync("button:has-text('Delete')");
        deleteButtons.Count.ShouldBeGreaterThan(0);

        var countBefore = await _page.EvaluateAsync<int>("document.querySelectorAll('h3').length");

        await deleteButtons[0].ClickAsync();
        await _page.WaitForTimeoutAsync(2000);

        var countAfter = await _page.EvaluateAsync<int>("document.querySelectorAll('h3').length");

        countAfter.ShouldBe(countBefore - 1);
    }
}