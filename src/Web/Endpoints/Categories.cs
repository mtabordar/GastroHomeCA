using GastroHomeCA.Application.Category.Commands.Create;
using GastroHomeCA.Application.Category.Commands.Delete;
using GastroHomeCA.Application.Category.Commands.Update;
using GastroHomeCA.Application.Category.Queries.GetCategoryById;
using GastroHomeCA.Application.Category.Queries.ListCategories;
using GastroHomeCA.Application.Common.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GastroHomeCA.Web.Endpoints;

public class Categories : IEndpointGroup
{
    public static string? RoutePrefix => null;

    public static void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapPost(CreateCategory);
        groupBuilder.MapPut(UpdateCategory, "{id:int}");
        groupBuilder.MapDelete(DeleteCategory, "{id:int}");
        groupBuilder.MapGet("/{id:int}", GetCategory);
        groupBuilder.MapGet("", ListCategories);
    }

    [EndpointSummary("Create a new Category")]
    [EndpointDescription("Creates a new category using the provided name and returns the ID of the created item.")]
    public static async Task<Created<int>> CreateCategory(ISender sender, CreateCategoryCommand command)
    {
        var id = await sender.Send(command);
        return TypedResults.Created($"/api/Categories/{id}", id);
    }

    [EndpointSummary("Update an existing Category")]
    [EndpointDescription("Updates an existing category with the provided name.")]
    public static async Task<Results<NoContent, BadRequest>> UpdateCategory(ISender sender, int id, UpdateCategoryCommand command)
    {
        if (id != command.Id) return TypedResults.BadRequest();

        await sender.Send(command);

        return TypedResults.NoContent();
    }

    [EndpointSummary("Delete a Category")]
    [EndpointDescription("Deletes a category by its ID. Fails if the category is used by one or more products.")]
    public static async Task<NoContent> DeleteCategory(ISender sender, int id)
    {
        var command = new DeleteCategoryCommand { Id = id };
        await sender.Send(command);
        return TypedResults.NoContent();
    }

    [EndpointSummary("Get a Category by ID")]
    [EndpointDescription("Returns a category by its ID.")]
    public static async Task<CategoryDto> GetCategory(ISender sender, int id)
    {
        var query = new GetCategoryByIdQuery(id);
        var category = await sender.Send(query);
        return category;
    }

    [EndpointSummary("List All Categories")]
    [EndpointDescription("Returns a list of all categories, ordered by name.")]
    public static async Task<List<CategoryDto>> ListCategories(ISender sender)
    {
        var query = new ListCategoriesQuery();
        var categories = await sender.Send(query);
        return categories;
    }
}