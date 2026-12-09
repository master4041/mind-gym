$ErrorActionPreference = 'Stop'
$sourceDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$compiler = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$gac = 'C:\Windows\Microsoft.NET\assembly'

function Find-GacAssembly([string]$name, [string]$group) {
    $path = Join-Path (Join-Path $gac $group) $name
    $file = Get-ChildItem -LiteralPath $path -Recurse -Filter ($name + '.dll') | Select-Object -First 1
    if (-not $file) { throw "Missing WPF assembly: $name" }
    return $file.FullName
}

$referencePaths = @(
    (Find-GacAssembly 'PresentationFramework' 'GAC_MSIL'),
    (Find-GacAssembly 'PresentationCore' 'GAC_64'),
    (Find-GacAssembly 'WindowsBase' 'GAC_MSIL'),
    (Find-GacAssembly 'System.Xaml' 'GAC_MSIL'),
    'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Net.Http.dll',
    'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Web.Extensions.dll'
)
$references = '/reference:' + ($referencePaths -join ',')

Push-Location $sourceDir
try {
    $outputName = if ($env:MINDGYM_OUTPUT) { $env:MINDGYM_OUTPUT } else { 'MindGym.exe' }
    & $compiler /nologo /codepage:65001 /target:winexe ("/out:" + $outputName) $references MindGym.cs
    if ($LASTEXITCODE -ne 0) { throw 'C# compilation failed.' }
} finally {
    Pop-Location
}
