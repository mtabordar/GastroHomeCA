namespace GastroHomeCA.Application.PriceHistory.Queries.GetPriceHistoryByProductId;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Interfaces;
using GastroHomeCA.Application.PriceHistory.Mappings;
using Microsoft.EntityFrameworkCore;

public class GetPriceHistoryByProductIdQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetPriceHistoryByProductIdQuery, List<PriceHistoryDto>>
{
    public async Task<List<PriceHistoryDto>> Handle(GetPriceHistoryByProductIdQuery request, CancellationToken cancellationToken)
    {
        var history = await context.PriceHistories
            .Where(ph => ph.ProductId == request.ProductId)
            .OrderByDescending(ph => ph.RecordedDate)
            .ThenByDescending(ph => ph.Id)
            .ToListAsync(cancellationToken);

        return history.Select(PriceHistoryMappings.ToPriceHistoryDto).ToList();
    }
}