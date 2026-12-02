using Microsoft.EntityFrameworkCore;
using WebApplication1.Results;

namespace WebApplication1.Helper
{
    public static class PaginationExtensions
    {
        private const int MaxPageSize = 20;

        public static async Task<PaginatedList<T>> ToPaginatedListAsync<T>(this IQueryable<T> query, int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize < 1)
                pageSize = 10;

            if (pageSize > MaxPageSize)
                pageSize = MaxPageSize;

            var totalRecords = await query.CountAsync();
            var data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PaginatedList<T>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPage = (int)Math.Ceiling(totalRecords / (double)pageSize),
                Data = data
            };
        }
    }
}
