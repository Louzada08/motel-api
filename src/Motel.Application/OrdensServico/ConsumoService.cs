using Motel.Application.Common;
using Motel.Core.Interfaces;

namespace Motel.Application.OrdensServico;

/// <summary>Lançamento e estorno de consumo, com baixa no estoque da recepção.</summary>
public interface IConsumoService
{
    Task<OrdemServicoDto> LancarItemAsync(long ordemServicoId, LancarItemRequest request, CancellationToken cancellationToken = default);
    Task<OrdemServicoDto> RemoverItemAsync(long ordemServicoId, short produtoId, short quantidade, CancellationToken cancellationToken = default);
}

public sealed class ConsumoService(
    IOrdemServicoRepository ordensServico,
    IProdutoRepository produtos,
    IParametrosRepository parametrosRepository,
    IUnitOfWork unitOfWork) : IConsumoService
{
    public async Task<OrdemServicoDto> LancarItemAsync(long ordemServicoId, LancarItemRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var os = await ordensServico.ObterOuFalharAsync(ordemServicoId, cancellationToken);
        var produto = await produtos.ObterAsync(request.ProdutoId, cancellationToken)
            ?? throw new NaoEncontradoException("Produto", request.ProdutoId);
        var parametros = await parametrosRepository.ObterAsync(cancellationToken);

        os.AdicionarItem(produto, request.Quantidade);
        produto.BaixarEstoqueRecepcao(request.Quantidade, parametros.PermiteEstoqueNegativo);

        await unitOfWork.SalvarAsync(cancellationToken);
        return await produtos.MontarDtoAsync(os, cancellationToken);
    }

    public async Task<OrdemServicoDto> RemoverItemAsync(long ordemServicoId, short produtoId, short quantidade,
        CancellationToken cancellationToken = default)
    {
        var os = await ordensServico.ObterOuFalharAsync(ordemServicoId, cancellationToken);
        var produto = await produtos.ObterAsync(produtoId, cancellationToken)
            ?? throw new NaoEncontradoException("Produto", produtoId);

        os.RemoverItem(produtoId, quantidade);
        produto.EstornarEstoqueRecepcao(quantidade);

        await unitOfWork.SalvarAsync(cancellationToken);
        return await produtos.MontarDtoAsync(os, cancellationToken);
    }
}
