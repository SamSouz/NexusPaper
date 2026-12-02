# Nexus Paper — ERP para papelaria

**Revisão acadêmica v1.1 | C# / Windows Forms / .NET 10 / MySQL 8.4**

Sistema acadêmico para uma única papelaria. Reúne a solução inteira, os 19 Models, 17 DAOs, serviços comerciais, telas, scripts de banco, dados fictícios, testes unitários e documentação de planejamento. Não é necessário mesclar pacotes incrementais. A revisão v1.1 foi compilada com êxito no Windows, com 35 testes unitários aprovados. As 16 capturas reais mostram os módulos em execução. Em 01/12/2026, a equipe confirmou a aprovação dos 23 itens do checklist funcional no MySQL, sem pendências informadas. O objetivo é automatizar vendas, estoque, compras e cadastros de uma papelaria, com rastreabilidade e controle de acesso.

## Instalação para quem já possui o banco

1. Extraia todo o ZIP em uma **nova pasta**, por exemplo `NexusPaper-Completo`, sem sobrescrever o projeto anterior.
2. Confirme que o serviço MySQL está em execução e que a conta local `nexus_app` possui os privilégios previstos em `database/05_permissoes_app.sql`.
3. **Não execute novamente os scripts 01–03** se o banco `nexus_paper` já contém as 19 tabelas. Não apague o banco nem seus registros. O projeto reutiliza a configuração privada `%LOCALAPPDATA%\NexusPaper\appsettings.Local.json`.
4. Abra `NexusPaper.sln` no Visual Studio 2026 (SDK .NET 10 e carga de trabalho Desktop com .NET). Defina `NexusPaper.Desktop` como projeto de inicialização. Execute F5.
5. Alternativamente, clique duas vezes em `Iniciar-NexusPaper.cmd`, que restaura pacotes, compila e inicia o Desktop. Para compilar e executar testes sem abrir a interface, use `Validar-Projeto.cmd`.

Se a configuração privada não existir, `Configurar-MySQL-Local.ps1` solicita a senha da conta MySQL local, sem exibi-la. O script não altera uma configuração existente. A senha fica em arquivo local de texto fora do repositório; não use credenciais reais compartilhadas ou publicadas. Se uma senha real foi exposta, altere-a administrativamente e atualize a configuração local.

### Instalação nova (somente se ainda não existir o banco)

No Workbench, confirme primeiro que `SHOW DATABASES LIKE 'nexus_paper';` não retorna linhas. Abra `database/NexusPaper.sql` (DDL + DML unificados), habilite a interrupção em caso de erro e execute uma única vez. Alternativamente, execute os scripts `01_schema.sql`, `02_constraints.sql` e `03_seed.sql` nesta ordem. Nunca execute os dois procedimentos na mesma instalação. Interrompa ao primeiro erro; se o seed falhar, faça `ROLLBACK;` na mesma conexão. Execute `04_queries.sql` para conferência. Crie uma conta local dedicada pela conta administrativa (`CREATE USER 'nexus_app'@'127.0.0.1' IDENTIFIED BY RANDOM PASSWORD;`) e execute `05_permissoes_app.sql`. Depois, configure a senha local. Não rode esses scripts sobre uma base de trabalho existente. Os dados de demonstração são exclusivamente fictícios.

### Login de demonstração

Contas fictícias criadas por `database/03_seed.sql` (também incluídas em `database/NexusPaper.sql`). Se as credenciais iniciais permanecerem inalteradas, utilize qualquer uma das seguintes contas para avaliar as permissões:

| Perfil | E-mail | Senha de demonstração |
|---|---|---|
| Administrador | `admin@nexus.example` | `Nexus@Demo2026!` |
| Operador de caixa 1 | `caixa1@nexus.example` | `Nexus@Demo2026!` |
| Operador de caixa 2 | `caixa2@nexus.example` | `Nexus@Demo2026!` |
| Estoquista 1 | `estoque1@nexus.example` | `Nexus@Demo2026!` |
| Estoquista 2 | `estoque2@nexus.example` | `Nexus@Demo2026!` |

As credenciais acima são públicas e exclusivas da massa fictícia de demonstração; **não são a senha da conta MySQL `nexus_app`**. Em uma instalação nova, primeiro configure a conexão privada e importe a massa de dados. Em uma base existente, não redefina senhas nem recrie o banco apenas para usar essas contas. Troque as senhas de demonstração antes de qualquer uso não acadêmico.

### Comandos equivalentes

Na raiz do projeto:

```powershell
dotnet restore NexusPaper.sln
dotnet build NexusPaper.sln
dotnet test NexusPaper.sln
dotnet run --project src/NexusPaper.Desktop/NexusPaper.Desktop.csproj
```

## Funcionalidades entregues em código

