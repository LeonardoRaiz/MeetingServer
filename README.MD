# Sistema de Reserva de Salas (API)

Este repositório contém o **Back-end** do sistema de gestão e reserva de salas de reunião. 

---

## Como Rodar a Aplicação

### Pré-requisitos

* **SDK do .NET 8** instalado.
* Uma instância de **PostgreSQL** (recomendado: [Supabase](https://supabase.com/)).


### Passo a Passo

1. Configurar Segredos (User Secrets): Por segurança, as credenciais de banco e tokens não são enviadas para o GitHub.
   Execute os comandos abaixo na pasta do projeto para configurar o seu ambiente local:

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=aws-0-us-west-2.pooler.supabase.com;Port=6543;Database=postgres;Username=[SEU_USER];Password='[SUA_SENHA]';Pooling=true"
dotnet user-secrets set "JwtSettings:Secret" "MINHA_CHAVE_SECRETA_SUPER_SEGURA_PARA_TESTES_123"
```
2. Aplicar Migrations (Criar Banco de Dados): Este comando irá criar as tabelas Salas, Reservas e Usuarios no seu banco de dados. 
```
dotnet ef database update
```
3. Popular Tabelas: Como a tabela de Salas começa vazia, recomenda-se inserir algumas salas via SQL no seu banco de dados para testar o front-end (ex: "Sala Alfa", "Sala Beta").
4. Executar a API:
```
dotnet run
```
---
## Tecnologias e Padrões Utilizados
A arquitetura foi pensada para ser escalável, testável e de fácil manutenção.

### Tecnologias Principais

* **.NET 8 (C#)**: Escolhido pela sua performance, tipagem forte e ecossistema maduro para Web APIs.
* **Entity Framework Core**: ORM utilizado para abstrair a complexidade do SQL e facilitar a manipulação de dados relacionais.
* **PostgreSQL (Npgsql)**: Banco de dados relacional robusto, ideal para garantir a integridade das reservas e relacionamentos.
* **JWT (JSON Web Tokens)**: Padrão de indústria para autenticação stateless (sem sessão no servidor), permitindo escalabilidade segura.
* **BCrypt**: Algoritmo de hashing para garantir que as senhas nunca sejam salvas em texto plano.
### Padrões de Arquitetura e Design
* **Repository Pattern**: Utilizado para desacoplar a camada de lógica de negócio da camada de acesso a dados. Isso facilita a troca de banco de dados no futuro e a criação de testes unitários.
* **Unit of Work (UoW)**: Garante a atomicidade das transações. Se alterarmos reservas e usuários na mesma requisição, o UoW garante que ou tudo é salvo, ou nada é, mantendo o banco consistente.
* **DTOs (Data Transfer Objects)**: Separação estrita entre os Modelos de Domínio (banco) e os dados expostos na API. Isso evita exposição acidental de dados sensíveis e permite validação específica ([Required], etc.) para entrada de dados.
* **AutoMapper**: Reduz o código repetitivo (boilerplate) de conversão entre Entidades e DTOs.
* **Injeção de Dependência (DI)**: Recurso nativo do .NET utilizado extensivamente para gerir o ciclo de vida dos serviços.