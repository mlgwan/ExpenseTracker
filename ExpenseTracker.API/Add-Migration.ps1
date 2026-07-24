param([string]$MigrationName)
$providers = @("Postgres", "Sqlite", "SqlServer")

# Phase 1: generate migrations for all providers
if ($MigrationName) {
    foreach ($p in $providers) {
        dotnet ef migrations add $MigrationName --project "ExpenseTracker.API.Migrations.$p" --startup-project ExpenseTracker.API -- --provider $p
        if ($LASTEXITCODE -ne 0) { exit 1 }
    }

    # Review gate
    Write-Host ""
    Write-Host "Generated '$MigrationName' for: $($providers -join ', ')" -ForegroundColor Cyan
    Write-Host "Review the migration files now (ExpenseTracker.API.Migrations.<Provider>\Migrations\)."
    $answer = Read-Host "Apply to all databases? [y = apply / n = keep files but don't apply / r = remove migrations again]"

    if ($answer -eq "r") {
        foreach ($p in $providers) {
            dotnet ef migrations remove --project "ExpenseTracker.API.Migrations.$p" --startup-project ExpenseTracker.API -- --provider $p
        }
        Write-Host "Migrations removed." -ForegroundColor Yellow
        exit 0
    }
    if ($answer -ne "y") {
        Write-Host "Not applied. Run the script without a name later to apply." -ForegroundColor Yellow
        exit 0
    }
}

# Phase 2: apply to all databases
foreach ($p in $providers) {
    dotnet ef database update --project "ExpenseTracker.API.Migrations.$p" --startup-project ExpenseTracker.API -- --provider $p
    if ($LASTEXITCODE -ne 0) { exit 1 }
}