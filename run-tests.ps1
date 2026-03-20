param(
    [switch]$KeepRunning,
    [int]$TimeoutSeconds = 60
)

$ErrorActionPreference = 'Stop'

$apiUrl = 'https://localhost:7080'
$logFile = 'TEST_RESULTS.md'
$timelineFile = 'TEST_RESULTS_TIMELINE.md'
$startedAt = Get-Date
$runId = (Get-Date -Format 'yyyyMMddHHmmss')

$proc = $null
$results = New-Object System.Collections.Generic.List[object]

$startupOut = "api-startup-$runId.out.log"
$startupErr = "api-startup-$runId.err.log"
if (Test-Path $startupOut) { Remove-Item $startupOut -Force }
if (Test-Path $startupErr) { Remove-Item $startupErr -Force }

function Invoke-Test {
    param(
        [string]$Name,
        [string]$Method,
        [string]$Url,
        [string]$Body,
        [int]$Expected
    )

    $tmp = New-TemporaryFile
    if ($Body) {
        $bodyFile = New-TemporaryFile
        Set-Content -Path $bodyFile -Value $Body -Encoding UTF8
        $status = & curl.exe -k -s -o $tmp -w "%{http_code}" -X $Method -H "Content-Type: application/json" --data-binary "@$bodyFile" $Url
        Remove-Item $bodyFile -Force
    }
    else {
        $status = & curl.exe -k -s -o $tmp -w "%{http_code}" -X $Method $Url
    }

    $content = Get-Content $tmp -Raw
    Remove-Item $tmp -Force

    $obj = [PSCustomObject]@{
        Test = $Name
        Expected = $Expected
        Actual = [int]$status
        Result = if ([int]$status -eq $Expected) { 'PASS' } else { 'FAIL' }
        Body = $content
    }

    $results.Add($obj) | Out-Null
    Write-Host ("[{0}] {1} -> expected {2}, got {3}" -f $obj.Result, $obj.Test, $obj.Expected, $obj.Actual)

    return $obj
}

function Wait-ForApi {
    param(
        [string]$Url,
        [int]$TimeoutSeconds = 60
    )

    Write-Host "Esperando API en $Url ..."
    $sw = [System.Diagnostics.Stopwatch]::StartNew()

    while ($sw.Elapsed.TotalSeconds -lt $TimeoutSeconds) {
        $tmp = New-TemporaryFile
        $status = & curl.exe -k -s -o $tmp -w "%{http_code}" -X GET "$Url/api/entity/Sucursal"
        Remove-Item $tmp -Force

        if ([int]$status -ge 200 -and [int]$status -lt 500) {
            Write-Host "API lista (status $status)."
            return $true
        }

        Start-Sleep -Seconds 2
        Write-Host "... aún iniciando ($([int]$sw.Elapsed.TotalSeconds)s)"
    }

    Write-Host "Timeout esperando API."
    return $false
}

