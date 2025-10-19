using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000424 RID: 1060
public class PatrolLootPointsData : GClass429
{
	// Token: 0x170005AC RID: 1452
	// (get) Token: 0x0600228A RID: 8842 RVA: 0x0018DBF6 File Offset: 0x0018BDF6
	public AILootPoint CachedLootPoint
	{
		get
		{
			return this.CachedLootPoint_1;
		}
	}

	// Token: 0x170005AD RID: 1453
	// (get) Token: 0x0600228B RID: 8843 RVA: 0x0018DBFE File Offset: 0x0018BDFE
	public AILootPointsCluster TargetLootCluster
	{
		get
		{
			return this.TargetLootCluster_1;
		}
	}

	// Token: 0x170005AE RID: 1454
	// (get) Token: 0x0600228C RID: 8844 RVA: 0x0018DC06 File Offset: 0x0018BE06
	public float BeginLootClusterTime
	{
		get
		{
			return this.BeginLootClusterTime_1;
		}
	}

	// Token: 0x0600228D RID: 8845 RVA: 0x0018DC0E File Offset: 0x0018BE0E
	public PatrolLootPointsData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600228E RID: 8846 RVA: 0x0018DC43 File Offset: 0x0018BE43
	public bool HaveActions(float maxFarSDist = 400f, int voxelsRadius = 1)
	{
		return this.HaveActions(this.BotOwner_0.Position, maxFarSDist, voxelsRadius);
	}

	// Token: 0x0600228F RID: 8847 RVA: 0x0030217C File Offset: 0x0030037C
	public bool HaveActions(Vector3 positionToSearch, float maxFarSDist = 400f, int voxelsRadius = 1)
	{
		if (this.CachedLootPoint_1 == null)
		{
			this.UpdateFindNextLootPoint(positionToSearch, maxFarSDist, voxelsRadius);
			return false;
		}
		if (!this.CachedLootPoint_1.IsFree(this.BotOwner_0.Id))
		{
			this.method_0(PatrolLootPointsData.EAIDropLootPointCause.NotFree);
			return false;
		}
		if (this.BotOwner_0.SDistTo(this.CachedLootPoint_1.Position) > maxFarSDist)
		{
			this.method_0(PatrolLootPointsData.EAIDropLootPointCause.Dist);
			return false;
		}
		this.CachedLootPoint_1.LockFor(this.BotOwner_0.Id, 3f);
		return true;
	}

	// Token: 0x06002290 RID: 8848 RVA: 0x003021FC File Offset: 0x003003FC
	public void CheckWantLeave()
	{
		if (!this.AtPointNow)
		{
			return;
		}
		if (Time.time - this.LastTimeToPoint > this.StayAtPointPeriod)
		{
			if (this.CurrentPointHasItemsBeforeLooting)
			{
				if (!this.LootingNow)
				{
					this.LootingNow = true;
					return;
				}
			}
			else
			{
				this.method_0(PatrolLootPointsData.EAIDropLootPointCause.Period);
				this.NextCheck = Time.time + GClass856.Random(this.BotOwner_0.Settings.FileSettings.Patrol.STAY_AFTER_LOOT_TIME_MIN, this.BotOwner_0.Settings.FileSettings.Patrol.STAY_AFTER_LOOT_TIME_MAX);
			}
		}
	}

	// Token: 0x06002291 RID: 8849 RVA: 0x0018DC58 File Offset: 0x0018BE58
	public bool ReadyForNextCheck()
	{
		return this.NextCheck <= Time.time;
	}

	// Token: 0x06002292 RID: 8850 RVA: 0x0030228C File Offset: 0x0030048C
	public void method_0(PatrolLootPointsData.EAIDropLootPointCause cause)
	{
		if (this.CachedLootPoint_1 != null)
		{
			this.Visited.Add(this.CachedLootPoint_1.Id);
			this.LastCachedLootPoint = this.CachedLootPoint_1;
		}
		this.Cause = cause;
		this.TimeDropVisited = Time.time + 30f;
		this.CachedLootPoint_1 = null;
		this.AtPointNow = false;
	}