- Login BCrypt, logout, sessão, permissões e auditoria de operações.
- Dashboard por perfil, faturamento e gráfico de sete dias para perfis comerciais.
- Clientes, categorias, produtos, fornecedores e usuários: inclusão, consulta, edição, inativação e exclusão física onde autorizada e sem vínculos. A consulta de produtos combina pesquisa por nome/SKU/código de barras com seletor de categoria; o PDV também oferece seletor de categorias ativas.
- Estoque, alertas, ajustes com justificativa e histórico.
- PDV: pesquisa, carrinho, agrupamento, cálculo de descontos, pagamentos mistos, troco, baixa, consulta de vendas e cancelamento integral.
- Pedidos de compra, vínculos fornecedor/produto, recebimentos parciais e totais, cancelamento antes do primeiro recebimento e histórico.
- Promoções percentuais/fixas, vigência, vínculos, seleção da melhor oferta e preservação das condições após uso.
- Oito relatórios, auditoria e diagnóstico de conexão.

## Arquitetura

- `NexusPaper.Domain`: Models, enums e contratos de persistência.
- `NexusPaper.Application`: autenticação, autorização, DTOs, regras comerciais e validações. As operações de negócio foram consolidadas em `ErpService` (arquivos parciais por módulo), em vez de criar 16 Services separados.
- `NexusPaper.Infrastructure`: 17 DAOs, MySqlConnector, BCrypt e sessão transacional. Todas as escritas comerciais usam uma transação compartilhada e bloqueio conservador dos registros administrativos, adequado ao projeto acadêmico de loja única.
- `NexusPaper.Desktop`: Windows Forms, tela de login, janela principal, módulos e diálogos reutilizáveis. A implementação agrupa módulos no `FrmPrincipal` parcial e em componentes auxiliares, em vez de criar um UserControl para cada tela conceitual.
- `NexusPaper.Tests`: testes de autenticação, permissões, BCrypt, validações e cálculos.

O código de apresentação não executa SQL; consulta os Services. As 19 tabelas e as 28 FKs permanecem sem alterações. Veja `docs/Implementacao.md` e `docs/Validacao.md` para detalhes e limites.

## Documentação

- [Documento acadêmico revisado v1.1](docs/NexusPaper-Arquitetura.pdf)
- [MER](docs/MER.md) e [modelo físico](docs/ModeloFisico.md)
- [Regras de negócio](docs/RegrasDeNegocio.md)
- [Arquitetura planejada](docs/Arquitetura.md)
- [Planejamento de telas](docs/PlanejamentoTelas.md)
- [Manual de instalação](docs/ManualInstalacao.md), [utilização](docs/ManualUsuario.md)
- [Implementação consolidada](docs/Implementacao.md), [validação local](docs/Validacao.md)

Os documentos de planejamento originais registram as decisões históricas; em caso de diferença, consulte a documentação revisada, `docs/Implementacao.md` e o código. O MER abaixo contém os atributos e cardinalidades das 19 entidades.

![MER completo com atributos](docs/diagrams/MER-completo.svg)

Os recortes legíveis estão no [MER](docs/MER.md). O PDF inclui o modelo físico derivado dos scripts reais.

## Desenvolvedores e créditos

##### RA - NOMES COMPLETOS DOS ALUNOS
##### 924112804 - Samuel Pereira De Souza
##### 923206157 - Leonardo Cazumba Alves
##### 424105381 - Diego de Jesus Almeida
##### 924111527 - João Vitor dos Santos Pereira
##### 924106834 - Olimar Barbiero Filho
##### 924101613 - Maria Aparecida Gonçalves Pereira
##### 924103752 - Nadson Viana Domingues
##### 924112661 - Edhy Henrique de Souza Dias Machado

Equipe: 8 integrantes.

**Responsável pelo repositório e pela submissão acadêmica (Tech Lead): Samuel Pereira De Souza (RA 924112804).** Confirmado em 01/12/2026.

Instituição e disciplina: informar caso exigido pela plataforma de entrega. Antes de publicar o repositório, confirme a autorização de todos para divulgar os RAs; se necessário, mantenha apenas os nomes no GitHub e os RAs no PDF de entrega acadêmica.

## Repositório público e entrega

A publicação não é feita pelo ZIP. Copie a versão revisada para uma pasta de trabalho Git (preserve `.git` e os arquivos privados), confira `git status` e `git diff`, faça commit e push. Confirme o acesso em uma janela anônima sem login. A publicação e a submissão oficial ainda dependem do responsável. Entregue o link público, `docs/NexusPaper-Arquitetura.pdf` e `database/NexusPaper.sql`. Prazo informado: 03/12/2026 às 23h59.

## Validação

Resultado observado no registro de `Validar-Projeto.cmd` enviado pela equipe para a versão v1.1:

| Verificação | Resultado |
|---|---|
| Restauração de dependências | Concluída |
| Compilação dos cinco projetos | Êxito |
| Testes unitários | 35 aprovados de 35 |
| Testes com falha | 0 |
| Testes ignorados | 0 |
| Capturas reais da interface | 16 imagens fornecidas |
| Homologação funcional (checklist) | 23 aprovados de 23, conforme confirmação da equipe |
| Pendências funcionais informadas | Nenhuma |

