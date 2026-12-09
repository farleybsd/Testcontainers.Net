# Testes de integração

Testes dos endpoints via HTTP contra um SQL Server real, que sobe em container com
[Testcontainers](https://dotnet.testcontainers.org/examples/aspnet/).

## Pré-requisitos

- Docker em execução (Docker Desktop no Windows/Mac, ou Docker Engine no Linux).
- Para rodar **fora** de container: SDK do .NET 10 (veja `global.json`).

## Opção 1: rodar no container (recomendado para CI)

Não precisa do SDK do .NET na máquina. Execute a partir da **raiz do repositório**
(onde ficam `docker-compose.tests.yml` e `Dockerfile.tests`):

```bash
docker compose -f docker-compose.tests.yml up --build --abort-on-container-exit --exit-code-from integration-tests
```

- `--build` reconstrói a imagem quando o código muda.
- `--abort-on-container-exit` encerra o compose quando os testes terminam.
- `--exit-code-from integration-tests` faz o comando devolver o código de saída dos testes, então
  ele falha se algum teste falhar.

Ao terminar, remova a rede e o container do compose:

```bash
docker compose -f docker-compose.tests.yml down
```

### Docker Engine no Linux

O compose define `TESTCONTAINERS_HOST_OVERRIDE=host.docker.internal` por padrão, o que vale para
Docker Desktop. No Linux com Docker Engine essa variável não é necessária; rode com ela vazia:

```bash
TESTCONTAINERS_HOST_OVERRIDE= docker compose -f docker-compose.tests.yml up --build --abort-on-container-exit --exit-code-from integration-tests
```

### Como funciona

```
host (Docker)
├── integration-tests   container com o SDK do .NET, roda `dotnet test`
└── mssql               container do SQL Server, criado pelo Testcontainers
```

O container de testes monta o socket do Docker (`/var/run/docker.sock`). Com ele, o Testcontainers
cria o SQL Server como um container **irmão** (padrão "Docker Wormhole"), e os testes se conectam a
ele pela porta mapeada no host. Por isso a variável `TESTCONTAINERS_HOST_OVERRIDE` é necessária no
Docker Desktop.

> O socket dá ao container de testes controle total do Docker da máquina. Use em máquinas de
> desenvolvimento e em CI, não em ambientes compartilhados sem isolamento.

## Opção 2: rodar direto na máquina

```bash
dotnet test tests/WebApi.IntegrationTests
```

## O que acontece em cada execução

1. `MsSqlFixture` (um por classe de testes) sobe o SQL Server em container e aplica as migrations uma vez.
2. Antes de cada teste, o Respawn limpa o banco, preservando `__EFMigrationsHistory`.
3. O `CustomWebApplicationFactory` sobrescreve a connection string com a do container.
4. Ao final, o Resource Reaper (Ryuk) remove os containers que sobraram, mesmo se os testes falharem.
   Por isso o container `testcontainers-ryuk` pode continuar em execução depois dos testes. Isso é esperado.

## Problemas comuns

| Sintoma | Causa provável |
|---|---|
| `Docker is either not running or misconfigured` | Docker não está em execução, ou o socket não está acessível. |
| Os testes não conseguem conectar no SQL Server dentro do compose | `TESTCONTAINERS_HOST_OVERRIDE` ausente (Docker Desktop) ou definida indevidamente (Linux). |
| Primeira execução muito lenta | Download da imagem do SQL Server (alguns GB) e da imagem do SDK. As próximas usam o cache. |
| `--exit-code-from` retorna erro sem testes falhando | Falha no build da imagem; veja o log do `docker compose build`. |
| No Mac, erro ao montar o socket | A documentação do Testcontainers indica `/var/run/docker.sock.raw` no Docker Desktop para Mac. Ajuste o volume no compose. |

## Arquivos relacionados

- `MsSqlFixture.cs`: container do SQL Server, migrations e Respawn.
- `CustomWebApplicationFactory.cs`: factory do ASP.NET Core com a connection string de teste.
- `../../Dockerfile.tests` e `../../docker-compose.tests.yml`: execução em container.
