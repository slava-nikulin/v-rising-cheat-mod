param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Debug",

    [Parameter(ValueFromRemainingArguments)]
    [string[]]$DotnetArguments
)

$ErrorActionPreference = "Stop"

$envFile = Join-Path $PSScriptRoot ".env"
$projectFile = Join-Path $PSScriptRoot "src\SlavaTweaks\SlavaTweaks.csproj"

if (Test-Path -LiteralPath $envFile) {
    foreach ($line in Get-Content -LiteralPath $envFile) {
        $line = $line.Trim()

        if ($line.Length -eq 0 -or $line.StartsWith("#")) {
            continue
        }

        $separator = $line.IndexOf("=")
        if ($separator -lt 1) {
            throw "Invalid .env entry: '$line'. Expected NAME=VALUE."
        }

        $name = $line.Substring(0, $separator).Trim()
        $value = $line.Substring($separator + 1).Trim()

        if ($value.Length -ge 2 -and
            (($value.StartsWith('"') -and $value.EndsWith('"')) -or
            ($value.StartsWith("'") -and $value.EndsWith("'")))) {
            $value = $value.Substring(1, $value.Length - 2)
        }

        [Environment]::SetEnvironmentVariable($name, $value, "Process")
    }
}
else {
    Write-Warning "No .env file found. Build will continue without local environment settings."
}

& dotnet build $projectFile --configuration $Configuration @DotnetArguments
exit $LASTEXITCODE
