using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020003CF RID: 975
public class BotFirstAidClass : GClass485
{
	// Token: 0x14000039 RID: 57
	// (add) Token: 0x06001F69 RID: 8041 RVA: 0x002F3DF0 File Offset: 0x002F1FF0
	// (remove) Token: 0x06001F6A RID: 8042 RVA: 0x002F3E28 File Offset: 0x002F2028
	public event Action OnNoDamagedParts
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400003A RID: 58
	// (add) Token: 0x06001F6B RID: 8043 RVA: 0x002F3E60 File Offset: 0x002F2060
	// (remove) Token: 0x06001F6C RID: 8044 RVA: 0x002F3E98 File Offset: 0x002F2098
	public event Action<BotOwner> OnStartApply
	{
		[CompilerGenerated]
		add
		{
			Action<BotOwner> action = this.action_2;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BotOwner> action = this.action_2;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400003B RID: 59
	// (add) Token: 0x06001F6D RID: 8045 RVA: 0x002F3ED0 File Offset: 0x002F20D0
	// (remove) Token: 0x06001F6E RID: 8046 RVA: 0x002F3F08 File Offset: 0x002F2108
	public event Action<BotOwner> OnEndApply
	{
		[CompilerGenerated]
		add
		{
			Action<BotOwner> action = this.action_3;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BotOwner> action = this.action_3;
			Action<BotOwner> action2;
			do
			{
				action2 = action;
				Action<BotOwner> value2 = (Action<BotOwner>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<BotOwner>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000533 RID: 1331
	// (get) Token: 0x06001F6F RID: 8047 RVA: 0x0018BC8A File Offset: 0x00189E8A
	public bool IsBleeding
	{
		get
		{
			return this.Bool_3 || this.Bool_4;
		}
	}

	// Token: 0x17000534 RID: 1332
	// (get) Token: 0x06001F70 RID: 8048 RVA: 0x0018BC9C File Offset: 0x00189E9C
	public virtual float min_percent
	{
		get
		{
			return 0.05f;
		}
	}

	// Token: 0x17000535 RID: 1333
	// (get) Token: 0x06001F71 RID: 8049 RVA: 0x0018BCA3 File Offset: 0x00189EA3
	public float LastEndTime
	{
		get
		{
			return this.Float_1;
		}
	}

	// Token: 0x17000536 RID: 1334
	// (get) Token: 0x06001F72 RID: 8050 RVA: 0x0018BCAB File Offset: 0x00189EAB
	public bool Have2Do
	{
		get
		{
			return base.Using || (this.Damaged && base.HaveSmth2Use && this.method_1());
		}
	}

	// Token: 0x17000537 RID: 1335
	// (get) Token: 0x06001F73 RID: 8051 RVA: 0x0018BCCF File Offset: 0x00189ECF
	// (set) Token: 0x06001F74 RID: 8052 RVA: 0x0018BCD7 File Offset: 0x00189ED7
	public bool Damaged { get; set; }

	// Token: 0x06001F75 RID: 8053 RVA: 0x0018BCE0 File Offset: 0x00189EE0
	public BotFirstAidClass(BotOwner owner, Action<bool> callback) : base(owner, callback)
	{
	}

	// Token: 0x06001F76 RID: 8054 RVA: 0x0018BCEA File Offset: 0x00189EEA
	public bool method_1()
	{
		return this.Float_0 <= Time.time;
	}

	// Token: 0x06001F77 RID: 8055 RVA: 0x002F3F40 File Offset: 0x002F2140
	public bool ShallStartUse()
	{
		this.FindDamagedPart();
		if (!this.method_1())
		{
			return false;
		}
		if (base.Using)
		{
			return false;
		}
		if (this.BotOwner_0.WeaponManager.Grenades.ThrowindNow)
		{
			return false;
		}
		if (this.Damaged)
		{
			this.FindDamagedPart();
			if (base.HaveSmth2Use)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001F78 RID: 8056 RVA: 0x002F3F9C File Offset: 0x002F219C
	public float GetHpPercent(EBodyPart percent)
	{
		ValueStruct bodyPartHealth = this.IhealthController_0.GetBodyPartHealth(percent, false);
		return bodyPartHealth.Current / bodyPartHealth.Maximum;
	}

	// Token: 0x06001F79 RID: 8057 RVA: 0x002F3FC4 File Offset: 0x002F21C4
	public override void Activate()
	{
		this.IhealthController_0 = this.BotOwner_0.GetPlayer.HealthController;
		this.Bool_2 = this.BotOwner_0.Settings.FileSettings.Mind.MEDS_ONLY_SAFE_CONTAINER;
		this.RefreshMeds();
		base.Activate();
	}

	// Token: 0x06001F7A RID: 8058 RVA: 0x0018BCFC File Offset: 0x00189EFC
	public void GetDamaged()
	{
		this.FindDamagedPart();
	}

	// Token: 0x06001F7B RID: 8059 RVA: 0x002F4014 File Offset: 0x002F2214
	public bool IsPartDamaged(EBodyPart partType)
	{
		for (int i = 0; i < this.EbodyPart_0.Length; i++)
		{
			EBodyPart ebodyPart = this.EbodyPart_0[i];
			if (ebodyPart == partType && this.IhealthController_0.GetBodyPartHealth(ebodyPart, false).Normalized < this.BotOwner_0.Settings.FileSettings.Mind.PART_PERCENT_TO_HEAL)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001F7C RID: 8060 RVA: 0x002F4078 File Offset: 0x002F2278
	public void TryApplyToCurrentPart(int? varianAnim = null, Action callback = null)
	{
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			return;
		}
		if (base.CurUsingMeds == null)
		{
			return;
		}
		if (this.Nullable_0 != null && (this.IsBleeding || this.BotOwner_0.GetPlayer.HealthController.CanApplyItem(base.CurUsingMeds, this.Nullable_0.Value)))
		{
			this.method_3(varianAnim, callback);
		}
	}

	// Token: 0x06001F7D RID: 8061 RVA: 0x002F40EC File Offset: 0x002F22EC
	public virtual void SetRandomPartToHeal()
	{
		this.RefreshMeds();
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

	// Token: 0x06001F7E RID: 8062 RVA: 0x0018BD04 File Offset: 0x00189F04
	public void CheckParts()
	{
		this.FindDamagedPart();
	}

	// Token: 0x06001F7F RID: 8063 RVA: 0x0018BD0C File Offset: 0x00189F0C
	public void Refresh()
	{
		base.CurUsingMeds = null;
		this.RefreshMeds();
	}

	// Token: 0x06001F80 RID: 8064 RVA: 0x0018BD1B File Offset: 0x00189F1B
	public virtual void FirstAidApplied()
	{
	}

	// Token: 0x06001F81 RID: 8065 RVA: 0x002F414C File Offset: 0x002F234C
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
		List<MedKitItemClass> source = this.List_0.OfType<MedKitItemClass>().ToList<MedKitItemClass>();
		MedKitItemClass medKitItemClass = source.FirstOrDefault(new Func<MedKitItemClass, bool>(BotFirstAidClass.Class245.class245_0.method_0));
		if (medKitItemClass != null)
		{
			base.CurUsingMeds = medKitItemClass;
			return;
		}
		base.CurUsingMeds = source.FirstOrDefault<MedKitItemClass>();
	}

	// Token: 0x06001F82 RID: 8066 RVA: 0x002F4204 File Offset: 0x002F2404
	public virtual void FindDamagedPart()
	{
		if (base.CurUsingMeds == null)
		{
			return;
		}
		if (!this.BotOwner_0.HealthController.IsAlive)
		{
			return;
		}
		if (!this.BotOwner_0.Settings.FileSettings.Mind.CAN_USE_MEDS)
		{
			return;
		}
		if (base.CurUsingMeds == null)
		{
			return;
		}
		this.Bool_4 = false;
		this.Bool_3 = false;
		if (this.method_2(base.CurUsingMeds, EDamageEffectType.HeavyBleeding))
		{
			GInterface340 ginterface = this.IhealthController_0.FindExistingEffect<GInterface340>(EBodyPart.Common);
			if (ginterface != null)
			{
				this.Nullable_0 = new EBodyPart?(ginterface.BodyPart);
				this.Bool_4 = true;
				this.Damaged = true;
				return;
			}
		}
		if (this.method_2(base.CurUsingMeds, EDamageEffectType.LightBleeding))
		{
			GInterface339 ginterface2 = this.IhealthController_0.FindExistingEffect<GInterface339>(EBodyPart.Common);
			if (ginterface2 != null)
			{
				this.Nullable_0 = new EBodyPart?(ginterface2.BodyPart);
				this.Bool_3 = true;
				this.Damaged = true;
				return;
			}
		}
		for (int i = 0; i < this.EbodyPart_0.Length; i++)
		{
			EBodyPart ebodyPart = this.EbodyPart_0[i];
			float normalized = this.IhealthController_0.GetBodyPartHealth(ebodyPart, false).Normalized;
			if (normalized < this.BotOwner_0.Settings.FileSettings.Mind.PART_PERCENT_TO_HEAL && normalized > this.min_percent)
			{
				this.Nullable_0 = new EBodyPart?(ebodyPart);
				this.Damaged = true;
				return;
			}
		}
		Action action = this.action_1;
		if (action != null)
		{
			action();
		}
		this.Nullable_0 = null;
		this.Damaged = false;
	}

	// Token: 0x06001F83 RID: 8067 RVA: 0x002F4374 File Offset: 0x002F2574
	public bool method_2(MedsItemClass med, EDamageEffectType damageEffectType)
	{
		HealthEffectsComponent healthEffectsComponent;
		return med != null && (med.TryGetItemComponent<HealthEffectsComponent>(out healthEffectsComponent) && healthEffectsComponent.DamageEffects.ContainsKey(damageEffectType));
	}

	// Token: 0x06001F84 RID: 8068 RVA: 0x002F43A4 File Offset: 0x002F25A4
	public void method_3(int? varianAnim = null, Action callback = null)
	{
		BotFirstAidClass.Class246 @class = new BotFirstAidClass.Class246();
		@class.callback = callback;
		@class.BotFirstAidClass = this;
		base.Using = true;
		Action<BotOwner> action = this.action_2;
		if (action != null)
		{
			action(this.BotOwner_0);
		}
		int animationVariant = (varianAnim != null) ? varianAnim.Value : base.CurUsingMeds.GetRandomAnimationVariant();
		this.BotOwner_0.BotTalk.Say(EPhraseTrigger.StartHeal, false, null);
		this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, 30f, new Action(this.method_4));
		this.BotOwner_0.GetPlayer.SetInHands(base.CurUsingMeds, this.Nullable_0.Value, animationVariant, new Callback<GInterface203>(@class.method_0));
	}

	// Token: 0x06001F85 RID: 8069 RVA: 0x002F4474 File Offset: 0x002F2674
	public void method_4()
	{
		base.Using = false;
		BotWeaponManager weaponManager = this.BotOwner_0.WeaponManager;
		if (weaponManager != null)
		{
			BotWeaponSelector selector = weaponManager.Selector;
			if (selector != null)
			{
				selector.TakePrevWeapon();
			}
		}
		this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Mind.HEAL_DELAY_SEC;
		Action<BotOwner> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(this.BotOwner_0);
	}

	// Token: 0x06001F86 RID: 8070 RVA: 0x0018BD1D File Offset: 0x00189F1D
	public override void Dispose()
	{
		base.Dispose();
	}

	// Token: 0x040016AB RID: 5803
	[NonSerialized]
	public static EDamageEffectType[] EdamageEffectType_0 = new EDamageEffectType[]
	{
		EDamageEffectType.HeavyBleeding,
		EDamageEffectType.LightBleeding
	};

	// Token: 0x040016AC RID: 5804
	[NonSerialized]
	public float Float_1;

	// Token: 0x040016AD RID: 5805
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040016AE RID: 5806
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x040016AF RID: 5807
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040016B0 RID: 5808
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040016B1 RID: 5809
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x040016B2 RID: 5810
	[CompilerGenerated]
	private Action<BotOwner> action_2;

	// Token: 0x040016B3 RID: 5811
	[CompilerGenerated]
	private Action<BotOwner> action_3;

	// Token: 0x040016B4 RID: 5812
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x020022B7 RID: 8887
	[CompilerGenerated]
	[Serializable]
	public class Class245
	{
		// Token: 0x06010EEB RID: 69355 RVA: 0x00230377 File Offset: 0x0022E577
		public bool method_0(MedKitItemClass kit)
		{
			HealthEffectsComponent healthEffectsComponent = kit.HealthEffectsComponent;
			EDamageEffectType[] array = new EDamageEffectType[2];
			array[0] = EDamageEffectType.LightBleeding;
			return healthEffectsComponent.AffectsAny(array);
		}

		// Token: 0x0400D174 RID: 53620
		public static readonly BotFirstAidClass.Class245 class245_0 = new BotFirstAidClass.Class245();

		// Token: 0x0400D175 RID: 53621
		public static Func<MedKitItemClass, bool> func_0;
	}

	// Token: 0x020022B8 RID: 8888
	[CompilerGenerated]
	public class Class246
	{
		// Token: 0x06010EED RID: 69357 RVA: 0x006461F8 File Offset: 0x006443F8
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
				return;
			}
			if (!this.BotFirstAidClass.Bool_5)
			{
				this.BotFirstAidClass.Bool_5 = true;
			}
		}

		// Token: 0x06010EEE RID: 69358 RVA: 0x00646254 File Offset: 0x00644454
		public void method_1(Result<IOnHandsUseCallback> applyResult)
		{
			Action action = this.callback;
			if (action != null)
			{
				action();
			}
			this.BotFirstAidClass.BotOwner_0.WeaponManager.Selector.TakePrevWeapon();
			this.BotFirstAidClass.FindDamagedPart();
			this.BotFirstAidClass.RefreshMeds();
			this.BotFirstAidClass.Using = false;
			this.BotFirstAidClass.Float_1 = Time.time;
			this.BotFirstAidClass.FirstAidApplied();
			this.BotFirstAidClass.Float_0 = Time.time + this.BotFirstAidClass.BotOwner_0.Settings.FileSettings.Mind.HEAL_DELAY_SEC;
			Action<BotOwner> action_ = this.BotFirstAidClass.action_3;
			if (action_ == null)
			{
				return;
			}
			action_(this.BotFirstAidClass.BotOwner_0);
		}

		// Token: 0x0400D176 RID: 53622
		public Action callback;

		// Token: 0x0400D177 RID: 53623
		public BotFirstAidClass BotFirstAidClass;

		// Token: 0x0400D178 RID: 53624
		public Callback<IOnHandsUseCallback> callback_0;
	}
}
