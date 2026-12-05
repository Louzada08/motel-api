using Motel.Core.Common;
using Motel.Core.Entities;

namespace Motel.Tests.Core;

public class ParametrosSistemaTests
{
    [Fact]
    public void Abertura_incrementa_o_numero_do_caixa()
    {
        var parametros = ParametrosSistema.Criar("00.000.000/0001-00", "FRENTE", controlaLimpeza: true);

        var id = parametros.ProximoCaixaId();
        parametros.RegistrarAberturaCaixa(id, "01", Fabricas.Entrada);

        Assert.Equal("1", parametros.ExigirCaixaAberto());
        Assert.Equal("2", parametros.ProximoCaixaId());
    }

    [Fact]
    public void Nao_abre_dois_caixas_ao_mesmo_tempo()
    {
        var parametros = ParametrosSistema.Criar("00.000.000/0001-00", "FRENTE", controlaLimpeza: true);
        parametros.RegistrarAberturaCaixa("1", "01", Fabricas.Entrada);

        Assert.Throws<RegraNegocioException>(() => parametros.RegistrarAberturaCaixa("2", "02", Fabricas.Entrada));
    }

    [Fact]
    public void Sem_caixa_aberto_operacoes_sao_bloqueadas()
    {
        var parametros = ParametrosSistema.Criar("00.000.000/0001-00", "FRENTE", controlaLimpeza: false);

        Assert.Throws<RegraNegocioException>(() => parametros.ExigirCaixaAberto());
    }
}
