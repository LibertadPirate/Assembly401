using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x0200021F RID: 543
public class BotsPlantedMinesController
{
	// Token: 0x14000010 RID: 16
	// (add) Token: 0x06000D0F RID: 3343 RVA: 0x0029C04C File Offset: 0x0029A24C
	// (remove) Token: 0x06000D10 RID: 3344 RVA: 0x0029C084 File Offset: 0x0029A284
	public event GDelegate3 OnAdd;

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06000D11 RID: 3345 RVA: 0x0029C0BC File Offset: 0x0029A2BC
	// (remove) Token: 0x06000D12 RID: 3346 RVA: 0x0029C0F4 File Offset: 0x0029A2F4
	public event GDelegate3 OnRemove;

	// Token: 0x06000D13 RID: 3347 RVA: 0x0017E441 File Offset: 0x0017C641
	public BotsPlantedMinesController(AICoversData data)
	{
		this.Data = data;
	}

	// Token: 0x06000D14 RID: 3348 RVA: 0x0017E45B File Offset: 0x0017C65B
	public void Activate()
	{
		Singleton<BotEventHandler>.Instance.OnPlantTripwire += this.method_2;
		Singleton<BotEventHandler>.Instance.OnDeactivateTripwire += this.method_0;
	}

	// Token: 0x06000D15 RID: 3349 RVA: 0x0029C12C File Offset: 0x0029A32C
	public void method_0(TripwireSynchronizableObject throwwear)
	{
		PlantedMineAIInfo plantedMineAIInfo;
		if (this.Planted.TryGetValue(throwwear, out plantedMineAIInfo))
		{
			this.Planted.Remove(throwwear);
			plantedMineAIInfo.Deativate();
			GDelegate3 onRemove = this.OnRemove;
			if (onRemove != null)
			{
				onRemove(throwwear, plantedMineAIInfo);
			}
		}
		throwwear.OnDestroyed -= this.method_1;
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x0029C184 File Offset: 0x0029A384
	public void method_1(TripwireSynchronizableObject throwwear)
	{
		PlantedMineAIInfo plantedMineAIInfo;
		if (this.Planted.TryGetValue(throwwear, out plantedMineAIInfo))
		{
			this.Planted.Remove(throwwear);
			plantedMineAIInfo.Deativate();
			GDelegate3 onRemove = this.OnRemove;
			if (onRemove != null)
			{
				onRemove(throwwear, plantedMineAIInfo);
			}
		}
		throwwear.OnDestroyed -= this.method_1;
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x0029C1DC File Offset: 0x0029A3DC
	public void method_2(TripwireSynchronizableObject throwweap, Vector3 position)
	{
		if (throwweap == null)
		{
			return;
		}
		if (this.Planted.ContainsKey(throwweap))
		{
			return;
		}
		NavGraphVoxelSimple voxelSafe = this.Data.GetVoxelSafe(position, false);
		List<NavGraphVoxelSimple> voxelesExtended = this.Data.GetVoxelesExtended((int)voxelSafe.IndexX, (int)voxelSafe.IndexY, (int)voxelSafe.IndexZ, 1, false);
		PlantedMineAIInfo plantedMineAIInfo = new PlantedMineAIInfo(throwweap, position);
		throwweap.OnDestroyed += this.method_1;
		this.Planted.Add(throwweap, plantedMineAIInfo);
		plantedMineAIInfo.Init(voxelesExtended);
		GDelegate3 onAdd = this.OnAdd;
		if (onAdd == null)
		{
			return;
		}
		onAdd(throwweap, plantedMineAIInfo);
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x0017E489 File Offset: 0x0017C689
	public void Dispose()
	{
		Singleton<BotEventHandler>.Instance.OnDeactivateTripwire -= this.method_0;
		Singleton<BotEventHandler>.Instance.OnPlantTripwire -= this.method_2;
	}

	// Token: 0x04000B5D RID: 2909
	[NonSerialized]
	public AICoversData Data;

	// Token: 0x04000B5E RID: 2910
	[NonSerialized]
	public Dictionary<TripwireSynchronizableObject, PlantedMineAIInfo> Planted = new Dictionary<TripwireSynchronizableObject, PlantedMineAIInfo>();
}
