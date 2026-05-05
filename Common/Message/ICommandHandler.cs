using MediatR;
using JobHubCQRS.Common.Response;

namespace JobHubCQRS.Common.Message;

// Handler cho Command không trả về data
public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, ApiResponse<object>>
    where TCommand : ICommand
{ }

// Handler cho Command có trả về data
public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, ApiResponse<TResponse>>
    where TCommand : ICommand<TResponse>
{ }
