# Manual de instalação — revisão acadêmica v1.1

Pré-requisitos: Windows, Visual Studio 2026 com Desenvolvimento para desktop com .NET, SDK .NET 10, MySQL 8.4 LTS e Workbench ou cliente MySQL. Git para publicar. Verifique `dotnet --list-sdks` e `SELECT VERSION();`. O procedimento abaixo corresponde à solução entregue; precisa de confirmação em instalação limpa.

## Banco existente (atualização do código)

1. Faça backup dos dados e mantenha a pasta anterior. Extraia a solução revisada em nova pasta. Não altere a estrutura do banco.
2. Confirme que MySQL está ativo e a conta `nexus_app` já configurada tem os privilégios de `05_permissoes_app.sql`. Não execute scripts de instalação novamente.
3. A aplicação usa `%LOCALAPPDATA%\NexusPaper\appsettings.Local.json`. Se a configuração não existe, execute `Configurar-MySQL-Local.ps1` seguindo as instruções; informe a senha privada da conta dedicada. Não use root como usuário da aplicação.
4. Abra `NexusPaper.sln` no Visual Studio, defina `NexusPaper.Desktop` como inicialização e pressione F5. Alternativamente execute `Iniciar-NexusPaper.cmd`.
5. Use `Validar-Projeto.cmd` para restaurar, compilar e rodar os testes unitários. Registre o resultado.

## Instalação nova (banco inexistente)

1. Abra Workbench com uma conta administrativa. Execute `SHOW DATABASES LIKE 'nexus_paper';`. Se retornar registro, PARE; não recrie nem apague banco.
2. Abra `database/NexusPaper.sql`, habilite a interrupção no primeiro erro e execute uma única vez. O arquivo contém DDL, constraints e DML. Alternativa: execute 01, 02 e 03 separados, nunca ambos os métodos. Se falhar no DML, faça ROLLBACK na mesma sessão. DDL tem commits implícitos; investigue falhas antes de repetir.
3. Execute `04_queries.sql` e confira tabelas, chaves e integridade. A base inicial contém 19 tabelas, 50 produtos, 100 vendas e 15 pedidos.
4. Crie a conta dedicada se ainda não existir: `CREATE USER 'nexus_app'@'127.0.0.1' IDENTIFIED BY RANDOM PASSWORD;`. Guarde a senha retornada de forma privada. Execute `05_permissoes_app.sql` com a conta administrativa. Se a conta já existir, confira seus privilégios e não a recrie automaticamente.
5. Configure a senha privada com `Configurar-MySQL-Local.ps1` (ou edite localmente o JSON fora do Git). Abra a solução conforme o procedimento anterior.
6. Login de demonstração: `admin@nexus.example`, `caixa1@nexus.example`, `estoque1@nexus.example`; senha pública fictícia `Nexus@Demo2026!`. Não confunda com a senha do MySQL. Troque as senhas em uso não acadêmico.

## Comandos na raiz

```powershell
dotnet restore NexusPaper.sln
dotnet build NexusPaper.sln
dotnet test NexusPaper.sln
dotnet run --project src/NexusPaper.Desktop/NexusPaper.Desktop.csproj
```

## Diagnóstico

| Sintoma | Conferência |
|---|---|
| Framework não reconhecido | SDK 10 e workload desktop |
| NuGet indisponível | Fonte nuget.org e rede |
| Conexão recusada | Serviço, host e porta |
| Acesso negado | Conta e senha privada, privilégios |
| Login inválido | Usuário ativo e seed de demonstração |
| Resultado incerto da gravação | Conferir histórico; não repetir automaticamente |

Não publique configuração privada, dados pessoais, backups, logs ou credenciais. A solução usa conexão direta ao MySQL local, adequada ao ambiente acadêmico, não a redes não confiáveis.
