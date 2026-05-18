@echo off
REM Add NuGet package references to Final_project.csproj
REM This script adds the required assembly references for MySql.Data

setlocal enabledelayedexpansion

set "projectPath=C:\Users\srkap\coding\csharp\Final_project\Final_project.csproj"

REM Create a backup
copy "%projectPath%" "%projectPath%.bak"

REM This script requires the project to be closed
echo Please ensure Visual Studio is COMPLETELY CLOSED before running this script.
echo.
pause

powershell -Command "
$file = '%projectPath%'
$xml = [xml](Get-Content $file)
$ns = @{msbuild='http://schemas.microsoft.com/developer/msbuild/2003'}

# Find the Reference ItemGroup
$refGroup = $xml.GetElementsByTagName('ItemGroup') | Where-Object { $_.Reference -ne $null } | Select-Object -First 1

if ($refGroup) {
	# Add MySql.Data reference if not exists
	if (-not ($refGroup.Reference | Where-Object { $_.Include -eq 'MySql.Data' })) {
		$ref = $xml.CreateElement('Reference', 'http://schemas.microsoft.com/developer/msbuild/2003')
		$ref.SetAttribute('Include', 'MySql.Data, Version=8.0.33.0, Culture=neutral, PublicKeyToken=c5687fc88969c44d, processorArchitecture=MSIL')

		$hint = $xml.CreateElement('HintPath', 'http://schemas.microsoft.com/developer/msbuild/2003')
		$hint.InnerText = 'packages\MySql.Data.8.0.33\lib\net452\MySql.Data.dll'
		$ref.AppendChild($hint)

		$priv = $xml.CreateElement('Private', 'http://schemas.microsoft.com/developer/msbuild/2003')
		$priv.InnerText = 'True'
		$ref.AppendChild($priv)

		$refGroup.AppendChild($ref)
	}
}

$xml.Save($file)
Write-Host 'Updated .csproj file'
"

echo.
echo Update complete! You can now open the project in Visual Studio again.
pause
