# Install NuGet Packages Script for Final_project
# Run this in PowerShell with admin privileges

Write-Host "Installing NuGet packages for Final_project..." -ForegroundColor Green

# Navigate to project directory
cd "C:\Users\srkap\coding\csharp\Final_project\"

# Check if nuget.exe exists, if not download it
if (-not (Test-Path ".\nuget.exe")) {
	Write-Host "Downloading NuGet CLI..." -ForegroundColor Yellow
	$nugetUrl = "https://dist.nuget.org/win-x86-commandline/latest/nuget.exe"
	Invoke-WebRequest -Uri $nugetUrl -OutFile "nuget.exe"
}

Write-Host "Installing EntityFramework..." -ForegroundColor Cyan
.\nuget.exe install EntityFramework -Version 6.4.4 -OutputDirectory packages

Write-Host "Installing MySql.Data..." -ForegroundColor Cyan
.\nuget.exe install MySql.Data -Version 8.0.33 -OutputDirectory packages

Write-Host "Installing MySql.Data.EntityFramework..." -ForegroundColor Cyan
.\nuget.exe install MySql.Data.EntityFramework -Version 8.0.33 -OutputDirectory packages

Write-Host "Installing Newtonsoft.Json..." -ForegroundColor Cyan
.\nuget.exe install Newtonsoft.Json -Version 13.0.3 -OutputDirectory packages

Write-Host "NuGet packages installation completed!" -ForegroundColor Green
Write-Host "Rebuild the solution in Visual Studio now." -ForegroundColor Yellow
