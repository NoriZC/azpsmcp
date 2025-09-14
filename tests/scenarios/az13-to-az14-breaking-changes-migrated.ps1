# Migrated Breaking Change Examples: Az 13.0.0 to 14.0.0
# This script has been updated to work with Az 14.0.0
# Original patterns that worked in Az 13.0.0 have been migrated

# Example 1: Get-AzAccessToken Token property breaking change
# FIXED: Token property changed from System.String to System.Security.SecureString
$accessToken = Get-AzAccessToken

# MIGRATED: Convert SecureString to plain text when needed
$tokenAsString = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto([System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($accessToken.Token))
$authHeader = "Bearer " + [System.Runtime.InteropServices.Marshal]::PtrToStringAuto([System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($accessToken.Token))

# For string operations, convert to plain text first
$plainTextToken = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto([System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($accessToken.Token))
$tokenLength = $plainTextToken.Length
if ($plainTextToken.StartsWith("ey")) {
    Write-Host "JWT token detected"
}

# MIGRATED: Type checking now checks for SecureString
if ($accessToken.Token -is [System.Security.SecureString]) {
    Write-Host "Token is SecureString type (Az 14.0.0)"
}

# Alternative approach using ConvertFrom-SecureString (PowerShell 7+)
if ($PSVersionTable.PSVersion.Major -ge 7) {
    $tokenAsPlainText = $accessToken.Token | ConvertFrom-SecureString -AsPlainText
    $authHeaderAlt = "Bearer " + $tokenAsPlainText
    Write-Host "Using PowerShell 7+ ConvertFrom-SecureString method"
}

# Example 2: AKS ServiceMeshProfile type breaking change
# MIGRATED: ServiceMeshProfile type changed from PSServiceMeshProfile to PSManagedClusterServiceMeshProfile
$cluster = Get-AzAksCluster -ResourceGroupName 'myRG' -Name 'myCluster'
if ($cluster.ServiceMeshProfile -is [Microsoft.Azure.Commands.Aks.Models.PSManagedClusterServiceMeshProfile]) {
    Write-Host "Service mesh is configured (Az 14.0.0 type)"
}

# Example 3: App Configuration Store parameter breaking change
# MIGRATED: IdentityType and UserAssignedIdentity parameters removed - use Set-AzAppConfigurationStoreIdentity instead
# Step 1: Create the store without identity parameters
New-AzAppConfigurationStore -Name 'mystore' -ResourceGroupName 'myRG' -Location 'East US'

# Step 2: Configure identity separately using Set-AzAppConfigurationStoreIdentity
Set-AzAppConfigurationStoreIdentity -Name 'mystore' -ResourceGroupName 'myRG' -IdentityType 'SystemAssigned'

# For user-assigned identity:
Set-AzAppConfigurationStoreIdentity -Name 'mystore' -ResourceGroupName 'myRG' `
    -IdentityType 'UserAssigned' `
    -UserAssignedIdentity '/subscriptions/sub-id/resourceGroups/rg/providers/Microsoft.ManagedIdentity/userAssignedIdentities/myIdentity'

# For updating existing store identity:
Set-AzAppConfigurationStoreIdentity -Name 'mystore' -ResourceGroupName 'myRG' `
    -IdentityType 'UserAssigned' `
    -UserAssignedIdentity '/subscriptions/sub-id/resourceGroups/rg/providers/Microsoft.ManagedIdentity/userAssignedIdentities/myIdentity'

# Example 4: CDN Profile OriginResponseTimeoutSecond type breaking change
# MIGRATED: OriginResponseTimeoutSecond changed from System.Int32 to System.Int64
$profile = Get-AzCdnProfile -Name 'myprofile' -ResourceGroupName 'myRG'
if ($profile.OriginResponseTimeoutSecond -is [System.Int64]) {
    Write-Host "Timeout is Int64 (Az 14.0.0)"
}

$frontDoorProfile = Get-AzFrontDoorCdnProfile -Name 'myfdprofile' -ResourceGroupName 'myRG'
if ($frontDoorProfile.OriginResponseTimeoutSecond -is [System.Nullable[System.Int64]]) {
    Write-Host "FrontDoor timeout is nullable Int64 (Az 14.0.0)"
}

# Example 5: Resource Provider Operation parameter breaking change
# MIGRATED: OperationSearchString parameter removed - use filtering after retrieval
# Get all operations and filter using Where-Object
$computeOperations = Get-AzProviderOperation | Where-Object { $_.Operation -like 'Microsoft.Compute/*' }
$storageOperations = Get-AzProviderOperation | Where-Object { $_.Operation -like 'Microsoft.Storage/*' }

# Alternative: Get operations for specific resource provider
$computeProvider = Get-AzResourceProvider -ProviderNamespace 'Microsoft.Compute'
$storageProvider = Get-AzResourceProvider -ProviderNamespace 'Microsoft.Storage'

# Display the results
Write-Host "Found $($computeOperations.Count) Compute operations"
Write-Host "Found $($storageOperations.Count) Storage operations"

# Helper function for secure token conversion (reusable)
function ConvertFrom-AccessTokenSecureString {
    param(
        [System.Security.SecureString]$SecureToken
    )
    
    if ($PSVersionTable.PSVersion.Major -ge 7) {
        return $SecureToken | ConvertFrom-SecureString -AsPlainText
    } else {
        return [System.Runtime.InteropServices.Marshal]::PtrToStringAuto([System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($SecureToken))
    }
}

# Example usage of helper function
$accessToken2 = Get-AzAccessToken
$plainToken = ConvertFrom-AccessTokenSecureString -SecureToken $accessToken2.Token
Write-Host "Token length: $($plainToken.Length)"
