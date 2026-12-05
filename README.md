# Motel — API .NET 10

Reescrita do backend do sistema de gestão de motel (legado em ASP.NET Web Forms / .NET Framework,
pasta `motel`, já descontinuado). A API usa **o mesmo banco SQL Server (BDLOVEIN)**; a única alteração de schema
é o aumento da coluna de senha (`database/scripts/001_aumentar_coluna_senha.sql`).

## Estrutura

```
Motel.slnx
src/
  Motel.Core          Domínio: entidades, regras, cálculo de permanência, interfaces de repositório
  Motel.Application   Casos de uso (serviços), DTOs e abstrações (usuário atual, hash de senha, token)
  Motel.Infra         EF Core mapeado para o banco legado, repositórios, senha legada/PBKDF2, JWT
  Motel.InfraIOC      Raiz de composição: injeção de dependência, autenticação e políticas
  Motel.Logs          Serilog, correlation id e log de requisições
  Motel.API           Controllers REST, tratamento de erros (ProblemDetails), OpenAPI/Scalar
  Motel.Tests         xUnit: domínio, casos de uso, segurança e mapeamento EF
```

Dependências (de fora para dentro): `API → InfraIOC → Infra → Application → Core`. O `Core` não depende de nada.

### Princípios aplicados

- **Domínio rico**: as regras ficam nas entidades (`Suite`, `OrdemServico`, `Produto`, `SessaoCaixa`), com
  setters privados e transições validadas. Violação gera `RegraNegocioException` (HTTP 422).
- **SRP**: um serviço por caso de uso (`CheckInService`, `ConsumoService`, `PagamentoService`,
  `SuiteOperacaoService`, `CaixaService`…), em vez de um "serviço de OS" genérico.
- **DIP**: Application e Core dependem só de interfaces (`IOrdemServicoRepository`, `ISenhaHasher`,
  `IGeradorToken`, `IUsuarioAtual`, `TimeProvider`); as implementações ficam na Infra e na API.
- **Testabilidade**: horário injetado via `TimeProvider` e cálculo de preço puro (`CalculadoraPermanencia`).

## Como executar

Pré-requisitos:

- SDK .NET 10 (fixado em `global.json`);
- no banco, o script `database/scripts/001_aumentar_coluna_senha.sql` executado uma vez. Ele é necessário para a
  migração automática das senhas legadas para PBKDF2, que vem habilitada (ver `docs/MIGRACAO.md`).

```bash
cd src/Motel.API
dotnet user-secrets set "ConnectionStrings:MotelDb" "Server=...;Database=lz_BDLOVEIN;User ID=...;Password=...;TrustServerCertificate=true"
dotnet user-secrets set "Jwt:ChaveSecreta" "<no mínimo 32 caracteres aleatórios>"
dotnet run
```

Em desenvolvimento, a documentação interativa fica em `/scalar/v1` e o OpenAPI em `/openapi/v1.json`.
Health check: `/health`. Em produção, configure por variáveis de ambiente
(`ConnectionStrings__MotelDb`, `Jwt__ChaveSecreta`). **Nunca grave credenciais no appsettings.**

Testes: `dotnet test Motel.slnx`

## Endpoints

| Área | Método e rota | Perfil |
|---|---|---|
| Login | `POST /api/auth/login` (limite de 5/min por IP) | anônimo |
| Painel | `GET /api/suites`, `GET /api/suites/{id}` | atendimento |
| Entrada | `POST /api/suites/{id}/entrada` | atendimento |
| Saída / reabertura | `POST /api/suites/{id}/saida`, `POST /api/suites/{id}/reabertura` | atendimento |
| Vistoria / limpeza / liberação | `POST /api/suites/{id}/vistoria`, `/limpeza`, `/liberacao` | atendimento |
| Manutenção | `POST` e `DELETE /api/suites/{id}/manutencao` | atendimento |
| OS | `GET /api/ordens-servico/{id}`, `GET /api/ordens-servico/{id}/conta` | atendimento |
| Consumo | `POST /api/ordens-servico/{id}/itens`, `DELETE /api/ordens-servico/{id}/itens/{produtoId}?quantidade=` | atendimento |
| Pagamento | `POST /api/ordens-servico/{id}/pagamento` | atendimento |
| Caixa | `GET /api/caixa/atual`, `POST /api/caixa/abertura`, `/fechamento`, `/sangrias`, `/reforcos` | atendimento |
| Categorias / Produtos | `GET` para atendimento; `POST`/`PUT`/`DELETE` só administrador | — |

Os perfis vêm de `TB_LOGIN_GROUP` (`LOGIN_GROUP_IS_ADMIN` → Administrador, `LOGIN_GROUP_IS_ATTENDANT` → Atendente).

Ciclo da suíte: `Livre → Ocupada → AguardandoVistoria → AguardandoLimpeza → Limpando → Livre`
(sem controle de limpeza, `PAR_CTRL_LIMPEZA = 'N'`, a suíte fica livre logo após o pagamento).

Veja [docs/MIGRACAO.md](docs/MIGRACAO.md) para o que já foi migrado, o que falta e os pontos de atenção.
