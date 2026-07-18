param([string]$MigrationName)
$providers = @("Postgres", "Sqlite", "SqlServer")

foreach ($p in $providers) {
    if ($MigrationName) {
        dotnet ef migrations add $MigrationName --project "ExpenseTracker.API.Migrations.$p" --startup-project ExpenseTracker.API -- --provider $p
        if ($LASTEXITCODE -ne 0) { exit 1 }
    }
    dotnet ef database update --project "ExpenseTracker.API.Migrations.$p" --startup-project ExpenseTracker.API -- --provider $p
}