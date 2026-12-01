namespace NexusPaper.Application.Exceptions;

public sealed class ResultadoOperacaoIndeterminadoException(string message, Exception? inner = null) : Exception(message, inner)
{
}