	// Token: 0x06002293 RID: 8851 RVA: 0x0018DC6A File Offset: 0x0018BE6A
	public void UpdateFindNextLootPoint(float maxFarSDist = 400f, int voxelsRadius = 1)
	{
		this.UpdateFindNextLootPoint(this.BotOwner_0.Position, maxFarSDist, voxelsRadius);
	}

	// Token: 0x06002294 RID: 8852 RVA: 0x003022EC File Offset: 0x003004EC
	public void UpdateFindNextLootPoint(Vector3 pointToSearch, float maxFarSDist = 400f, int voxelsRadius = 1)
	{
		if (this.NextCheck > Time.time)
		{
			return;
		}
		if (this.TimeDropVisited < Time.time && this.Visited.Count > 12)
		{
			this.Visited.Clear();
		}
		this.NextCheck = Time.time + GClass856.Random(5f, 6f);
		foreach (NavGraphVoxelSimple navGraphVoxelSimple in this.BotOwner_0.VoxelesPersonalData.GetVoxelesExtended(pointToSearch, voxelsRadius, false))
		{
			foreach (AILootPoint ailootPoint in navGraphVoxelSimple.LootPoints)
			{
				if (!this.Visited.Contains(ailootPoint.Id) && ailootPoint.IsFree(this.BotOwner_0.Id) && ailootPoint.CorePointInGame.ConnectionGroupId == this.BotOwner_0.StartCorePoint.ConnectionGroupId && (!this.BotOwner_0.Settings.FileSettings.Patrol.USE_REAL_LOOTING || !ailootPoint.Empty()) && (this.Cause != PatrolLootPointsData.EAIDropLootPointCause.Dist || this.LastCachedLootPoint == null || (this.LastCachedLootPoint.Position - ailootPoint.Position).sqrMagnitude >= 4f) && pointToSearch.SqrDistance(ailootPoint.Position) <= maxFarSDist)
				{
					this.CachedLootPoint_1 = ailootPoint;
					if (this.CachedLootPoint_1.CorePointInGame.ConnectionGroupId != this.BotOwner_0.StartCorePoint.ConnectionGroupId && !this.CachedLootPointError)
					{
						this.CachedLootPointError = true;
					}
					this.AtPointNow = false;
					return;
				}
			}
		}
	}

	// Token: 0x06002295 RID: 8853 RVA: 0x003024E8 File Offset: 0x003006E8
	public void ComeToLootPoint()
	{
		if (this.AtPointNow)
		{
			return;
		}
		this.LastTimeToPoint = Time.time;
		this.AtPointNow = true;
		this.CurrentPointHasItemsBeforeLooting = this.method_1(this.CachedLootPoint_1);
		if (this.CurrentPointHasItemsBeforeLooting)
		{
			this.StayAtPointPeriod = (this.BotOwner_0.Settings.FileSettings.Patrol.USE_REAL_LOOTING ? GClass856.Random(3f, 10f) : GClass856.Random(5f, 15f));
		}
		else
		{
			this.StayAtPointPeriod = 0.2f;
		}
		this.Visited.Add(this.CachedLootPoint_1.Id);
	}

