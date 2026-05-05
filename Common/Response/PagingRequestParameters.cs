namespace JobHubCQRS.Common.Response;

public class PagingRequestParameters
{
    private const int MaxPageSize = 50;
    private int _pageIndex = 1;
    private int _pageSize = 10;

    public int PageIndex
    {
        get => _pageIndex;
        set => _pageIndex = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set
        {
            // Không nhận giá trị âm, và giới hạn tối đa MaxPageSize
            if (value > 0)
                _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }
}