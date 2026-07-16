# PetShop Control

Sistema desktop para gerenciamento de pet shop, desenvolvido em C# com Windows Forms, .NET Framework e SQL Server LocalDB.

O projeto foi criado para centralizar rotinas comuns de uma loja pet: cadastro de funcionarios, clientes e produtos, controle de estoque, registro de vendas e impressao de faturas.

## Funcionalidades

- Autenticacao de funcionarios por usuario e senha.
- Cadastro, edicao, remocao e listagem de funcionarios.
- Cadastro, edicao, remocao e listagem de clientes.
- Cadastro, edicao, remocao e listagem de produtos.
- Controle de quantidade em estoque.
- Painel inicial com resumo de estoque por categoria.
- Pesquisa de produtos na tela de pagamento.
- Registro de vendas/pagamentos.
- Baixa automatica de estoque ao adicionar produto na fatura.
- Previa e impressao de fatura.
- Senhas armazenadas com hash PBKDF2 e salt individual.

## Tecnologias utilizadas

- C#
- Windows Forms
- .NET Framework 4.7.2
- SQL Server LocalDB
- ADO.NET
- Visual Studio

## Estrutura do projeto

```text
.
├── Banco de dados/
│   ├── PetShopDb.mdf
│   └── PetShopDb_log.ldf
├── PetShop/
│   ├── PetShop.sln
│   └── PetShop/
│       ├── DAO/
│       ├── Modelo/
│       ├── Resources/
│       └── *.cs
├── .gitignore
└── README.md
```

## Principais telas

- Login
- Menu principal
- Funcionarios
- Clientes
- Produtos
- Pagamento/Fatura

## Como executar

1. Instale o Visual Studio com suporte a desenvolvimento desktop com .NET Framework.
2. Instale ou habilite o SQL Server LocalDB.
3. Abra a solucao:

   ```text
   PetShop/PetShop.sln
   ```

4. Compile o projeto no Visual Studio.
5. Execute a aplicacao.

## Banco de dados

Os arquivos do banco ficam na pasta:

```text
Banco de dados/
```

A aplicacao localiza automaticamente o arquivo `PetShopDb.mdf` procurando a pasta `Banco de dados` a partir do diretorio de execucao. Isso evita depender de um caminho fixo do computador do desenvolvedor.

## Melhorias ja aplicadas

- Criado README para apresentacao no GitHub.
- Criado `.gitignore` para evitar envio de arquivos de build.
- Removidos caminhos fixos da string de conexao.
- Centralizada a configuracao do banco na classe `Conexao`.
- Parametrizadas consultas SQL de busca e contagem.
- Ajustadas mensagens exibidas ao usuario.
- Adicionado hash de senha com PBKDF2.
- Adicionada migracao automatica de senha antiga em texto puro no proximo login valido.

## Possiveis proximas melhorias

- Criar scripts SQL para recriar o banco sem depender dos arquivos `.mdf` e `.ldf`.
- Melhorar validacoes de campos numericos, como preco e quantidade.
- Adicionar testes automatizados para regras de estoque e venda.
- Incluir capturas de tela no README.
