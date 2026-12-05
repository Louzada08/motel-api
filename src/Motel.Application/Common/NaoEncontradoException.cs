namespace Motel.Application.Common;

public sealed class NaoEncontradoException(string recurso, object chave)
    : Exception($"{recurso} '{chave}' não encontrado(a).");
