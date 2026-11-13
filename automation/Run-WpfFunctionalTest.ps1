param(
    [Parameter(Mandatory = $true)]
    [string]$AppPath,

    [Parameter(Mandatory = $true)]
    [string]$EvidenceDirectory
)

$ErrorActionPreference = 'Stop'

Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Drawing

New-Item -ItemType Directory -Force -Path $EvidenceDirectory | Out-Null

function Find-ByAutomationId {
    param(
        [System.Windows.Automation.AutomationElement]$Root,
        [string]$AutomationId
    )

    $condition = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::AutomationIdProperty,
        $AutomationId)

    $element = $Root.FindFirst(
        [System.Windows.Automation.TreeScope]::Descendants,
        $condition)

    if ($null -eq $element) {
        throw "No se encontró el control con AutomationId '$AutomationId'."
    }

    return $element
}

function Set-TextValue {
    param(
        [System.Windows.Automation.AutomationElement]$Root,
        [string]$AutomationId,
        [string]$Value
    )

    $element = Find-ByAutomationId -Root $Root -AutomationId $AutomationId
    $pattern = $element.GetCurrentPattern(
        [System.Windows.Automation.ValuePattern]::Pattern)
    $pattern.SetValue($Value)
}

function Get-ControlName {
    param(
        [System.Windows.Automation.AutomationElement]$Root,
        [string]$AutomationId
    )

    return (Find-ByAutomationId -Root $Root -AutomationId $AutomationId).Current.Name
}

function Save-WindowScreenshot {
    param(
        [System.Windows.Automation.AutomationElement]$Window,
        [string]$Path
    )

    $bounds = $Window.Current.BoundingRectangle
    $width = [Math]::Max(1, [int][Math]::Ceiling($bounds.Width))
    $height = [Math]::Max(1, [int][Math]::Ceiling($bounds.Height))
    $bitmap = New-Object System.Drawing.Bitmap($width, $height)
    $graphics = [System.Drawing.Graphics]::FromImage($bitmap)

    try {
        $graphics.CopyFromScreen(
            [int]$bounds.X,
            [int]$bounds.Y,
            0,
            0,
            $bitmap.Size)
        $bitmap.Save($Path, [System.Drawing.Imaging.ImageFormat]::Png)
    }
    finally {
        $graphics.Dispose()
        $bitmap.Dispose()
    }
}

$startedAt = Get-Date
$process = Start-Process -FilePath $AppPath -PassThru

try {
    $deadline = (Get-Date).AddSeconds(20)
    do {
        Start-Sleep -Milliseconds 250
        $process.Refresh()
    } while ($process.MainWindowHandle -eq 0 -and (Get-Date) -lt $deadline)

    if ($process.MainWindowHandle -eq 0) {
        throw 'La ventana principal no estuvo disponible dentro del tiempo esperado.'
    }

    $window = [System.Windows.Automation.AutomationElement]::FromHandle(
        $process.MainWindowHandle)

    Set-TextValue $window 'WorkerCodeTextBox' 'G7002'
    Set-TextValue $window 'WorkDateTextBox' '2026-10-21'
    Set-TextValue $window 'ScheduleStartTextBox' '08:00'
    Set-TextValue $window 'ScheduleEndTextBox' '17:00'
    Set-TextValue $window 'ToleranceTextBox' '10'
    Set-TextValue $window 'EntryTextBox' '08:12'
    Set-TextValue $window 'ExitTextBox' '17:00'

    $button = Find-ByAutomationId $window 'ProcessButton'
    $invoke = $button.GetCurrentPattern(
        [System.Windows.Automation.InvokePattern]::Pattern)
    $invoke.Invoke()

    $resultDeadline = (Get-Date).AddSeconds(10)
    do {
        Start-Sleep -Milliseconds 200
        $observedStatus = Get-ControlName $window 'ResultStatusText'
    } while ($observedStatus -eq 'Pendiente' -and (Get-Date) -lt $resultDeadline)

    $observedLate = Get-ControlName $window 'LateMinutesText'
    $observedDetail = Get-ControlName $window 'ResultDetailsText'
    $passed = $observedStatus -eq 'Tardanza' -and
              $observedLate -eq 'Minutos de tardanza: 2'

    $screenshotPath = Join-Path $EvidenceDirectory 'CP-CA-010_WPF_Tardanza.png'
    Save-WindowScreenshot -Window $window -Path $screenshotPath

    $result = [ordered]@{
        id = 'CP-CA-010'
        version = 'v3.0.1'
        tool = 'Windows UI Automation'
        started_at = $startedAt.ToString('o')
        finished_at = (Get-Date).ToString('o')
        environment = [Environment]::OSVersion.VersionString
        data = [ordered]@{
            worker = 'G7002'
            date = '2026-10-21'
            schedule = '08:00-17:00'
            tolerance_minutes = 10
            entry = '08:12'
            exit = '17:00'
        }
        expected = [ordered]@{
            status = 'Tardanza'
            late_minutes = 2
        }
        observed = [ordered]@{
            status = $observedStatus
            late_text = $observedLate
            detail = $observedDetail
        }
        result = if ($passed) { 'Passed' } else { 'Failed' }
        evidence = $screenshotPath
    }

    $jsonPath = Join-Path $EvidenceDirectory 'CP-CA-010_resultado.json'
    $result | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $jsonPath -Encoding UTF8
    $result | Format-List | Out-String |
        Set-Content -LiteralPath (Join-Path $EvidenceDirectory 'CP-CA-010_resultado.txt') -Encoding UTF8

    if (-not $passed) {
        throw "La prueba funcional falló: estado='$observedStatus'; tardanza='$observedLate'."
    }

    Write-Output "PASSED CP-CA-010"
    Write-Output "status=$observedStatus"
    Write-Output "late=$observedLate"
    Write-Output "evidence=$screenshotPath"
}
finally {
    if (-not $process.HasExited) {
        $process.CloseMainWindow() | Out-Null
        if (-not $process.WaitForExit(3000)) {
            $process.Kill()
        }
    }
}
