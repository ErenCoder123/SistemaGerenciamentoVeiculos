
# Sistema de Gerenciamento de Veículos

Sistema desktop desenvolvido em **C# (.NET 10) Windows Forms** com banco de dados **PostgreSQL** para gerenciamento de marcas e veículos, aplicando os conceitos de **Programação Orientada a Objetos (POO)**, separação em camadas, validações no banco de dados, auditoria via trigger e testes unitários.

[docs/menu.png]

---

## Sumário

* [Sobre o projeto](#sobre-o-projeto)
* [Telas](#telas)
* [Tecnologias](#tecnologias)
* [Quick Start](#quick-start)
* [Banco de dados](#banco-de-dados)
* [Arquitetura e POO](#arquitetura-e-poo)
* [Estrutura do projeto](#estrutura-do-projeto)
* [Funcionalidades](#funcionalidades)
* [Regras de negócio](#regras-de-negócio)
* [Testes unitários](#testes-unitários)

---

## Sobre o projeto

Aplicação desktop que permite o cadastro e gerenciamento de marcas e veículos (carros e motos), utilizando herança a partir de uma classe abstrata `Veiculo`. O sistema executa todas as validações de integridade no PostgreSQL, registra automaticamente todas as operações realizadas na tabela de veículos em uma tabela de log (`logtransacao`), trata exceções com mensagens amigáveis ao usuário e grava um arquivo local de log para erros técnicos.

O projeto foi desenvolvido com separação clara entre interface (`GerenciamentoVeiculos.UI`), regras de negócio e acesso a dados (`GerenciamentoVeiculos.Core`) e testes automatizados (`GerenciamentoVeiculos.Tests`).

* **Status:** Concluído

---

## Telas

### Menu principal
<img width="461" height="294" alt="PrimeiraTela" src="https://github.com/user-attachments/assets/337eb4a1-d537-4edb-b2c4-abde47b02811" />

### Cadastro de marcas
<img width="640" height="471" alt="TelaCadastroMarcas" src="https://github.com/user-attachments/assets/99947e31-09a3-46e0-afac-dcb5c7ef16e6" />

### Cadastro de veículos
<img width="862" height="569" alt="TelaCadastroVeiculos" src="https://github.com/user-attachments/assets/011abdee-d829-4448-88b5-48b61dcd7d3a" />

### Testes Validados
<img width="791" height="395" alt="TestesAprovados" src="https://github.com/user-attachments/assets/fe985026-1d94-4c3d-ab6f-fc0674924d89" />

---


## Tecnologias

* **C#** — linguagem principal
* **.NET 10** — framework
* **Windows Forms** — interface desktop
* **PostgreSQL** — banco de dados relacional
* **Npgsql** — driver oficial de conexão com o PostgreSQL
* **xUnit** — framework de testes unitários

---

## Quick Start

### Pré-requisitos

* [Visual Studio 2026](https://visualstudio.microsoft.com/) (ou compatível com .NET 10)
* [PostgreSQL](https://www.postgresql.org/download/) (porta padrão `5432`) e pgAdmin 4
* [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download)

### Passo a passo

**1. Clone o repositório**

```shell
git clone [https://github.com/SEU_USUARIO/GerenciamentoVeiculos.git](https://github.com/SEU_USUARIO/GerenciamentoVeiculos.git)
```

**2. Configure o banco de dados**

Abra o pgAdmin 4 (ou seu cliente PostgreSQL), crie um banco de dados chamado `GerenciamentoVeiculos` e execute o script:

```text
database/script.sql
```

**3. Configure a conexão**

Em `GerenciamentoVeiculos.UI/appsettings.json`, substitua `SUA_SENHA_AQUI` pela sua senha do PostgreSQL:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=GerenciamentoVeiculos;Username=postgres;Password=SUA_SENHA_AQUI"
  }
}
```

**4. Execute a aplicação**

Abra a solution `GerenciamentoVeiculos.sln` no Visual Studio, defina `GerenciamentoVeiculos.UI` como projeto de inicialização (*Set as Startup Project*) e pressione **F5**.

**5. Execute os testes unitários**

No Visual Studio, pressione **Ctrl + R, A** (*Test > Run All Tests*) ou execute na raiz do projeto pelo terminal:

```shell
dotnet test
```

---

## Banco de dados

### Tabelas

| Tabela | Descrição |
| --- | --- |
| `marca` | Cadastro de marcas de veículos (código e nome único) |
| `veiculo` | Cadastro de veículos vinculados às marcas, suportando herança (`Carro` e `Moto`) |
| `logtransacao` | Histórico automático das operações realizadas na tabela `veiculo` |

### Trigger e função

| Nome | Descrição |
| --- | --- |
| `fn_registrar_log_veiculo` | Função PL/pgSQL que grava `tipo_operacao` (`INSERT`, `UPDATE`, `DELETE`) e `data_hora` na tabela `logtransacao` |
| `trg_veiculo_log` | Trigger `AFTER INSERT OR UPDATE OR DELETE ON veiculo` que dispara automaticamente a função de auditoria |

---

## Arquitetura e POO

* **Domain (`GerenciamentoVeiculos.Core/Domain`)**:
  * `Marca`: encapsulamento de dados da marca.
  * `Veiculo`: classe abstrata com `Codigo`, `Placa`, `Modelo`, `Ano`, `Marca` e membros polimórficos (`TipoVeiculo` e `ObterDetalhesEspecificos()`).
  * `Carro` e `Moto`: subclasses que herdam de `Veiculo`, adicionando `QuantidadePortas` e `Cilindradas` e sobrescrevendo o comportamento polimórfico.
  * `BusinessException`: exceção dedicada para erros de regra de negócio e mensagens amigáveis.
* **Data (`GerenciamentoVeiculos.Core/Data`)**:
  * Interfaces `IMarcaRepository` e `IVeiculoRepository` (inversão de dependência para facilitar manutenção e testes).
  * Repositórios com `Npgsql` e consultas SQL parametrizadas contra SQL Injection.
* **Services (`GerenciamentoVeiculos.Core/Services`)**:
  * Validação das regras de negócio e tradução de códigos de erro do PostgreSQL (`PostgresExceptionTranslator`) para mensagens claras ao usuário.
* **Infrastructure (`GerenciamentoVeiculos.Core/Infrastructure`)**:
  * `ErrorLogger`: gravação de exceções técnicas com data/hora, contexto e *stack trace* em `logs/erros.log`.

---

## Estrutura do projeto

```text
GerenciamentoVeiculos/
├── GerenciamentoVeiculos.Core/
│   ├── Data/
│   │   ├── DbConnectionFactory.cs
│   │   ├── IMarcaRepository.cs
│   │   ├── IVeiculoRepository.cs
│   │   ├── MarcaRepository.cs
│   │   └── VeiculoRepository.cs
│   │
│   ├── Domain/
│   │   ├── BusinessException.cs
│   │   ├── Carro.cs
│   │   ├── Marca.cs
│   │   ├── Moto.cs
│   │   └── Veiculo.cs
│   │
│   ├── Infrastructure/
│   │   └── ErrorLogger.cs
│   │
│   └── Services/
│       ├── MarcaService.cs
│       ├── PostgresExceptionTranslator.cs
│       └── VeiculoService.cs
│
├── GerenciamentoVeiculos.UI/
│   ├── Forms/
│   │   ├── FrmMarcas.cs
│   │   ├── FrmPrincipal.cs
│   │   └── FrmVeiculos.cs
│   │
│   ├── appsettings.json
│   └── Program.cs
│
├── GerenciamentoVeiculos.Tests/
│   └── VeiculoServiceTests.cs
│
├── database/
│   └── script.sql
│
├── docs/
│   ├── menu.png
│   ├── marcas.png
│   └── veiculos.png
│
├── .gitignore
├── GerenciamentoVeiculos.sln
└── README.md
```

---

## Funcionalidades

### Marcas

* ✅ Inserir marca
* ✅ Listar marcas cadastradas
* ✅ Alterar nome da marca
* ✅ Excluir marca (quando não houver veículos vinculados)

### Veículos

* ✅ Inserir veículo escolhendo o tipo (`Carro` ou `Moto`), com adaptação dinâmica dos campos específicos (`QuantidadePortas` ou `Cilindradas`)
* ✅ Listar veículos com nome da marca e detalhes polimórficos
* ✅ Alterar dados do veículo
* ✅ Excluir veículo

### Auditoria e Tratamento de Erros

* ✅ Registro automático de `INSERT`, `UPDATE` e `DELETE` da tabela `veiculo` em `logtransacao` via Trigger no PostgreSQL
* ✅ Tratamento global e local de exceções com mensagens amigáveis ao usuário
* ✅ Registro de erros técnicos em arquivo local (`logs/erros.log`)

---

## Regras de negócio

Todas as validações são garantidas no banco de dados via constraints (`NOT NULL`, `UNIQUE`, `CHECK` e `FOREIGN KEY`) e reforçadas na camada de serviços:

* ✅ Nome da marca é obrigatório e único
* ✅ Não é permitido excluir marcas vinculadas a veículos (`ON DELETE RESTRICT`)
* ✅ Placa do veículo é obrigatória e única
* ✅ Modelo do veículo é obrigatório
* ✅ Ano do veículo deve estar entre `1950` e o ano atual
* ✅ Todo veículo deve possuir uma marca vinculada
* ✅ Todas as operações na tabela `veiculo` (`INSERT`, `UPDATE` e `DELETE`) são registradas automaticamente em `logtransacao`

---

## Testes unitários

Os 2 testes unitários em `GerenciamentoVeiculos.Tests/VeiculoServiceTests.cs` utilizam um repositório *fake* em memória (`VeiculoRepositoryFake`) para validar regras de negócio sem depender de conexão ativa com o banco:

1. **Validação de ano (`Inserir_DeveLancarBusinessException_QuandoAnoForMenorQue1950`)**: verifica que o sistema impede o cadastro de um veículo com ano inferior a `1950`.
2. **Obrigatoriedade de marca (`Inserir_DeveLancarBusinessException_QuandoVeiculoNaoPossuirMarca`)**: verifica que o sistema impede o cadastro de um veículo sem marca selecionada.
