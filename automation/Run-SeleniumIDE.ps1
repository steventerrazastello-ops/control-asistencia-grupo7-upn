param(
    [switch]$Visible,
    [string]$NodePath
)

$ErrorActionPreference = 'Stop'
$repositoryRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$workspaceRoot = (Resolve-Path (Join-Path $repositoryRoot '..\..\..\..')).Path
$automationRoot = Join-Path $repositoryRoot 'automation\selenium-ide'
$evidenceRoot = Join-Path $repositoryRoot 'artifacts\selenium-ide'
$serverScript = Join-Path $automationRoot 'static-server.mjs'

# El runner 4.1.0-beta.3 usa un proceso hijo con shell y no escapa rutas con
# espacios. Una unión temporal ofrece rutas estables sin mover el proyecto.
$workspaceJunction = Join-Path $env:TEMP 'SeleniumIDE_G7_Workspace'
if (-not (Test-Path -LiteralPath $workspaceJunction)) {
    New-Item -ItemType Junction -Path $workspaceJunction -Target $workspaceRoot | Out-Null
}
$repositoryRelativePath = $repositoryRoot.Substring($workspaceRoot.Length).TrimStart('\')
$executionRepositoryRoot = Join-Path $workspaceJunction $repositoryRelativePath
$runner = Join-Path $workspaceJunction 'HERRAMIENTAS\SeleniumIDE\node_modules\selenium-side-runner\bin.js'
$project = Join-Path $executionRepositoryRoot 'automation\selenium-ide\Control_Asistencia_G7.side'
$temporaryOutputRoot = Join-Path $env:TEMP 'SeleniumIDE_G7_Output'

if (-not $NodePath) {
    $nodeCommand = Get-Command node -ErrorAction SilentlyContinue
    if ($nodeCommand) {
        $NodePath = $nodeCommand.Source
    } else {
        $NodePath = Get-ChildItem -LiteralPath "$env:USERPROFILE\.cache\codex-runtimes" -Recurse -Filter node.exe -ErrorAction SilentlyContinue |
            Select-Object -First 1 -ExpandProperty FullName
    }
}

if (-not $NodePath -or -not (Test-Path -LiteralPath $NodePath)) { throw 'No se encontró Node.js.' }
if (-not (Test-Path -LiteralPath $runner)) { throw "No se encontró selenium-side-runner: $runner" }

New-Item -ItemType Directory -Force -Path $evidenceRoot | Out-Null
New-Item -ItemType Directory -Force -Path $temporaryOutputRoot | Out-Null
$serverOut = Join-Path $evidenceRoot 'servidor-local.log'
$runnerLog = Join-Path $evidenceRoot 'CP-CA-010_Ejecucion_Selenium_IDE.log'

# Jest 30 requiere descubrir un archivo de configuración desde el directorio
# de trabajo, aunque selenium-side-runner también envíe --config. Se crea una
# configuración puente para mantener la ejecución reproducible en Windows.
$runnerPackageRoot = (Split-Path -Parent $runner).Replace('\', '/')
$jestBridge = @"
module.exports = {
  reporters: ['default'],
  rootDir: '$runnerPackageRoot',
  testEnvironment: 'node',
  testPathIgnorePatterns: ['<rootDir>/node_modules/'],
  verbose: true
}
"@
Set-Content -LiteralPath (Join-Path $temporaryOutputRoot 'jest.config.cjs') -Value $jestBridge -Encoding utf8

$server = Start-Job -ScriptBlock {
    param($NodeExecutable, $ScriptPath, $WorkingDirectory)
    Set-Location -LiteralPath $WorkingDirectory
    & $NodeExecutable $ScriptPath 2>&1
} -ArgumentList $NodePath, $serverScript, $repositoryRoot

try {
    $available = $false
    foreach ($attempt in 1..30) {
        try {
            $health = Invoke-RestMethod -Uri 'http://127.0.0.1:5087/api/salud' -TimeoutSec 1
            if ($health.estado -eq 'Disponible') { $available = $true; break }
        } catch { Start-Sleep -Milliseconds 250 }
    }
    if (-not $available) { throw 'El servidor local no respondió dentro del tiempo esperado.' }

    $chromeArguments = if ($Visible) {
        'browserName=chrome goog:chromeOptions.args=[disable-infobars,window-size=1440,1000]'
    } else {
        'browserName=chrome goog:chromeOptions.args=[headless=new,disable-gpu,window-size=1440,1000]'
    }

    $previousErrorActionPreference = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    Push-Location -LiteralPath $temporaryOutputRoot
    try {
        & $NodePath $runner -c $chromeArguments --steps --output-directory $temporaryOutputRoot $project 2>&1 |
            Tee-Object -FilePath $runnerLog
        $runnerExitCode = $LASTEXITCODE
    } finally {
        Pop-Location
    }
    $ErrorActionPreference = $previousErrorActionPreference
    if ($runnerExitCode -ne 0) { throw "Selenium IDE finalizó con código $runnerExitCode." }

    Get-ChildItem -LiteralPath $temporaryOutputRoot -Filter '*.json' -File |
        Copy-Item -Destination $evidenceRoot -Force

    $summary = @(
        'Herramienta: Selenium IDE + selenium-side-runner 4.1.0-beta.3'
        'Proyecto: Control_Asistencia_G7.side'
        'Caso: CP-CA-010 - Procesar jornada con tardanza'
        'Navegador: Google Chrome'
        'Resultado: APROBADO'
        "Fecha de ejecucion: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss zzz')"
    )
    Set-Content -LiteralPath (Join-Path $evidenceRoot 'Resumen_Ejecucion_Selenium_IDE.txt') -Value $summary -Encoding utf8
} finally {
    if ($server) {
        Stop-Job -Job $server -ErrorAction SilentlyContinue
        Receive-Job -Job $server -ErrorAction SilentlyContinue | Set-Content -LiteralPath $serverOut -Encoding utf8
        Remove-Job -Job $server -Force -ErrorAction SilentlyContinue
    }
}
