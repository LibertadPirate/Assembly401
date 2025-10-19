using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000283 RID: 643
public class BotDeadBodyWork : GClass429
{
	// Token: 0x14000028 RID: 40
	// (add) Token: 0x06001137 RID: 4407 RVA: 0x002AC468 File Offset: 0x002AA668
	// (remove) Token: 0x06001138 RID: 4408 RVA: 0x002AC4A0 File Offset: 0x002AA6A0
	public event Action<float> OnStartLookToBody;

	// Token: 0x17000408 RID: 1032
	// (get) Token: 0x06001139 RID: 4409 RVA: 0x001812C0 File Offset: 0x0017F4C0
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Patrol.DEAD_BODY_LOOK_PERIOD;
		}
	}

	// Token: 0x17000409 RID: 1033
	// (get) Token: 0x0600113A RID: 4410 RVA: 0x001812DC File Offset: 0x0017F4DC
	// (set) Token: 0x0600113B RID: 4411 RVA: 0x001812E4 File Offset: 0x0017F4E4
	public bool ShallUse { get; set; }

	// Token: 0x1700040A RID: 1034
	// (get) Token: 0x0600113C RID: 4412 RVA: 0x001812ED File Offset: 0x0017F4ED
	public bool Boolean_0
	{
		get
		{
			return this.IsStay && !this.LookInProgress;
		}
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x002AC4D8 File Offset: 0x002AA6D8
	public BotDeadBodyWork(BotOwner owner) : base(owner)
	{
		float b = 0.3f;
		float a = 0.15f;
		float x = GClass856.Random(0.15f, b) * Mathf.Sign(GClass856.Random(-1f, 1f));
		float z = GClass856.Random(a, b) * Mathf.Sign(GClass856.Random(-1f, 1f));
		this.CachedOffset = new Vector3(x, 0f, z);
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x002AC578 File Offset: 0x002AA778
	public static void LookToLoot(BotOwner bot, Vector3 posLoot)
	{
		Vector3 vector = posLoot - bot.Position;
		if (GClass369.SDistHorizontal(vector) > 0.0225f)
		{
			vector = GClass855.NormalizeFastSelf(vector);
			if (vector.y > 0f)
			{
				vector.y = -0.01f;
				vector = GClass855.NormalizeFastSelf(vector);
			}
			bot.Steering.LookToDirection(vector);
		}
	}

	// Token: 0x0600113F RID: 4415 RVA: 0x002AC5D4 File Offset: 0x002AA7D4
	public void method_0(GClass386 body)
	{
		this.LookInProgress = true;
		if (body != null)
		{
			EPlayerSide side = body.Side;
			if (side - EPlayerSide.Usec > 1)
			{
				if (side == EPlayerSide.Savage)
				{
					ETagStatus value = (ETagStatus)0;
					if (body.Player != null && body.Player.AIData.IsAI)
					{
						value = BotSettingsRepoClass.GetPhraseTagFromRole(body.Player.AIData.BotOwner.Profile.Info.Settings.Role);
					}
					this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnFriendlyDown, false, new ETagStatus?(value));
				}
			}
			else
			{
				this.BotOwner_0.BotTalk.Say(EPhraseTrigger.EnemyDown, false, null);
			}
		}
		EDeadBodyWorkWay how_WORK_OVER_DEAD_BODY = (EDeadBodyWorkWay)this.BotOwner_0.Settings.FileSettings.Mind.HOW_WORK_OVER_DEAD_BODY;
		float num = this.Single_0 * 2f + 8f;
		if (how_WORK_OVER_DEAD_BODY != EDeadBodyWorkWay.UseSurgicalKit)
		{
			if (how_WORK_OVER_DEAD_BODY != EDeadBodyWorkWay.LootBody)
			{
				this.method_6();
				this.CurLookState = BotDeadBodyWork.ELookState.Exit;
				this.method_1(num);
			}
			else
			{
				this.CurLookState = BotDeadBodyWork.ELookState.Initial;
			}
		}
		else
		{
			this.method_7();
			this.CurLookState = BotDeadBodyWork.ELookState.Exit;
			this.method_1(num);
		}
		Action<float> onStartLookToBody = this.OnStartLookToBody;
		if (onStartLookToBody == null)
		{
			return;
		}
		onStartLookToBody(num);
	}

	// Token: 0x06001140 RID: 4416 RVA: 0x00181302 File Offset: 0x0017F502
	public void method_1(float pTime)
	{
		this.UnpauseTime = Time.time + pTime;
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x002AC704 File Offset: 0x002AA904
	public void method_2()
	{
		if (this.UnpauseTime > 0f)
		{
			if (Time.time < this.UnpauseTime)
			{
				return;
			}
			this.UnpauseTime = -1f;
		}
		float deadbodywork_INITIAL_DELAY = this.BotOwner_0.Settings.FileSettings.Mind.DEADBODYWORK_INITIAL_DELAY;
		float deadbodywork_CHECK_ITEMS_DELAY = this.BotOwner_0.Settings.FileSettings.Mind.DEADBODYWORK_CHECK_ITEMS_DELAY;
		float deadbodywork_MOVE_ITEMS_DELAY = this.BotOwner_0.Settings.FileSettings.Mind.DEADBODYWORK_MOVE_ITEMS_DELAY;
		float deadbodywork_DROP_ITEMS_DELAY = this.BotOwner_0.Settings.FileSettings.Mind.DEADBODYWORK_DROP_ITEMS_DELAY;
		InventoryController inventoryController = this.BotOwner_0.GetPlayer.InventoryController;
		InventoryEquipment equipment = inventoryController.Inventory.Equipment;
		InventoryEquipment equipment2 = this.ActiveBody.Player.InventoryController.Inventory.Equipment;
		switch (this.CurLookState)
		{
		case BotDeadBodyWork.ELookState.Initial:
			this.method_1(deadbodywork_INITIAL_DELAY);
			this.CurLookState = BotDeadBodyWork.ELookState.LootWeapon;
			return;
		case BotDeadBodyWork.ELookState.LootWeapon:
		{
			this.ItemsCache.Clear();
			Item containedItem = equipment2.GetSlot(EquipmentSlot.FirstPrimaryWeapon).ContainedItem;
			if (containedItem != null)
			{
				this.ItemsCache.Add(containedItem);
			}
			Item containedItem2 = equipment2.GetSlot(EquipmentSlot.SecondPrimaryWeapon).ContainedItem;
			if (containedItem2 != null)
			{
				this.ItemsCache.Add(containedItem2);
			}
			Item containedItem3 = equipment2.GetSlot(EquipmentSlot.Holster).ContainedItem;
			if (containedItem3 != null)
			{
				this.ItemsCache.Add(containedItem3);
			}
			for (int i = 0; i < this.ItemsCache.Count; i++)
			{
				Item item = this.ItemsCache[i];
				ItemAddress itemAddress = this.BotOwner_0.GetPlayer.InventoryController.FindSlotToPickUp(item);
				if (itemAddress != null)
				{
					GStruct154<GClass3411> value = InteractionsHandlerClass.Move(item, itemAddress, inventoryController, true);
					if (value.Succeeded)
					{
						inventoryController.TryRunNetworkTransaction(value, null);
						this.method_1(deadbodywork_MOVE_ITEMS_DELAY);
						IL_1F0:
						this.CurLookState = BotDeadBodyWork.ELookState.CheckBackpack;
						return;
					}
				}
			}
			goto IL_1F0;
		}
		case BotDeadBodyWork.ELookState.CheckBackpack:
		{
			Slot slot = equipment.GetSlot(EquipmentSlot.Backpack);
			if (slot.ContainedItem == null)
			{
				Item containedItem4 = equipment2.GetSlot(EquipmentSlot.Backpack).ContainedItem;
				if (containedItem4 != null)
				{
					GStruct154<GClass3411> value2 = InteractionsHandlerClass.Move(containedItem4, slot.CreateItemAddress(), inventoryController, true);
					if (value2.Succeeded)
					{
						inventoryController.TryRunNetworkTransaction(value2, null);
						this.method_1(deadbodywork_MOVE_ITEMS_DELAY);
					}
				}
			}
			this.CurLookState = BotDeadBodyWork.ELookState.LootAllCalculations;
			return;
		}
		case BotDeadBodyWork.ELookState.LootAllCalculations:
		{
			this.ItemsCache.Clear();
			this.ContainersCache.Clear();
			CompoundItem compoundItem = equipment2.GetSlot(EquipmentSlot.Backpack).ContainedItem as CompoundItem;
			if (compoundItem != null)
			{
				this.ContainersCache.Add(compoundItem);
			}
			CompoundItem compoundItem2 = equipment2.GetSlot(EquipmentSlot.TacticalVest).ContainedItem as CompoundItem;
			if (compoundItem2 != null)
			{
				this.ContainersCache.Add(compoundItem2);
			}
			CompoundItem compoundItem3 = equipment2.GetSlot(EquipmentSlot.Pockets).ContainedItem as CompoundItem;
			if (compoundItem3 != null)
			{
				this.ContainersCache.Add(compoundItem3);
			}
			for (int j = 0; j < this.ContainersCache.Count; j++)
			{
				this.ContainersCache[j].GetAllAssembledItems(this.ItemsCache);
			}
			for (int k = this.ItemsCache.Count - 1; k >= 0; k--)
			{
				if (this.ItemsCache[k] is SearchableItemItemClass)
				{
					this.ItemsCache.RemoveAt(k);
				}
			}
			if (this.ItemsCache.Count > 1)
			{
				this.WeightedItems.Clear();
				for (int l = 0; l < this.ItemsCache.Count; l++)
				{
					Item item2 = this.ItemsCache[l];
					XYCellSizeStruct xycellSizeStruct = item2.CalculateCellSize();
					int num = item2.Template.CreditsPrice / (xycellSizeStruct.X * xycellSizeStruct.Y);
					float item3 = Mathf.Pow(GClass856.Random(0f, 1f), 1f / (float)num);
					this.WeightedItems.Add(new ValueTuple<float, Item>(item3, item2));
				}
				this.WeightedItems.Sort(new Comparison<ValueTuple<float, Item>>(BotDeadBodyWork.Class183.class183_0.method_0));
				this.ItemsCache.Clear();
				for (int m = 0; m < this.WeightedItems.Count; m++)
				{
					this.ItemsCache.Add(this.WeightedItems[m].Item2);
				}
			}
			this.TakeItemsLeft = GClass856.RandomInclude(1, this.ItemsCache.Count);
			if (this.TakeItemsLeft != 0 && this.ItemsCache.Count != 0)
			{
				this.ContainersCache.Clear();
				compoundItem = (equipment.GetSlot(EquipmentSlot.Backpack).ContainedItem as CompoundItem);
				if (compoundItem != null)
				{
					this.ContainersCache.Add(compoundItem);
				}
				compoundItem2 = (equipment.GetSlot(EquipmentSlot.TacticalVest).ContainedItem as CompoundItem);
				if (compoundItem2 != null)
				{
					this.ContainersCache.Add(compoundItem2);
				}
				compoundItem3 = (equipment.GetSlot(EquipmentSlot.Pockets).ContainedItem as CompoundItem);
				if (compoundItem3 != null)
				{
					this.ContainersCache.Add(compoundItem3);
				}
				this.CurItemIndex = 0;
				this.CurLookState = BotDeadBodyWork.ELookState.LootAllItemsMoving;
				this.method_1(deadbodywork_CHECK_ITEMS_DELAY);
				return;
			}
			this.CurLookState = (GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Patrol.DEAD_BODY_DROP_ITEM_PROBABILITY) ? BotDeadBodyWork.ELookState.DropBodyVest : BotDeadBodyWork.ELookState.Exit);
			return;
		}
		case BotDeadBodyWork.ELookState.LootAllItemsMoving:
			if (this.MoveItemTask != null)
			{
				if (!this.MoveItemTask.IsCompleted)
				{
					this.method_1(1f);
					return;
				}
				if (this.MoveItemTask.Result.Succeed)
				{
					this.TakeItemsLeft--;
				}
				this.CurItemIndex++;
				this.MoveItemTask = null;
			}
			if (this.CurItemIndex < this.ItemsCache.Count && this.TakeItemsLeft > 0)
			{
				GStruct154<GInterface424> value3 = InteractionsHandlerClass.QuickFindAppropriatePlace(this.ItemsCache[this.CurItemIndex], inventoryController, this.ContainersCache, InteractionsHandlerClass.EMoveItemOrder.PickUp, true);
				if (value3.Succeeded)
				{
					this.MoveItemTask = inventoryController.TryRunNetworkTransaction(value3, null);
					this.method_1(deadbodywork_MOVE_ITEMS_DELAY);
				}
				this.CurItemIndex++;
				return;
			}
			this.CurLookState = (GClass856.IsTrue100(this.BotOwner_0.Settings.FileSettings.Patrol.DEAD_BODY_DROP_ITEM_PROBABILITY) ? BotDeadBodyWork.ELookState.DropBodyVest : BotDeadBodyWork.ELookState.Exit);
			return;
		case BotDeadBodyWork.ELookState.DropBodyVest:
		{
			Item containedItem5 = equipment2.GetSlot(EquipmentSlot.TacticalVest).ContainedItem;
			this.CurLookState = BotDeadBodyWork.ELookState.DropBodyBackpack;
			if (containedItem5 != null)
			{
				inventoryController.ThrowItem(containedItem5, false, null);
				this.method_1(deadbodywork_DROP_ITEMS_DELAY);
				return;
			}
			break;
		}
		case BotDeadBodyWork.ELookState.DropBodyBackpack:
		{
			Item containedItem6 = equipment2.GetSlot(EquipmentSlot.Backpack).ContainedItem;
			this.CurLookState = BotDeadBodyWork.ELookState.Exit;
			if (containedItem6 != null)
			{
				inventoryController.ThrowItem(containedItem6, false, null);
				this.method_1(deadbodywork_DROP_ITEMS_DELAY);
				return;
			}
			break;
		}
		case BotDeadBodyWork.ELookState.Exit:
			this.LookInProgress = false;
			this.BotOwner_0.WeaponManager.Grenades.SetDirty();
			break;
		default:
			return;
		}
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x00181311 File Offset: 0x0017F511
	public void Activate()
	{
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x00181313 File Offset: 0x0017F513
	public void UpdateCheck()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Patrol.CAN_LOOK_TO_DEADBODIES)
		{
			return;
		}
		if (this.ShallUse)
		{
			this.method_3();
			return;
		}
		this.method_4();
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x002ACDC4 File Offset: 0x002AAFC4
	public void ManualUpdate()
	{
		float num;
		if (this.IsClose(out num))
		{
			if (!this.IsStay)
			{
				this.method_0(this.ActiveBody);
				this.IsStay = true;
			}
			else
			{
				this.method_2();
			}
			this.BotOwner_0.SetPose(0f);
			BotDeadBodyWork.LookToLoot(this.BotOwner_0, this.ActiveBody.Position);
			return;
		}
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
		this.method_9();
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x002ACE4C File Offset: 0x002AB04C
	public bool IsClose(out float dist)
	{
		if (this.NextCheckClose < Time.time)
		{
			this.NextCheckClose = Time.time + 2f;
			Vector3 vector = this.BotOwner_0.Position - this.ActiveBody.Position;
			float y = vector.y;
			vector.y = 0f;
			dist = vector.magnitude;
			this.LastBodyDistCheck = dist;
			this.LastDesicion = (dist < 1.7f && Mathf.Abs(y) < 1.3f);
			return this.LastDesicion;
		}
		dist = this.LastBodyDistCheck;
		return this.LastDesicion;
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x002ACEEC File Offset: 0x002AB0EC
	public void method_3()
	{
		if (this.Boolean_0)
		{
			this.BotOwner_0.BotsGroup.DeadBodiesController.RemoveBody(this.ActiveBody);
			this.method_5();
			return;
		}
		if (this.NextShallStopCheck < Time.time)
		{
			this.NextShallStopCheck = Time.time + 3f;
			float num;
			this.IsClose(out num);
			if (num > this.BotOwner_0.Settings.FileSettings.Patrol.DEAD_BODY_LEAVE_DIST)
			{
				this.method_5();
			}
		}
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x002ACF70 File Offset: 0x002AB170
	public void method_4()
	{
		if (this.NextCheckBody < Time.time)
		{
			this.NextCheckBody = Time.time + 3f;
			this.Bodies = this.BotOwner_0.BotsGroup.DeadBodiesController.BodiesByGroup(this.BotOwner_0.BotsGroup);
			if (this.Bodies.Count > 0)
			{
				int nearEntity = GClass369.GetNearEntity<GClass386>(this.BotOwner_0.Position, this.Bodies);
				GClass386 gclass = this.Bodies[nearEntity];
				if (GClass369.IsPointInsideDangerZone(this.BotOwner_0, gclass.BodyPosition))
				{
					return;
				}
				if (!gclass.IsOnNavMesh)
				{
					return;
				}
				Vector3[] array;
				if (BotPathFinderClass.FindPath(this.BotOwner_0.Position, gclass.BodyPosition, out array) && gclass.IsFreeFor(this.BotOwner_0) && (gclass.Position - this.BotOwner_0.Position).magnitude < this.BotOwner_0.Settings.FileSettings.Patrol.DEAD_BODY_SEE_DIST)
				{
					this.ActiveBody = gclass;
					this.ActiveBody.SetUnderWork(this.BotOwner_0);
					this.ShallUse = true;
				}
			}
		}
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x002AD098 File Offset: 0x002AB298
	public void method_5()
	{
		if (this.ActiveBody != null)
		{
			this.BotOwner_0.BotsGroup.DeadBodiesController.RemoveBody(this.ActiveBody);
		}
		this.ActiveBody = null;
		this.ShallUse = false;
		this.IsStay = false;
		this.LookInProgress = false;
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x00181347 File Offset: 0x0017F547
	public void method_6()
	{
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x002AD0E4 File Offset: 0x002AB2E4
	public void method_7()
	{
		if (this.BotOwner_0.Medecine.SurgicalKit.HaveSmth2Use)
		{
			this.BotOwner_0.Medecine.SurgicalKit.SetRandomPartToHeal();
			this.BotOwner_0.Medecine.SurgicalKit.ApplyToCurrentPart(new Action(this.method_8));
		}
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x00181349 File Offset: 0x0017F549
	public void method_8()
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			return;
		}
		this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 3f, new Action(this.method_10));
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x002AD140 File Offset: 0x002AB340
	public void method_9()
	{
		if (this.BotOwner_0.HasPathAndNotComplete)
		{
			this.BotOwner_0.Steering.LookToMovingDirection();
		}
		if (this.NextPosibleGo < Time.time)
		{
			this.NextPosibleGo = Time.time + 6f;
			Vector3 a = this.ActiveBody.Position + this.CachedOffset;
			Vector3 b = GClass855.NormalizeFastSelf(a - this.BotOwner_0.Position);
			Vector3 position = a - b;
			if (this.BotOwner_0.GoToPoint(position, true, -1f, false, false, true, false, false) != NavMeshPathStatus.PathComplete)
			{
				this.method_5();
			}
		}
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x002AD1DC File Offset: 0x002AB3DC
	[CompilerGenerated]
	public void method_10()
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			return;
		}
		if (this.BotOwner_0.Medecine.SurgicalKit.HaveSmth2Use)
		{
			this.BotOwner_0.Medecine.SurgicalKit.SetRandomPartToHeal();
			this.BotOwner_0.Medecine.SurgicalKit.ApplyToCurrentPart(null);
		}
	}

	// Token: 0x04000D89 RID: 3465
	[NonSerialized]
	public const float MOVEITEM_TRANSACTION_DELAY = 1f;

	// Token: 0x04000D8A RID: 3466
	[NonSerialized]
	public List<GClass386> Bodies;

	// Token: 0x04000D8B RID: 3467
	[NonSerialized]
	public float NextCheckClose;

	// Token: 0x04000D8C RID: 3468
	[NonSerialized]
	public float NextPosibleGo;

	// Token: 0x04000D8D RID: 3469
	[NonSerialized]
	public float NextCheckBody = 20f;

	// Token: 0x04000D8E RID: 3470
	[NonSerialized]
	public float NextShallStopCheck;

	// Token: 0x04000D8F RID: 3471
	[NonSerialized]
	public float LastBodyDistCheck;

	// Token: 0x04000D90 RID: 3472
	[NonSerialized]
	public float LeaveBodyTime;

	// Token: 0x04000D91 RID: 3473
	[NonSerialized]
	public bool LookInProgress;

	// Token: 0x04000D92 RID: 3474
	[NonSerialized]
	public bool LastDesicion;

	// Token: 0x04000D93 RID: 3475
	[NonSerialized]
	public GClass386 ActiveBody;

	// Token: 0x04000D94 RID: 3476
	[NonSerialized]
	public bool IsStay;

	// Token: 0x04000D95 RID: 3477
	[NonSerialized]
	public BotDeadBodyWork.ELookState CurLookState;

	// Token: 0x04000D96 RID: 3478
	[NonSerialized]
	public float UnpauseTime;

	// Token: 0x04000D97 RID: 3479
	[NonSerialized]
	public List<Item> ItemsCache = new List<Item>(32);

	// Token: 0x04000D98 RID: 3480
	[NonSerialized]
	public List<CompoundItem> ContainersCache = new List<CompoundItem>(4);

	// Token: 0x04000D99 RID: 3481
	[TupleElementNames(new string[]
	{
		"Weight",
		"Item"
	})]
	[NonSerialized]
	public List<ValueTuple<float, Item>> WeightedItems = new List<ValueTuple<float, Item>>(32);

	// Token: 0x04000D9A RID: 3482
	[NonSerialized]
	public int TakeItemsLeft;

	// Token: 0x04000D9B RID: 3483
	[NonSerialized]
	public int CurItemIndex;

	// Token: 0x04000D9C RID: 3484
	[NonSerialized]
	public Task<IResult> MoveItemTask;

	// Token: 0x04000D9D RID: 3485
	[NonSerialized]
	public Vector3 CachedOffset;

	// Token: 0x04000D9F RID: 3487
	public const float LOOK_TO_CLOSE_SAFE_SDIST = 0.0225f;

	// Token: 0x0200226B RID: 8811
	public enum ELookState
	{
		// Token: 0x0400D0AC RID: 53420
		Initial,
		// Token: 0x0400D0AD RID: 53421
		LootWeapon,
		// Token: 0x0400D0AE RID: 53422
		CheckBackpack,
		// Token: 0x0400D0AF RID: 53423
		LootAllCalculations,
		// Token: 0x0400D0B0 RID: 53424
		LootAllItemsMoving,
		// Token: 0x0400D0B1 RID: 53425
		DropBodyVest,
		// Token: 0x0400D0B2 RID: 53426
		DropBodyBackpack,
		// Token: 0x0400D0B3 RID: 53427
		Exit
	}

	// Token: 0x0200226C RID: 8812
	[CompilerGenerated]
	[Serializable]
	public class Class183
	{
		// Token: 0x06010E3E RID: 69182 RVA: 0x0022FAAE File Offset: 0x0022DCAE
		public int method_0([TupleElementNames(new string[]
		{
			"Weight",
			"Item"
		})] ValueTuple<float, Item> a, [TupleElementNames(new string[]
		{
			"Weight",
			"Item"
		})] ValueTuple<float, Item> b)
		{
			return -1 * a.Item1.CompareTo(b.Item1);
		}

		// Token: 0x0400D0B4 RID: 53428
		public static readonly BotDeadBodyWork.Class183 class183_0 = new BotDeadBodyWork.Class183();

		// Token: 0x0400D0B5 RID: 53429
		[TupleElementNames(new string[]
		{
			"Weight",
			"Item"
		})]
		public static Comparison<ValueTuple<float, Item>> comparison_0;
	}
}