try {
    Write-Host 'Levantando API...'
    $proc = Start-Process dotnet -ArgumentList 'run --no-build --urls https://localhost:7080' -PassThru -RedirectStandardOutput $startupOut -RedirectStandardError $startupErr
    Write-Host "PID API: $($proc.Id)"

    $ready = Wait-ForApi -Url $apiUrl -TimeoutSeconds $TimeoutSeconds
    if (-not $ready) {
        throw "La API no respondió dentro del tiempo esperado. Revisa $startupOut y $startupErr"
    }

    Invoke-Test -Name 'GET Sucursal (smoke)' -Method 'GET' -Url "$apiUrl/api/entity/Sucursal" -Body $null -Expected 200 | Out-Null

    # Metadata endpoints
    Invoke-Test -Name 'GET Metadata all entities' -Method 'GET' -Url "$apiUrl/api/entity/metadata" -Body $null -Expected 200 | Out-Null
    Invoke-Test -Name 'GET Metadata Categoria' -Method 'GET' -Url "$apiUrl/api/entity/metadata/Categoria" -Body $null -Expected 200 | Out-Null
    Invoke-Test -Name 'GET Metadata Supervisor' -Method 'GET' -Url "$apiUrl/api/entity/metadata/Supervisor" -Body $null -Expected 200 | Out-Null
    Invoke-Test -Name 'GET Metadata entidad inexistente' -Method 'GET' -Url "$apiUrl/api/entity/metadata/NoExiste" -Body $null -Expected 404 | Out-Null

    # Metadata DTO schema endpoints
    Invoke-Test -Name 'GET Metadata DTOs all entities' -Method 'GET' -Url "$apiUrl/api/entity/metadata/dtos" -Body $null -Expected 200 | Out-Null
    Invoke-Test -Name 'GET Metadata DTOs Categoria' -Method 'GET' -Url "$apiUrl/api/entity/metadata/Categoria/dtos" -Body $null -Expected 200 | Out-Null
    Invoke-Test -Name 'GET Metadata DTOs Proveedor' -Method 'GET' -Url "$apiUrl/api/entity/metadata/Proveedor/dtos" -Body $null -Expected 200 | Out-Null
    Invoke-Test -Name 'GET Metadata DTOs entidad inexistente' -Method 'GET' -Url "$apiUrl/api/entity/metadata/NoExiste/dtos" -Body $null -Expected 404 | Out-Null

    $catCode = "CAT-TP-$runId"
    $catCreateBody = "{""descripcion"":""Categoria TP $runId"",""codigo"":""$catCode""}"
    $catCreate = Invoke-Test -Name 'POST Categoria válida' -Method 'POST' -Url "$apiUrl/api/entity/Categoria" -Body $catCreateBody -Expected 201
    $catId = $null
    try { $catId = (ConvertFrom-Json $catCreate.Body).id } catch {}

    Invoke-Test -Name 'GET Categoria all' -Method 'GET' -Url "$apiUrl/api/entity/Categoria" -Body $null -Expected 200 | Out-Null

    if ($catId) {
        $catGet = Invoke-Test -Name 'GET Categoria by id' -Method 'GET' -Url "$apiUrl/api/entity/Categoria/$catId" -Body $null -Expected 200
        $catRowVersion = $null
        try { $catRowVersion = (ConvertFrom-Json $catGet.Body).data.RowVersion } catch {}

        if (-not $catRowVersion) {
            $tmp = New-TemporaryFile
            $status = & curl.exe -k -s -o $tmp -w "%{http_code}" -X GET "$apiUrl/api/entity/Categoria/$catId?fields=RowVersion"
            if ([int]$status -eq 200) {
                try { $catRowVersion = (Get-Content $tmp -Raw | ConvertFrom-Json).data.RowVersion } catch {}
            }
            Remove-Item $tmp -Force
        }

        $catUpdateBody = "{""id"":$catId,""descripcion"":""Categoria TP Upd $runId"",""codigo"":""$catCode-UPD"""
        if ($catRowVersion) {
            $catUpdateBody += ",""rowVersion"":""$catRowVersion"""
        }
        $catUpdateBody += "}"

        Invoke-Test -Name 'PUT Categoria válida' -Method 'PUT' -Url "$apiUrl/api/entity/Categoria/$catId" -Body $catUpdateBody -Expected 200 | Out-Null

        # Concurrencia: reintentar con rowVersion antigua debe devolver 409
        if ($catRowVersion) {
            $catStaleUpdateBody = "{""id"":$catId,""descripcion"":""Categoria TP Concurrency $runId"",""codigo"":""$catCode-STALE"",""rowVersion"":""$catRowVersion""}"
            Invoke-Test -Name 'PUT Categoria conflicto concurrencia (rowVersion stale)' -Method 'PUT' -Url "$apiUrl/api/entity/Categoria/$catId" -Body $catStaleUpdateBody -Expected 409 | Out-Null
        }
    }

    $sucBody = "{""nombre"":""Sucursal TP $runId"",""ubicacion"":""Centro"",""activo"":true}"
    $sucCreate = Invoke-Test -Name 'POST sucursal lowercase + props lowercase' -Method 'POST' -Url "$apiUrl/api/entity/sucursal" -Body $sucBody -Expected 201
    $sucId = $null
    try { $sucId = (ConvertFrom-Json $sucCreate.Body).id } catch {}

    if ($sucId) {
        Invoke-Test -Name 'GET Sucursal by id' -Method 'GET' -Url "$apiUrl/api/entity/Sucursal/$sucId" -Body $null -Expected 200 | Out-Null
        $sucUpdateBody = "{""id"":$sucId,""nombre"":""Sucursal TP Upd $runId"",""ubicacion"":""Centro-2"",""activo"":true}"
        Invoke-Test -Name 'PUT Sucursal válida' -Method 'PUT' -Url "$apiUrl/api/entity/Sucursal/$sucId" -Body $sucUpdateBody -Expected 200 | Out-Null
    }

    # Supervisor (requiere Sucursal)
    $supId = $null
    if ($sucId) {
        $supBody = "{""nombre"":""Supervisor TP $runId"",""correo"":""supervisor.$runId@test.com"",""sucursalId"":$sucId}"
        $supCreate = Invoke-Test -Name 'POST Supervisor válido' -Method 'POST' -Url "$apiUrl/api/entity/Supervisor" -Body $supBody -Expected 201
        try { $supId = (ConvertFrom-Json $supCreate.Body).id } catch {}

        Invoke-Test -Name 'GET Supervisor all' -Method 'GET' -Url "$apiUrl/api/entity/Supervisor" -Body $null -Expected 200 | Out-Null

        if ($supId) {
            Invoke-Test -Name 'GET Supervisor by id' -Method 'GET' -Url "$apiUrl/api/entity/Supervisor/$supId" -Body $null -Expected 200 | Out-Null
            $supUpdateBody = "{""id"":$supId,""nombre"":""Supervisor TP Upd $runId"",""correo"":""supervisor.upd.$runId@test.com"",""sucursalId"":$sucId}"
            Invoke-Test -Name 'PUT Supervisor válido' -Method 'PUT' -Url "$apiUrl/api/entity/Supervisor/$supId" -Body $supUpdateBody -Expected 200 | Out-Null
        }

        Invoke-Test -Name 'POST Supervisor inválido correo' -Method 'POST' -Url "$apiUrl/api/entity/Supervisor" -Body '{"nombre":"X","correo":"correo-invalido","sucursalId":1}' -Expected 400 | Out-Null
    }

    # Proveedor
    $provId = $null
    $provBody = "{""nombre"":""Proveedor TP $runId"",""telefono"":""9999-9999"",""correo"":""proveedor.$runId@test.com""}"
    $provCreate = Invoke-Test -Name 'POST Proveedor válido' -Method 'POST' -Url "$apiUrl/api/entity/Proveedor" -Body $provBody -Expected 201
    try { $provId = (ConvertFrom-Json $provCreate.Body).id } catch {}

    Invoke-Test -Name 'GET Proveedor all' -Method 'GET' -Url "$apiUrl/api/entity/Proveedor" -Body $null -Expected 200 | Out-Null

    if ($provId) {
        Invoke-Test -Name 'GET Proveedor by id' -Method 'GET' -Url "$apiUrl/api/entity/Proveedor/$provId" -Body $null -Expected 200 | Out-Null
        $provUpdateBody = "{""id"":$provId,""nombre"":""Proveedor TP Upd $runId"",""telefono"":""8888-8888"",""correo"":""proveedor.upd.$runId@test.com""}"
        Invoke-Test -Name 'PUT Proveedor válido' -Method 'PUT' -Url "$apiUrl/api/entity/Proveedor/$provId" -Body $provUpdateBody -Expected 200 | Out-Null
    }

    Invoke-Test -Name 'POST Proveedor inválido correo' -Method 'POST' -Url "$apiUrl/api/entity/Proveedor" -Body '{"nombre":"Prov X","telefono":"1234","correo":"no-email"}' -Expected 400 | Out-Null

    $prodId = $null
    if ($catId) {
        $prodBody = "{""nombre"":""Producto TP $runId"",""categoriaId"":$catId,""precio"":12.5,""activo"":true}"
        $prodCreate = Invoke-Test -Name 'POST Producto válido' -Method 'POST' -Url "$apiUrl/api/entity/Producto" -Body $prodBody -Expected 201
        try { $prodId = (ConvertFrom-Json $prodCreate.Body).id } catch {}

        Invoke-Test -Name 'GET Producto all' -Method 'GET' -Url "$apiUrl/api/entity/Producto" -Body $null -Expected 200 | Out-Null

        if ($prodId) {
            Invoke-Test -Name 'GET Producto by id' -Method 'GET' -Url "$apiUrl/api/entity/Producto/$prodId" -Body $null -Expected 200 | Out-Null
            $prodUpdateBody = "{""id"":$prodId,""nombre"":""Producto TP Upd $runId"",""categoriaId"":$catId,""precio"":22.5,""activo"":true}"
            Invoke-Test -Name 'PUT Producto válido' -Method 'PUT' -Url "$apiUrl/api/entity/Producto/$prodId" -Body $prodUpdateBody -Expected 200 | Out-Null
            Invoke-Test -Name 'DELETE Producto' -Method 'DELETE' -Url "$apiUrl/api/entity/Producto/$prodId" -Body $null -Expected 204 | Out-Null
            Invoke-Test -Name 'GET Producto eliminado (NotFound)' -Method 'GET' -Url "$apiUrl/api/entity/Producto/$prodId" -Body $null -Expected 404 | Out-Null
        }
    }

    Invoke-Test -Name 'POST Producto inválido precio<=0' -Method 'POST' -Url "$apiUrl/api/entity/Producto" -Body '{"nombre":"X","categoriaId":1,"precio":0,"activo":true}' -Expected 400 | Out-Null
    Invoke-Test -Name 'GET entidad inválida' -Method 'GET' -Url "$apiUrl/api/entity/NoExiste" -Body $null -Expected 400 | Out-Null
    Invoke-Test -Name 'GET Categoria ID inexistente' -Method 'GET' -Url "$apiUrl/api/entity/Categoria/99999" -Body $null -Expected 404 | Out-Null
    Invoke-Test -Name 'GET Categoria paginado' -Method 'GET' -Url "$apiUrl/api/entity/Categoria?skip=0&take=1" -Body $null -Expected 200 | Out-Null

    if ($provId) {
        Invoke-Test -Name 'DELETE Proveedor' -Method 'DELETE' -Url "$apiUrl/api/entity/Proveedor/$provId" -Body $null -Expected 204 | Out-Null
        Invoke-Test -Name 'GET Proveedor eliminado (NotFound)' -Method 'GET' -Url "$apiUrl/api/entity/Proveedor/$provId" -Body $null -Expected 404 | Out-Null
    }

    if ($supId) {
        Invoke-Test -Name 'DELETE Supervisor' -Method 'DELETE' -Url "$apiUrl/api/entity/Supervisor/$supId" -Body $null -Expected 204 | Out-Null
        Invoke-Test -Name 'GET Supervisor eliminado (NotFound)' -Method 'GET' -Url "$apiUrl/api/entity/Supervisor/$supId" -Body $null -Expected 404 | Out-Null
    }

    if ($sucId) {
        Invoke-Test -Name 'DELETE Sucursal' -Method 'DELETE' -Url "$apiUrl/api/entity/Sucursal/$sucId" -Body $null -Expected 204 | Out-Null
        Invoke-Test -Name 'GET Sucursal eliminada (NotFound)' -Method 'GET' -Url "$apiUrl/api/entity/Sucursal/$sucId" -Body $null -Expected 404 | Out-Null
    }
}
finally {
    if ($proc -and !$proc.HasExited -and -not $KeepRunning) {
        Stop-Process -Id $proc.Id -Force
        Write-Host "API detenida (PID $($proc.Id))"
    }
    elseif ($proc -and !$proc.HasExited -and $KeepRunning) {
        Write-Host "API sigue levantada (PID $($proc.Id))."
    }
}

