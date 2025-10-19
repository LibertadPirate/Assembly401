using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003D4 RID: 980
public class GClass489 : GClass485
{
	// Token: 0x1700053E RID: 1342
	// (get) Token: 0x06001FAF RID: 8111 RVA: 0x0018BEFE File Offset: 0x0018A0FE
	// (set) Token: 0x06001FB0 RID: 8112 RVA: 0x0018BF06 File Offset: 0x0018A106
	public bool Damaged { get; set; }

	// Token: 0x1700053F RID: 1343
	// (get) Token: 0x06001FB1 RID: 8113 RVA: 0x0018BF0F File Offset: 0x0018A10F
	public bool HaveWork
	{
		get
		{
			return this.Damaged && base.HaveSmth2Use;
		}
	}

	// Token: 0x06001FB2 RID: 8114 RVA: 0x0018BF21 File Offset: 0x0018A121
	public GClass489(BotOwner owner, Action<bool> callback) : base(owner, callback)
	{
	}

	// Token: 0x06001FB3 RID: 8115 RVA: 0x0018BF2B File Offset: 0x0018A12B
	public bool ShallStartUse()
	{
		return this.Float_0 <= Time.time && !this.BotOwner_0.WeaponManager.Grenades.ThrowindNow && !base.Using && this.HaveWork;
	}

	// Token: 0x06001FB4 RID: 8116 RVA: 0x002F4A4C File Offset: 0x002F2C4C
	public override void Activate()
	{
		this.IhealthController_0 = this.BotOwner_0.GetPlayer.HealthController;
		this.Bool_2 = this.BotOwner_0.Settings.FileSettings.Mind.SURGE_KIT_ONLY_SAFE_CONTAINER;
		this.RefreshMeds();
		base.Activate();
	}

	// Token: 0x06001FB5 RID: 8117 RVA: 0x002F4A9C File Offset: 0x002F2C9C
	public void SetRandomPartToHeal()
	{
		this.RefreshMeds();
		this.FindDamagedPart();
		if (this.Nullable_0 == null)
		{
			this.Nullable_0 = new EBodyPart?(EBodyPart.LeftArm);
			ActiveHealthController activeHealthController = (ActiveHealthController)this.BotOwner_0.HealthController;
			if (activeHealthController == null)
			{
				return;
			}
			activeHealthController.ApplyDamage(this.Nullable_0.Value, 1f, default(DamageInfoStruct));
		}
	}

	// Token: 0x06001FB6 RID: 8118 RVA: 0x002F4B04 File Offset: 0x002F2D04
	public void ApplyToCurrentPart([CanBeNull] Action callbackEndUse = null)
	{
		GClass489.Class248 @class = new GClass489.Class248();
		@class.gclass489_0 = this;
		@class.callbackEndUse = callbackEndUse;
		if (this.Nullable_0 == null || !base.HaveSmth2Use || this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			return;
		}
		if (!this.BotOwner_0.GetPlayer.HealthController.CanApplyItem(base.CurUsingMeds, this.Nullable_0.Value))
		{
			return;
		}
		base.Using = true;
		this.BotOwner_0.GetPlayer.SetInHands(base.CurUsingMeds, this.Nullable_0.Value, base.CurUsingMeds.GetRandomAnimationVariant(), new Callback<GInterface203>(@class.method_0));
	}

	// Token: 0x06001FB7 RID: 8119 RVA: 0x0018BF6A File Offset: 0x0018A16A
	public void Refresh()
	{
		base.CurUsingMeds = null;
		this.RefreshMeds();
	}

	// Token: 0x06001FB8 RID: 8120 RVA: 0x0018BF79 File Offset: 0x0018A179
	public virtual void GetDamage()
	{
		if (!this.Damaged)
		{
			this.FindDamagedPart();
		}
	}

	// Token: 0x06001FB9 RID: 8121 RVA: 0x002F4BC0 File Offset: 0x002F2DC0
	public virtual void RefreshMeds()
	{
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_USE_MEDS)
		{
			return;
		}
		Player getPlayer = this.BotOwner_0.GetPlayer;
		EquipmentSlot[] equipmentSlots = this.Bool_2 ? BotMedecine.secureSlots : BotMedecine.anySlots;
		this.List_0.Clear();
		getPlayer.InventoryController.GetAcceptableItemsNonAlloc<MedsItemClass>(equipmentSlots, this.List_0, null, null);
		base.CurUsingMeds = null;
		foreach (MedsItemClass medsItemClass in this.List_0)
		{
			if (medsItemClass.HealthEffectsComponent.AffectsAny(new EDamageEffectType[]
			{
				EDamageEffectType.DestroyedPart
			}))
			{
				base.CurUsingMeds = medsItemClass;
				break;
			}
		}
	}

	// Token: 0x06001FBA RID: 8122 RVA: 0x002F4C90 File Offset: 0x002F2E90
	public void FindDamagedPart()
	{
		if (!this.BotOwner_0.HealthController.IsAlive)
		{
			return;
		}
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_USE_MEDS)
		{
			return;
		}
		this.Nullable_0 = null;
		this.Damaged = false;
		for (int i = 0; i < this.EbodyPart_0.Length; i++)
		{
			EBodyPart ebodyPart = this.EbodyPart_0[i];
			if (this.IhealthController_0.IsBodyPartDestroyed(ebodyPart))
			{
				this.Nullable_0 = new EBodyPart?(ebodyPart);
				this.Damaged = true;
				return;
			}
		}
	}

	// Token: 0x040016CB RID: 5835
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040016CC RID: 5836
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x020022BA RID: 8890
	[CompilerGenerated]
	public class Class248
	{
		// Token: 0x06010EF3 RID: 69363 RVA: 0x006463FC File Offset: 0x006445FC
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

		// Token: 0x06010EF4 RID: 69364 RVA: 0x00646440 File Offset: 0x00644640
		public void method_1(Result<IOnHandsUseCallback> applyResult)
		{
			this.gclass489_0.Using = false;
			this.gclass489_0.BotOwner_0.WeaponManager.Selector.TakePrevWeapon();
			this.gclass489_0.BotOwner_0.AITaskManager.RegisterDelayedTask(this.gclass489_0.BotOwner_0, 1f, new Action(this.gclass489_0.FindDamagedPart));
			this.gclass489_0.RefreshMeds();
			this.gclass489_0.BotOwner_0.Medecine.FirstAid.CheckParts();
			this.gclass489_0.Float_0 = Time.time + this.gclass489_0.BotOwner_0.Settings.FileSettings.Mind.HEAL_DELAY_SEC;
			Action action = this.callbackEndUse;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400D17C RID: 53628
		public GClass489 gclass489_0;

		// Token: 0x0400D17D RID: 53629
		public Action callbackEndUse;

		// Token: 0x0400D17E RID: 53630
		public Callback<IOnHandsUseCallback> callback_0;
	}
}