A homologação funcional de 01/12/2026 foi confirmada pela equipe para login, permissões, logout, cinco cadastros, filtros, estoque, PDV, pagamento, baixa automática, rejeição de estoque insuficiente, cancelamento, compras, recebimentos, promoções, dashboard, histórico, relatórios e auditoria. Os 35 testes unitários têm evidência de execução; os 23 itens funcionais são resultados declarados pela equipe, sem logs individuais de execução. As imagens ilustram o sistema. Consulte [Validação local](docs/Validacao.md) para o registro e os cenários adicionais de regressão.

## Segurança e escopo

A aplicação é desktop e se conecta diretamente ao MySQL local. Não possui integrações fiscais/bancárias, contas a pagar/receber, exportação PDF/Excel nem devoluções parciais. A confirmação dos pagamentos externos é responsabilidade do operador. Um commit de resultado indeterminado bloqueia novas gravações na sessão, mas não há chave de idempotência para reenvios completos; consulte o histórico antes de repetir uma operação. Não publique credenciais reais ou dados pessoais. O banco de testes de integração deve ser separado de qualquer banco utilizado na apresentação.

## Capturas de tela

As 16 imagens abaixo foram fornecidas pela equipe a partir do sistema em execução. Consulte também o [índice de capturas](docs/screenshots/README.md).

[01. Login](docs/screenshots/01_Login.png) | [02. Dashboard](docs/screenshots/02_Dashboard.png) | [03. Ponto de venda (PDV)](docs/screenshots/03_Ponto_de_Venda.png) | [04. Vendas](docs/screenshots/04_Vendas.png) | [05. Clientes](docs/screenshots/05_Clientes.png) | [06. Produtos](docs/screenshots/06_Produtos.png) | [07. Categorias](docs/screenshots/07_Categorias.png) | [08. Fornecedores](docs/screenshots/08_Fornecedores.png) | [09. Estoque](docs/screenshots/09_Estoque.png) | [10. Movimentações](docs/screenshots/10_Movimentacoes.png) | [11. Compras e recebimentos](docs/screenshots/11_Compras_e_Recebimentos.png) | [12. Promoções](docs/screenshots/12_Promocoes.png) | [13. Relatórios](docs/screenshots/13_Relatorios.png) | [14. Usuários](docs/screenshots/14_Usuarios.png) | [15. Auditoria](docs/screenshots/15_Auditoria.png) | [16. Configurações](docs/screenshots/16_Configuracoes.png)

### 01. Login

Autenticação de usuários.

![Nexus Paper - Login](docs/screenshots/01_Login.png)

### 02. Dashboard

Indicadores e gráficos gerenciais.

![Nexus Paper - Dashboard](docs/screenshots/02_Dashboard.png)

### 03. Ponto de venda (PDV)

Consulta de produtos, carrinho e total da venda.

![Nexus Paper - Ponto de venda (PDV)](docs/screenshots/03_Ponto_de_Venda.png)

### 04. Vendas

Histórico e consulta de vendas.

![Nexus Paper - Vendas](docs/screenshots/04_Vendas.png)

### 05. Clientes

Cadastro e pesquisa de clientes.

![Nexus Paper - Clientes](docs/screenshots/05_Clientes.png)

### 06. Produtos

Cadastro, pesquisa e filtro por categoria.

![Nexus Paper - Produtos](docs/screenshots/06_Produtos.png)

### 07. Categorias

Cadastro de categorias.

![Nexus Paper - Categorias](docs/screenshots/07_Categorias.png)

### 08. Fornecedores

Cadastro e vínculos com produtos.

![Nexus Paper - Fornecedores](docs/screenshots/08_Fornecedores.png)

### 09. Estoque

Consulta de saldo e alertas.

![Nexus Paper - Estoque](docs/screenshots/09_Estoque.png)

### 10. Movimentações

Histórico das entradas e saídas de estoque.

![Nexus Paper - Movimentações](docs/screenshots/10_Movimentacoes.png)

### 11. Compras e recebimentos

Pedidos de compra e recebimentos.

![Nexus Paper - Compras e recebimentos](docs/screenshots/11_Compras_e_Recebimentos.png)

### 12. Promoções

Cadastro e consulta de campanhas.

![Nexus Paper - Promoções](docs/screenshots/12_Promocoes.png)

### 13. Relatórios

Consultas e relatórios gerenciais.

![Nexus Paper - Relatórios](docs/screenshots/13_Relatorios.png)

### 14. Usuários

Gestão de usuários e perfis.

![Nexus Paper - Usuários](docs/screenshots/14_Usuarios.png)

### 15. Auditoria

Consulta dos registros de operações.

![Nexus Paper - Auditoria](docs/screenshots/15_Auditoria.png)

### 16. Configurações

Informações do aplicativo e teste de conexão.

![Nexus Paper - Configurações](docs/screenshots/16_Configuracoes.png)
