# Migration Guide for Az 11.0.0

## Az.Aks

### `New-AzAksCluster`
The parameter 'DockerBridgeCidr' is removed from the cmdlet 'New-AzAksCluster', and there is no replacement for it.

## Az.Compute

### `New-AzDisk`
Creation of Disk without any Image or SecurityType values provided will default to turn Trusted Launch on.

#### Before
```powershell
$diskconfig = New-AzDiskConfig -DiskSizeGB 127 -AccountType Premium_LRS -OsType Windows -CreateOption FromImage -Location $loc;
```
#### After
```powershell
$diskconfig = New-AzDiskConfig -DiskSizeGB 127 -AccountType Premium_LRS -OsType Windows -CreateOption FromImage -Location $loc -SecurityType "Standard";
```

### `New-AzVM`
Linux image aliases CentOS, Debian, RHEL, and UbuntuLTS are removed. Instead use the aliases CentOS85Gen2, Debian11, RHELRaw8LVMGen2, Ubuntu2204.

#### Before
```powershell
New-AzVM -ResourceGroupName MyResourceGroup -Name mytestvm -Location $loc -Credential $cred -DomainNameLabel $domainNameLabel -Image UbuntuLTS;
```
#### After
```powershell
New-AzVM -ResourceGroupName MyResourceGroup -Name mytestvm -Location $loc -Credential $cred -DomainNameLabel $domainNameLabel -Image Ubuntu2204;
```

### `New-AzVM`
Creation of VM without any Image or SecurityType values provided will default to turn Trusted Launch on.

#### Before
```powershell
$result = New-AzVM -ResourceGroupName $rgname -Credential $vmCred -Name $vmName -DomainNameLabel $domainNameLabel;
```
#### After
```powershell
$result = New-AzVM -ResourceGroupName $rgname -Credential $vmCred -Name $vmName -ImageName $imageName -DomainNameLabel $domainNameLabel -SecurityType "Standard";
```

## Az.KeyVault

### `New-AzKeyVaultManagedHsm`
parameter `SoftDeleteRetentionInDays` in `New-AzKeyVaultManagedHsm` is becoming mandatory

#### Before
```powershell
New-AzKeyVaultManagedHsm -HsmName $hsmName -ResourceGroupName $rgName -Location $hsmLocation -Administrator $adminId
```
#### After
```powershell
New-AzKeyVaultManagedHsm -HsmName $hsmName -ResourceGroupName $rgName -Location $hsmLocation -Administrator $adminId -SoftDeleteRetentionInDays 7
```
