# Customer Management System

Sistema de gerenciamento de clientes desenvolvido com .NET 8, WPF e Clean Architecture.

## 🏗️ Arquitetura

O projeto segue os princípios da **Clean Architecture** e está organizado em 4 camadas:

### 1. **CustomerManagement.Domain**
- Contém as entidades de domínio com regras de negócio (Rich Domain Model)
- Interfaces de repositórios
- Entidades:
  - `Customer`: Representa um cliente com validações de negócio
  - `TypeAccount`: Representa os tipos de conta (Diamond, Gold, Platine, Silver, Iron)

### 2. **CustomerManagement.Application**
- Serviços de aplicação (casos de uso)
- `CustomerService`: Gerencia operações com clientes
- `TypeAccountService`: Gerencia operações com tipos de conta

### 3. **CustomerManagement.Infrastructure**
- Implementação do Entity Framework Core com SQLite
- Repositórios implementando o pattern Repository
- DbContext e configurações de banco de dados
- O banco de dados SQLite é criado no mesmo diretório do executável

### 4. **CustomerManagement.WPF**
- Interface gráfica usando WPF
- Padrão MVVM (Model-View-ViewModel)
- ViewModels, Views e Commands

## ✨ Funcionalidades

### Gerenciamento de Clientes
- ✅ Listagem de clientes com suas informações
- ✅ Inclusão de novos clientes
- ✅ Edição de clientes existentes (botão com ícone de lápis ✏)
- ✅ Exclusão de clientes com confirmação (botão com ícone de lixeira 🗑)
- ✅ Validações:
  - Nome: mínimo 3 caracteres, máximo 100
  - Idade: mínima 18 anos, máxima 120 anos
  - Data de nascimento não pode ser futura
  - Tipo de conta obrigatório

### Gerenciamento de Tipos de Conta
- ✅ Listagem de tipos de conta
- ✅ Inclusão de novos tipos
- ✅ Edição de tipos existentes (botão com ícone de lápis ✏)
- ✅ Exclusão de tipos com confirmação (botão com ícone de lixeira 🗑)
- ✅ Validações:
  - Nome: mínimo 2 caracteres, máximo 50
  - Nome não pode ser vazio

### Dados Iniciais
O sistema vem pré-configurado com 5 tipos de conta:
- Diamond
- Gold
- Platine
- Silver
- Iron

## 🚀 Como Executar

### Pré-requisitos
- .NET 8 SDK instalado
- Visual Studio 2022 (ou superior) com suporte a WPF

### Passos para execução

1. **Abrir a solução**
   ```
   Abra o arquivo CustomerManagement.slnx no Visual Studio
   ```

2. **Restaurar pacotes NuGet**
   ```bash
   dotnet restore
   ```

3. **Compilar a solução**
   ```bash
   dotnet build
   ```

4. **Executar a aplicação**
   - No Visual Studio: Defina `CustomerManagement.WPF` como projeto de inicialização e pressione F5
   - Ou via linha de comando:
   ```bash
   dotnet run --project CustomerManagement.WPF
   ```

### Localização do Banco de Dados
O arquivo `CustomerManagement.db` será criado automaticamente no diretório:
```
CustomerManagement.WPF\bin\Debug\net8.0-windows\
```

## 🎨 Interface do Usuário

### Página Principal (Home)
- Dois botões principais:
  - **Manage Customers**: Abre a tela de gerenciamento de clientes
  - **Manage Type Accounts**: Abre a tela de gerenciamento de tipos de conta

### Tela de Listagem
- Grid com as informações das entidades
- Botões de ação (Adicionar, Atualizar)
- Coluna de ações com botões de Editar e Excluir para cada registro

### Formulários
- Formulários de inclusão/edição com validação
- Botões Salvar e Cancelar
- Mensagens de sucesso/erro

## 🛠️ Tecnologias Utilizadas

- **.NET 8.0**: Framework principal
- **WPF**: Interface gráfica
- **Entity Framework Core 8.0**: ORM
- **SQLite**: Banco de dados
- **MVVM Pattern**: Arquitetura de apresentação
- **Repository Pattern**: Acesso a dados
- **Clean Architecture**: Organização do código
- **Rich Domain Model**: Regras de negócio no domínio

## 📂 Estrutura de Pastas

```
CustomerManagement/
├── CustomerManagement.Domain/
│   ├── Entities/
│   │   ├── Customer.cs
│   │   └── TypeAccount.cs
│   └── Interfaces/
│       ├── IRepository.cs
│       ├── ICustomerRepository.cs
│       └── ITypeAccountRepository.cs
├── CustomerManagement.Application/
│   └── Services/
│       ├── CustomerService.cs
│       └── TypeAccountService.cs
├── CustomerManagement.Infrastructure/
│   ├── Data/
│   │   └── ApplicationDbContext.cs
│   ├── Repositories/
│   │   ├── Repository.cs
│   │   ├── CustomerRepository.cs
│   │   └── TypeAccountRepository.cs
│   └── DependencyInjection.cs
└── CustomerManagement.WPF/
    ├── Commands/
    │   └── RelayCommand.cs
    ├── ViewModels/
    │   ├── ViewModelBase.cs
    │   ├── MainViewModel.cs
    │   ├── CustomerListViewModel.cs
    │   ├── CustomerFormViewModel.cs
    │   ├── TypeAccountListViewModel.cs
    │   └── TypeAccountFormViewModel.cs
    ├── Views/
    │   ├── CustomerListView.xaml
    │   ├── CustomerFormView.xaml
    │   ├── TypeAccountListView.xaml
    │   └── TypeAccountFormView.xaml
    ├── App.xaml
    └── MainWindow.xaml
```

## 📝 Observações

- O sistema utiliza confirmação antes de excluir qualquer registro
- Todas as validações de domínio são feitas nas próprias entidades (Rich Domain Model)
- O banco de dados é criado automaticamente na primeira execução
- Os tipos de conta padrão são inseridos automaticamente no primeiro uso
- A aplicação usa Dependency Injection para gerenciar as dependências entre as camadas

## 🎯 Padrões de Projeto Utilizados

1. **Repository Pattern**: Abstração da camada de acesso a dados
2. **MVVM (Model-View-ViewModel)**: Separação de responsabilidades na UI
3. **Dependency Injection**: Inversão de controle e injeção de dependências
4. **Rich Domain Model**: Lógica de negócio encapsulada nas entidades
5. **Clean Architecture**: Separação em camadas com dependências bem definidas

---

Desenvolvido seguindo as melhores práticas de desenvolvimento .NET e Clean Architecture.
