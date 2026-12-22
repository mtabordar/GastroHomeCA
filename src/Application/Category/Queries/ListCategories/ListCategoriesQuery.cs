namespace GastroHomeCA.Application.Category.Queries.ListCategories;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve all categories.
/// </summary>
public class ListCategoriesQuery : IRequest<List<CategoryDto>>
{
    public ListCategoriesQuery() { }
}