using System;
using System.Collections.Generic;
using Comfort.Common;
using CommonAssets.Scripts.ArtilleryShelling;
using CommonAssets.Scripts.ArtilleryShelling.Client;
using EFT;
using UnityEngine;
using UnityEngine.LowLevel;

// Token: 0x02000E6A RID: 3690
public class ClientShellingControllerClass : IDisposable
{
	// Token: 0x17000FF1 RID: 4081
	// (get) Token: 0x06007233 RID: 29235 RVA: 0x001C4A45 File Offset: 0x001C2C45
	public ArtilleryShellingMapConfiguration CurrentMapConfiguration
	{
		get
		{
			return this.ArtilleryShellingMapConfiguration_0;
		}
	}

	// Token: 0x06007234 RID: 29236 RVA: 0x001C4A4D File Offset: 0x001C2C4D
	public ClientShellingControllerClass(bool hasAuthority)
	{
		this.Bool_0 = hasAuthority;
		this.method_0();
	}

	// Token: 0x06007235 RID: 29237 RVA: 0x0044EE34 File Offset: 0x0044D034
	public void method_0()
	{
		this.GameWorld_0 = Singleton<GameWorld>.Instance;
		this.GameWorld_0.OnLateUpdate += this.method_1;
		this.Gclass1510_0 = new GClass1510();
		this.ArtilleryShellingGlobalSettings_0 = Singleton<BackendConfigSettingsClass>.Instance.ArtilleryShelling;
		this.Gclass1510_0.InitPool(15, this.ArtilleryShellingGlobalSettings_0);
		if (this.ArtilleryShellingGlobalSettings_0.ArtilleryMapsConfigs.ContainsKey(this.GameWorld_0.LocationId))
		{
			this.ArtilleryShellingMapConfiguration_0 = this.ArtilleryShellingGlobalSettings_0.ArtilleryMapsConfigs[this.GameWorld_0.LocationId];
		}
		if (this.ArtilleryShellingMapConfiguration_0.ShellingZones.Length == 0)
		{
			return;
		}
		this.Gclass1508_0.Init(this);
		this.Gclass1513_0 = new GClass1513(this.ActiveClientProjectiles);
		this.Gclass1513_0.Init().HandleExceptions();
	}

	// Token: 0x06007236 RID: 29238 RVA: 0x001C4A78 File Offset: 0x001C2C78
	public void method_1(float deltaTime)
	{
		this.Gclass1508_0.OnUpdate();
	}

	// Token: 0x06007237 RID: 29239 RVA: 0x0044EF0C File Offset: 0x0044D10C
	public void SyncProjectilesStates(ref List<ArtilleryPacketStruct> packets)
	{
		for (int i = 0; i < packets.Count; i++)
		{
			ArtilleryPacketStruct artilleryPacketStruct = packets[i];
			if (this.ActiveClientProjectiles.ContainsKey(artilleryPacketStruct.id))
			{
				this.ActiveClientProjectiles[artilleryPacketStruct.id].SyncProjectileState(ref artilleryPacketStruct);
			}
			else if (!artilleryPacketStruct.explosion)
			{
				this.CreateActiveProjectile(artilleryPacketStruct.id, artilleryPacketStruct.position);
			}
		}
	}

	// Token: 0x06007238 RID: 29240 RVA: 0x0044EF7C File Offset: 0x0044D17C
	public ArtilleryProjectileClient CreateActiveProjectile(int id, Vector3 startPosition = default(Vector3))
	{
		ArtilleryProjectileClient projectile = this.Gclass1510_0.GetProjectile();
		projectile.Init(id, this.Bool_0);
		ArtilleryProjectileClient artilleryProjectileClient = projectile;
		artilleryProjectileClient.ExplosionEvent = (Action<ArtilleryProjectileClient>)Delegate.Combine(artilleryProjectileClient.ExplosionEvent, new Action<ArtilleryProjectileClient>(this.method_2));
		this.ActiveClientProjectiles.Add(id, projectile);
		GlobalEventHandlerClass.CreateEvent<GClass3577>().Invoke(id, startPosition, projectile.transform);
		return projectile;
	}

	// Token: 0x06007239 RID: 29241 RVA: 0x0044EFE4 File Offset: 0x0044D1E4
	public void method_2(ArtilleryProjectileClient projectile)
	{
		GlobalEventHandlerClass.CreateEvent<GClass3578>().Invoke(projectile.id, projectile.transform.position);
		projectile.ExplosionEvent = (Action<ArtilleryProjectileClient>)Delegate.Remove(projectile.ExplosionEvent, new Action<ArtilleryProjectileClient>(this.method_2));
		this.ActiveClientProjectiles.Remove(projectile.id);
		this.Gclass1510_0.ReturnProjectile(projectile);
	}

	// Token: 0x0600723A RID: 29242 RVA: 0x001C4A85 File Offset: 0x001C2C85
	public void Dispose()
	{
		this.GameWorld_0.OnLateUpdate -= this.method_1;
		GClass1513 gclass1513_ = this.Gclass1513_0;
		if (gclass1513_ == null)
		{
			return;
		}
		gclass1513_.Dispose();
	}

	// Token: 0x0400633D RID: 25405
	[NonSerialized]
	public GClass1508 Gclass1508_0 = new GClass1508();

	// Token: 0x0400633E RID: 25406
	[NonSerialized]
	public BackendConfigSettingsClass.ArtilleryShellingGlobalSettings ArtilleryShellingGlobalSettings_0;

	// Token: 0x0400633F RID: 25407
	[NonSerialized]
	public ArtilleryShellingMapConfiguration ArtilleryShellingMapConfiguration_0;

	// Token: 0x04006340 RID: 25408
	[NonSerialized]
	public GClass1510 Gclass1510_0;

	// Token: 0x04006341 RID: 25409
	public Dictionary<int, ArtilleryProjectileClient> ActiveClientProjectiles = new Dictionary<int, ArtilleryProjectileClient>();

	// Token: 0x04006342 RID: 25410
	[NonSerialized]
	public GameWorld GameWorld_0;

	// Token: 0x04006343 RID: 25411
	[NonSerialized]
	public PlayerLoopSystem PlayerLoopSystem_0;

	// Token: 0x04006344 RID: 25412
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006345 RID: 25413
	[NonSerialized]
	public GClass1513 Gclass1513_0;
}
