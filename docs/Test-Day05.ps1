$ErrorActionPreference = "Stop"
$base = "https://localhost:7050"
$create = "$base/Movies/Create"
$year = (Get-Date).Year
$name = "Перевірка " + (Get-Date -Format "yyyyMMddHHmmss")
$valid = @{
    "Input.Title" = $name
    "Input.GenreName" = "Фантастика"
    "Input.Year" = "$year"
    "Input.Duration" = "120"
    "Input.Director" = "Олександр Коваль"
    "Input.Rating" = "8"
    "Input.PremiereDate" = ""
}
$tests = @(
    @{ Name = "Empty title"; Change = @{"Input.Title" = ""}; Expected = "Введіть назву фільму." },
    @{ Name = "Title 201 chars"; Change = @{"Input.Title" = ("А" * 201)}; Expected = "Назва має містити від 1 до 200 символів." },
    @{ Name = "Year 1894"; Change = @{"Input.Year" = "1894"}; Expected = "Рік має бути не раніше 1895." },
    @{ Name = "Future year"; Change = @{"Input.Year" = "$($year + 1)"}; Expected = "Рік випуску не може бути в майбутньому." },
    @{ Name = "Duration 0"; Change = @{"Input.Duration" = "0"}; Expected = "Тривалість має бути від 1 до 600 хв." },
    @{ Name = "Rating 11"; Change = @{"Input.Rating" = "11"}; Expected = "Рейтинг має бути від 0 до 10." },
    @{ Name = "Duplicate Title + Year"; Change = @{"Input.Title" = "Останній сеанс"; "Input.Year" = "2021"}; Expected = "Фільм із такою назвою та роком уже існує." },
    @{ Name = "Future premiere"; Change = @{"Input.PremiereDate" = (Get-Date).AddDays(1).ToString("yyyy-MM-dd")}; Expected = "Дата прем'єри не може бути в майбутньому." },
    @{ Name = "Valid record"; Change = @{}; Expected = "Фільм додано успішно." }
)
$passed = 0
foreach ($test in $tests) {
    try {
        $form = Invoke-WebRequest -UseBasicParsing -Uri $create -SessionVariable session
        $match = [regex]::Match($form.Content, '<input\b(?=[^>]*\bname="__RequestVerificationToken")(?=[^>]*\bvalue="([^"]+)")[^>]*>', 'IgnoreCase')
        if (-not $match.Success) { throw "Antiforgery field not found" }
        $body = $valid.Clone()
        foreach ($key in $test.Change.Keys) { $body[$key] = $test.Change[$key] }
        $body["__RequestVerificationToken"] = [System.Net.WebUtility]::HtmlDecode($match.Groups[1].Value)
        $encoded = ($body.GetEnumerator() | ForEach-Object { [uri]::EscapeDataString([string]$_.Key) + "=" + [uri]::EscapeDataString([string]$_.Value) }) -join "&"
        $reply = Invoke-WebRequest -UseBasicParsing -Uri $create -Method Post -Body $encoded -ContentType "application/x-www-form-urlencoded; charset=utf-8" -WebSession $session
        $html = [System.Net.WebUtility]::HtmlDecode($reply.Content)
        if ($html.Contains($test.Expected)) {
            Write-Host ("PASS | " + $test.Name) -ForegroundColor Green
            $passed++
        } else {
            Write-Host ("FAIL | " + $test.Name + " | HTTP " + $reply.StatusCode) -ForegroundColor Red
        }
    } catch {
        Write-Host ("FAIL | " + $test.Name + " | " + $_.Exception.Message) -ForegroundColor Red
    }
}
Write-Host "Result: $passed / $($tests.Count) passed."
Write-Host "The valid test adds one temporary movie to the in-memory catalog."
