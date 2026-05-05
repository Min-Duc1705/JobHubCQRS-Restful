using Microsoft.EntityFrameworkCore;

namespace JobHubCQRS.Common.Response;

/// <summary>
/// Wrapper cho kết quả phân trang. Dùng factory method CreateAsync/Create thay vì new trực tiếp.
/// </summary>
public class PagedResult<T>
{
    public const int UpperPageSize = 100;
    public const int DefaultPageSize = 10;
    public const int DefaultPageIndex = 1;

    // Constructor private → bắt buộc dùng CreateAsync hoặc Create
    private PagedResult(List<T> items, int pageIndex, int pageSize, int totalCount)
    {
        Items = items;
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    public List<T> Items { get; }
    public int PageIndex { get; }
    public int PageSize { get; }
    public int TotalCount { get; }

    public bool HasNextPage => PageIndex * PageSize < TotalCount;
    public bool HasPreviousPage => PageIndex > 1;

    // Dùng khi query từ DB (IQueryable) — async
    public static async Task<PagedResult<T>> CreateAsync(
        IQueryable<T> query,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // Guard clause: tự sửa lại nếu client gửi giá trị không hợp lệ
        pageIndex = pageIndex <= 0 ? DefaultPageIndex : pageIndex;
        pageSize = pageSize <= 0
            ? DefaultPageSize
            : pageSize > UpperPageSize
            ? UpperPageSize : pageSize;

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new(items, pageIndex, pageSize, totalCount);
    }

    // Dùng khi đã có data trong bộ nhớ (unit test, mock data)
    public static PagedResult<T> Create(List<T> items, int pageIndex, int pageSize, int totalCount)
        => new(items, pageIndex, pageSize, totalCount);
}
