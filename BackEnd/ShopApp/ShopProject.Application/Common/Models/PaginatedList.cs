using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ShopProject.Application.Common.Models
{
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
        public int PageIndex { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public int TotalPages { get; init; }
        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public PagedResult() { }

        public PagedResult(IReadOnlyList<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalCount = count;
            TotalPages = pageSize > 0 ? (int)Math.Ceiling(count / (double)pageSize) : 0;
            Items = items;
        }

        public static async Task<PagedResult<T>> CreateAsync(
            IQueryable<T> source, 
            int pageIndex, 
            int pageSize, 
            CancellationToken cancellationToken = default)
        {
            var count = await source.CountAsync(cancellationToken);
            var safePageIndex = Math.Max(1, pageIndex);
            var safePageSize = Math.Max(1, Math.Min(100, pageSize));

            var items = await source
                .Skip((safePageIndex - 1) * safePageSize)
                .Take(safePageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<T>(items, count, safePageIndex, safePageSize);
        }
    }

    // Retain PaginatedList for backward compatibility, mapped to PagedResult
    public class PaginatedList<T> : PagedResult<T>
    {
        public int PageNumber => PageIndex;

        public PaginatedList(List<T> items, int count, int pageNumber, int pageSize)
            : base(items, count, pageNumber, pageSize)
        {
        }

        public static async Task<PaginatedList<T>> CreatedAsync(
            IQueryable<T> source, 
            int pageNumber, 
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            var count = await source.CountAsync(cancellationToken);
            var safePageNumber = Math.Max(1, pageNumber);
            var safePageSize = Math.Max(1, Math.Min(100, pageSize));

            var items = await source
                .Skip((safePageNumber - 1) * safePageSize)
                .Take(safePageSize)
                .ToListAsync(cancellationToken);

            return new PaginatedList<T>(items, count, safePageNumber, safePageSize);
        }
    }
}
