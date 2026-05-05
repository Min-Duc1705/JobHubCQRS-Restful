using MediatR;
using JobHubCQRS.Common.Response;

namespace JobHubCQRS.Common.Message;

// Command không trả về data (Delete...)
public interface ICommand : IRequest<ApiResponse<object>>
{ }

// Command có trả về data (Create trả về ID, Update trả về DTO...)
public interface ICommand<TResponse> : IRequest<ApiResponse<TResponse>>
{ }
