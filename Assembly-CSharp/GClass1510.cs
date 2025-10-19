using System;
using CommonAssets.Scripts.ArtilleryShelling.Client;
using UnityEngine;

// Token: 0x02000E67 RID: 3687
public class GClass1510
{
	// Token: 0x06007222 RID: 29218 RVA: 0x001C491C File Offset: 0x001C2B1C
	public void InitPool(int capacity, BackendConfigSettingsClass.ArtilleryShellingGlobalSettings artilleryShellingSettings)
	{
		this.ArtilleryShellingGlobalSettings_0 = artilleryShellingSettings;
		this.Object_0 = Resources.Load("weapon_mine_om_82mm_template");
		this.Gclass835_0 = new GClass835<ArtilleryProjectileClient>(capacity, new Func<ArtilleryProjectileClient>(this.method_0), null, null);
	}

	// Token: 0x06007223 RID: 29219 RVA: 0x001C494F File Offset: 0x001C2B4F
	public ArtilleryProjectileClient GetProjectile()
	{
		ArtilleryProjectileClient artilleryProjectileClient = this.Gclass835_0.Withdraw();
		artilleryProjectileClient.gameObject.SetActive(true);
		return artilleryProjectileClient;
	}

	// Token: 0x06007224 RID: 29220 RVA: 0x001C4968 File Offset: 0x001C2B68
	public void ReturnProjectile(ArtilleryProjectileClient projectile)
	{
		projectile.gameObject.SetActive(false);
		this.Gclass835_0.Return(projectile);
	}

	// Token: 0x06007225 RID: 29221 RVA: 0x0044EC5C File Offset: 0x0044CE5C
	public ArtilleryProjectileClient method_0()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(this.Object_0) as GameObject;
		ArtilleryProjectileClient component = gameObject.GetComponent<ArtilleryProjectileClient>();
		int id = UnityEngine.Random.Range(1, int.MaxValue);
		component.id = id;
		component.SetExplosiveItemParams(this.ArtilleryShellingGlobalSettings_0.ProjectileExplosionParams);
		gameObject.gameObject.SetActive(false);
		return component;
	}

	// Token: 0x04006329 RID: 25385
	[NonSerialized]
	public const string String_0 = "weapon_mine_om_82mm_template";

	// Token: 0x0400632A RID: 25386
	[NonSerialized]
	public GClass835<ArtilleryProjectileClient> Gclass835_0;

	// Token: 0x0400632B RID: 25387
	[NonSerialized]
	public UnityEngine.Object Object_0;

	// Token: 0x0400632C RID: 25388
	[NonSerialized]
	public BackendConfigSettingsClass.ArtilleryShellingGlobalSettings ArtilleryShellingGlobalSettings_0;
}
