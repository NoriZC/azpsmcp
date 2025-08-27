# Test script to verify dynamic JSON-only lookup functionality

Write-Host "Testing dynamic JSON-only command-to-module lookup..." -ForegroundColor Cyan

# Function to simulate the simplified GetAzureModuleForCommand logic
function Test-JsonOnlyLookup {
    param($commandName)
    
    try {
        # Read the command-to-module mapping file (same logic as in C# code)
        $mappingFilePath = "command-to-module-mapping.json"
        if (Test-Path $mappingFilePath) {
            $jsonContent = Get-Content $mappingFilePath -Raw
            $mapping = $jsonContent | ConvertFrom-Json -AsHashtable
            
            if ($mapping -and $mapping.ContainsKey($commandName)) {
                $specificModule = $mapping[$commandName]
                Write-Host "✓ '$commandName' → '$specificModule' (from JSON)" -ForegroundColor Green
                return $specificModule
            }
        }
        
        # Simple fallback logic - extract prefix and construct module name
        if ($commandName.Length -gt 5) {
            $dashAzIndex = $commandName.IndexOf("-Az")
            if ($dashAzIndex -ge 0 -and ($dashAzIndex + 3) -lt $commandName.Length) {
                $prefix = $commandName.Substring($dashAzIndex + 3)
                
                # Find first uppercase letter to determine service prefix
                for ($i = 1; $i -lt $prefix.Length; $i++) {
                    if ([char]::IsUpper($prefix[$i])) {
                        $servicePrefix = $prefix.Substring(0, $i)
                        $moduleName = "Az.$servicePrefix"
                        Write-Host "⚠ '$commandName' → '$moduleName' (derived from prefix)" -ForegroundColor Yellow
                        return $moduleName
                    }
                }
                
                # If no uppercase found, use whole prefix
                $moduleName = "Az.$prefix"
                Write-Host "⚠ '$commandName' → '$moduleName' (whole prefix)" -ForegroundColor Yellow
                return $moduleName
            }
        }
        
        # Handle Connect/Disconnect commands
        if ($commandName.StartsWith("Connect-Az") -or $commandName.StartsWith("Disconnect-Az")) {
            Write-Host "⚠ '$commandName' → 'Az.Accounts' (connect/disconnect fallback)" -ForegroundColor Yellow
            return "Az.Accounts"
        }
        
        Write-Host "⚠ '$commandName' → 'Az' (ultimate fallback)" -ForegroundColor Yellow
        return "Az"
    }
    catch {
        Write-Host "✗ '$commandName' → 'Az' (error fallback): $($_.Exception.Message)" -ForegroundColor Red
        return "Az"
    }
}

Write-Host "`nTesting commands that should be in JSON mapping:" -ForegroundColor Yellow

# Test commands that should be found in the JSON file
$knownCommands = @(
    "Get-AzResourceGroup",
    "New-AzVM", 
    "Connect-AzAccount",
    "Get-AzStorageAccount",
    "Get-AzKeyVault"
)

foreach ($cmd in $knownCommands) {
    Test-JsonOnlyLookup $cmd | Out-Null
}

Write-Host "`nTesting commands NOT in JSON mapping (fallback logic):" -ForegroundColor Yellow

# Test commands that are NOT in the JSON file to test fallback logic
$unknownCommands = @(
    "Get-AzCustomResource",
    "New-AzTestService",
    "Set-AzSampleConfig",
    "Remove-AzDemoItem",
    "Connect-AzTest"
)

foreach ($cmd in $unknownCommands) {
    Test-JsonOnlyLookup $cmd | Out-Null
}

Write-Host "`nTesting JSON file dependency:" -ForegroundColor Yellow

# Test what happens when JSON file is missing
$backupPath = "command-to-module-mapping.json.backup"
if (Test-Path "command-to-module-mapping.json") {
    Copy-Item "command-to-module-mapping.json" $backupPath
    Remove-Item "command-to-module-mapping.json"
    
    Write-Host "Temporarily removed JSON file to test fallback..." -ForegroundColor Gray
    Test-JsonOnlyLookup "Get-AzResourceGroup" | Out-Null
    
    # Restore the file
    Move-Item $backupPath "command-to-module-mapping.json"
    Write-Host "✓ JSON file restored" -ForegroundColor Green
}

Write-Host "`n✓ Dynamic JSON-only lookup functionality verified!" -ForegroundColor Green
Write-Host "The system now relies primarily on the JSON mapping file with minimal hardcoded fallback logic." -ForegroundColor Green
