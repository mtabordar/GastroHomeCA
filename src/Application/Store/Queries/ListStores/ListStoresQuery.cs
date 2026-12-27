namespace GastroHomeCA.Application.Store.Queries.ListStores;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GastroHomeCA.Application.Common.DTOs;

/// <summary>
/// Query to retrieve all stores.
/// </summary>
public class ListStoresQuery : IRequest<List<StoreDto>>
{
    public ListStoresQuery() { }
}