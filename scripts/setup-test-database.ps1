[CmdletBinding()]
param(
    [string]$ServerInstance = '.\SQLEXPRESS',
    [string]$TestDatabase = 'RealEstateTests',
    [string]$Username,
    [string]$Password,
    [switch]$Recreate
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

if ($TestDatabase -notmatch '^[A-Za-z0-9_]+Tests$') {
    throw 'Guvenlik nedeniyle hedef veritabani adi Tests ile bitmeli ve yalnizca harf, rakam, alt cizgi icermelidir.'
}

if ([string]::IsNullOrWhiteSpace($Username) -xor [string]::IsNullOrWhiteSpace($Password)) {
    throw 'SQL kimlik dogrulamasi icin Username ve Password birlikte verilmelidir.'
}

$sqlcmd = Get-Command sqlcmd -ErrorAction Stop | Select-Object -ExpandProperty Source
$scriptRoot = Join-Path $PSScriptRoot 'test-db'
$baselineScript = Join-Path $PSScriptRoot '000_baseline_schema.sql'
$seedScript = Join-Path $scriptRoot 'seed.sql'
$authArguments = if ([string]::IsNullOrWhiteSpace($Username)) {
    [string[]]@('-E')
} else {
    [string[]]@('-U', $Username, '-P', $Password)
}
$authArguments = [string[]]@($authArguments)

$existingDatabase = & $sqlcmd -S $ServerInstance -d master @authArguments -C -h -1 -W -b -Q "SET NOCOUNT ON; SELECT CASE WHEN DB_ID(N'$TestDatabase') IS NULL THEN 0 ELSE 1 END;"
if ($LASTEXITCODE -ne 0) {
    throw 'SQL Server test veritabani kontrolu basarisiz oldu.'
}

if (($existingDatabase | Out-String).Trim() -eq '1') {
    if (-not $Recreate) {
        throw "$TestDatabase zaten var. Bilerek yeniden kurmak icin -Recreate kullanin."
    }

    Write-Host "$TestDatabase yeniden olusturuluyor..."
    & $sqlcmd -S $ServerInstance -d master @authArguments -C -b -Q "ALTER DATABASE [$TestDatabase] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$TestDatabase];"
    if ($LASTEXITCODE -ne 0) {
        throw 'Eski test veritabani kaldirilamadi.'
    }
}

Write-Host "$TestDatabase bagimsiz baseline semasindan olusturuluyor..."
& $sqlcmd -S $ServerInstance -d master @authArguments -C -b -i $baselineScript -v "DatabaseName=$TestDatabase"
if ($LASTEXITCODE -ne 0) {
    throw 'Test veritabani semasi olusturulamadi.'
}

Write-Host 'Minimum test verisi ekleniyor...'
& $sqlcmd -S $ServerInstance -d $TestDatabase @authArguments -C -b -i $seedScript -v "TestDatabase=$TestDatabase"
if ($LASTEXITCODE -ne 0) {
    throw 'Test verisi eklenemedi.'
}

Write-Host ''
Write-Host "$TestDatabase hazir. Test hesaplarinin ortak parolasi: Test123!"
Write-Host "Sonraki komut: .\scripts\run-database-tests.ps1 -ServerInstance '$ServerInstance' -TestDatabase '$TestDatabase'"
