# Migration Guide for Az 12.0.0

## Az.Accounts

### `Clear-AzConfig`
- The cmdlet 'Clear-AzConfig' no longer supports the parameter 'Force' and no alias was found for the original parameter name.

## Az.Compute

### `New-AzVM`
- The parameter 'OpenPorts' will now create network security group rules with lower priority values. This may break scripts that depend on the previous values.

## Az.EventGrid

### `Update-AzEventGridTopic`
- The cmdlet 'Update-AzEventGridTopic' no longer supports the parameter 'EnableSystemAssignedIdentity' and no alias was found for the original parameter name.
- The cmdlet 'Update-AzEventGridTopic' no longer supports the parameter 'UserAssignedIdentity' and no alias was found for the original parameter name.

### `New-AzEventGridTopic`
- The cmdlet 'New-AzEventGridTopic' no longer supports the parameter 'EnableSystemAssignedIdentity' and no alias was found for the original parameter name.
- The cmdlet 'New-AzEventGridTopic' no longer supports the parameter 'UserAssignedIdentity' and no alias was found for the original parameter name.

### `Update-AzEventGridDomain`
- The cmdlet 'Update-AzEventGridDomain' no longer supports the parameter 'EnableSystemAssignedIdentity' and no alias was found for the original parameter name.
- The cmdlet 'Update-AzEventGridDomain' no longer supports the parameter 'UserAssignedIdentity' and no alias was found for the original parameter name.

### `New-AzEventGridDomain`
- The cmdlet 'New-AzEventGridDomain' no longer supports the parameter 'EnableSystemAssignedIdentity' and no alias was found for the original parameter name.
- The cmdlet 'New-AzEventGridDomain' no longer supports the parameter 'UserAssignedIdentity' and no alias was found for the original parameter name.

## Az.EventHub

### `New-AzEventHubNamespace`
- The element type for parameter 'PublicNetworkAccess' has been changed from 'System.String' to 'Microsoft.Azure.PowerShell.Cmdlets.EventHub.Support.PublicNetworkAccess'.

### `Set-AzEventHubNamespace`
- The element type for parameter 'PublicNetworkAccess' has been changed from 'System.String' to 'Microsoft.Azure.PowerShell.Cmdlets.EventHub.Support.PublicNetworkAccess'.

## Az.KeyVault

### `Restore-AzKeyVaultKey`
- The parameter 'InputFile' in Restore-AzKeyVaultKey will by default be interpreted as BYOK format instead of the older Microsoft format.

### `Restore-AzKeyVaultManagedStorageAccount`
- The parameter 'InputFile' in Restore-AzKeyVaultManagedStorageAccount will by default be interpreted as BYOK format instead of the older Microsoft format.

### `Restore-AzKeyVaultSecret`
- The parameter 'InputFile' in Restore-AzKeyVaultSecret will by default be interpreted as BYOK format instead of the older Microsoft format.

### `Restore-AzKeyVaultCertificate`
- The parameter 'InputFile' in Restore-AzKeyVaultCertificate will by default be interpreted as BYOK format instead of the older Microsoft format.

### `New-AzKeyVault`
- Newly created key vaults will have RBAC authorization enabled by default.

## Az.ServiceBus

### `New-AzServiceBusNamespace`
- The element type for parameter 'PublicNetworkAccess' has been changed from 'System.String' to 'Microsoft.Azure.PowerShell.Cmdlets.ServiceBus.Support.PublicNetworkAccess'.

### `Set-AzServiceBusNamespace`
- The element type for parameter 'PublicNetworkAccess' has been changed from 'System.String' to 'Microsoft.Azure.PowerShell.Cmdlets.ServiceBus.Support.PublicNetworkAccess'.

## Az.Storage

### `New-AzStorageContext`
- Creation of storage context using shared access signature requires the full URI when using the -SasToken parameter.

### `Get-AzStorageBlob`
- Deprecation of Microsoft.WindowsAzure.Storage v11 SDK and switch to Azure.Storage.Blobs v12 SDK.
