using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020003C6 RID: 966
public class BotNightVisionData : GClass429
{
	// Token: 0x1700051D RID: 1309
	// (get) Token: 0x06001F14 RID: 7956 RVA: 0x0018B8DD File Offset: 0x00189ADD
	// (set) Token: 0x06001F15 RID: 7957 RVA: 0x0018B8E5 File Offset: 0x00189AE5
	public bool HaveNightVision { get; set; }

	// Token: 0x1700051E RID: 1310
	// (get) Token: 0x06001F16 RID: 7958 RVA: 0x0018B8EE File Offset: 0x00189AEE
	// (set) Token: 0x06001F17 RID: 7959 RVA: 0x0018B8F6 File Offset: 0x00189AF6
	public bool UsingNow { get; set; }

	// Token: 0x06001F18 RID: 7960 RVA: 0x0018B8FF File Offset: 0x00189AFF
	public BotNightVisionData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001F19 RID: 7961 RVA: 0x002F27A0 File Offset: 0x002F09A0
	public void Activate()
	{
		BotNightVisionData.Struct12 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.botNightVisionData_0 = this;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<BotNightVisionData.Struct12>(ref @struct);
	}

	// Token: 0x06001F1A RID: 7962 RVA: 0x0018B908 File Offset: 0x00189B08
	public float UpdateVision(float distVision)
	{
		if (this.HaveNightVision && this.NightVisionItem.Togglable.On && !this.NightVisionAtPocket)
		{
			return this.BotOwner_0.Settings.FileSettings.Look.NIGHT_VISION_DIST;
		}
		return distVision;
	}

	// Token: 0x06001F1B RID: 7963 RVA: 0x002F27D8 File Offset: 0x002F09D8
	public void ManualUpdate()
	{
		if (!this.HaveNightVision)
		{
			return;
		}
		if (this.NextTimeCheck < Time.time)
		{
			float num = 60f;
			this.NextTimeCheck = Time.time + num;
			this.method_0();
		}
	}

	// Token: 0x06001F1C RID: 7964 RVA: 0x002F2814 File Offset: 0x002F0A14
	public void method_0()
	{
		if (this.BotOwner_0.FlashGrenade.IsFlashed)
		{
			return;
		}
		if (this.NightVisionAtPocket)
		{
			if (this.BotOwner_0.LookSensor.ClearVisibleDist < this.BotOwner_0.Settings.FileSettings.Look.NIGHT_VISION_ON)
			{
				this.method_4();
				return;
			}
		}
		else
		{
			if (this.BotOwner_0.LookSensor.ClearVisibleDist < this.BotOwner_0.Settings.FileSettings.Look.NIGHT_VISION_ON)
			{
				this.method_5();
			}
			if (this.BotOwner_0.LookSensor.ClearVisibleDist > this.BotOwner_0.Settings.FileSettings.Look.NIGHT_VISION_OFF)
			{
				this.method_1();
			}
		}
	}

	// Token: 0x06001F1D RID: 7965 RVA: 0x0018B948 File Offset: 0x00189B48
	public void method_1()
	{
		if (this.StopTryingMove)
		{
			return;
		}
		if (!this.method_7(this.TradableItem, EquipmentSlot.SecuredContainer))
		{
			this.StopTryingMove = true;
			return;
		}
		this.UsingNow = false;
	}

