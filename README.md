# PetShop

Sistema desktop para gerenciamento de um pet shop, desenvolvido em C# com Windows Forms e SQL Server LocalDB.

## Funcionalidades

- Login de funcionarios.
- Cadastro, edicao, remocao e listagem de funcionarios.
- Cadastro, edicao, remocao e listagem de clientes.
- Cadastro, edicao, remocao e listagem de produtos.
- Controle de estoque por categoria de produto.
- Registro de vendas/pagamentos.
- Geracao e impressao de fatura.

## Tecnologias

- C#
- Windows Forms
- .NET Framework 4.7.2
- SQL Server LocalDB

## Estrutura

- `PetShop/PetShop.sln`: solucao do Visual Studio.
- `PetShop/PetShop/`: codigo-fonte da aplicacao.
- `Banco de dados/`: arquivos do banco LocalDB (`.mdf` e `.ldf`).

## Como executar

1. Abra `PetShop/PetShop.sln` no Visual Studio.
2. Verifique se o SQL Server LocalDB esta instalado.
3. Ajuste a string de conexao nos arquivos C# caso o banco esteja em outro caminho.
4. Compile e execute o projeto.

Atualmente o codigo usa uma string de conexao apontando para:

```text
C:\Users\aliss\Documents\PetShopDb.mdf
```

Se o banco estiver na pasta `Banco de dados`, atualize esse caminho antes de executar.

