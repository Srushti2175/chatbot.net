# PowerShell script to manually add package references to .csproj
# This is a workaround since NuGet Package Manager may not be installing properly

$projectPath = "C:\Users\srkap\coding\csharp\Final_project\Final_project.csproj"

Write-Host "Backing up project file..." -ForegroundColor Yellow
Copy-Item $projectPath "$projectPath.bak" -Force

Write-Host "Reading project file..." -ForegroundColor Yellow
[xml]$proj = Get-Content $projectPath

# Define namespace
$ns = New-Object System.Xml.XmlNamespaceManager $proj.NameTable
$ns.AddNamespace("msbuild", "http://schemas.microsoft.com/developer/msbuild/2003")

# Find the first ItemGroup with System references
$systemRef = $proj.SelectSingleNode('//msbuild:ItemGroup[msbuild:Reference[@Include="System"]]', $ns)

if ($systemRef) {
	Write-Host "Found reference group, adding MySql.Data references..." -ForegroundColor Cyan

	# Create MySql.Data reference
	$mysqlRef = $proj.CreateElement("Reference", "http://schemas.microsoft.com/developer/msbuild/2003")
	$mysqlRef.SetAttribute("Include", "MySql.Data, Version=8.0.33.0, Culture=neutral, PublicKeyToken=c5687fc88969c44d, processorArchitecture=MSIL")

	$hintPath = $proj.CreateElement("HintPath", "http://schemas.microsoft.com/developer/msbuild/2003")
	$hintPath.InnerText = "packages\MySql.Data.8.0.33\lib\net452\MySql.Data.dll"
	$mysqlRef.AppendChild($hintPath)

	$private = $proj.CreateElement("Private", "http://schemas.microsoft.com/developer/msbuild/2003")
	$private.InnerText = "True"
	$mysqlRef.AppendChild($private)

	$systemRef.AppendChild($mysqlRef)

	# Create EntityFramework reference
	$efRef = $proj.CreateElement("Reference", "http://schemas.microsoft.com/developer/msbuild/2003")
	$efRef.SetAttribute("Include", "EntityFramework, Version=6.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089, processorArchitecture=MSIL")

	$efHint = $proj.CreateElement("HintPath", "http://schemas.microsoft.com/developer/msbuild/2003")
	$efHint.InnerText = "packages\EntityFramework.6.4.4\lib\net45\EntityFramework.dll"
	$efRef.AppendChild($efHint)

	$efPrivate = $proj.CreateElement("Private", "http://schemas.microsoft.com/developer/msbuild/2003")
	$efPrivate.InnerText = "True"
	$efRef.AppendChild($efPrivate)

	$systemRef.AppendChild($efRef)

	Write-Host "Saving project file..." -ForegroundColor Yellow
	$proj.Save($projectPath)

	Write-Host "Done! Rebuild the project now." -ForegroundColor Green
} else {
	Write-Host "Could not find reference group in project file" -ForegroundColor Red
}
