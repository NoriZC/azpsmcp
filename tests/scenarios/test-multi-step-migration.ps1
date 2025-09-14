$accessToken = Get-AzAccessToken
$token = $accessToken.Token

Get-AzProviderOperation -OperationSearchString 'Microsoft.Compute/*'

$resourceGroup = Get-AzResourceGroup -Name 'test-rg'
$storageAccount = Get-AzStorageAccount -ResourceGroupName 'test-rg' -Name 'teststorage'

Write-Host "Script contains various Azure PowerShell cmdlets for testing multi-step migration"
