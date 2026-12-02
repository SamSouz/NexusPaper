$pasta = Join-Path $env:LOCALAPPDATA 'NexusPaper'
$arquivo = Join-Path $pasta 'appsettings.Local.json'
New-Item -ItemType Directory -Path $pasta -Force | Out-Null
if (Test-Path $arquivo) { Write-Host 'Configuracao ja existe. Nenhuma alteracao realizada.' -ForegroundColor Yellow; return }
$segredo = Read-Host 'Senha MySQL do nexus_app' -AsSecureString
$ptr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($segredo)
try {
    $config = @{
        Database = @{
            Server = '127.0.0.1'
            Port = 3306
            Database = 'nexus_paper'
            User = 'nexus_app'
            Password = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)
        }
    }
    $config | ConvertTo-Json -Depth 4 | Set-Content -Path $arquivo -Encoding UTF8
    Write-Host 'Configuracao local salva.' -ForegroundColor Green
} finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)
    Remove-Variable segredo,ptr,config -ErrorAction SilentlyContinue
}
