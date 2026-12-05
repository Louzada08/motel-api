using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Motel.Application.Autenticacao;
using Motel.Core.Entities;
using Motel.Core.Interfaces;
using Motel.Infra.Seguranca;
using Motel.Tests.Infra;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace Motel.Tests.Application;

public class AutenticacaoServiceTests
{
    private readonly IUsuarioRepository _usuarios = Substitute.For<IUsuarioRepository>();
    private readonly IGeradorToken _token = Substitute.For<IGeradorToken>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly SenhaHasher _hasher = new(Options.Create(new SegurancaOptions { IteracoesPbkdf2 = 100_000 }));
    private readonly AutenticacaoService _servico;

    public AutenticacaoServiceTests()
    {
        _token.Gerar(Arg.Any<Usuario>(), Arg.Any<IReadOnlyList<string>>())
            .Returns(new TokenResponse("token", DateTime.UtcNow.AddHours(1), "Recepção", []));
        _servico = new AutenticacaoService(_usuarios, _hasher, _token, _uow, NullLogger<AutenticacaoService>.Instance);
    }

    private Usuario CadastrarUsuario(string senhaHash)
    {
        var usuario = Usuario.Criar("recepcao", "Recepção", senhaHash, "ATENDENTES");
        _usuarios.ObterPorLoginAsync("recepcao", Arg.Any<CancellationToken>()).Returns(usuario);
        return usuario;
    }

    [Fact]
    public void Migracao_de_senhas_vem_habilitada_por_padrao()
    {
        Assert.True(new SegurancaOptions().MigrarSenhasLegadas);
    }

    [Fact]
    public async Task Login_com_senha_legada_regrava_em_pbkdf2()
    {
        var usuario = CadastrarUsuario(AlgoritmoLegadoReferencia.Encripta("1234"));

        var token = await _servico.LoginAsync(new LoginRequest("recepcao", "1234"));

        Assert.Equal("token", token.AccessToken);
        Assert.StartsWith("PBKDF2$", usuario.SenhaHash);
        Assert.True(usuario.SenhaHash.Length <= 200);
        Assert.Equal(ResultadoVerificacaoSenha.Valida, _hasher.Verificar("1234", usuario.SenhaHash));
        await _uow.Received(1).SalvarAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Falha_ao_gravar_o_hash_nao_impede_o_login()
    {
        var hashLegado = AlgoritmoLegadoReferencia.Encripta("1234");
        var usuario = CadastrarUsuario(hashLegado);
        _uow.SalvarAsync(Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("String or binary data would be truncated"));

        var token = await _servico.LoginAsync(new LoginRequest("recepcao", "1234"));

        Assert.Equal("token", token.AccessToken);
        Assert.Equal(hashLegado, usuario.SenhaHash);
    }

    [Fact]
    public async Task Senha_ja_migrada_nao_e_regravada()
    {
        CadastrarUsuario(_hasher.GerarHashAtualizado("1234")!);

        await _servico.LoginAsync(new LoginRequest("recepcao", "1234"));

        await _uow.DidNotReceive().SalvarAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Senha_errada_e_recusada_sem_migrar()
    {
        CadastrarUsuario(AlgoritmoLegadoReferencia.Encripta("1234"));

        await Assert.ThrowsAsync<CredenciaisInvalidasException>(() =>
            _servico.LoginAsync(new LoginRequest("recepcao", "errada")));
        await _uow.DidNotReceive().SalvarAsync(Arg.Any<CancellationToken>());
    }
}
