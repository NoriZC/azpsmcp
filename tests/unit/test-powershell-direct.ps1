#!/usr/bin/env pwsh

Write-Host "Direct PowerShell Command Execution Test" -ForegroundColor Green
Write-Host "Testing the same logic used by the ExecutePowerShellCommand tool..." -ForegroundColor Yellow

function Test-PowerShellCommand {
    param(
        [string]$Command,
        [string]$TestName
    )
    
    Write-Host "`n=== $TestName ===" -ForegroundColor Cyan
    Write-Host "Command: $Command" -ForegroundColor White
    Write-Host "Output:" -ForegroundColor Yellow
    
    try {
        # Execute the command using the same approach as the MCP tool
        $result = pwsh -Command $Command 2>&1
        if ($result) {
            Write-Host $result -ForegroundColor Green
        } else {
            Write-Host "No output returned" -ForegroundColor Gray
        }
    }
    catch {
        Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    }
}

# Test various PowerShell commands
Test-PowerShellCommand "Get-Date" "Get Current Date"
Test-PowerShellCommand "2 + 3 * 4" "Simple Math"
Test-PowerShellCommand "`$PSVersionTable.PSVersion" "PowerShell Version"
Test-PowerShellCommand "Get-Process | Select-Object -First 3 Name, Id | Format-Table -AutoSize" "List Processes"
Test-PowerShellCommand "`$env:USERNAME" "Get Username"
Test-PowerShellCommand "Write-Output 'Hello from PowerShell!'" "Write Output"

# Test error handling
Test-PowerShellCommand "Get-NonExistentCommand" "Error Test (Expected to fail)"

Write-Host "`n=== Test Summary ===" -ForegroundColor Green
Write-Host "These tests demonstrate the PowerShell command execution capabilities" -ForegroundColor White
Write-Host "that the ExecutePowerShellCommand MCP tool provides." -ForegroundColor White
