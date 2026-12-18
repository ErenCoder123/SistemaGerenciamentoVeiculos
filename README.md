# Gerenciamento de Veículos (Windows Forms + C# + PostgreSQL)

Aplicação desktop desenvolvida em **C# (.NET 10)** com **Windows Forms** e **PostgreSQL**, aplicando os conceitos de Programação Orientada a Objetos (POO) e separação em camadas.

# Fluxo de Telas 

- **Tela Principal**
<br>
<img width="461" height="294" alt="PrimeiraTela" src="https://github.com/user-attachments/assets/f8d379f2-3818-464e-974b-07800aef50cd" />
<br>
- **Tela de Cadastro de Marcas**
<br>
<img width="640" height="471" alt="TelaCadastroMarcas" src="https://github.com/user-attachments/assets/363e1bb1-52bc-4389-9cd4-d20ab80f66d1" />
<br>
- **Tela de Cadastro de Veículos**
<br>
<img width="862" height="569" alt="TelaCadastroVeiculos" src="https://github.com/user-attachments/assets/1855cef3-90be-41cc-a5c9-524682dda8f6" />
<br>
- **Testes de Regra de Negócios Aprovados**
<br>
<img width="791" height="395" alt="TestesAprovados" src="https://github.com/user-attachments/assets/d65e3661-e2f1-4909-a2a6-80564c75fa88" />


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
