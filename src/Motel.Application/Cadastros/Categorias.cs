using System.ComponentModel.DataAnnotations;
using Motel.Application.Common;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Interfaces;

namespace Motel.Application.Cadastros;

public sealed record CategoriaDto(short Id, string Nome, string Abreviatura)
{
    public static CategoriaDto De(Categoria c) => new(c.Id, c.Nome, c.Abreviatura);
}

public sealed record SalvarCategoriaRequest(
    [Required, MaxLength(Categoria.TamanhoNome)] string Nome,
    [Required, MaxLength(Categoria.TamanhoAbreviatura)] string Abreviatura);

public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaDto>> ListarAsync(CancellationToken cancellationToken = default);
    Task<CategoriaDto> ObterAsync(short id, CancellationToken cancellationToken = default);
    Task<CategoriaDto> CriarAsync(SalvarCategoriaRequest request, CancellationToken cancellationToken = default);
    Task<CategoriaDto> AtualizarAsync(short id, SalvarCategoriaRequest request, CancellationToken cancellationToken = default);
    Task ExcluirAsync(short id, CancellationToken cancellationToken = default);
}

public sealed class CategoriaService(ICategoriaRepository categorias, IUnitOfWork unitOfWork) : ICategoriaService
{
    public async Task<IReadOnlyList<CategoriaDto>> ListarAsync(CancellationToken cancellationToken = default)
        => (await categorias.ListarAsync(cancellationToken)).Select(CategoriaDto.De).ToList();

    public async Task<CategoriaDto> ObterAsync(short id, CancellationToken cancellationToken = default)
        => CategoriaDto.De(await ObterEntidadeAsync(id, cancellationToken));

    public async Task<CategoriaDto> CriarAsync(SalvarCategoriaRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var categoria = Categoria.Criar(request.Nome, request.Abreviatura);
        categorias.Adicionar(categoria);
        await unitOfWork.SalvarAsync(cancellationToken);
        return CategoriaDto.De(categoria);
    }

    public async Task<CategoriaDto> AtualizarAsync(short id, SalvarCategoriaRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var categoria = await ObterEntidadeAsync(id, cancellationToken);
        categoria.Atualizar(request.Nome, request.Abreviatura);
        await unitOfWork.SalvarAsync(cancellationToken);
        return CategoriaDto.De(categoria);
    }

    public async Task ExcluirAsync(short id, CancellationToken cancellationToken = default)
    {
        var categoria = await ObterEntidadeAsync(id, cancellationToken);
        if (await categorias.PossuiSuitesAsync(id, cancellationToken))
            throw new RegraNegocioException("A categoria possui suítes vinculadas e não pode ser excluída.");

        categorias.Remover(categoria);
        await unitOfWork.SalvarAsync(cancellationToken);
    }

    private async Task<Categoria> ObterEntidadeAsync(short id, CancellationToken cancellationToken)
        => await categorias.ObterAsync(id, cancellationToken) ?? throw new NaoEncontradoException("Categoria", id);
}
