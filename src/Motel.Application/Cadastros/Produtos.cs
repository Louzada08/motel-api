using System.ComponentModel.DataAnnotations;
using Motel.Application.Common;
using Motel.Core.Common;
using Motel.Core.Entities;
using Motel.Core.Interfaces;

namespace Motel.Application.Cadastros;

public sealed record ProdutoDto(
    short Id, string Descricao, string? DescricaoCardapio, short GrupoId, decimal Valor, decimal? ValorCusto,
    short QuantidadeRecepcao, short QuantidadeAlmoxarifado, short QuantidadeMinima, bool EstoqueAbaixoDoMinimo,
    string Tipo, bool ExibeNoCardapio, bool Inativo)
{
    public static ProdutoDto De(Produto p) => new(
        p.Id, p.Descricao, p.DescricaoCardapio, p.GrupoId, p.Valor, p.ValorCusto,
        p.QuantidadeRecepcao, p.QuantidadeAlmoxarifado, p.QuantidadeMinima, p.EstoqueAbaixoDoMinimo,
        p.Tipo, p.ExibeNoCardapio, p.Inativo);
}

public sealed record SalvarProdutoRequest(
    [Required, MaxLength(Produto.TamanhoDescricao)] string Descricao,
    [Range(1, short.MaxValue)] short GrupoId,
    [Range(typeof(decimal), "0", "999999.99")] decimal Valor,
    [Range(typeof(decimal), "0", "9999.99")] decimal? ValorCusto,
    [Range(0, short.MaxValue)] short QuantidadeMinima,
    [Required, StringLength(1, MinimumLength = 1)] string Tipo,
    bool ExibeNoCardapio,
    [MaxLength(Produto.TamanhoDescricaoCardapio)] string? DescricaoCardapio);

public interface IProdutoService
{
    Task<IReadOnlyList<ProdutoDto>> ListarAsync(bool incluirInativos, string? busca, CancellationToken cancellationToken = default);
    Task<ProdutoDto> ObterAsync(short id, CancellationToken cancellationToken = default);
    Task<ProdutoDto> CriarAsync(SalvarProdutoRequest request, CancellationToken cancellationToken = default);
    Task<ProdutoDto> AtualizarAsync(short id, SalvarProdutoRequest request, CancellationToken cancellationToken = default);
    Task InativarAsync(short id, CancellationToken cancellationToken = default);
    Task ReativarAsync(short id, CancellationToken cancellationToken = default);
}

public sealed class ProdutoService(IProdutoRepository produtos, IUnitOfWork unitOfWork) : IProdutoService
{
    public async Task<IReadOnlyList<ProdutoDto>> ListarAsync(bool incluirInativos, string? busca, CancellationToken cancellationToken = default)
        => (await produtos.ListarAsync(incluirInativos, busca, cancellationToken)).Select(ProdutoDto.De).ToList();

    public async Task<ProdutoDto> ObterAsync(short id, CancellationToken cancellationToken = default)
        => ProdutoDto.De(await ObterEntidadeAsync(id, cancellationToken));

    public async Task<ProdutoDto> CriarAsync(SalvarProdutoRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await ValidarAsync(request, null, cancellationToken);

        var produto = Produto.Criar(request.Descricao, request.GrupoId, request.Valor, request.ValorCusto,
            request.QuantidadeMinima, request.Tipo, request.ExibeNoCardapio, request.DescricaoCardapio);
        produtos.Adicionar(produto);
        await unitOfWork.SalvarAsync(cancellationToken);
        return ProdutoDto.De(produto);
    }

    public async Task<ProdutoDto> AtualizarAsync(short id, SalvarProdutoRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var produto = await ObterEntidadeAsync(id, cancellationToken);
        await ValidarAsync(request, id, cancellationToken);

        produto.Atualizar(request.Descricao, request.GrupoId, request.Valor, request.ValorCusto,
            request.QuantidadeMinima, request.Tipo, request.ExibeNoCardapio, request.DescricaoCardapio);
        await unitOfWork.SalvarAsync(cancellationToken);
        return ProdutoDto.De(produto);
    }

    public async Task InativarAsync(short id, CancellationToken cancellationToken = default)
    {
        (await ObterEntidadeAsync(id, cancellationToken)).Inativar();
        await unitOfWork.SalvarAsync(cancellationToken);
    }

    public async Task ReativarAsync(short id, CancellationToken cancellationToken = default)
    {
        (await ObterEntidadeAsync(id, cancellationToken)).Reativar();
        await unitOfWork.SalvarAsync(cancellationToken);
    }

    private async Task ValidarAsync(SalvarProdutoRequest request, short? id, CancellationToken cancellationToken)
    {
        if (!await produtos.ExisteGrupoAsync(request.GrupoId, cancellationToken))
            throw new RegraNegocioException($"Grupo de produto {request.GrupoId} não existe.");
        if (await produtos.ExisteDescricaoAsync(request.Descricao.Trim(), id, cancellationToken))
            throw new RegraNegocioException($"Já existe um produto com a descrição '{request.Descricao.Trim()}'.");
    }

    private async Task<Produto> ObterEntidadeAsync(short id, CancellationToken cancellationToken)
        => await produtos.ObterAsync(id, cancellationToken) ?? throw new NaoEncontradoException("Produto", id);
}
