using System.Globalization;
using Motel.Core.Common;
using Motel.Core.Enums;

namespace Motel.Core.Pricing;

/// <summary>
/// Calcula o valor de uso da suíte pela tabela de preços.
/// <para>
/// Porte do <c>OrdemServicoMovto.LeValorPermanencia</c> do sistema legado (App_Code/GM300_recebepagamento.cs).
/// O legado guardava o estado em campos estáticos, compartilhados entre todas as requisições.
/// Aqui cada cálculo tem o próprio estado, então a classe pode ser singleton.
/// As regras e a ordem de avaliação das faixas foram mantidas para dar os mesmos valores do legado.
/// </para>
/// </summary>
public sealed class CalculadoraPermanencia : ICalculadoraPermanencia
{
    /// <summary>O legado repetia as faixas sem limite (do/while); aqui há um limite de segurança.</summary>
    private const int MaximoDeVoltas = 10;

    public ResultadoPermanencia Calcular(IReadOnlyList<FaixaPreco> faixas, DateTime entrada, DateTime saida, TipoPeriodo tipo)
    {
        ArgumentNullException.ThrowIfNull(faixas);
        if (saida < entrada)
            throw new RegraNegocioException("A data de saída não pode ser anterior à entrada.");
        if (faixas.Count == 0)
            return ResultadoPermanencia.SemTabela(saida - entrada);

        var calculo = new Calculo(entrada, saida, tipo);
        calculo.Executar(faixas);
        return new ResultadoPermanencia(calculo.ValorUso, saida - entrada, calculo.Descricao());
    }

    /// <summary>Estado de um único cálculo.</summary>
    private sealed class Calculo(DateTime entrada, DateTime saida, TipoPeriodo tipo)
    {
        private FaixaPreco _faixa = null!;
        private TimeSpan _horaInicial;
        private TimeSpan _horaFinal;
        private decimal _valorPernoite;
        private DateTime _inicioPeriodoFixo;
        private DateTime _fimPeriodoFixo;
        private TimeSpan _tempoUso;
        private TimeSpan _limite;
        private TimeSpan _permanenciaTabela;
        private bool _encerrou;
        private bool _repetirFaixas;

        public decimal ValorUso { get; private set; }

        public void Executar(IReadOnlyList<FaixaPreco> faixas)
        {
            var voltas = 0;
            do
            {
                foreach (var faixa in faixas)
                {
                    PrepararFaixa(faixa);
                    AvaliarFaixa();
                    if (_encerrou)
                        break;
                }
            }
            while (_repetirFaixas && ++voltas < MaximoDeVoltas);
        }

        public string Descricao()
        {
            if (_faixa is null)
                return string.Empty;

            var cultura = CultureInfo.GetCultureInfo("pt-BR");
            var minutosAdicional = _faixa.IntervaloAdicional.Hours * 60 + _faixa.IntervaloAdicional.Minutes;
            var horas = tipo == TipoPeriodo.Pernoite ? "h" : "hora(s)";
            return string.Format(cultura, "{0} {1:C} por {2}{3} + {4:C} cada {5}min.",
                _faixa.NomeRegra, _faixa.ValorPermanencia, _faixa.Permanencia.Hours, horas,
                _faixa.ValorAdicional, minutosAdicional);
        }

        private void PrepararFaixa(FaixaPreco faixa)
        {
            _faixa = faixa;
            _valorPernoite = faixa.ValorPernoite;
            _horaInicial = faixa.HoraInicial;
            _horaFinal = faixa.HoraFinal;

            if (_repetirFaixas)
            {
                _repetirFaixas = false;
                _encerrou = false;
                _valorPernoite = ValorUso;
            }

            if (_horaInicial >= _horaFinal)
                _horaFinal = _horaFinal.Add(TimeSpan.FromDays(1));

            // Janela do período fixo no dia da entrada (o legado descarta os dias de _horaFinal aqui).
            _inicioPeriodoFixo = entrada.Date + HoraDoDia(_horaInicial);
            _fimPeriodoFixo = entrada.Date + HoraDoDia(_horaFinal);
            if (saida < _inicioPeriodoFixo)
                _inicioPeriodoFixo = _inicioPeriodoFixo.AddDays(-1);
            if (_inicioPeriodoFixo >= _fimPeriodoFixo)
                _fimPeriodoFixo = _fimPeriodoFixo.AddDays(1);

            _tempoUso = saida - entrada;
            _limite = faixa.Tolerancia;
        }

