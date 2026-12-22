namespace GastroHomeCA.Application.Recommendations.Queries.GetRecommendations;

using GastroHomeCA.Application.Common.DTOs;
using GastroHomeCA.Application.Common.Interfaces;

public class GetRecommendationsQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetRecommendationsQuery, RecommendationsDto>
{
    private const int MinPurchasesForPattern = 2;
    private const int MinPurchasesForTrend = 4;
    private const int TrendWindowSize = 3;
    private const decimal OverdueRatio = 1.5m;
    private const decimal RunningOutRatio = 0.8m;
    private const int MaxFrequentProducts = 10;

    public async Task<RecommendationsDto> Handle(GetRecommendationsQuery request, CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;

        var purchases = await context.ShoppingTripItems
            .Join(context.ShoppingTrips,
                item => item.ShoppingTripId,
                trip => trip.Id,
                (item, trip) => new { item, trip })
            .OrderBy(p => p.trip.TripDate)
            .ToListAsync(cancellationToken);

        var products = await context.Products.ToDictionaryAsync(p => p.Id, p => p, cancellationToken);

        var latestPrices = await context.PriceHistories
            .GroupBy(ph => ph.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                LastPrice = g.OrderByDescending(ph => ph.RecordedDate).ThenByDescending(ph => ph.Id).First().Price
            })
            .ToDictionaryAsync(x => x.ProductId, x => x.LastPrice, cancellationToken);

        var patterns = purchases
            .Select(p => (ProductId: p.item.ProductId, Date: p.trip.TripDate.Date, Quantity: p.item.Quantity))
            .GroupBy(x => x.ProductId)
            .Select(g => BuildPattern(g))
            .Where(x => x.TimesPurchased >= MinPurchasesForPattern)
            .ToList();

        ProductRecommendationDto ToDto(ProductPattern pattern)
        {
            var product = products.GetValueOrDefault(pattern.ProductId);
            return new ProductRecommendationDto
            {
                ProductId = pattern.ProductId,
                ProductName = product?.Name ?? "Unknown product",
                Category = product?.Category ?? string.Empty,
                TimesPurchased = pattern.TimesPurchased,
                TotalQuantity = pattern.TotalQuantity,
                LastPurchasedDate = pattern.LastPurchasedDate,
                DaysSinceLastPurchase = pattern.DaysSinceLastPurchase,
                AverageIntervalDays = Math.Round(pattern.AverageIntervalDays, 1),
                AverageQuantityPerPurchase = Math.Round(pattern.AverageQuantityPerPurchase, 1),
                RecentAverageQuantity = Math.Round(pattern.RecentAverageQuantity, 1),
                CurrentPrice = product?.CurrentPrice ?? 0m,
                PreviousPrice = latestPrices.GetValueOrDefault(pattern.ProductId)
            };
        }

        var frequentProducts = patterns
            .OrderByDescending(x => x.TimesPurchased)
            .ThenByDescending(x => x.TotalQuantity)
            .Take(MaxFrequentProducts)
            .Select(ToDto)
            .ToList();

        var overdueProducts = patterns
            .Where(x => x.AverageIntervalDays > 0 && x.DaysSinceLastPurchase >= x.AverageIntervalDays * OverdueRatio)
            .OrderByDescending(x => RatioElapsed(x))
            .Select(ToDto)
            .ToList();

        var quantityTrends = patterns
            .Where(x => x.TimesPurchased >= MinPurchasesForTrend &&
                        x.RecentAverageQuantity > x.AverageQuantityPerPurchase)
            .OrderByDescending(x => x.RecentAverageQuantity - x.AverageQuantityPerPurchase)
            .Select(ToDto)
            .ToList();

        var priceDrops = patterns
            .Select(ToDto)
            .Where(dto => dto.CurrentPrice > 0 && dto.PreviousPrice > 0 && dto.CurrentPrice < dto.PreviousPrice)
            .OrderBy(dto => dto.PreviousPrice - dto.CurrentPrice)
            .ToList();

        var runningOutSoon = patterns
            .Where(x => x.AverageIntervalDays > 0 &&
                        x.DaysSinceLastPurchase < x.AverageIntervalDays * OverdueRatio &&
                        x.DaysSinceLastPurchase >= x.AverageIntervalDays * RunningOutRatio)
            .OrderByDescending(x => RatioElapsed(x))
            .Select(ToDto)
            .ToList();

        return new RecommendationsDto
        {
            FrequentProducts = frequentProducts,
            OverdueProducts = overdueProducts,
            QuantityTrends = quantityTrends,
            PriceDrops = priceDrops,
            RunningOutSoon = runningOutSoon
        };
    }

    private static decimal RatioElapsed(ProductPattern pattern) =>
        pattern.DaysSinceLastPurchase / pattern.AverageIntervalDays;

    private static ProductPattern BuildPattern(IGrouping<int, (int ProductId, DateTime Date, int Quantity)> group)
    {
        var dates = group.Select(x => x.Date).ToList();
        var gaps = new List<int>();
        for (var i = 1; i < dates.Count; i++)
        {
            gaps.Add((dates[i] - dates[i - 1]).Days);
        }

        var quantities = group.Select(x => x.Quantity).ToList();
        var recentQuantities = quantities.Skip(Math.Max(0, quantities.Count - TrendWindowSize)).ToList();

        return new ProductPattern
        {
            ProductId = group.Key,
            TimesPurchased = group.Count(),
            TotalQuantity = quantities.Sum(),
            AverageQuantityPerPurchase = quantities.Count > 0 ? (decimal)quantities.Average() : 0m,
            RecentAverageQuantity = recentQuantities.Count > 0 ? (decimal)recentQuantities.Average() : 0m,
            AverageIntervalDays = gaps.Count > 0 ? gaps.Average(x => (decimal)x) : 0m,
            LastPurchasedDate = dates.Count > 0 ? dates.Max() : null,
            DaysSinceLastPurchase = dates.Count > 0 ? (DateTime.UtcNow.Date - dates.Max()).Days : 0
        };
    }

    private sealed class ProductPattern
    {
        public int ProductId { get; init; }
        public int TimesPurchased { get; init; }
        public decimal TotalQuantity { get; init; }
        public decimal AverageQuantityPerPurchase { get; init; }
        public decimal RecentAverageQuantity { get; init; }
        public decimal AverageIntervalDays { get; init; }
        public DateTime? LastPurchasedDate { get; init; }
        public int DaysSinceLastPurchase { get; init; }
    }
}