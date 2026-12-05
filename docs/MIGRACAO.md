# Migração do legado (Web Forms) para a API .NET 10

## O que já foi migrado

| Legado (página / processo) | Nova API |
|---|---|
| `Access.aspx` + `GMembershipProvider` | `POST /api/auth/login` (aceita as senhas atuais) |
| `fw003.aspx` (painel de suítes) | `GET /api/suites` |
| `PPD311_Abre_OS` / `PPD312` | `POST /api/suites/{id}/entrada` |
| `PPD315_FechaSuite` / `PPD316` (fechar/reabrir) | `POST /api/suites/{id}/saida`, `/reabertura` |
| `GM317_PPD_Vistoria` / `GM318` | `POST /api/suites/{id}/vistoria` |
| `GM348IniciarLimpeza` / `IP348` | `POST /api/suites/{id}/limpeza` |
| `PPD313_Libera_Suite` / `PPD314` | `POST /api/suites/{id}/liberacao` |
| `GM038Suite_em_Manutencao` | `POST`/`DELETE /api/suites/{id}/manutencao` |
| `GM004_CAD_OS_ITENS` / `GM343` (consumo) | `POST`/`DELETE /api/ordens-servico/{id}/itens` |
| `PPD322_Recebe_USO` / `PPD323` / `PPD326` | `POST /api/ordens-servico/{id}/pagamento` |
| `GM300_recebepagamento.cs` (cálculo de permanência) | `CalculadoraPermanencia` + `GET /api/ordens-servico/{id}/conta` |
| `gm302Novocaixa` / `gm304fechamentocaixa` | `POST /api/caixa/abertura`, `/fechamento` |
| `gm327lancsangriareforco` | `POST /api/caixa/sangrias`, `/reforcos` |
| `SaldoCaixa.cs` / `VwCaixaAtualXTipoPagto` | `GET /api/caixa/atual` |
| `GM029categoria`, `GM020_TabProdutos` | `/api/categorias`, `/api/produtos` |

## Ainda não migrado

- Venda direta / comanda PDV (`gm005vendadireta`, `GM072VendaDireita`, `gm073abrecomandavendadir`, `GM044CancelaComanda`)
- Transferência de suíte (`gm013transfsuites`, `PPD319`, `PPD320`, `PPD321`)
- Incidentes e ocorrências (`GM037RegistroIncidentes`, `GM346CalcIncidente`, `gm012registroocorrencias`). Hoje a API só **lê** `OSV_VLRINCIDENTE`.
- Depósito / recebimento antecipado (`gm042recebantencipado`, `TB_OS_DEPOSITO`). Hoje a API só **lê** `OSV_DEPOSITO`.
- Estoque: entradas de nota, entrada rápida, transferência almoxarifado → recepção (`GM027`, `GM028`, `gm032`, `GM337`)
- Financeiro: plano de contas, centro de custo, lançamentos, parcelas, transferências, contas a pagar (`Financeiro/*`, `gm067`, `gm068`, `GM025`, `GM026`)
- Cartões cortesia (`gm045`, `gm046`, `GM047`)
- Recados e lembretes (`gm069`, `gm070`, `GM036`)
- Cadastros: usuários/grupos, pessoas/fornecedores, suítes, status, tabela de preços e períodos (`GM015`, `GM030`), parâmetros (`GM040`), álbum de suítes
- Relatórios Telerik (`Relat/*`): recomenda-se reescrever como consultas da API + relatórios no front-end ou no QuestPDF
- Licença (`GM900`) e guia digital (`gm901`, `gm902`)

## Pontos que precisam de validação com dados reais

1. **Cálculo de permanência.** O porte mantém as regras do legado, inclusive comportamentos suspeitos (documentados
   no código e nos testes). Exemplo: com 4h00 de uso, permanência de 2h, adicional de 60 min e tolerância de 0h15,
   cobram-se **3** adicionais. Antes de corrigir, compare as duas versões com OS reais, principalmente no
   **período fixo de pernoite** (`RegraFixoPernoite`), que é o trecho mais complexo.
   O legado também tinha um bug: a data de saída usada vinha de um campo estático compartilhado entre os usuários.
   Na API, cada cálculo usa a própria saída.
2. **Dia da semana da tabela de preços.** A procedure usava `DATEPART(weekday)`, que depende do `@@DATEFIRST`
   do login SQL. Ajuste `TabelaPreco:PrimeiroDiaDaSemana` (7 = domingo, 1 = segunda) conforme o servidor legado.
3. **Sangria e reforço.** Usam `PAR_PLSANGRIACAIXA`/`PAR_PLREFORCOCAIXA`, o tipo de pagamento dinheiro, a pessoa
   `PAR_IDCLIENTE` e os centros de custo `PAR_CC_DESPESA`/`PAR_CC_VENDA`. Confira se os relatórios legados batem.
   A view `VwMovtoCaixaAtendimento` faz INNER JOIN com pessoa e centro de custo, então esses parâmetros precisam
   estar preenchidos em `TB_PARAMETROS`.
4. **Concorrência.** O legado não controlava gravações simultâneas, e a API também não. Para impedir que dois
   atendentes abram a mesma suíte ao mesmo tempo, adicione uma coluna `rowversion` em `TB_SUITE` e `TB_OS`
   e marque-a como token de concorrência.

## Senhas

O legado grava as senhas com um algoritmo reversível e chave fixa (`Crypt.Encripta`, chave `HDEGW`).
**Isso não é seguro.** A API:

- confere as senhas nesse formato (o porte é testado contra uma cópia literal do algoritmo original);
- regrava a senha em PBKDF2-SHA256 no primeiro login bem-sucedido. A migração vem **habilitada**
  (`Seguranca:MigrarSenhasLegadas = true`), porque o sistema Web Forms foi descontinuado.

**Antes de publicar a API**, execute no banco o script
[`database/scripts/001_aumentar_coluna_senha.sql`](../database/scripts/001_aumentar_coluna_senha.sql).
Ele aumenta `LOGIN_USER_PASSWORD` de `varchar(40)` para `varchar(200)`, já que o hash PBKDF2 tem cerca de 85 caracteres.
O script pode ser executado mais de uma vez, não apaga dados e, no final, mostra quantos usuários ainda estão com senha legada.

Se a API subir sem o script, o login continua funcionando: a falha ao gravar o novo hash é registrada no log
como erro, e a migração é tentada de novo no próximo login.

O formato legado só deixa de existir quando todos os usuários tiverem entrado pelo menos uma vez. Quem não entra há muito
tempo continua com a senha reversível no banco. Para eliminar esse resto, defina uma senha nova para esses usuários
(a consulta no final do script mostra quantos ainda faltam).

## Segredos

O `App_Data/App.Config` e o `web.config` do legado têm a senha do SQL Server e a senha do SMTP em texto puro.
Troque essas senhas e não copie esses arquivos para o novo repositório. Na API, os segredos vêm de
user-secrets (desenvolvimento) ou de variáveis de ambiente / cofre de segredos (produção).
