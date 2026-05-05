using MediatR;
using JobHubCQRS.Common.Response;

namespace JobHubCQRS.Common.Message;

// Handler cho Query
public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, ApiResponse<TResponse>>
    where TQuery : IQuery<TResponse>
{ }
