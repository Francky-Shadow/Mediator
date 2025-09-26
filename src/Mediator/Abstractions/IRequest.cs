namespace Mediator.Abstractions
{
    // Marker interface for a request that does not produce a response
    public interface IRequest
    {
    }

    // Marker interface for a request that produces a response of type TResponse
    public interface IRequest<TResponse>
    {
    }
}

