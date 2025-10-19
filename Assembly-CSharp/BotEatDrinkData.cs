using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000430 RID: 1072
public class BotEatDrinkData : GClass429
{
	// Token: 0x170005B3 RID: 1459
	// (get) Token: 0x060022E3 RID: 8931 RVA: 0x0018DF0C File Offset: 0x0018C10C
	// (set) Token: 0x060022E4 RID: 8932 RVA: 0x0018DF14 File Offset: 0x0018C114
	public bool Using
	{
		get
		{
			return this.Using_1;
		}
		set
		{
			this.Using_1 = value;
			Action<bool> callback = this.Callback;
			if (callback == null)
			{
				return;
			}
			callback(this.Using_1);
		}
	}

	// Token: 0x060022E5 RID: 8933 RVA: 0x0018DF33 File Offset: 0x0018C133
	public BotEatDrinkData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060022E6 RID: 8934 RVA: 0x0018DF47 File Offset: 0x0018C147
	public void StartDo(GClass413 closest)
	{
		this.LookTo = closest.GetAnother(this.BotOwner_0);
		this.ShallStart = true;
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x0018DF62 File Offset: 0x0018C162
	public void Activate()
	{
		this.NextPossibleUseTime = Time.time + GClass856.GreateRandom(this.BotOwner_0.Settings.FileSettings.Patrol.EAT_DRINK_PERIOD) + 90f;
		this.method_1();
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x00303EBC File Offset: 0x003020BC
	public void ManualUpdate()
	{
		if (!this.ShallStart)
		{
			return;
		}
		if (this.LookTo != null && !(this.BotOwner_0 == null))
		{
			Vector3 point = this.LookTo.Position + BotOwner.STAY_HEIGHT;
			this.BotOwner_0.Steering.LookToPoint(point);
			this.BotOwner_0.StopMove();
			if (this.NextPossibleUseTime < Time.time)
			{
				this.Apply(null, null);
				this.method_0();
			}
			return;
		}
		this.ShallStart = false;
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x0018DF9B File Offset: 0x0018C19B
	public bool HaveEat()
	{
		return this.HaveItems;
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x00303F48 File Offset: 0x00302148
	public void Apply(int? varianAnim = null, Action callback = null)
	{
		BotEatDrinkData.Class260 @class = new BotEatDrinkData.Class260();
		@class.callback = callback;
		@class.botEatDrinkData_0 = this;
		if (!this.HaveItems)
		{
			return;
		}
		if (this.FoodToUse == null)
		{
			return;
		}
		this.Using = true;
		int animationVariant = (varianAnim != null) ? varianAnim.Value : this.FoodToUse.GetRandomAnimationVariant();
		this.BotOwner_0.GetPlayer.SetInHands(this.FoodToUse, 1f, animationVariant, new Callback<GInterface203>(@class.method_0));
	}

	// Token: 0x060022EB RID: 8939 RVA: 0x0018DFA3 File Offset: 0x0018C1A3
	public bool HaveActions()
	{
		return this.ShallStart;
	}

	// Token: 0x060022EC RID: 8940 RVA: 0x0018DFAB File Offset: 0x0018C1AB
	public void method_0()
	{
		this.NextPossibleUseTime = Time.time + GClass856.GreateRandom(this.BotOwner_0.Settings.FileSettings.Patrol.EAT_DRINK_PERIOD);
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x00303FC8 File Offset: 0x003021C8
	public void method_1()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_USE_FOOD_DRINK)
		{
			this.HaveItems = false;
			return;
		}
		Player getPlayer = this.BotOwner_0.GetPlayer;
		EquipmentSlot[] anySlots = BotMedecine.anySlots;
		this.ItemsToUse.Clear();
		getPlayer.InventoryController.GetAcceptableItemsNonAlloc<FoodDrinkItemClass>(anySlots, this.ItemsToUse, null, null);
		foreach (FoodDrinkItemClass foodDrinkItemClass in this.ItemsToUse)
		{
			if (foodDrinkItemClass != null)
			{
				FoodDrinkItemClass foodToUse = foodDrinkItemClass;
				this.HaveItems = true;
				this.FoodToUse = foodToUse;
				return;
			}
		}
		this.HaveItems = false;
		this.FoodToUse = null;
	}

	// Token: 0x060022EE RID: 8942 RVA: 0x0018DFD8 File Offset: 0x0018C1D8
	public void Dispose()
	{
	}

	// Token: 0x040018CD RID: 6349
	[NonSerialized]
	public const float START_TIME_OFFSET = 90f;

	// Token: 0x040018CE RID: 6350
	[NonSerialized]
	public Action<bool> Callback;

	// Token: 0x040018CF RID: 6351
	[NonSerialized]
	public List<FoodDrinkItemClass> ItemsToUse = new List<FoodDrinkItemClass>();

	// Token: 0x040018D0 RID: 6352
	[NonSerialized]
	public float NextPossibleUseTime;

	// Token: 0x040018D1 RID: 6353
	[NonSerialized]
	public bool Using_1;

	// Token: 0x040018D2 RID: 6354
	[NonSerialized]
	public bool HaveItems;

	// Token: 0x040018D3 RID: 6355
	[NonSerialized]
	public FoodDrinkItemClass FoodToUse;

	// Token: 0x040018D4 RID: 6356
	[NonSerialized]
	public IPlayer LookTo;

	// Token: 0x040018D5 RID: 6357
	[NonSerialized]
	public bool ShallStart;

	// Token: 0x020022CC RID: 8908
	[CompilerGenerated]
	public class Class260
	{
		// Token: 0x06010F18 RID: 69400 RVA: 0x0064677C File Offset: 0x0064497C
		public void method_0(Result<GInterface203> hands)
		{
			if (hands.Succeed)
			{
				IOnHandsUseCallback value = hands.Value;
				Callback<IOnHandsUseCallback> onUsedCallback;
				if ((onUsedCallback = this.callback_0) == null)
				{
					onUsedCallback = (this.callback_0 = new Callback<IOnHandsUseCallback>(this.method_1));
				}
				value.SetOnUsedCallback(onUsedCallback);
			}
		}

		// Token: 0x06010F19 RID: 69401 RVA: 0x006467C0 File Offset: 0x006449C0
		public void method_1(Result<IOnHandsUseCallback> applyResult)
		{
			Action action = this.callback;
			if (action != null)
			{
				action();
			}
			this.botEatDrinkData_0.BotOwner_0.WeaponManager.Selector.TakePrevWeapon();
			this.botEatDrinkData_0.method_1();
			this.botEatDrinkData_0.Using = false;
			this.botEatDrinkData_0.method_0();
			this.botEatDrinkData_0.ShallStart = false;
		}

		// Token: 0x0400D1B2 RID: 53682
		public Action callback;

		// Token: 0x0400D1B3 RID: 53683
		public BotEatDrinkData botEatDrinkData_0;

		// Token: 0x0400D1B4 RID: 53684
		public Callback<IOnHandsUseCallback> callback_0;
	}
}
