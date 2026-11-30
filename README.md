# TechStore

Loja virtual acadêmica em ASP.NET Core MVC, C# 13, Entity Framework Core 9, SQLite e Bootstrap 5.3.9. O catálogo e o banco são locais; não é necessário instalar um servidor de banco de dados.

## Abrir no Visual Studio 2022

1. Use o Visual Studio 2022 versão 17.12 ou superior com a carga de trabalho **ASP.NET e desenvolvimento Web**.
2. Abra `TechStore.sln`.
3. Selecione o perfil `TechStore.Web` e pressione **F5**. O perfil abre `http://localhost:5080` no navegador.

O projeto tem como alvo `net9.0`, que é compatível com Visual Studio 2022 17.12+. O .NET 9 encerrou o ciclo de suporte da Microsoft em novembro de 2026; o alvo foi escolhido para atender ao requisito de Visual Studio 2022.

## Executar pelo terminal

No PowerShell aberto na raiz do projeto, com o SDK do .NET 9 instalado:

```powershell
$env:DOTNET_CLI_HOME = Join-Path $PWD ".dotnet-cli"
$dotnet = Join-Path $env:LOCALAPPDATA "Programs\dotnet-sdk-vs2022\dotnet.exe"
& $dotnet run --project .\src\TechStore.Web\TechStore.Web.csproj --launch-profile TechStore.Web
```

O perfil de execução cria a conta de demonstração `admin@techstore.local` com a senha `TechStoreDemo@2026`. Acesse `/Account/Login` e depois `/Admin`.

Na primeira inicialização, o sistema cria o arquivo `src/TechStore.Web/TechStore.db`, as tabelas, categorias e produtos de exemplo. Não apague esse arquivo se quiser preservar os dados. Bootstrap, CSS e JavaScript estão em `wwwroot/lib/bootstrap`, então a interface não depende de CDN.

## Funcionalidades

- Página inicial e catálogo responsivo com busca por nome, categoria, faixa de preço e estoque.
- Cadastro, login e atualização de perfil de clientes.
- Carrinho com inclusão, ajuste de quantidade e remoção de itens.
- Finalização com validação transacional do estoque e registro do pedido.
- Histórico e acompanhamento de pedidos.
- Painel administrativo com CRUD de produtos e categorias, controle de estoque e atualização de pedidos.
- Cancelamento de pedido devolve as quantidades ao estoque.

## Observações

- O fluxo acadêmico não processa pagamento, frete real nem emissão fiscal.
- Senhas são armazenadas pelo ASP.NET Identity usando hash.
- O esquema demonstrativo usa `EnsureCreated`. Para alterar o modelo depois de já haver dados, use migrations ou recrie o banco local conscientemente.
