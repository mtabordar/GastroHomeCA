namespace GastroHomeCA.Application.Store.Queries.ListStores;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Application.Store.Mappings;

/// <summary>
/// Handler to retrieve all stores.
/// </summary>
public class ListStoresQueryHandler(IApplicationDbContext context) : IRequestHandler<ListStoresQuery, List<StoreDto>>
{
    public async Task<List<StoreDto>> Handle(ListStoresQuery request, CancellationToken cancellationToken)
    {
        var stores = await context.Stores
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        return stores.Select(StoreMappings.ToStoreDto).ToList();
    }
}