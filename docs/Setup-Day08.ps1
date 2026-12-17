$ErrorActionPreference = 'Stop'
Set-Location (Split-Path -Parent $PSScriptRoot)
dotnet build .\MovieCatalog\MovieCatalog.csproj
if ($LASTEXITCODE -ne 0) { throw "Build failed." }
Add-Type -AssemblyName System.Data
$config = Get-Content .\MovieCatalog\appsettings.json -Raw -Encoding UTF8 | ConvertFrom-Json
$conn = [System.Data.SqlClient.SqlConnection]::new([string]$config.ConnectionStrings.Catalog)
$rows = @(
    @{ Title = 'Нічний експрес'; Genre = 'Детектив'; Year = 2023; Duration = 118; Director = 'Марія Гнатюк'; Rating = 8.3 },
    @{ Title = 'Сонячний берег'; Genre = 'Пригоди'; Year = 2022; Duration = 97; Director = 'Ірина Савчук'; Rating = 7.8 },
    @{ Title = 'Зоряний шлях'; Genre = 'Фантастика'; Year = 2025; Duration = 128; Director = 'Максим Левченко'; Rating = 8.6 },
    @{ Title = 'Листи додому'; Genre = 'Драма'; Year = 2024; Duration = 105; Director = 'Олена Коваль'; Rating = 8.1 },
    @{ Title = 'Веселий вихідний'; Genre = 'Комедія'; Year = 2021; Duration = 92; Director = 'Андрій Бондар'; Rating = 7.5 }
)
try {
    $conn.Open()
    foreach ($row in $rows) {
        $cmd = $conn.CreateCommand()
        $cmd.CommandText = @'
INSERT INTO Movies (Title, GenreId, [Year], Duration, Director, Rating)
SELECT @title, g.Id, @year, @duration, @director, @rating
FROM Genres g
WHERE g.Name = @genre
  AND NOT EXISTS (SELECT 1 FROM Movies WHERE Title=@title AND [Year]=@year);
'@
        [void]$cmd.Parameters.AddWithValue('@title', [string]$row.Title)
        [void]$cmd.Parameters.AddWithValue('@genre', [string]$row.Genre)
        [void]$cmd.Parameters.AddWithValue('@year', [int]$row.Year)
        [void]$cmd.Parameters.AddWithValue('@duration', [int]$row.Duration)
        [void]$cmd.Parameters.AddWithValue('@director', [string]$row.Director)
        [void]$cmd.Parameters.AddWithValue('@rating', [decimal]$row.Rating)
        $n = $cmd.ExecuteNonQuery()
        Write-Host "$($row.Title): inserted $n"
        $cmd.Dispose()
    }
    $cmd = $conn.CreateCommand()
    $cmd.CommandText = 'SELECT COUNT(*) FROM Movies'
    $count = $cmd.ExecuteScalar()
    Write-Host "Movies in database: $count" -ForegroundColor Green
    $cmd.CommandText = 'SELECT MigrationId FROM __EFMigrationsHistory ORDER BY MigrationId'
    $reader = $cmd.ExecuteReader()
    while ($reader.Read()) { Write-Host ($reader.GetString(0)) }
    $reader.Close()
    $cmd.Dispose()
}
finally { $conn.Dispose() }
Write-Host "DAY 8: build and demo data completed." -ForegroundColor Green
