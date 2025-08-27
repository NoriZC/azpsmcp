#!/usr/bin/env pwsh

Write-Host "Testing ExecutePowerShellCommand tool functionality..." -ForegroundColor Green

# Test simple PowerShell commands
Write-Host "`nTesting basic PowerShell commands:" -ForegroundColor Yellow

# Test 1: Simple command
Write-Host "Test 1: Get current date"
$command1 = "Get-Date"
Write-Host "Command: $command1"

# Test 2: Simple calculation
Write-Host "`nTest 2: Simple calculation"
$command2 = "2 + 3"
Write-Host "Command: $command2"

# Test 3: Get PowerShell version
Write-Host "`nTest 3: Get PowerShell version"
$command3 = "`$PSVersionTable.PSVersion"
Write-Host "Command: $command3"

# Test 4: List processes (limited output)
Write-Host "`nTest 4: List first 5 processes"
$command4 = "Get-Process | Select-Object -First 5 | Format-Table -AutoSize"
Write-Host "Command: $command4"

# Test 5: Working with variables
Write-Host "`nTest 5: Working with variables"
$command5 = "`$name = 'World'; Write-Output 'Hello, `$name!'"
Write-Host "Command: $command5"

# Test 6: Error handling test
Write-Host "`nTest 6: Error handling (intentional error)"
$command6 = "Get-NonExistentCommand"
Write-Host "Command: $command6"

Write-Host "`n" -ForegroundColor Green
Write-Host "These commands can be used to test the ExecutePowerShellCommand tool." -ForegroundColor Green
Write-Host "The tool should execute each command and return the output." -ForegroundColor Green
Write-Host "`nNote: The actual testing requires the MCP server to be running" -ForegroundColor Yellow
Write-Host "and an MCP client to send the tool requests." -ForegroundColor Yellow