$endedAt = Get-Date
$fails = $results | Where-Object { $_.Result -eq 'FAIL' }
$passCount = $results.Count - $fails.Count

# Bitácora
$sb = New-Object System.Text.StringBuilder
[void]$sb.AppendLine("# TEST RESULTS")
[void]$sb.AppendLine("")
[void]$sb.AppendLine("- Inicio: $startedAt")
[void]$sb.AppendLine("- Fin: $endedAt")
[void]$sb.AppendLine("- RunId: $runId")
[void]$sb.AppendLine("- Total: $($results.Count)")
[void]$sb.AppendLine("- PASS: $passCount")
[void]$sb.AppendLine("- FAIL: $($fails.Count)")
[void]$sb.AppendLine("- Startup OUT: $startupOut")
[void]$sb.AppendLine("- Startup ERR: $startupErr")
[void]$sb.AppendLine("- KeepRunning: $KeepRunning")
[void]$sb.AppendLine("")
[void]$sb.AppendLine("## Resumen")
[void]$sb.AppendLine("")
[void]$sb.AppendLine("| Test | Expected | Actual | Result |")
[void]$sb.AppendLine("|---|---:|---:|---|")
foreach ($r in $results) {
    [void]$sb.AppendLine(("| {0} | {1} | {2} | {3} |" -f $r.Test, $r.Expected, $r.Actual, $r.Result))
}

