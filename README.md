
# Gerenciamento de Veículos  e Proprietários

Um pequeno microserviço de gerenciamento de veículos construído com .NET 8. Este repositório contém a lógica principal da aplicação, infraestrutura, controllers e utilitários compartilhados para gerenciar veículos e proprietários.
## Estrutura do repositório
- `GVP` — código-fonte da solução
  - `GVP.API` — controllers ASP.NET Core
  - `GVP.Aplicacao` — serviços de aplicação, DTOs, eventos e middlewares
  - `GVP.Dominio` — modelos de domínio e serviços
  - `GVP.Infraestrutura.Data` — acesso a dados, repositórios
  - `GVP.Infraestrutura.InjecaoDependencia` — injeção de dependência
  - `GVP.Infraestrutura.Comuns` — helpers e extensões compartilhadas
 
Este projeto utiliza **Clean Architecture** baseada em **DDD (Domain-Driven Design)**, separando responsabilidades em camadas para facilitar manutenção, testabilidade e escalabilidade.

## Pré-requisitos
- .NET 8 SDK
- Visual Studio 2022/2023, Visual Studio Code ou outra IDE compatível
- Opcional) Docker para execução em containers

## Compilar e executar
1. Restaure e compile o projeto. A API será executada na URL configurada (veja Program.cs ou launchSettings.json). Substitua {baseUrl} pela URL real (por exemplo: https://localhost:5001).

## Recursos e rotas da API
Todos os endpoints são prefixados com `/api`.

Veículos (`/api/veiculos`)
- Listar veículos
  - Método: `GET`
  - Rota: `/api/veiculos`
  - Resposta: `200 OK` — array JSON de `VeiculoDto`
  - Exemplo:
    ```bash
    curl -v "{baseUrl}/api/veiculos"
    ```

- Obter veículo por id
  - Método: `GET`
  - Rota: `/api/veiculos/{id}`
  - Resposta: `200 OK` — `VeiculoDto` or `404 Not Found`
  - Exemplo:
    ```bash
    curl -v "{baseUrl}/api/veiculos/{id}"
    ```

- Criar veículo
  - Método: `POST`
  - Rota: `/api/veiculos`
  - Headers: `Content-Type: application/json`
  - Corpo (exemplo):
    ```json
    {
      "placa": "ABC-1234",
      "modelo": "Fiesta",
      "ano": 2018,
      "proprietarioId": "00000000-0000-0000-0000-000000000000"
    }
    ```
  - Resposta: `201 Created` se for criado `VeiculoDto` ou se falhar `400 Bad Request`
  - Exemplo:
    ```bash
    curl -v -H "Content-Type: application/json" -d '{"placa":"ABC-1234","modelo":"Fiesta","ano":2018,"proprietarioId":"00000000-0000-0000-0000-000000000000"}' "{baseUrl}/api/veiculos"
    ```

- Atualizar Veículo
  - Método: `PUT`
  - Rota: `/api/veiculos/{id}`
  - Headers: `Content-Type: application/json`
  - Corpo: mesmo formato da criação
  - Resposta: `200 OK` with updated `VeiculoDto` or `404 Not Found`
  - Exemplo:
    ```bash
    curl -v -X PUT -H "Content-Type: application/json" -d '{"placa":"ABC-1234","modelo":"Fiesta","ano":2019,"proprietarioId":"00000000-0000-0000-0000-000000000000"}' "{baseUrl}/api/veiculos/{id}"
    ```

- Delete Veículo
  - Método: `DELETE`
  - Rota: `/api/veiculos/{id}`
  - Resposta: `204 No Content` or `404 Not Found`
  - Exemplo:
    ```bash
    curl -v -X DELETE "{baseUrl}/api/veiculos/{id}"
    ```

Proprietários (`/api/proprietarios`)
- List Proprietários
  - Método: `GET`
  - Rota: `/api/proprietarios`
  - Resposta: `200 OK` — JSON array
  - Exemplo:
    ```bash
    curl -v "{baseUrl}/api/proprietarios"
    ```

- Get proprietário by id
  - Método: `GET`
  - Rota: `/api/proprietarios/{id}`
  - Resposta: `200 OK` or `404 Not Found`
  - Exemplo:
    ```bash
    curl -v "{baseUrl}/api/proprietarios/{id}"
    ```

- Create proprietário
  - Método: `POST`
  - Rota: `/api/proprietarios`
  - Headers: `Content-Type: application/json`
  - Corpo (Exemplo):
    ```json
    {
      "nome": "João Silva",
      "cpf": "12345678901",
      "dataNascimento": "1980-01-01"
    }
    ```
  - Resposta: `201 Created` or `400 Bad Request`
  - Exemplo:
    ```bash
    curl -v -H "Content-Type: application/json" -d '{"nome":"João Silva","cpf":"12345678901","dataNascimento":"1980-01-01"}' "{baseUrl}/api/proprietarios"
    ```

- Update proprietário
  - Método: `PUT`
  - Rota: `/api/proprietarios/{id}`
  - Corpo: mesmo formato da criação
  - Resposta: `200 OK` or `404 Not Found`
  - Exemplo:
    ```bash
    curl -v -X PUT -H "Content-Type: application/json" -d '{"nome":"João Silva","cpf":"12345678901","dataNascimento":"1980-01-01"}' "{baseUrl}/api/proprietarios/{id}"
    ```

- Delete proprietário
  - Método: `DELETE`
  - Rota: `/api/proprietarios/{id}`
  - Resposta: `204 No Content` or `404 Not Found`
  - Exemplo:
    ```bash
    curl -v -X DELETE "{baseUrl}/api/proprietarios/{id}"
    ```

## Notas Gerais
- Headers
  - `Content-Type: application/json` para requisições com corpo
  - `X-Correlation-ID` (optional) — o middleware de logging ecoa esse header e o inclui nos logs
- Estrutura dos DTOs
  - `VeiculoDto`: `{ "id": "guid", "placa": "ABC-1234", "modelo": "Model", "ano": 2020, "proprietarioId": "guid" }`
  - proprietário DTOs are defined in `src/GVP.Aplicacao/Dtos` — Execute a API localmente para verificar os campos exatos.
- Erros
  - Erros de validação: `400 Bad Request` with error details
  - Não encontrado: `404 Not Found`
  - Erros de servidor: `500 Internal Server Error`

## Testes
Se o repositório contiver projetos de teste, execute-os conforme configurado:

## Logging and middleware
A solução inclui um middleware de logging que adiciona um ID de correlação (`X-Correlation-ID`) e registra detalhes de requisição/resposta. Veja `src/GerenciamentoVeiculos.Core.Application/Middlewares/LoggingMiddleware.cs`.

## Tecnologias Usadas
-  .NET 8
-  EntityFramework Core
-  Dapper
-  FluentValidation
-  MediatR
-  AutoMapper
-  RabbitMQ


## Pontos a melhorar
- Mudar para uma base de dados Real (pois foi utilizado no projeto uma base fictícia (InMemory)).
- Só foi aplicado o conceito de mensageria (Producers e Consumers), mas o serviço está apto para modificação e uso de um servidor RabbitMQ.
- Adicionar segurança com autenticação (Token JWT) e autorização e trilhas de auditorias.
- Escrever testes Unitários com cobertura total do projeto.
- Adicionar recursos de Circuit Breaker e Polly para garantir que os serviços não travam quando se uss/integra com um serviço externo.
- Adicionar mais recursos de observabilidade como Grafana, Phometheus e Jaeger.
- Criar um frontEnd usando Angular

## Contributing
Contribuições são bem-vindas. Crie issues ou pull requests e siga as instruções do `CONTRIBUTING.md`.
Adicione testes para novos comportamentos e mantenha commits focados.

## Licença
Adicione aqui as informações de licença (ex: MIT).
Se não houver arquivo de licença, defina a licença antes de aceitar contribuições externas.
