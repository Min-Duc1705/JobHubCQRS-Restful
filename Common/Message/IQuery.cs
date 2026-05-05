using MediatR;
using JobHubCQRS.Common.Response;

namespace JobHubCQRS.Common.Message;

// Query luôn trả về data bọc trong ApiResponse<T>
public interface IQuery<TResponse> : IRequest<ApiResponse<TResponse>>
{ }
