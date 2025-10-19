using System;
using UnityEngine;

// Token: 0x02000696 RID: 1686
public abstract class LayerMaskClass
{
	// Token: 0x060037EA RID: 14314 RVA: 0x0034B874 File Offset: 0x00349A74
	static LayerMaskClass()
	{
		LayerMaskClass.TerrainLowPoly = (1 << LayerMask.NameToLayer("Terrain") | 1 << LayerMaskClass.LowPolyColliderLayer);
		LayerMaskClass.HighPolyWithTerrainMask = (1 << LayerMask.NameToLayer("Terrain") | 1 << LayerMask.NameToLayer("HighPolyCollider"));
		LayerMaskClass.HighPolyWithTerrainMaskAI = (1 << LayerMask.NameToLayer("Terrain") | 1 << LayerMask.NameToLayer("HighPolyCollider") | 1 << LayerMask.NameToLayer("Grass") | 1 << LayerMask.NameToLayer("Foliage"));
		LayerMaskClass.HighPolyWithTerrainNoGrassMask = (1 << LayerMask.NameToLayer("Terrain") | 1 << LayerMask.NameToLayer("HighPolyCollider") | 1 << LayerMask.NameToLayer("Foliage"));
		LayerMaskClass.HighPolyCollider = 1 << LayerMask.NameToLayer("HighPolyCollider");
		LayerMaskClass.PlayerMask = 1 << LayerMaskClass.PlayerLayer;
		LayerMaskClass.Grass = 1 << LayerMask.NameToLayer("Grass");
		LayerMaskClass.Foliage = 1 << LayerMask.NameToLayer("Foliage");
		LayerMaskClass.TerrainLayer = LayerMask.NameToLayer("Terrain");
		LayerMaskClass.TerrainMask = 1 << LayerMaskClass.TerrainLayer;
		LayerMaskClass.layerMask_0 = (LayerMaskClass.HighPolyWithTerrainMask | 1 << LayerMaskClass.HitColliderLayer);
		LayerMaskClass.DefaultLayerMask = 1 << LayerMask.NameToLayer("Default");
		LayerMaskClass.AI = GClass1458.Create(new string[]
		{
			"Foliage",
			"Grass"
		});
		LayerMaskClass.HitColliderMask = 1 << LayerMaskClass.HitColliderLayer;
		LayerMaskClass.PlayerCollisionsMask = GClass1458.GetAllCollisionsLayerMask(LayerMaskClass.PlayerLayer);
		LayerMaskClass.PlayerStaticCollisionsMask = (LayerMaskClass.PlayerCollisionsMask & ~LayerMaskClass.PlayerMask);
		LayerMaskClass.ShellsCollisionsMask = GClass1458.GetAllCollisionsLayerMask(LayerMask.NameToLayer("Shells"));
		LayerMaskClass.PlayerCollisionTestLayer = LayerMask.NameToLayer("PlayerCollisionTest");
		LayerMaskClass.PlayerCollisionTestMask = LayerMask.GetMask(new string[]
		{
			"LowPolyCollider",
			"DoorLowPolyCollider",
			"Terrain",
			"Player"
		});
		LayerMaskClass.GrenadeAffectedMask = LayerMask.GetMask(new string[]
		{
			"Player",
			"Interactive"
		});
		LayerMaskClass.GrenadeObstaclesColliderMask = LayerMask.GetMask(new string[]
		{
			"HighPolyCollider",
			"DoorLowPolyCollider",
			"Terrain"
		});
		LayerMaskClass.PlayerStaticDoorMask = LayerMask.GetMask(new string[]
		{
			"DoorLowPolyCollider"
		});
		LayerMaskClass.DisablerCullingObjectLayer = LayerMask.NameToLayer("DisablerCullingObject");
		LayerMaskClass.DisablerCullingObjectLayerMask = 1 << LayerMaskClass.DisablerCullingObjectLayer;
		LayerMaskClass.DoorLayer = LayerMask.NameToLayer("DoorLowPolyCollider");
		LayerMaskClass.ShellsLayer = LayerMask.NameToLayer("Shells");
		LayerMaskClass.WaterLayer = LayerMask.NameToLayer("Water");
		LayerMaskClass.LootLayer = LayerMask.NameToLayer("Loot");
		LayerMaskClass.LootLayerMask = 1 << LayerMaskClass.LootLayer;
		LayerMaskClass.LootCollisionMask = GClass1458.GetAllCollisionsLayerMask(LayerMaskClass.LootLayer);
		LayerMaskClass.InteractiveLayer = LayerMask.NameToLayer("Interactive");
		LayerMaskClass.InteractiveMask = 1 << LayerMaskClass.InteractiveLayer;
		LayerMaskClass.TriggersLayer = LayerMask.NameToLayer("Triggers");
		LayerMaskClass.TriggersMask = 1 << LayerMaskClass.TriggersLayer;
		LayerMaskClass.TripwireCheckLayerMask = (LayerMaskClass.TerrainLowPoly | 1 << LayerMaskClass.DoorLayer | LayerMaskClass.LootLayerMask | LayerMaskClass.PlayerMask | LayerMaskClass.DefaultLayerMask | LayerMaskClass.HighPolyCollider);
		LayerMaskClass.TripwireCheckLayerMaskNoPlayer = (LayerMaskClass.TerrainLowPoly | 1 << LayerMaskClass.DoorLayer | LayerMaskClass.LootLayerMask | LayerMaskClass.DefaultLayerMask | LayerMaskClass.HighPolyCollider);
		LayerMaskClass.AudioControllerStepLayerMask = LayerMask.GetMask(new string[]
		{
			"Terrain",
			"HighPolyCollider",
			"TransparentCollider",
			"Water"
		});
		LayerMaskClass.WeaponPreview = LayerMask.NameToLayer("Weapon Preview");
		LayerMaskClass.TransparentLayerMask = 1 << LayerMask.NameToLayer("TransparentCollider");
	}