if ($fails.Count -gt 0) {
    [void]$sb.AppendLine("")
    [void]$sb.AppendLine("## Fallos")
    [void]$sb.AppendLine("")
    foreach ($f in $fails) {
        [void]$sb.AppendLine(("### {0}" -f $f.Test))
        [void]$sb.AppendLine(("- Expected: {0}" -f $f.Expected))
        [void]$sb.AppendLine(("- Actual: {0}" -f $f.Actual))
        [void]$sb.AppendLine(("- Body: {0}" -f ($f.Body -replace "`r`n", " ")))
        [void]$sb.AppendLine("")
    }
}

Set-Content -Path $logFile -Value $sb.ToString() -Encoding UTF8

# Línea de tiempo de iteraciones
$timeline = New-Object System.Text.StringBuilder
if (-not (Test-Path $timelineFile)) {
    [void]$timeline.AppendLine('# TEST RESULTS TIMELINE')
    [void]$timeline.AppendLine('')
}

[void]$timeline.AppendLine("## Iteración $runId")
[void]$timeline.AppendLine("")
[void]$timeline.AppendLine("- Inicio: $startedAt")
[void]$timeline.AppendLine("- Fin: $endedAt")
[void]$timeline.AppendLine("- Total: $($results.Count)")
[void]$timeline.AppendLine("- PASS: $passCount")
[void]$timeline.AppendLine("- FAIL: $($fails.Count)")
[void]$timeline.AppendLine("- KeepRunning: $KeepRunning")

if ($fails.Count -gt 0) {
    [void]$timeline.AppendLine('')
    [void]$timeline.AppendLine('### Fallos detectados')
    foreach ($f in $fails) {
        [void]$timeline.AppendLine(("- {0}: expected {1}, actual {2}" -f $f.Test, $f.Expected, $f.Actual))
    }
} else {
    [void]$timeline.AppendLine('')
    [void]$timeline.AppendLine('### Resultado')
    [void]$timeline.AppendLine('- Sin fallos en esta iteración.')
}

[void]$timeline.AppendLine('')
Add-Content -Path $timelineFile -Value $timeline.ToString() -Encoding UTF8

Write-Host ""
Write-Host "Resultados guardados en $logFile"
Write-Host "Línea de tiempo actualizada en $timelineFile"
Write-Host "TOTAL: $($results.Count) | PASS: $passCount | FAIL: $($fails.Count)"
if ($fails.Count -gt 0) { exit 1 } else { exit 0 }
