# Breaking Change Examples: Az 13.0.0 to 14.0.0
# These code patterns work in Az 13.0.0 but break in Az 14.0.0

# Example 1: Get-AzAccessToken Token property breaking change
# BREAKING: Token property changed from System.String to System.Security.SecureString
$accessToken = Get-AzAccessToken

# These will break in Az 14.0.0:
$tokenAsString = $accessToken.Token                 # Direct string assignment
$authHeader = "Bearer " + $accessToken.Token        # String concatenation
$tokenLength = $accessToken.Token.Length            # String property access
if ($accessToken.Token.StartsWith("ey")) {          # String method calls
    Write-Host "JWT token detected"
}
if ($accessToken.Token -is [string]) {              # Type checking
    Write-Host "Token is string type"
}

# Example 2: AKS ServiceMeshProfile type breaking change
# BREAKING: ServiceMeshProfile type changed from PSServiceMeshProfile to PSManagedClusterServiceMeshProfile
$cluster = Get-AzAksCluster -ResourceGroupName 'myRG' -Name 'myCluster'
if ($cluster.ServiceMeshProfile -is [Microsoft.Azure.Commands.Aks.Models.PSServiceMeshProfile]) {
    Write-Host "Service mesh is configured"
}

# Example 3: App Configuration Store parameter breaking change
# BREAKING: IdentityType and UserAssignedIdentity parameters removed
New-AzAppConfigurationStore -Name 'mystore' -ResourceGroupName 'myRG' `
  -Location 'East US' -IdentityType 'SystemAssigned' `
  -UserAssignedIdentity '/subscriptions/sub-id/resourceGroups/rg/providers/Microsoft.ManagedIdentity/userAssignedIdentities/myIdentity'

Update-AzAppConfigurationStore -Name 'mystore' -ResourceGroupName 'myRG' `
  -IdentityType 'UserAssigned' `
  -UserAssignedIdentity '/subscriptions/sub-id/resourceGroups/rg/providers/Microsoft.ManagedIdentity/userAssignedIdentities/myIdentity'

# Example 4: CDN Profile OriginResponseTimeoutSecond type breaking change
# BREAKING: OriginResponseTimeoutSecond changed from System.Int32 to System.Int64
$profile = Get-AzCdnProfile -Name 'myprofile' -ResourceGroupName 'myRG'
if ($profile.OriginResponseTimeoutSecond -is [System.Int32]) {
    Write-Host "Timeout is Int32"
}

$frontDoorProfile = Get-AzFrontDoorCdnProfile -Name 'myfdprofile' -ResourceGroupName 'myRG'
if ($frontDoorProfile.OriginResponseTimeoutSecond -is [System.Nullable[System.Int32]]) {
    Write-Host "FrontDoor timeout is nullable Int32"
}

# Example 5: Resource Provider Operation parameter breaking change
# BREAKING: OperationSearchString parameter removed from Get-AzProviderOperation
Get-AzProviderOperation -OperationSearchString 'Microsoft.Compute/*'
Get-AzProviderOperation -OperationSearchString 'Microsoft.Storage/*'
