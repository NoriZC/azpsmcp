# Migration Guide for Az 14.0.0

## Az.Accounts

### `Connect-AzAccount`
- The type of property 'PSAccessToken' of type 'Microsoft.Azure.Commands.Profile.Models.Core.PSAzureProfile' has changed from 'Microsoft.Azure.Commands.Profile.Models.PSAccessToken' to 'Microsoft.Azure.Commands.Profile.Models.PSSecureAccessToken'.

### `Get-AzAccessToken`
- The type of property 'Token' of type 'Microsoft.Azure.Commands.Profile.Models.PSAccessToken' has changed from 'System.String' to 'System.Security.SecureString'.

## Az.Aks

### `New-AzAksCluster`
- The type of property 'ServiceMeshProfile' of type 'Microsoft.Azure.Commands.Aks.Models.PSKubernetesCluster' has changed from 'Microsoft.Azure.Commands.Aks.Models.PSServiceMeshProfile' to 'Microsoft.Azure.Commands.Aks.Models.PSManagedClusterServiceMeshProfile'.

### `Import-AzAksCredential`
- The type of property 'ServiceMeshProfile' of type 'Microsoft.Azure.Commands.Aks.Models.PSKubernetesCluster' has changed from 'Microsoft.Azure.Commands.Aks.Models.PSServiceMeshProfile' to 'Microsoft.Azure.Commands.Aks.Models.PSManagedClusterServiceMeshProfile'.

### `Set-AzAksCluster`
- The type of property 'ServiceMeshProfile' of type 'Microsoft.Azure.Commands.Aks.Models.PSKubernetesCluster' has changed from 'Microsoft.Azure.Commands.Aks.Models.PSServiceMeshProfile' to 'Microsoft.Azure.Commands.Aks.Models.PSManagedClusterServiceMeshProfile'.

### `Start-AzAksCluster`
- The type of property 'ServiceMeshProfile' of type 'Microsoft.Azure.Commands.Aks.Models.PSKubernetesCluster' has changed from 'Microsoft.Azure.Commands.Aks.Models.PSServiceMeshProfile' to 'Microsoft.Azure.Commands.Aks.Models.PSManagedClusterServiceMeshProfile'.

### `Stop-AzAksCluster`
- The type of property 'ServiceMeshProfile' of type 'Microsoft.Azure.Commands.Aks.Models.PSKubernetesCluster' has changed from 'Microsoft.Azure.Commands.Aks.Models.PSServiceMeshProfile' to 'Microsoft.Azure.Commands.Aks.Models.PSManagedClusterServiceMeshProfile'.

### `Get-AzAksCluster`
- The type of property 'ServiceMeshProfile' of type 'Microsoft.Azure.Commands.Aks.Models.PSKubernetesCluster' has changed from 'Microsoft.Azure.Commands.Aks.Models.PSServiceMeshProfile' to 'Microsoft.Azure.Commands.Aks.Models.PSManagedClusterServiceMeshProfile'.

## Az.AppConfiguration

### `New-AzAppConfigurationStore`
- The cmdlet 'New-AzAppConfigurationStore' no longer supports the parameter 'IdentityType' and no alias was found for the original parameter name.
- The cmdlet 'New-AzAppConfigurationStore' no longer supports the parameter 'UserAssignedIdentity' and no alias was found for the original parameter name.

### `Update-AzAppConfigurationStore`
- The cmdlet 'Update-AzAppConfigurationStore' no longer supports the parameter 'IdentityType' and no alias was found for the original parameter name.
- The cmdlet 'Update-AzAppConfigurationStore' no longer supports the parameter 'UserAssignedIdentity' and no alias was found for the original parameter name.

## Az.Cdn

### `Update-AzCdnProfile`
- The type of property 'OriginResponseTimeoutSecond' of type 'Microsoft.Azure.PowerShell.Cmdlets.Cdn.Models.Api20240201.Profile' has changed from 'System.Nullable`1[System.Int32]' to 'System.Nullable`1[System.Int64]'.

### `Update-AzFrontDoorCdnProfile`
- The type of property 'OriginResponseTimeoutSecond' of type 'Microsoft.Azure.PowerShell.Cmdlets.Cdn.Models.Api20240201.Profile' has changed from 'System.Nullable`1[System.Int32]' to 'System.Nullable`1[System.Int64]'.

### `Get-AzCdnProfile`
- The type of property 'OriginResponseTimeoutSecond' of type 'Microsoft.Azure.PowerShell.Cmdlets.Cdn.Models.Api20240201.Profile' has changed from 'System.Nullable`1[System.Int32]' to 'System.Nullable`1[System.Int64]'.

### `Get-AzFrontDoorCdnProfile`
- The type of property 'OriginResponseTimeoutSecond' of type 'Microsoft.Azure.PowerShell.Cmdlets.Cdn.Models.Api20240201.Profile' has changed from 'System.Nullable`1[System.Int32]' to 'System.Nullable`1[System.Int64]'.

### `New-AzCdnProfile`
- The type of property 'OriginResponseTimeoutSecond' of type 'Microsoft.Azure.PowerShell.Cmdlets.Cdn.Models.Api20240201.Profile' has changed from 'System.Nullable`1[System.Int32]' to 'System.Nullable`1[System.Int64]'.

### `New-AzFrontDoorCdnProfile`
- The type of property 'OriginResponseTimeoutSecond' of type 'Microsoft.Azure.PowerShell.Cmdlets.Cdn.Models.Api20240201.Profile' has changed from 'System.Nullable`1[System.Int32]' to 'System.Nullable`1[System.Int64]'.

## Az.Resources

### `Remove-AzResourceGroup`
- The parameter set '__AllParameterSets' for cmdlet 'Remove-AzResourceGroup' has been removed.

### `Get-AzPolicyDefinition`
- The parameter set '__AllParameterSets' for cmdlet 'Get-AzPolicyDefinition' has been removed.

### `Get-AzPolicySetDefinition`
- The parameter set '__AllParameterSets' for cmdlet 'Get-AzPolicySetDefinition' has been removed.

### `Get-AzProviderOperation`
- The cmdlet 'Get-AzProviderOperation' no longer supports the parameter 'OperationSearchString' and no alias was found for the original parameter name.

### `Get-AzRoleDefinition`
- The parameter set '__AllParameterSets' for cmdlet 'Get-AzRoleDefinition' has been removed.
