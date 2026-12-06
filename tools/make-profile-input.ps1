param(
    [ValidateRange(1, 2000000)]
    [int]$Count = 1000000
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$folder = Join-Path $root 'artifacts'
New-Item -ItemType Directory -Force $folder | Out-Null
$path = Join-Path $folder 'profile-input.txt'
$examples = @(Get-Content -LiteralPath (Join-Path $root 'examples/works.txt') -Encoding UTF8)
$writer = [IO.StreamWriter]::new($path, $false, [Text.UTF8Encoding]::new($false))
try {
    for ($i = 0; $i -lt $Count; $i++) {
        $writer.WriteLine($examples[$i % $examples.Count])
    }
}
finally { $writer.Dispose() }
Write-Output $path
