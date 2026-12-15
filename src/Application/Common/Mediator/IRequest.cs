namespace GastroHomeCA.Application.Common.Mediator;

public readonly struct Unit
{
    public static readonly Unit Value = default;
}

public interface IRequest : IRequest<Unit>
{
}

public interface IRequest<TResponse>
{
}