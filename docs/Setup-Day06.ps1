$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$project = '.\MovieCatalog\MovieCatalog.csproj'
function Run-Dotnet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed: $args" }
}
Run-Dotnet tool restore
Run-Dotnet restore $project
$migrations = '.\MovieCatalog\Migrations'
if (-not (Get-ChildItem $migrations -Filter '*_InitialCreate.cs' -ErrorAction SilentlyContinue)) {
    Run-Dotnet ef migrations add InitialCreate --project $project
}
Run-Dotnet ef database update InitialCreate --project $project
$modelFile = Resolve-Path '.\MovieCatalog\Models\Movie.cs'
$contextFile = Resolve-Path '.\MovieCatalog\Data\AppDbContext.cs'
$encoding = New-Object System.Text.UTF8Encoding($false)
$model = [IO.File]::ReadAllText($modelFile)
if (-not $model.Contains('public DateTime? CreatedAt')) {
    $model = $model.Replace('public int Id { get; set; }', "public int Id { get; set; }`r`n    public DateTime? CreatedAt { get; set; }")
    [IO.File]::WriteAllText($modelFile, $model, $encoding)
}
$context = [IO.File]::ReadAllText($contextFile)
if ($context.Contains('// SECOND_MIGRATION')) {
    $context = $context.Replace('// SECOND_MIGRATION', 'b.Entity<Movie>().Property(m => m.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");')
    [IO.File]::WriteAllText($contextFile, $context, $encoding)
}
if (-not (Get-ChildItem $migrations -Filter '*_AddCreatedAt.cs' -ErrorAction SilentlyContinue)) {
    Run-Dotnet ef migrations add AddCreatedAt --project $project
}
Run-Dotnet ef database update --project $project
Write-Host 'Rollback to InitialCreate' -ForegroundColor Cyan
Run-Dotnet ef database update InitialCreate --project $project
Write-Host 'Reapply AddCreatedAt' -ForegroundColor Cyan
Run-Dotnet ef database update --project $project
Run-Dotnet ef migrations script --project $project --output '.\docs\migrations.sql'
Run-Dotnet ef migrations list --project $project
Write-Host 'DAY 6: migrations and SQL script completed.' -ForegroundColor Green
