# Migration Guide for Az 13.0.0

## Az.Accounts

### `Resolve-Error`
- The alias 'Resolve-Error' has been removed and no alias was found for the original cmdlet name.

## Az.App

### `New-AzContainerApp`
- The cmdlet 'New-AzContainerApp' no longer supports the parameter 'IdentityType' and no alias was found for the original parameter name.
- The cmdlet 'New-AzContainerApp' no longer supports the parameter 'IdentityUserAssignedIdentity' and no alias was found for the original parameter name.

### `Update-AzContainerApp`
- The cmdlet 'Update-AzContainerApp' no longer supports the parameter 'IdentityType' and no alias was found for the original parameter name.
- The cmdlet 'Update-AzContainerApp' no longer supports the parameter 'IdentityUserAssignedIdentity' and no alias was found for the original parameter name.

## Az.DevCenter

### `Get-AzDevCenterUserEnvironment`
- The type of property 'Parameter' of type 'Microsoft.Azure.PowerShell.Cmdlets.DevCenter.Models.Api20231001Preview.Environment' has changed from 'Microsoft.Azure.PowerShell.Cmdlets.DevCenter.Models.IAny' to 'System.Object'.

### `New-AzDevCenterUserEnvironment`
- The type of property 'Parameter' of type 'Microsoft.Azure.PowerShell.Cmdlets.DevCenter.Models.Api20231001Preview.Environment' has changed from 'Microsoft.Azure.PowerShell.Cmdlets.DevCenter.Models.IAny' to 'System.Object'.

## Az.Storage

### `Remove-AzStorageContainer`
- The cmdlet 'Remove-AzStorageContainer' no longer supports the parameter 'CloudFile' and no alias was found for the original parameter name.

### `Remove-AzStorageDirectory`
- The cmdlet 'Remove-AzStorageDirectory' no longer supports the parameter 'CloudFile' and no alias was found for the original parameter name.

### `Remove-AzStorageFile`
- The cmdlet 'Remove-AzStorageFile' no longer supports the parameter 'CloudFile' and no alias was found for the original parameter name.

### `Get-AzStorageFileContent`
- The cmdlet 'Get-AzStorageFileContent' no longer supports the parameter 'CloudFile' and no alias was found for the original parameter name.

### `Set-AzStorageFileContent`
- The cmdlet 'Set-AzStorageFileContent' no longer supports the parameter 'CloudFile' and no alias was found for the original parameter name.
