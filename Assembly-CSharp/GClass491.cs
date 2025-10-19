using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020003D3 RID: 979
public class GClass491 : GClass484
{
	// Token: 0x1700053B RID: 1339
	// (get) Token: 0x06001FA2 RID: 8098 RVA: 0x0018BE55 File Offset: 0x0018A055
	// (set) Token: 0x06001FA3 RID: 8099 RVA: 0x0018BE5D File Offset: 0x0018A05D
	public bool HaveSmt { get; set; }

	// Token: 0x1700053C RID: 1340
	// (get) Token: 0x06001FA4 RID: 8100 RVA: 0x0018BE66 File Offset: 0x0018A066
	// (set) Token: 0x06001FA5 RID: 8101 RVA: 0x0018BE6E File Offset: 0x0018A06E
	public float LastUseTime { get; set; }

	// Token: 0x1700053D RID: 1341
	// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x0018BE77 File Offset: 0x0018A077
	// (set) Token: 0x06001FA7 RID: 8103 RVA: 0x0018BE7F File Offset: 0x0018A07F
	public float LastEndUseTime { get; set; }

	// Token: 0x06001FA8 RID: 8104 RVA: 0x0018BE88 File Offset: 0x0018A088
	public GClass491(BotOwner owner, Action<bool> callback) : base(owner, callback)
	{
	}

	// Token: 0x06001FA9 RID: 8105 RVA: 0x002F4874 File Offset: 0x002F2A74
	public void StartApplyToTarget(Action<bool> callback = null)
	{
		this.TryApply(true, null, callback);
	}

	// Token: 0x06001FAA RID: 8106 RVA: 0x0018BE92 File Offset: 0x0018A092
	public override void Activate()
	{
		this.Bool_2 = this.BotOwner_0.Settings.FileSettings.Mind.MEDS_ONLY_SAFE_CONTAINER;
		this.method_1();
		base.Activate();
	}

	// Token: 0x06001FAB RID: 8107 RVA: 0x0018BEC0 File Offset: 0x0018A0C0
	public bool CanUseNow()
	{
		return !this.BotOwner_0.WeaponManager.Grenades.ThrowindNow && this.Float_0 < Time.time;
	}

	// Token: 0x06001FAC RID: 8108 RVA: 0x002F4894 File Offset: 0x002F2A94
	public void TryApply(bool noCheckDelay = false, int? animVarian = null, Action<bool> callback = null)
	{
		GClass491.Class247 @class = new GClass491.Class247();
		@class.gclass491_0 = this;
		@class.callback = callback;
		if (!this.BotOwner_0.WeaponManager.Reload.Reloading && !base.Using && this.StimulatorItemClass != null)
		{
			if (this.CanUseNow() || noCheckDelay)
			{
				base.Using = true;
				this.LastUseTime = Time.time;
				this.BotOwner_0.BotTalk.Say(EPhraseTrigger.StartHeal, false, null);
				int animationVariant = (animVarian != null) ? animVarian.Value : this.StimulatorItemClass.GetRandomAnimationVariant();
				this.BotOwner_0.GetPlayer.SetInHands(this.StimulatorItemClass, EBodyPart.Chest, animationVariant, new Callback<GInterface203>(@class.method_0));
				return;
			}
			Action<bool> callback2 = @class.callback;
			if (callback2 == null)
			{
				return;
			}
			callback2(false);
			return;
		}
		else
		{
			Action<bool> callback3 = @class.callback;
			if (callback3 == null)
			{
				return;
			}
			callback3(false);
			return;
		}
	}

	// Token: 0x06001FAD RID: 8109 RVA: 0x0018BEE8 File Offset: 0x0018A0E8
	public void Refresh()
	{
		this.StimulatorItemClass = null;
		this.HaveSmt = false;
		this.method_1();
	}

	// Token: 0x06001FAE RID: 8110 RVA: 0x002F4984 File Offset: 0x002F2B84
	public void method_1()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_USE_MEDS)
		{
			return;
		}
		Player getPlayer = this.BotOwner_0.GetPlayer;
		EquipmentSlot[] equipmentSlots = this.Bool_2 ? BotMedecine.secureSlots : BotMedecine.anySlots;
		this.List_0.Clear();
		getPlayer.InventoryController.GetAcceptableItemsNonAlloc<MedsItemClass>(equipmentSlots, this.List_0, null, null);
		foreach (MedsItemClass medsItemClass in this.List_0)
		{
			StimulatorItemClass stimulatorItemClass = medsItemClass as StimulatorItemClass;
			if (stimulatorItemClass != null)
			{
				this.StimulatorItemClass = stimulatorItemClass;
				this.HaveSmt = true;
				return;
			}
		}
		this.HaveSmt = false;
	}

	// Token: 0x040016C6 RID: 5830
	[NonSerialized]
	public StimulatorItemClass StimulatorItemClass;

	// Token: 0x040016C7 RID: 5831
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040016C8 RID: 5832
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x040016C9 RID: 5833
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x040016CA RID: 5834
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x020022B9 RID: 8889
	[CompilerGenerated]
	public class Class247
	{
		// Token: 0x06010EF0 RID: 69360 RVA: 0x0064631C File Offset: 0x0064451C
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

		// Token: 0x06010EF1 RID: 69361 RVA: 0x00646360 File Offset: 0x00644560
		public void method_1(Result<IOnHandsUseCallback> applyResult)
		{
			this.gclass491_0.Using = false;
			this.gclass491_0.LastEndUseTime = Time.time;
			this.gclass491_0.BotOwner_0.WeaponManager.Selector.TakePrevWeapon();
			this.gclass491_0.method_1();
			this.gclass491_0.Float_0 = Time.time + this.gclass491_0.BotOwner_0.Settings.FileSettings.Mind.FOOD_DRINK_DELAY_SEC;
			if (applyResult.Succeed)
			{
				Action<bool> action = this.callback;
				if (action == null)
				{
					return;
				}
				action(true);
			}
		}

		// Token: 0x0400D179 RID: 53625
		public GClass491 gclass491_0;

		// Token: 0x0400D17A RID: 53626
		public Action<bool> callback;

		// Token: 0x0400D17B RID: 53627
		public Callback<IOnHandsUseCallback> callback_0;
	}
}
