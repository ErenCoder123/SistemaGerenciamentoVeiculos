# Gerenciamento de Veículos (Windows Forms + C# + PostgreSQL)

Aplicação desktop desenvolvida em **C# (.NET 10)** com **Windows Forms** e **PostgreSQL**, aplicando os conceitos de Programação Orientada a Objetos (POO) e separação em camadas.

## Tecnologias utilizadas
- **.NET 10** / **C#**
- **Windows Forms** (`GerenciamentoVeiculos.UI`)
- **PostgreSQL** + **Npgsql** (`GerenciamentoVeiculos.Core`)

## Arquitetura e POO
- **Domain (`GerenciamentoVeiculos.Core/Domain`)**:
  - Classe `Marca` com encapsulamento.
  - Classe abstrata `Veiculo` (`Codigo`, `Placa`, `Modelo`, `Ano`, `Marca`) com membros polimórficos (`TipoVeiculo` e `ObterDetalhesEspecificos()`).
  - Subclasses `Carro` (`QuantidadePortas`) e `Moto` (`Cilindradas`) aplicando herança e polimorfismo.
- **Data (`GerenciamentoVeiculos.Core/Data`)**:
  - Interfaces `IMarcaRepository` e `IVeiculoRepository` com implementações usando `Npgsql` e consultas parametrizadas.
- **Services (`GerenciamentoVeiculos.Core/Services`)**:
  - Regras de negócio e tradução de exceções do PostgreSQL (`PostgresExceptionTranslator`) para mensagens amigáveis.
- **Infrastructure (`GerenciamentoVeiculos.Core/Infrastructure`)**:
  - `ErrorLogger` para registro de exceções no arquivo `logs/erros.log`.

## Como executar o projeto

### 1. Configurar o banco de dados
1. No PostgreSQL (ou pgAdmin 4), crie um banco de dados chamado `GerenciamentoVeiculos`.
2. Execute o script localizado em `database/script.sql` dentro desse banco. Isso criará as tabelas `marca`, `veiculo`, `logtransacao`, todas as constraints de validação e a trigger de auditoria.

### 2. Configurar a conexão
Abra o arquivo `GerenciamentoVeiculos.UI/appsettings.json` e informe sua senha do PostgreSQL em `DefaultConnection`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=GerenciamentoVeiculos;Username=postgres;Password=SUA_SENHA_AQUI"
  }
}
