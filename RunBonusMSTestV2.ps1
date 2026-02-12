# PowerShell script to run MSTest V2 tests for Bonus class
Write-Host "Running MSTest V2 Tests for ConsoleRefactorWithBonus.Tests.MSTest..." -ForegroundColor Green

# Build the solution first
Write-Host "Building solution..." -ForegroundColor Yellow
dotnet build ConsoleRefactorWithBonus.Tests.MSTest\ConsoleRefactorWithBonus.Tests.MSTest.csproj --configuration Debug

if ($LASTEXITCODE -eq 0) {
    Write-Host "Build successful. Running tests..." -ForegroundColor Green
    
    # Run MSTest using VSTest.Console
    $vsTestPath = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2019\Professional\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"
    
    if (-not (Test-Path $vsTestPath)) {
        $vsTestPath = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\2022\Professional\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"
    }
    
    if (-not (Test-Path $vsTestPath)) {
        Write-Host "VSTest.Console.exe not found. Using dotnet test instead..." -ForegroundColor Yellow
        dotnet test ConsoleRefactorWithBonus.Tests.MSTest\ConsoleRefactorWithBonus.Tests.MSTest.csproj --configuration Debug --logger "console;verbosity=detailed"
    } else {
        & "$vsTestPath" "ConsoleRefactorWithBonus.Tests.MSTest\bin\Debug\ConsoleRefactorWithBonus.Tests.MSTest.dll" /logger:console
    }
} else {
    Write-Host "Build failed. Please check the build errors above." -ForegroundColor Red
}

Write-Host "Test execution completed." -ForegroundColor Green