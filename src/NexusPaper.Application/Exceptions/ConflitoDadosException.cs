namespace NexusPaper.Application.Exceptions;

public sealed class ConflitoDadosException(string message, Exception? inner = null) : Exception(message, inner)
{
}
