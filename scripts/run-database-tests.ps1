[CmdletBinding()]
param(
    [string]$ServerInstance = '.\SQLEXPRESS',
    [string]$TestDatabase = 'RealEstateTests',
    [string]$Username,
    [string]$Password
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

if ($TestDatabase -notmatch '^[A-Za-z0-9_]+Tests$') {
    throw 'Veri yazan testler yalnizca Tests ile biten bir veritabaninda calistirilabilir.'
}

if ([string]::IsNullOrWhiteSpace($Username) -xor [string]::IsNullOrWhiteSpace($Password)) {
    throw 'SQL kimlik dogrulamasi icin Username ve Password birlikte verilmelidir.'
}

$authentication = if ([string]::IsNullOrWhiteSpace($Username)) {
    'Trusted_Connection=True'
} else {
    "User Id=$Username;Password=$Password"
}
$env:REAL_ESTATE_TEST_CONNECTION_STRING = "Server=$ServerInstance;Database=$TestDatabase;$authentication;Encrypt=False;TrustServerCertificate=True;MultipleActiveResultSets=True"

dotnet test "$PSScriptRoot\..\RealEstate_Dapper_Api.Tests\RealEstate_Dapper_Api.Tests.csproj" `
    --filter 'FullyQualifiedName~Database' `
    --logger 'console;verbosity=minimal'

if ($LASTEXITCODE -ne 0) {
    throw 'Veritabani entegrasyon testleri basarisiz oldu.'
}