	// Token: 0x06002296 RID: 8854 RVA: 0x00302590 File Offset: 0x00300790
	public void BeginLootCluster()
	{
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (!(botOwner == this.BotOwner_0) && botOwner.PatrollingData.LootData.ClusterLootingNow() && botOwner.PatrollingData.LootData.TargetLootCluster == this.TargetLootCluster_1 && !this.TargetLootCluster_1.Looted)
			{
				this.BeginLootClusterTime_1 = botOwner.PatrollingData.LootData.BeginLootClusterTime;
				return;
			}
		}
		this.BeginLootClusterTime_1 = Time.time;
	}

	// Token: 0x06002297 RID: 8855 RVA: 0x0018DC7F File Offset: 0x0018BE7F
	public void StopLootCluster()
	{
		this.BeginLootClusterTime_1 = float.MaxValue;
	}

	// Token: 0x06002298 RID: 8856 RVA: 0x0018DC8C File Offset: 0x0018BE8C
	public bool ClusterLootingNow()
	{
		return this.BeginLootClusterTime_1 < float.MaxValue;
	}

	// Token: 0x06002299 RID: 8857 RVA: 0x00302634 File Offset: 0x00300834
	public void SetTargetLootCluster(AILootPointsCluster targetCluster)
	{
		if (targetCluster != this.TargetLootCluster_1)
		{
			this.BeginLootClusterTime_1 = Time.time;
		}
		this.TargetLootCluster_1 = targetCluster;
		if (this.TargetLootCluster_1 != null && this.TargetLootCluster_1.ConnectionGroup != this.BotOwner_0.StartCorePoint.ConnectionGroupId && !this.ClusterError)
		{
			this.ClusterError = true;
		}
	}

	// Token: 0x0600229A RID: 8858 RVA: 0x00302690 File Offset: 0x00300890
	public bool method_1(AILootPoint lootPoint)
	{
		if (this.CachedLootPoint_1.SpawnedItem != null)
		{
			return true;
		}
		LootableContainer lootableContainer = this.CachedLootPoint_1.LootableContainer;
		bool flag;
		if (lootableContainer == null)
		{
			flag = (null != null);
		}
		else
		{
			TraderControllerClass itemOwner = lootableContainer.ItemOwner;
			flag = (((itemOwner != null) ? itemOwner.RootItem : null) != null);
		}
		if (!flag)
		{
			return false;
		}
		this.AllItemsToLootCache.Clear();
		lootPoint.LootableContainer.ItemOwner.RootItem.GetAllAssembledItemsNonAlloc(this.AllItemsToLootCache);
		this.AllItemsToLootCache.RemoveAll(new Predicate<Item>(PatrolLootPointsData.Class258.class258_0.method_0));
		return this.AllItemsToLootCache.Count > 0;
	}

	// Token: 0x0600229B RID: 8859 RVA: 0x00302734 File Offset: 0x00300934
	public void UpdateLootState()
	{
		if (this.AtPointNow && this.LootingNow)
		{
			if (this.BotOwner_0.Settings.FileSettings.Patrol.USE_REAL_LOOTING)
			{
				this.method_2(this.CachedLootPoint_1);
			}
			else
			{
				this.LootingNow = false;
			}
			if (!this.LootingNow)
			{
				this.method_0(PatrolLootPointsData.EAIDropLootPointCause.Period);
				this.NextCheck = Time.time + GClass856.Random(this.BotOwner_0.Settings.FileSettings.Patrol.STAY_AFTER_LOOT_TIME_MIN, this.BotOwner_0.Settings.FileSettings.Patrol.STAY_AFTER_LOOT_TIME_MAX);
			}
			return;
		}
	}

	// Token: 0x0600229C RID: 8860 RVA: 0x003027E0 File Offset: 0x003009E0
	public void method_2(AILootPoint aiLootPoint)
	{
		if (this.method_5())
		{
			return;
		}
		InventoryController inventoryController = this.BotOwner_0.GetPlayer.InventoryController;
		InventoryEquipment equipment = inventoryController.Inventory.Equipment;
		switch (this.LootState)
		{
		case PatrolLootPointsData.EBotLootState.AssembleAllItemsToLoot:
		{
			this.AllItemsToLootCache.Clear();
			Item item = this.method_4(aiLootPoint);
			if (item == null)
			{
				this.ResetLootState();
				return;
			}
			item.GetAllAssembledItemsNonAlloc(this.AllItemsToLootCache);
			this.AllItemsToLootCache.RemoveAll(new Predicate<Item>(PatrolLootPointsData.Class258.class258_0.method_1));
			if (this.AllItemsToLootCache.Count == 0)
			{
				this.ResetLootState();
				return;
			}
			this.MoveItemIndex = 0;
			this.NotEquipableItemsToLoot.Clear();
			this.LootState = PatrolLootPointsData.EBotLootState.EquipItems;
			return;
		}
		case PatrolLootPointsData.EBotLootState.EquipItems:
			if (!this.method_3(aiLootPoint, ref this.MoveItemIndex, this.AllItemsToLootCache))
			{
				if (this.MoveItemIndex >= this.AllItemsToLootCache.Count)
				{
					this.MoveItemIndex = 0;
					this.method_7(equipment);
					this.LootState = PatrolLootPointsData.EBotLootState.LootItems;
					return;
				}
				Item item2 = this.AllItemsToLootCache[this.MoveItemIndex];
				PatrolLootPointsData.EReplaceOperationResult ereplaceOperationResult = this.method_8(item2, inventoryController);
				if (ereplaceOperationResult != PatrolLootPointsData.EReplaceOperationResult.Success)
				{
					switch (ereplaceOperationResult)
					{
					case PatrolLootPointsData.EReplaceOperationResult.NoPossibleSlotsToEquip:
					case PatrolLootPointsData.EReplaceOperationResult.MoveOperationFailed:
						this.NotEquipableItemsToLoot.Add(item2);
						break;
					}
					this.MoveItemIndex++;
					return;
				}
			}
			break;
		case PatrolLootPointsData.EBotLootState.LootItems:
			if (!this.method_3(aiLootPoint, ref this.MoveItemIndex, this.NotEquipableItemsToLoot))
			{
				if (this.MoveItemIndex < this.NotEquipableItemsToLoot.Count)
				{
					GStruct154<GInterface424> value = InteractionsHandlerClass.QuickFindAppropriatePlace(this.NotEquipableItemsToLoot[this.MoveItemIndex], inventoryController, this.BotContainersCache, InteractionsHandlerClass.EMoveItemOrder.Apply, true);
					if (value.Succeeded)
					{
						this.MoveItemTask = inventoryController.TryRunNetworkTransaction(value, null);
						this.method_6(this.BotOwner_0.Settings.FileSettings.Mind.DEADBODYWORK_MOVE_ITEMS_DELAY);
					}
					else
					{
						this.MoveItemIndex++;
					}
				}
				if (this.MoveItemTask == null && this.LootingNow && this.MoveItemIndex >= this.NotEquipableItemsToLoot.Count)
				{
					this.ResetLootState();
				}
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x0600229D RID: 8861 RVA: 0x00302A0C File Offset: 0x00300C0C
	public bool method_3(AILootPoint aiLootPoint, ref int index, List<Item> itemsList)
	{
		if (this.MoveItemTask == null)
		{
			return false;
		}
		if (!this.MoveItemTask.IsCompleted)
		{
			this.method_6(this.BotOwner_0.Settings.FileSettings.Mind.DEADBODYWORK_MOVE_ITEMS_DELAY);
			return true;
		}
		if (this.MoveItemTask.Result.Succeed && aiLootPoint.Type == EAiLootPointType.Item && index < itemsList.Count && itemsList[index] == aiLootPoint.SpawnedItem)
		{
			aiLootPoint.DisposeSpawnedItem();
		}
		index++;
		this.MoveItemTask = null;
		return false;
	}

	// Token: 0x0600229E RID: 8862 RVA: 0x00302A9C File Offset: 0x00300C9C
	[CanBeNull]
	public Item method_4(AILootPoint aiLootPoint)
	{
		switch (aiLootPoint.Type)
		{
		default:
			return null;
		case EAiLootPointType.Container:
			return aiLootPoint.LootableContainer.ItemOwner.RootItem;
		case EAiLootPointType.Item:
			return aiLootPoint.SpawnedItem;
		}
	}

	// Token: 0x0600229F RID: 8863 RVA: 0x0018DC9B File Offset: 0x0018BE9B
	public bool method_5()
	{
		if (this.UnpauseTime > 0f)
		{
			if (Time.time < this.UnpauseTime)
			{
				return true;
			}
			this.UnpauseTime = -1f;
		}
		return false;
	}

	// Token: 0x060022A0 RID: 8864 RVA: 0x0018DCC7 File Offset: 0x0018BEC7
	public void method_6(float pTime)
	{
		this.UnpauseTime = Time.time + pTime;
	}

	// Token: 0x060022A1 RID: 8865 RVA: 0x00302ADC File Offset: 0x00300CDC
	public void method_7(InventoryEquipment botEquipment)
	{
		this.BotContainersCache.Clear();
		CompoundItem compoundItem = botEquipment.GetSlot(EquipmentSlot.Backpack).ContainedItem as CompoundItem;
		if (compoundItem != null)
		{
			this.BotContainersCache.Add(compoundItem);
		}
		Item containedItem = botEquipment.GetSlot(EquipmentSlot.Backpack).ContainedItem;
	}

	// Token: 0x060022A2 RID: 8866 RVA: 0x00302B24 File Offset: 0x00300D24
	public PatrolLootPointsData.EReplaceOperationResult method_8(Item containerItem, InventoryController botInventoryController)
	{
		Item item;
		ItemAddress itemAddress = botInventoryController.FindEquipmentSlotToReplaceWithBetterItem(containerItem, true, out item);
		if (itemAddress == null)
		{
			if (item != null)
			{
				return PatrolLootPointsData.EReplaceOperationResult.NotSuitableRarityOrPrice;
			}
			return PatrolLootPointsData.EReplaceOperationResult.NoPossibleSlotsToEquip;
		}
		else
		{
			if (item != null)
			{
				botInventoryController.ThrowItem(item, false, null);
				this.method_6(this.BotOwner_0.Settings.FileSettings.Mind.DEADBODYWORK_DROP_ITEMS_DELAY);
			}
			GStruct154<GClass3411> value = InteractionsHandlerClass.Move(containerItem, itemAddress, botInventoryController, true);
			if (value.Succeeded)
			{
				this.MoveItemTask = botInventoryController.TryRunNetworkTransaction(value, null);
				this.method_6(this.BotOwner_0.Settings.FileSettings.Mind.DEADBODYWORK_MOVE_ITEMS_DELAY);
				return PatrolLootPointsData.EReplaceOperationResult.Success;
			}
			return PatrolLootPointsData.EReplaceOperationResult.MoveOperationFailed;
		}
	}

	// Token: 0x060022A3 RID: 8867 RVA: 0x0018DCD6 File Offset: 0x0018BED6
	public void ResetLootState()
	{
		this.CurrentPointHasItemsBeforeLooting = false;
		this.LootingNow = false;
		this.LootState = PatrolLootPointsData.EBotLootState.AssembleAllItemsToLoot;
	}

	// Token: 0x060022A4 RID: 8868 RVA: 0x00302BBC File Offset: 0x00300DBC
	public bool AllGroupWantLootCluster()
	{
		AILootPointsCluster targetLootCluster_ = this.TargetLootCluster_1;
		if (this.BotOwner_0.BotsGroup.BossGroup == null)
		{
			return true;
		}
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			if (this.BotOwner_0.BotsGroup.Member(i).PatrollingData.LootData.TargetLootCluster_1 != targetLootCluster_)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04001896 RID: 6294
	[NonSerialized]
	public const float MAX_FAR_SDIST = 400f;

	// Token: 0x04001897 RID: 6295
	[NonSerialized]
	public const int MIN_COUNT_TO_DROP_VISITED = 12;

	// Token: 0x04001898 RID: 6296
	[NonSerialized]
	public float NextCheck;

	// Token: 0x04001899 RID: 6297
	[NonSerialized]
	public float DropPointTime;

	// Token: 0x0400189A RID: 6298
	[NonSerialized]
	public float LastTimeToPoint;

	// Token: 0x0400189B RID: 6299
	[NonSerialized]
	public float TimeDropVisited;

	// Token: 0x0400189C RID: 6300
	[NonSerialized]
	public float StayAtPointPeriod;

	// Token: 0x0400189D RID: 6301
	[NonSerialized]
	public AILootPoint CachedLootPoint_1;

	// Token: 0x0400189E RID: 6302
	[NonSerialized]
	public AILootPoint LastCachedLootPoint;

	// Token: 0x0400189F RID: 6303
	[NonSerialized]
	public HashSet<int> Visited = new HashSet<int>();

	// Token: 0x040018A0 RID: 6304
	[NonSerialized]
	public bool ClusterError;

	// Token: 0x040018A1 RID: 6305
	[NonSerialized]
	public bool CachedLootPointError;

	// Token: 0x040018A2 RID: 6306
	[NonSerialized]
	public bool AtPointNow;

	// Token: 0x040018A3 RID: 6307
	[NonSerialized]
	public PatrolLootPointsData.EAIDropLootPointCause Cause;

	// Token: 0x040018A4 RID: 6308
	[NonSerialized]
	public AILootPointsCluster TargetLootCluster_1;

	// Token: 0x040018A5 RID: 6309
	[NonSerialized]
	public float BeginLootClusterTime_1;

	// Token: 0x040018A6 RID: 6310
	[NonSerialized]
	public Task<IResult> MoveItemTask;

	// Token: 0x040018A7 RID: 6311
	[NonSerialized]
	public List<CompoundItem> BotContainersCache = new List<CompoundItem>();

	// Token: 0x040018A8 RID: 6312
	[NonSerialized]
	public List<Item> NotEquipableItemsToLoot = new List<Item>();

	// Token: 0x040018A9 RID: 6313
	[NonSerialized]
	public List<Item> AllItemsToLootCache = new List<Item>();

	// Token: 0x040018AA RID: 6314
	[NonSerialized]
	public PatrolLootPointsData.EBotLootState LootState;

	// Token: 0x040018AB RID: 6315
	[NonSerialized]
	public int MoveItemIndex;

	// Token: 0x040018AC RID: 6316
	[NonSerialized]
	public float UnpauseTime;

	// Token: 0x040018AD RID: 6317
	[NonSerialized]
	public bool LootingNow;

	// Token: 0x040018AE RID: 6318
	[NonSerialized]
	public bool CurrentPointHasItemsBeforeLooting;

	// Token: 0x020022C7 RID: 8903
	public enum EAIDropLootPointCause
	{
		// Token: 0x0400D1A0 RID: 53664
		Used,
		// Token: 0x0400D1A1 RID: 53665
		Dist,
		// Token: 0x0400D1A2 RID: 53666
		NotFree,
		// Token: 0x0400D1A3 RID: 53667
		Period
	}

	// Token: 0x020022C8 RID: 8904
	public enum EBotLootState
	{
		// Token: 0x0400D1A5 RID: 53669
		AssembleAllItemsToLoot,
		// Token: 0x0400D1A6 RID: 53670
		EquipItems,
		// Token: 0x0400D1A7 RID: 53671
		LootItems
	}

	// Token: 0x020022C9 RID: 8905
	public enum EReplaceOperationResult
	{
		// Token: 0x0400D1A9 RID: 53673
		Success,
		// Token: 0x0400D1AA RID: 53674
		NoPossibleSlotsToEquip,
		// Token: 0x0400D1AB RID: 53675
		NotSuitableRarityOrPrice,
		// Token: 0x0400D1AC RID: 53676
		MoveOperationFailed
	}

	// Token: 0x020022CA RID: 8906
	[CompilerGenerated]
	[Serializable]
	public class Class258
	{
		// Token: 0x06010F12 RID: 69394 RVA: 0x002304B5 File Offset: 0x0022E6B5
		public bool method_0(Item item)
		{
			return item.QuestItem || !item.CanBePickedUp;
		}

		// Token: 0x06010F13 RID: 69395 RVA: 0x002304CA File Offset: 0x0022E6CA
		public bool method_1(Item item)
		{
			return item.QuestItem || !item.CanBePickedUp;
		}

		// Token: 0x0400D1AD RID: 53677
		public static readonly PatrolLootPointsData.Class258 class258_0 = new PatrolLootPointsData.Class258();

		// Token: 0x0400D1AE RID: 53678
		public static Predicate<Item> predicate_0;

		// Token: 0x0400D1AF RID: 53679
		public static Predicate<Item> predicate_1;
	}
}