	// Token: 0x060037EB RID: 14315 RVA: 0x0019C021 File Offset: 0x0019A221
	public static int HighPolyAsLayer()
	{
		return LayerMask.NameToLayer("HighPolyCollider");
	}

	// Token: 0x060037EC RID: 14316 RVA: 0x0019C02D File Offset: 0x0019A22D
	public static int LowPolyAsLayer()
	{
		return LayerMask.NameToLayer("LowPolyCollider");
	}

	// Token: 0x04002C03 RID: 11267
	public static readonly LayerMask HighPolyWithTerrainMask;

	// Token: 0x04002C04 RID: 11268
	public static readonly LayerMask HighPolyWithTerrainNoGrassMask;

	// Token: 0x04002C05 RID: 11269
	public static readonly LayerMask PlayerMask;

	// Token: 0x04002C06 RID: 11270
	public static readonly LayerMask HighPolyWithTerrainMaskAI;

	// Token: 0x04002C07 RID: 11271
	public static readonly LayerMask layerMask_0;

	// Token: 0x04002C08 RID: 11272
	public static readonly LayerMask HighPolyCollider;

	// Token: 0x04002C09 RID: 11273
	public static readonly LayerMask TerrainLowPoly;

	// Token: 0x04002C0A RID: 11274
	public static readonly LayerMask TripwireCheckLayerMaskNoPlayer;

	// Token: 0x04002C0B RID: 11275
	public static readonly LayerMask TripwireCheckLayerMask;

	// Token: 0x04002C0C RID: 11276
	public static readonly LayerMask DefaultLayerMask;

	// Token: 0x04002C0D RID: 11277
	public static readonly LayerMask AI;

	// Token: 0x04002C0E RID: 11278
	public static readonly LayerMask Grass;

	// Token: 0x04002C0F RID: 11279
	public static readonly LayerMask Foliage;

	// Token: 0x04002C10 RID: 11280
	public static readonly LayerMask TerrainLayer;

	// Token: 0x04002C11 RID: 11281
	public static readonly LayerMask TerrainMask;

	// Token: 0x04002C12 RID: 11282
	public static readonly LayerMask HitColliderMask;

	// Token: 0x04002C13 RID: 11283
	public static readonly LayerMask PlayerCollisionsMask;

	// Token: 0x04002C14 RID: 11284
	public static readonly LayerMask PlayerStaticDoorMask;

	// Token: 0x04002C15 RID: 11285
	public static readonly LayerMask PlayerStaticCollisionsMask;

	// Token: 0x04002C16 RID: 11286
	public static readonly LayerMask ShellsCollisionsMask;

	// Token: 0x04002C17 RID: 11287
	public static readonly LayerMask PlayerCollisionTestMask;

	// Token: 0x04002C18 RID: 11288
	public static readonly LayerMask GrenadeAffectedMask;

	// Token: 0x04002C19 RID: 11289
	public static readonly LayerMask GrenadeObstaclesColliderMask;

	// Token: 0x04002C1A RID: 11290
	public static readonly LayerMask WaterLayer;

	// Token: 0x04002C1B RID: 11291
	public static readonly LayerMask LootLayerMask;

	// Token: 0x04002C1C RID: 11292
	public static readonly LayerMask LootLayer;

	// Token: 0x04002C1D RID: 11293
	public static readonly LayerMask InteractiveMask;

	// Token: 0x04002C1E RID: 11294
	public static readonly LayerMask InteractiveLayer;

	// Token: 0x04002C1F RID: 11295
	public static readonly LayerMask LootCollisionMask;

	// Token: 0x04002C20 RID: 11296
	public static readonly LayerMask TriggersLayer;

	// Token: 0x04002C21 RID: 11297
	public static readonly LayerMask TriggersMask;

	// Token: 0x04002C22 RID: 11298
	public static readonly LayerMask AudioControllerStepLayerMask;

	// Token: 0x04002C23 RID: 11299
	public static readonly LayerMask TransparentLayerMask;

	// Token: 0x04002C24 RID: 11300
	public static readonly int DisablerCullingObjectLayer;

	// Token: 0x04002C25 RID: 11301
	public static readonly int DisablerCullingObjectLayerMask;

	// Token: 0x04002C26 RID: 11302
	public static int PlayerLayer = LayerMask.NameToLayer("Player");

	// Token: 0x04002C27 RID: 11303
	public static int DeadbodyLayer = LayerMask.NameToLayer("Deadbody");

	// Token: 0x04002C28 RID: 11304
	public static int HitColliderLayer = LayerMask.NameToLayer("HitCollider");

	// Token: 0x04002C29 RID: 11305
	public static int DoorLayer;

	// Token: 0x04002C2A RID: 11306
	public static int LowPolyColliderLayer = LayerMask.NameToLayer("LowPolyCollider");

	// Token: 0x04002C2B RID: 11307
	public static LayerMask LowPolyColliderLayerMask = 1 << LayerMaskClass.LowPolyColliderLayer;

	// Token: 0x04002C2C RID: 11308
	public static int ShellsLayer;

	// Token: 0x04002C2D RID: 11309
	public static int PlayerCollisionTestLayer;

	// Token: 0x04002C2E RID: 11310
	public static int WeaponPreview;
}
