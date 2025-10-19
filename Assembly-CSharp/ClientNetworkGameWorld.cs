using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x02000775 RID: 1909
public class ClientNetworkGameWorld : ClientGameWorld
{
	// Token: 0x06003F89 RID: 16265 RVA: 0x0036A760 File Offset: 0x00368960
	public override LootItem CreateLootWithRigidbody(GameObject lootObject, Item item, string objectName, bool randomRotation, MongoID[] validProfiles, out BoxCollider objectCollider, bool syncable = true, bool performPickUpValidation = true, float makeVisibleAfterDelay = 0f)
	{
		LootItem result;
		if (syncable)
		{
			result = ObservedLootItem.CreateLootWithRigidbody(lootObject, item, objectName, this, randomRotation, validProfiles, out objectCollider, performPickUpValidation, makeVisibleAfterDelay);
		}
		else
		{
			result = base.CreateLootWithRigidbody(lootObject, item, objectName, randomRotation, validProfiles, out objectCollider, true, performPickUpValidation, makeVisibleAfterDelay);
		}
		return result;
	}

	// Token: 0x06003F8A RID: 16266 RVA: 0x0036A7A0 File Offset: 0x003689A0
	public override void RegisterPlayer(IPlayer iPlayer)
	{
		ObservedPlayerView observedPlayerView = iPlayer as ObservedPlayerView;
		if (observedPlayerView != null)
		{
			this.allObservedPlayersByID[observedPlayerView.ProfileId] = observedPlayerView;
			this.AllAlivePlayerBridges[observedPlayerView.ProfileId] = new GClass1711(observedPlayerView);
		}
		base.RegisterPlayer(iPlayer);
	}

	// Token: 0x06003F8B RID: 16267 RVA: 0x001A1E8F File Offset: 0x001A008F
	public override void PlantTripwire(Item item1, string profileId, Vector3 fromPosition, Vector3 toPosition)
	{
	}

	// Token: 0x06003F8C RID: 16268 RVA: 0x001A1E91 File Offset: 0x001A0091
	public override void TriggerTripwire(TripwireSynchronizableObject tripwire)
	{
	}

	// Token: 0x06003F8D RID: 16269 RVA: 0x001A1E93 File Offset: 0x001A0093
	public override void DeActivateTripwire(TripwireSynchronizableObject tripwire)
	{
	}

	// Token: 0x06003F8E RID: 16270 RVA: 0x001A1E95 File Offset: 0x001A0095
	public override Task InitLevel(ItemFactoryClass itemFactory, ObjectsFactoryDataClass config, bool loadBundlesAndCreatePools = true, List<ResourceKey> resources = null, IProgress<LoadingProgressStruct> progress = null, CancellationToken ct = default(CancellationToken))
	{
		base.TriggersEmitter = new GClass3595();
		return base.InitLevel(itemFactory, config, loadBundlesAndCreatePools, resources, progress, ct);
	}

	// Token: 0x06003F8F RID: 16271 RVA: 0x001A1EB1 File Offset: 0x001A00B1
	public override GrenadeFactoryClass CreateGrenadeFactory()
	{
		return new ClientNetworkGrenadeFactoryClass();
	}

	// Token: 0x06003F90 RID: 16272 RVA: 0x001A1EB8 File Offset: 0x001A00B8
	public override bool IsLocalGame()
	{
		return false;
	}

	// Token: 0x06003F91 RID: 16273 RVA: 0x001A1EBB File Offset: 0x001A00BB
	public override void OnDestroy()
	{
		GClass3091.instance.Shutdown();
		base.OnDestroy();
	}
}
