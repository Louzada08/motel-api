using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Motel.Application.Cadastros;
using Motel.InfraIOC;

namespace Motel.API.Controllers;

[ApiController]
[Route("api/produtos")]
[Authorize(Policy = DependencyInjection.PoliticaAtendimento)]
public sealed class ProdutosController(IProdutoService produtos) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProdutoDto>>> Listar([FromQuery] bool incluirInativos,
        [FromQuery] string? busca, CancellationToken cancellationToken)
        => Ok(await produtos.ListarAsync(incluirInativos, busca, cancellationToken));

    [HttpGet("{id}")]
    public async Task<ActionResult<ProdutoDto>> Obter(short id, CancellationToken cancellationToken)
        => Ok(await produtos.ObterAsync(id, cancellationToken));

    [HttpPost]
    [Authorize(Policy = DependencyInjection.PoliticaAdministracao)]
    public async Task<ActionResult<ProdutoDto>> Criar(SalvarProdutoRequest request, CancellationToken cancellationToken)
    {
        var criado = await produtos.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = DependencyInjection.PoliticaAdministracao)]
    public async Task<ActionResult<ProdutoDto>> Atualizar(short id, SalvarProdutoRequest request, CancellationToken cancellationToken)
        => Ok(await produtos.AtualizarAsync(id, request, cancellationToken));

    [HttpPost("{id}/inativacao")]
    [Authorize(Policy = DependencyInjection.PoliticaAdministracao)]
    public async Task<IActionResult> Inativar(short id, CancellationToken cancellationToken)
    {
        await produtos.InativarAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}/inativacao")]
    [Authorize(Policy = DependencyInjection.PoliticaAdministracao)]
    public async Task<IActionResult> Reativar(short id, CancellationToken cancellationToken)
    {
        await produtos.ReativarAsync(id, cancellationToken);
        return NoContent();
    }
}