	// Token: 0x06001F1E RID: 7966 RVA: 0x002F28D4 File Offset: 0x002F0AD4
	public Task method_2(Item item)
	{
		BotNightVisionData.Struct13 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.botNightVisionData_0 = this;
		@struct.item = item;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<BotNightVisionData.Struct13>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06001F1F RID: 7967 RVA: 0x002F2920 File Offset: 0x002F0B20
	public Task method_3(Item item)
	{
		BotNightVisionData.Class243 @class = new BotNightVisionData.Class243();
		@class.completion = new TaskCompletionSource<object>();
		this.BotOwner_0.GetPlayer.InventoryController.ThrowItem(item, false, new Callback(@class.method_0));
		return @class.completion.Task;
	}

	// Token: 0x06001F20 RID: 7968 RVA: 0x0018B971 File Offset: 0x00189B71
	public void method_4()
	{
		this.method_6();
		this.method_5();
	}

	// Token: 0x06001F21 RID: 7969 RVA: 0x002F296C File Offset: 0x002F0B6C
	public void method_5()
	{
		if (!this.NightVisionItem.Togglable.On)
		{
			this.BotOwner_0.GetPlayer.InventoryController.TryRunNetworkTransaction(this.NightVisionItem.Togglable.Set(true, true, false), null);
		}
		this.UsingNow = true;
	}

	// Token: 0x06001F22 RID: 7970 RVA: 0x002F29C4 File Offset: 0x002F0BC4
	public void method_6()
	{
		TraderControllerClass inventoryController = this.BotOwner_0.GetPlayer.InventoryController;
		if (inventoryController == null)
		{
			return;
		}
		if (this.SlotHeadwear == null)
		{
			this.SlotHeadwear = this.BotOwner_0.GetPlayer.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Headwear);
		}
		Error error;
		ItemAddress itemAddress = this.SlotHeadwear.FindLocationForItem(this.TradableItem, out error);
		if (this.TradableItem == null)
		{
			return;
		}
		if (itemAddress != null)
		{
			GStruct154<GClass3411> value = InteractionsHandlerClass.Move(this.TradableItem, itemAddress, inventoryController, true);
			inventoryController.TryRunNetworkTransaction(value, null);
			this.NightVisionAtPocket = false;
			return;
		}
		CompoundItem compoundItem = this.SlotHeadwear.ContainedItem as CompoundItem;
		if (compoundItem == null)
		{
			return;
		}
		GStruct153 operationResult = compoundItem.Apply(inventoryController, this.TradableItem, 1, true);
		if (operationResult.Failed)
		{
			return;
		}
		inventoryController.TryRunNetworkTransaction(operationResult, null);
		this.NightVisionAtPocket = false;
	}

	// Token: 0x06001F23 RID: 7971 RVA: 0x002F2AA0 File Offset: 0x002F0CA0
	public bool method_7(Item item, EquipmentSlot slot)
	{
		TraderControllerClass inventoryController = this.BotOwner_0.GetPlayer.InventoryController;
		SearchableItemItemClass searchableItemItemClass = this.BotOwner_0.GetPlayer.InventoryController.Inventory.Equipment.GetSlot(slot).ContainedItem as SearchableItemItemClass;
		if (searchableItemItemClass == null)
		{
			return false;
		}
		StashGridClass stashGridClass = searchableItemItemClass.Grids.FirstOrDefault<StashGridClass>();
		if (stashGridClass == null)
		{
			return false;
		}
		GClass3393 gclass = stashGridClass.FindLocationForItem(item);
		if (gclass != null)
		{
			GStruct154<GClass3411> value = InteractionsHandlerClass.Move(item, gclass, inventoryController, true);
			inventoryController.TryRunNetworkTransaction(value, null);
			this.NightVisionAtPocket = true;
			return true;
		}
		return false;
	}

	// Token: 0x04001663 RID: 5731
	[NonSerialized]
	public const float CHECK_PERIOD_SEC = 60f;

	// Token: 0x04001664 RID: 5732
	public NightVisionComponent NightVisionItem;

	// Token: 0x04001665 RID: 5733
	public Item TradableItem;

	// Token: 0x04001666 RID: 5734
	[NonSerialized]
	public bool NightVisionAtPocket;

	// Token: 0x04001667 RID: 5735
	[NonSerialized]
	public float NextTimeCheck;

	// Token: 0x04001668 RID: 5736
	[NonSerialized]
	public Slot SlotHeadwear;

	// Token: 0x04001669 RID: 5737
	[NonSerialized]
	public bool StopTryingMove;

	// Token: 0x020022B3 RID: 8883
	[CompilerGenerated]
	public class Class243
	{
		// Token: 0x06010EE2 RID: 69346 RVA: 0x0023032C File Offset: 0x0022E52C
		public void method_0(IResult arg)
		{
			this.completion.SetResult(true);
		}

		// Token: 0x0400D164 RID: 53604
		public TaskCompletionSource<object> completion;
	}
}
