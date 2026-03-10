# Запуск API та Web одночасно
# API: http://localhost:5296
# Web: http://localhost:5119

$apiJob = Start-Job -ScriptBlock {
    Set-Location $using:PWD
    dotnet run --project Articles.Api --no-build
}

$webJob = Start-Job -ScriptBlock {
    Set-Location $using:PWD
    dotnet run --project Articles.Web --no-build
}

Write-Host "Запущено Articles.Api (порт 5296) та Articles.Web (порт 5119)"
Write-Host "Відкрийте http://localhost:5119 у браузері"
Write-Host "Натисніть Ctrl+C для зупинки"
try {
    Wait-Job $apiJob, $webJob
} finally {
    Stop-Job $apiJob, $webJob -ErrorAction SilentlyContinue
    Remove-Job $apiJob, $webJob -ErrorAction SilentlyContinue
}
