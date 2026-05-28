using System.Collections.Generic;

namespace Application.DTOs
{
    public record PaginatedResult<T>(
        IEnumerable<T> Items,
        int TotalCount,
        int PageNumber,
        int PageSize,
        string? NextCursor = null
    );
}