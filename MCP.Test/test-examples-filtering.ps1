#!/usr/bin/env pwsh

Write-Host "Testing Example Filtering in GetAzurePowerShellHelp..." -ForegroundColor Green

# Create a mock PowerShell help output with examples section
$mockHelpOutput = @"
NAME
    Get-AzResourceGroup

SYNOPSIS
    Gets Azure resource groups.

SYNTAX
    Get-AzResourceGroup [[-Name] <String>] [[-Location] <String>] [-Tag <Hashtable>] 
    [-ApiVersion <String>] [-Pre] [-DefaultProfile <IAzureContextContainer>] [<CommonParameters>]

DESCRIPTION
    The Get-AzResourceGroup cmdlet gets Azure resource groups in the current subscription.

PARAMETERS
    -Name <String>
        Specifies the name of the resource group to get.

    -Location <String>
        Specifies the location of the resource group to get.

EXAMPLES

    Example 1: Get all resource groups
    PS C:\> Get-AzResourceGroup
    
    This command gets all resource groups in the current subscription.

    Example 2: Get a resource group by name
    PS C:\> Get-AzResourceGroup -Name "MyResourceGroup"
    
    This command gets the resource group named MyResourceGroup.

    Example 3: Get resource groups by location
    PS C:\> Get-AzResourceGroup -Location "West US"
    
    This command gets all resource groups in the West US location.

INPUTS
    System.String

OUTPUTS
    Microsoft.Azure.Commands.ResourceManager.Cmdlets.SdkModels.PSResourceGroup

NOTES
    For more information about resource groups, see Azure Resource Manager documentation.

RELATED LINKS
    New-AzResourceGroup
    Remove-AzResourceGroup
    Set-AzResourceGroup
"@

Write-Host "`nOriginal help output:" -ForegroundColor Yellow
Write-Host $mockHelpOutput

Write-Host "`n" + "="*80 -ForegroundColor Cyan
Write-Host "Testing the RemoveExamplesFromHelp function logic..." -ForegroundColor Cyan

# Simulate the filtering logic
$lines = $mockHelpOutput -split "`r`n|`r|`n"
$filteredLines = @()
$inExamplesSection = $false
$foundNextSection = $false

for ($i = 0; $i -lt $lines.Length; $i++) {
    $line = $lines[$i]
    $trimmedLine = $line.Trim()

    # Check if we're entering the examples section
    if ($trimmedLine -eq "EXAMPLES") {
        $inExamplesSection = $true
        continue
    }

    # Check if we're entering a new section after examples
    if ($inExamplesSection -and -not $foundNextSection) {
        # Look for section headers
        if ($trimmedLine -eq "PARAMETERS" -or
            $trimmedLine -eq "INPUTS" -or
            $trimmedLine -eq "OUTPUTS" -or
            $trimmedLine -eq "NOTES" -or
            $trimmedLine -eq "RELATED LINKS" -or
            ($trimmedLine.Length -gt 0 -and $trimmedLine -match '^[A-Z\s]+$')) {
            $foundNextSection = $true
            $inExamplesSection = $false
            $filteredLines += $line
            continue
        }
    }

    # Add line if we're not in examples section
    if (-not $inExamplesSection) {
        $filteredLines += $line
    }
}

$filteredOutput = $filteredLines -join "`n"

Write-Host "`nFiltered help output (examples removed):" -ForegroundColor Green
Write-Host $filteredOutput

Write-Host "`n" + "="*80 -ForegroundColor Cyan
Write-Host "Test completed! Examples section should be removed from the output." -ForegroundColor Green
