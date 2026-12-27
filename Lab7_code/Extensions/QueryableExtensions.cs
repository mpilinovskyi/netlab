using FoodDelivery.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FoodDelivery.Api.Extensions;

public static class QueryableExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, PageQuery page, CancellationToken ct)
    {
        var totalCount = await query.CountAsync(ct);
        // long захищає від переповнення int при дуже великому номері сторінки
        var skip = (int)Math.Min((page.Page - 1L) * page.PageSize, int.MaxValue);
        var items = await query
            .Skip(skip)
            .Take(page.PageSize)
            .ToListAsync(ct);

        return new PagedResult<T>(items, page.Page, page.PageSize, totalCount);
    }
}
