using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000E64 RID: 3684
public class GClass1507
{
	// Token: 0x0600720B RID: 29195 RVA: 0x0044E5CC File Offset: 0x0044C7CC
	public void InitPool(int capacity, BackendConfigSettingsClass.ArtilleryShellingGlobalSettings artilleryShellingSettings)
	{
		this.ArtilleryShellingGlobalSettings_0 = artilleryShellingSettings;
		this.List_0 = new List<ArtilleryServerProjectileClass>();
		for (int i = 0; i < capacity; i++)
		{
			this.method_0();
		}
	}

	// Token: 0x0600720C RID: 29196 RVA: 0x0044E600 File Offset: 0x0044C800
	public ArtilleryServerProjectileClass GetProjectile()
	{
		if (this.List_0.Count == 0)
		{
			this.method_0();
		}
		ArtilleryServerProjectileClass artilleryServerProjectileClass = this.List_0[0];
		this.List_0.Remove(artilleryServerProjectileClass);
		return artilleryServerProjectileClass;
	}

	// Token: 0x0600720D RID: 29197 RVA: 0x001C481B File Offset: 0x001C2A1B
	public void ReturnProjectile(ArtilleryServerProjectileClass projectile)
	{
		if (!this.List_0.Contains(projectile))
		{
			projectile.finalPosition = Vector3.zero;
			projectile.startPosition = Vector3.zero;
			projectile.explosion = false;
			this.List_0.Add(projectile);
		}
	}

	// Token: 0x0600720E RID: 29198 RVA: 0x0044E63C File Offset: 0x0044C83C
	public void method_0()
	{
		ArtilleryServerProjectileClass artilleryServerProjectileClass = new ArtilleryServerProjectileClass
		{
			id = UnityEngine.Random.Range(1, int.MaxValue)
		};
		artilleryServerProjectileClass.SetExplosiveItemParams(this.ArtilleryShellingGlobalSettings_0.ProjectileExplosionParams);
		this.List_0.Add(artilleryServerProjectileClass);
	}

	// Token: 0x04006314 RID: 25364
	[NonSerialized]
	public List<ArtilleryServerProjectileClass> List_0;

	// Token: 0x04006315 RID: 25365
	[NonSerialized]
	public BackendConfigSettingsClass.ArtilleryShellingGlobalSettings ArtilleryShellingGlobalSettings_0;
}
