namespace Core;

public interface IToolHandler
{
    Task<object?> HandleAsync(object? arguments, CancellationToken cancellationToken);
}
