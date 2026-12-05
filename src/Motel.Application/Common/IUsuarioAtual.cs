namespace Motel.Application.Common;

/// <summary>Usuário autenticado na requisição atual.</summary>
public interface IUsuarioAtual
{
    long Id { get; }
    string Nome { get; }
}
