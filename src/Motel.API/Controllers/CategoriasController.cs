using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Motel.Application.Cadastros;
using Motel.InfraIOC;

namespace Motel.API.Controllers;

[ApiController]
[Route("api/categorias")]
[Authorize(Policy = DependencyInjection.PoliticaAtendimento)]
public sealed class CategoriasController(ICategoriaService categorias) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoriaDto>>> Listar(CancellationToken cancellationToken)
        => Ok(await categorias.ListarAsync(cancellationToken));

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoriaDto>> Obter(short id, CancellationToken cancellationToken)
        => Ok(await categorias.ObterAsync(id, cancellationToken));

    [HttpPost]
    [Authorize(Policy = DependencyInjection.PoliticaAdministracao)]
    public async Task<ActionResult<CategoriaDto>> Criar(SalvarCategoriaRequest request, CancellationToken cancellationToken)
    {
        var criada = await categorias.CriarAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Obter), new { id = criada.Id }, criada);
    }

    [HttpPut("{id}")]
    [Authorize(Policy = DependencyInjection.PoliticaAdministracao)]
    public async Task<ActionResult<CategoriaDto>> Atualizar(short id, SalvarCategoriaRequest request, CancellationToken cancellationToken)
        => Ok(await categorias.AtualizarAsync(id, request, cancellationToken));

    [HttpDelete("{id}")]
    [Authorize(Policy = DependencyInjection.PoliticaAdministracao)]
    public async Task<IActionResult> Excluir(short id, CancellationToken cancellationToken)
    {
        await categorias.ExcluirAsync(id, cancellationToken);
        return NoContent();
    }
}
