using Motel.Core.Entities;
using Motel.Core.Interfaces;

namespace Motel.Application.OrdensServico;

internal static class OrdemServicoMapper
{
    public static async Task<OrdemServicoDto> MontarDtoAsync(this IProdutoRepository produtos, OrdemServico os,
        CancellationToken cancellationToken)
    {
        var produtosDaOs = await produtos.ObterVariosAsync(os.Itens.Select(i => i.ProdutoId), cancellationToken);
        return OrdemServicoDto.De(os, produtosDaOs);
    }

    public static async Task<OrdemServico> ObterOuFalharAsync(this IOrdemServicoRepository ordensServico, long id,
        CancellationToken cancellationToken)
        => await ordensServico.ObterAsync(id, cancellationToken)
           ?? throw new Common.NaoEncontradoException("Ordem de serviço", id);
}
