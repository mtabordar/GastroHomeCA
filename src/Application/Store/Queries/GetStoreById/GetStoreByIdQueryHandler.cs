namespace GastroHomeCA.Application.Store.Queries.GetStoreById;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Exceptions;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Application.Store.Mappings;

public class GetStoreByIdQueryHandler(IApplicationDbContext context) : IRequestHandler<GetStoreByIdQuery, StoreDto>
{
    public async Task<StoreDto> Handle(GetStoreByIdQuery request, CancellationToken cancellationToken)
    {
        var store = await context.Stores
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (store == null)
        {
            throw new NotFoundException(request.Id);
        }

        return StoreMappings.ToStoreDto(store);
    }
}