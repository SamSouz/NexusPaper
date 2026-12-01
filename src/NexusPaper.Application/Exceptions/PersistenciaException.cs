namespace NexusPaper.Application.Exceptions;

public sealed class PersistenciaException(string message, Exception? inner = null) : Exception(message, inner)
{
}