        private void AvaliarFaixa()
        {
            // Dentro da tolerância: cobra apenas a permanência.
            if (Comparar(_tempoUso, _limite) <= 0)
            {
                ValorUso = _faixa.ValorPermanencia;
                _encerrou = true;
                return;
            }

            _limite = _faixa.Permanencia;
            _permanenciaTabela = new TimeSpan(_faixa.Permanencia.Hours, _faixa.Permanencia.Minutes, 0);

            if (tipo == TipoPeriodo.Diaria)
            {
                ValorUso += _faixa.ValorPermanencia * (_tempoUso.Days + 1);
                _encerrou = true;
                return;
            }

            if (!_faixa.PeriodoFixo)
            {
                if (tipo == TipoPeriodo.Permanencia) RegraLivreNormal();
                else RegraLivrePernoite();
                return;
            }

            if (tipo == TipoPeriodo.Permanencia) RegraFixoNormal();
            else RegraFixoPernoite();
        }

        private void RegraLivreNormal()
        {
            if (Comparar(_tempoUso, _limite) <= 0)
            {
                ValorUso = _faixa.ValorPermanencia;
                _encerrou = true;
                return;
            }

            if (PeriodoMinimoZerado())
                return;

            CobrarAdicionaisSeDentroDoPeriodoMinimo();
        }

        private void RegraLivrePernoite()
        {
            if (Comparar(_tempoUso, _limite) <= 0)
            {
                ValorUso = _faixa.ValorPermanencia;
                _encerrou = true;
                return;
            }

            CobrarAdicionaisSeDentroDoPeriodoMinimo();
        }

        private void CobrarAdicionaisSeDentroDoPeriodoMinimo()
        {
            // Passou do período mínimo desta faixa: tenta a próxima.
            if (_tempoUso > _faixa.PeriodoMinimo)
                return;

            if (!TentarCalcularAdicionais(_tempoUso, out var quantidade))
                return;

            ValorUso = _faixa.ValorPermanencia + _faixa.ValorAdicional * quantidade;
            _encerrou = true;
        }

        private void RegraFixoNormal()
        {
            var horaSaida = HoraDoDia(saida.TimeOfDay);
            if (horaSaida < _horaInicial || horaSaida > _horaFinal)
                return;

            if (Comparar(_tempoUso, _limite) <= 0)
            {
                ValorUso = _faixa.ValorPermanencia;
                _encerrou = true;
                return;
            }

            if (PeriodoMinimoZerado() || !TentarCalcularAdicionais(_tempoUso, out var quantidade))
                return;

            ValorUso = _faixa.ValorPermanencia + _faixa.ValorAdicional * quantidade;
            _encerrou = true;
        }

