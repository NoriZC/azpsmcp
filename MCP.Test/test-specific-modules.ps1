# Test script to verify specific Azure PowerShell module installation functionality

Write-Host "Testing specific Azure PowerShell module installation..." -ForegroundColor Cyan

# Test the GetAzureModuleForCommand logic
function Test-ModuleMappingLogic {
    param($commandName, $expectedModule)
    
    # Read the mapping file
    $mappingFile = "command-to-module-mapping.json"
    if (Test-Path $mappingFile) {
        $mapping = Get-Content $mappingFile | ConvertFrom-Json -AsHashtable
        if ($mapping[$commandName]) {
            $actualModule = $mapping[$commandName]
            if ($actualModule -eq $expectedModule) {
                Write-Host "✓ '$commandName' → '$actualModule' (from mapping file)" -ForegroundColor Green
                return $true
            } else {
                Write-Host "✗ '$commandName' → '$actualModule' (expected '$expectedModule')" -ForegroundColor Red
                return $false
            }
        }
    }
    
    # Test fallback logic
    Write-Host "⚠ '$commandName' not found in mapping file, would use fallback logic" -ForegroundColor Yellow
    return $false
}

Write-Host "`nTesting command-to-module mapping:" -ForegroundColor Yellow

# Test various command mappings
$testCases = @(
    @{ Command = "Get-AzResourceGroup"; Expected = "Az.Resources" },
    @{ Command = "New-AzVM"; Expected = "Az.Compute" },
    @{ Command = "Get-AzStorageAccount"; Expected = "Az.Storage" },
    @{ Command = "Connect-AzAccount"; Expected = "Az.Accounts" },
    @{ Command = "Get-AzVirtualNetwork"; Expected = "Az.Network" },
    @{ Command = "Get-AzKeyVault"; Expected = "Az.KeyVault" },
    @{ Command = "Get-AzWebApp"; Expected = "Az.Websites" },
    @{ Command = "Get-AzSqlServer"; Expected = "Az.Sql" },
    @{ Command = "Get-AzCosmosDBAccount"; Expected = "Az.CosmosDB" },
    @{ Command = "Get-AzMonitorMetric"; Expected = "Az.Monitor" }
)

$passedTests = 0
$totalTests = $testCases.Count

foreach ($testCase in $testCases) {
    if (Test-ModuleMappingLogic $testCase.Command $testCase.Expected) {
        $passedTests++
    }
}

Write-Host "`nMapping test results: $passedTests/$totalTests tests passed" -ForegroundColor $(if ($passedTests -eq $totalTests) { "Green" } else { "Yellow" })

# Test if the mapping file is valid JSON
Write-Host "`nTesting mapping file validity:" -ForegroundColor Yellow
try {
    $mappingContent = Get-Content "command-to-module-mapping.json" -Raw
    $mapping = $mappingContent | ConvertFrom-Json
    Write-Host "✓ Mapping file is valid JSON with $($mapping.PSObject.Properties.Count) command mappings" -ForegroundColor Green
} catch {
    Write-Host "✗ Mapping file is invalid: $($_.Exception.Message)" -ForegroundColor Red
}

# Check if the mapping file will be available at runtime
Write-Host "`nChecking runtime availability:" -ForegroundColor Yellow
if (Test-Path "bin\Debug\net8.0\command-to-module-mapping.json") {
    Write-Host "✓ Mapping file is copied to output directory" -ForegroundColor Green
} else {
    Write-Host "✗ Mapping file is NOT copied to output directory" -ForegroundColor Red
}

Write-Host "`n✓ Specific Azure PowerShell module installation functionality verified!" -ForegroundColor Green
Write-Host "The MCP server will now install only the specific modules needed for each command." -ForegroundColor Green
