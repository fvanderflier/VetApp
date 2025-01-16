param (
    [string]$Command, # m - migration; r - remove last migration
    [string]$ModuleName,
    [string]$MigrationName
)

# Get the script's directory as the root folder
$ScriptDirectory = Split-Path -Path $MyInvocation.MyCommand.Definition -Parent
$ModulesRoot = Join-Path -Path $ScriptDirectory -ChildPath "..\src\Modules"
$StartupProjectFile = "VetApp.Api\VetApp.Api.csproj"
$MigrationAction = if ($Command -eq "r") { "Removing"} else { "Creating" }

# Verify parameters
if (-not $Command -or -not $ModuleName -or -not $MigrationName) {
    Write-Host "Usage: ./ModuMigration.ps1 <Command> <ModuleName> <MigrationName>" -ForegroundColor Yellow
    exit 1
}

# Path to the module's Infrastructure project
$InfrastructurePath = Join-Path -Path $ModulesRoot -ChildPath "$ModuleName\src\$ModuleName.Infrastructure"

# Verify the Infrastructure path exists
if (-not (Test-Path $InfrastructurePath)) {
    Write-Host "Error: Module '$ModuleName' does not exist or lacks an Infrastructure project." -ForegroundColor Red
    exit 1
}

# Path to the Data folder
$DataFolderPath = Join-Path -Path $InfrastructurePath -ChildPath "Data"

# Verify the Data folder exists
if (-not (Test-Path $DataFolderPath)) {
    Write-Host "Error: Data folder not found in the Infrastructure project for module '$ModuleName'." -ForegroundColor Red
    exit 1
}

# Look for DbContext in the Data folder
$DbContextFile = Get-ChildItem -Path $DataFolderPath -Filter "*.cs" -Recurse |
        Select-String -Pattern "DbContext" |
        Select-Object -First 1 -ExpandProperty Path

if (-not $DbContextFile) {
    Write-Host "Error: No DbContext found in the Data folder of module '$ModuleName'." -ForegroundColor Red
    exit 1
}

# Extract the DbContext class name
$DbContextClass = Get-Content -Path $DbContextFile |
        Select-String -Pattern "class\s+(\w+DbContext)" |
        ForEach-Object { $_.Matches.Groups[1].Value } |
        Select-Object -First 1

if (-not $DbContextClass) {
    Write-Host "Error: Could not determine DbContext class name in '$DbContextFile'." -ForegroundColor Red
    exit 1
}

$StartupProjectFile = "..\..\..\..\" + $StartupProjectFile

Write-Host "Script Computed Params"
Write-Host "..."
Write-Host "Migration Name:" $MigrationName -ForegroundColor Yellow
Write-Host "Data Folder Path:" $DataFolderPath
Write-Host "DbContext File:" $DbContextFile
Write-Host "Startup Project File:" $StartupProjectFile
Write-Host "Infrastructure Project Path:" $InfrastructurePath

# Run the migration command
Write-Host "$MigrationAction migration '$MigrationName' for module '$ModuleName' using DbContext '$DbContextClass'..." -ForegroundColor Cyan
Push-Location -Path $InfrastructurePath

try {
    switch ($Command)
    {
        "r" {
            Push-Location ".\Data\Migrations"
#            dotnet ef migrations remove --context $DbContextClass --startup-project "..\..\..\..\..\"$StartupProjectFile --project $InfrastructurePath
            Pop-Location
        }
        "m" {
            dotnet ef migrations add $MigrationName --context $DbContextClass --startup-project $StartupProjectFile --project $InfrastructurePath  -o $DataFolderPath"/Migrations"
        }
    }
    
    # Check exit code
    if ($LASTEXITCODE -ne 0) {
        throw "The dotnet ef command failed with exit code $LASTEXITCODE."
    }
    
    Write-Host "$MigrationAction of Migration '$MigrationName' finished successfully for module '$ModuleName'." -ForegroundColor Green
} catch {
    Write-Host "Error: $MigrationAction of migration failed. Ensure EF tools are installed and the DbContext is correctly configured." -ForegroundColor Red
    Pop-Location
} finally {
    Pop-Location
}
