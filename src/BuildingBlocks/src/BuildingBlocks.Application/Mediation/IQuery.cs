using MediatR;

namespace BuildingBlocks.Application.Mediation;

public interface IQuery<out TResponse> : IRequest<TResponse>
{
}

public interface IQueryHandler<TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}