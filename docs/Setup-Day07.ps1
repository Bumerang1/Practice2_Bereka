$ErrorActionPreference = 'Stop'
Set-Location (Join-Path $PSScriptRoot '..')
$project = '.\MovieCatalog\MovieCatalog.csproj'
function Run-Dotnet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed: $args" }
}
Run-Dotnet tool restore
$existing = @(Get-ChildItem '.\MovieCatalog\Migrations' -Filter '*_AddRowVersion.cs')
if ($existing.Count -eq 0) {
    Run-Dotnet ef migrations add AddRowVersion --project $project
    $f = Get-ChildItem '.\MovieCatalog\Migrations' -Filter '*_AddRowVersion.cs'
    # Preserve generated designer/snapshot; only schema change is needed, not seed updates.
    $source = @'
using Microsoft.EntityFrameworkCore.Migrations;
namespace MovieCatalog.Migrations;
public partial class AddRowVersion : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<byte[]>(name: "RowVersion", table: "Movies", type: "rowversion", rowVersion: true, nullable: true);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "RowVersion", table: "Movies");
    }
}
'@
    Set-Content -LiteralPath $f.FullName -Value $source -Encoding UTF8
}
Run-Dotnet ef database update --project $project
Run-Dotnet ef migrations list --project $project
Run-Dotnet ef migrations script --project $project --output '.\docs\migrations.sql'
Write-Host 'DAY 7: AddRowVersion completed.' -ForegroundColor Green