        private void RegraFixoPernoite()
        {
            if (saida >= _inicioPeriodoFixo && saida.TimeOfDay <= _fimPeriodoFixo.TimeOfDay)
            {
                // Saindo dentro da janela da pernoite.
                if (entrada.TimeOfDay < _inicioPeriodoFixo.TimeOfDay)
                {
                    _tempoUso = (_inicioPeriodoFixo.TimeOfDay - entrada.TimeOfDay).Duration();
                }
                else
                {
                    ValorUso = _valorPernoite;
                    _encerrou = true;
                    return;
                }
            }
            else if (saida < _inicioPeriodoFixo)
            {
                // Entrou e saiu antes da pernoite.
                _tempoUso = (saida - entrada).Duration();
                _valorPernoite = 0;
            }
            else if (saida > _fimPeriodoFixo && entrada < _inicioPeriodoFixo)
            {
                // Entrou antes da pernoite e saiu depois dela.
                _tempoUso = TempoForaDaPernoite();
                if (!EntrouAntesSaiuDepoisDaPernoite())
                    return;
                if (ValorUso > 0 && _valorPernoite == 0)
                {
                    _repetirFaixas = true;
                    return;
                }
                _encerrou = false;
            }
            else if (saida > _fimPeriodoFixo && entrada >= _inicioPeriodoFixo)
            {
                // Entrou durante a pernoite e saiu depois dela.
                _tempoUso = TempoForaDaPernoite();
                if (ValorUso > 0 && _valorPernoite == 0)
                {
                    _repetirFaixas = true;
                    return;
                }
                _encerrou = false;
            }

            if (Comparar(_tempoUso, _limite) <= 0)
            {
                ValorUso += _faixa.ValorPermanencia + _valorPernoite;
                _encerrou = false;
                return;
            }

            if (PeriodoMinimoZerado())
                return;

            var saidaDentroDaPernoite = saida >= _inicioPeriodoFixo && saida <= _fimPeriodoFixo;
            if (saidaDentroDaPernoite)
            {
                // O legado já fechava o valor aqui e só depois tentava somar os adicionais.
                ValorUso = _faixa.ValorPermanencia + _valorPernoite;
                _encerrou = true;
            }
            else
            {
                _tempoUso = (saida - entrada).Duration();
            }

            if (!TentarCalcularAdicionais(_tempoUso, out var quantidade))
                return;

            ValorUso = _faixa.ValorPermanencia + _faixa.ValorAdicional * quantidade + _valorPernoite;
            _encerrou = true;
        }

        private bool EntrouAntesSaiuDepoisDaPernoite()
        {
            if (Comparar(_tempoUso, _limite) <= 0)
            {
                ValorUso += _faixa.ValorPermanencia;
                _valorPernoite = 0;
                _encerrou = true;
            }
            else if (PeriodoMinimoZerado())
            {
                _encerrou = false;
            }

            return _encerrou;
        }

        private TimeSpan TempoForaDaPernoite() =>
            (_inicioPeriodoFixo - entrada).Duration() + (saida - _fimPeriodoFixo).Duration();

        private bool PeriodoMinimoZerado() => _faixa.PeriodoMinimo.Hours == 0 && _faixa.PeriodoMinimo.Minutes == 0;

        /// <summary>
        /// Quantidade de horas adicionais cobradas.
        /// <para>
        /// ATENÇÃO, regra mantida do legado: depois de truncar, soma +1 sempre que os minutos do tempo de uso
        /// forem diferentes dos minutos da tolerância. Com 4h00 de uso, 2h de permanência, adicional de 60min
        /// e tolerância de 0h15, o resultado é 3 adicionais. Confirme com o negócio antes de mudar.
        /// </para>
        /// </summary>
        private bool TentarCalcularAdicionais(TimeSpan tempo, out decimal quantidade)
        {
            quantidade = 0;
            var minutosIntervalo = _faixa.IntervaloAdicional.Hours * 60 + _faixa.IntervaloAdicional.Minutes;
            if (minutosIntervalo <= 0)
                return false; // no legado isto gerava exceção e a faixa era ignorada

            var excedente = tempo - _permanenciaTabela;
            var adicionais = Math.Truncate(excedente.TotalMinutes / minutosIntervalo);

            if (adicionais == 0)
                adicionais = 1;
            else if (Math.Abs(tempo.Minutes - _faixa.Tolerancia.Minutes) > 0)
                adicionais += 1;

            quantidade = (decimal)adicionais;
            return true;
        }

        /// <summary>O legado comparava "HHHMMSS" como texto; isto equivale a comparar em segundos inteiros.</summary>
        private static int Comparar(TimeSpan tempo, TimeSpan limite) =>
            Math.Sign(TruncarSegundos(tempo).CompareTo(TruncarSegundos(limite)));

        private static TimeSpan TruncarSegundos(TimeSpan valor) =>
            TimeSpan.FromSeconds(Math.Truncate(valor.TotalSeconds));

        private static TimeSpan HoraDoDia(TimeSpan valor) => new(valor.Hours, valor.Minutes, valor.Seconds);
    }
}
