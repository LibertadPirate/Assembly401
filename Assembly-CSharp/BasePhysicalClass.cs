using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x02000629 RID: 1577
public class BasePhysicalClass
{
	// Token: 0x1700088D RID: 2189
	// (get) Token: 0x060034F9 RID: 13561 RVA: 0x0019A0B8 File Offset: 0x001982B8
	// (set) Token: 0x060034FA RID: 13562 RVA: 0x00341D2C File Offset: 0x0033FF2C
	public float RestoreRateBuff
	{
		get
		{
			return this.Float_2;
		}
		set
		{
			this.Float_2 = value;
			this.Stamina.BuffRestoration = this.Float_2;
			this.HandsStamina.BuffRestoration = this.Float_2 / 2f;
			this.Oxygen.BuffRestoration = this.Float_2;
		}
	}

	// Token: 0x140000A7 RID: 167
	// (add) Token: 0x060034FB RID: 13563 RVA: 0x00341D7C File Offset: 0x0033FF7C
	// (remove) Token: 0x060034FC RID: 13564 RVA: 0x00341DB4 File Offset: 0x0033FFB4
	public event Action<bool> OnSprintStateChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000A8 RID: 168
	// (add) Token: 0x060034FD RID: 13565 RVA: 0x00341DEC File Offset: 0x0033FFEC
	// (remove) Token: 0x060034FE RID: 13566 RVA: 0x00341E24 File Offset: 0x00340024
	public event Action WeightRelatedValuesUpdated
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

	// Token: 0x140000A9 RID: 169
	// (add) Token: 0x060034FF RID: 13567 RVA: 0x00341E5C File Offset: 0x0034005C
	// (remove) Token: 0x06003500 RID: 13568 RVA: 0x00341E94 File Offset: 0x00340094
	public event Action OverweightIncreased
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000AA RID: 170
	// (add) Token: 0x06003501 RID: 13569 RVA: 0x00341ECC File Offset: 0x003400CC
	// (remove) Token: 0x06003502 RID: 13570 RVA: 0x00341F04 File Offset: 0x00340104
	public event Action<bool> EncumberedChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_3;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_3;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000AB RID: 171
	// (add) Token: 0x06003503 RID: 13571 RVA: 0x00341F3C File Offset: 0x0034013C
	// (remove) Token: 0x06003504 RID: 13572 RVA: 0x00341F74 File Offset: 0x00340174
	public event Action<bool> OverEncumberedChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_4;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_4;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140000AC RID: 172
	// (add) Token: 0x06003505 RID: 13573 RVA: 0x00341FAC File Offset: 0x003401AC
	// (remove) Token: 0x06003506 RID: 13574 RVA: 0x00341FE4 File Offset: 0x003401E4
	public event Action HoldBreathChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700088E RID: 2190
	// (get) Token: 0x06003507 RID: 13575 RVA: 0x0019A0C0 File Offset: 0x001982C0
	public virtual bool Exhausted
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700088F RID: 2191
	// (get) Token: 0x06003508 RID: 13576 RVA: 0x0019A0C3 File Offset: 0x001982C3
	public virtual bool CanSprint
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000890 RID: 2192
	// (get) Token: 0x06003509 RID: 13577 RVA: 0x0019A0C6 File Offset: 0x001982C6
	public virtual bool Sprinting
	{
		get
		{
			return this.Bool_2;
		}
	}

	// Token: 0x17000891 RID: 2193
	// (get) Token: 0x0600350A RID: 13578 RVA: 0x0019A0CE File Offset: 0x001982CE
	public virtual bool HoldingBreath
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000892 RID: 2194
	// (get) Token: 0x0600350B RID: 13579 RVA: 0x0019A0D1 File Offset: 0x001982D1
	public virtual bool CanJump
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000893 RID: 2195
	// (get) Token: 0x0600350C RID: 13580 RVA: 0x0019A0D4 File Offset: 0x001982D4
	public virtual bool CanVault
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000894 RID: 2196
	// (get) Token: 0x0600350D RID: 13581 RVA: 0x0019A0D7 File Offset: 0x001982D7
	public virtual bool CanClimb
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000895 RID: 2197
	// (get) Token: 0x0600350E RID: 13582 RVA: 0x0019A0DA File Offset: 0x001982DA
	public virtual bool CanMeleeHit
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000896 RID: 2198
	// (get) Token: 0x0600350F RID: 13583 RVA: 0x0019A0DD File Offset: 0x001982DD
	public virtual float FastWeaponSwitchStaminaLack
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000897 RID: 2199
	// (get) Token: 0x06003510 RID: 13584 RVA: 0x0019A0E4 File Offset: 0x001982E4
	public bool CanFatigue
	{
		get
		{
			return this.Bool_3;
		}
	}

	// Token: 0x17000898 RID: 2200
	// (get) Token: 0x06003511 RID: 13585 RVA: 0x0019A0EC File Offset: 0x001982EC
	public BackendConfigSettingsClass.GClass1736 StaminaParameters
	{
		get
		{
			return Singleton<BackendConfigSettingsClass>.Instance.Stamina;
		}
	}

	// Token: 0x17000899 RID: 2201
	// (get) Token: 0x06003512 RID: 13586 RVA: 0x0019A0F8 File Offset: 0x001982F8
	// (set) Token: 0x06003513 RID: 13587 RVA: 0x0019A100 File Offset: 0x00198300
	public virtual bool BerserkRestorationFactor { get; set; }

	// Token: 0x1700089A RID: 2202
	// (get) Token: 0x06003514 RID: 13588 RVA: 0x0019A109 File Offset: 0x00198309
	public float SprintSpeed
	{
		get
		{
			return Mathf.Lerp(1f, this.StaminaParameters.SprintSpeedLowerLimit, this.Float_3);
		}
	}

	// Token: 0x1700089B RID: 2203
	// (get) Token: 0x06003515 RID: 13589 RVA: 0x0019A126 File Offset: 0x00198326
	public float SprintSensitivity
	{
		get
		{
			return Mathf.Lerp(1f, this.StaminaParameters.SprintSensitivityLowerLimit, this.Float_3);
		}
	}

	// Token: 0x1700089C RID: 2204
	// (get) Token: 0x06003516 RID: 13590 RVA: 0x0019A143 File Offset: 0x00198343
	public float MeleeSpeed
	{
		get
		{
			if (!this.HandsStamina.Exhausted)
			{
				return 1f;
			}
			return this.StaminaParameters.ExhaustedMeleeSpeed;
		}
	}

	// Token: 0x1700089D RID: 2205
	// (get) Token: 0x06003517 RID: 13591 RVA: 0x0034201C File Offset: 0x0034021C
	// (set) Token: 0x06003518 RID: 13592 RVA: 0x00342074 File Offset: 0x00340274
	public BasePhysicalClass.PhysicalStateStruct SerializationStruct
	{
		get
		{
			this.PhysicalStateStruct.StaminaExhausted = this.Stamina.Exhausted;
			this.PhysicalStateStruct.OxygenExhausted = this.Oxygen.Exhausted;
			this.PhysicalStateStruct.HandsExhausted = this.HandsStamina.Exhausted;
			return this.PhysicalStateStruct;
		}
		set
		{
			if (this.SerializationStruct.Equals(value))
			{
				return;
			}
			this.Stamina.UpdateStamina((float)(value.StaminaExhausted ? 0 : 100));
			this.Oxygen.UpdateStamina((float)(value.OxygenExhausted ? 0 : 100));
			this.HandsStamina.UpdateStamina((float)(value.HandsExhausted ? 0 : 100));
		}
	}

	// Token: 0x1700089E RID: 2206
	// (get) Token: 0x06003519 RID: 13593 RVA: 0x0019A163 File Offset: 0x00198363
	// (set) Token: 0x0600351A RID: 13594 RVA: 0x0019A16B File Offset: 0x0019836B
	public bool EncumberDisabled
	{
		get
		{
			return this.Bool_7;
		}
		set
		{
			this.Bool_7 = value;
			if (this.IobserverToPlayerBridge_0 != null)
			{
				this.UpdateWeightLimits();
				this.OnWeightUpdated();
			}
		}
	}

	// Token: 0x0600351B RID: 13595 RVA: 0x0019A188 File Offset: 0x00198388
	public virtual float GetOxygenRestorationFunc()
	{
		return 0f;
	}

	// Token: 0x0600351C RID: 13596 RVA: 0x0019A18F File Offset: 0x0019838F
	public virtual float GetOxygenCapacityFunc()
	{
		return 100f;
	}

	// Token: 0x0600351D RID: 13597 RVA: 0x0019A196 File Offset: 0x00198396
	public virtual float GetStaminaRestorationFunc()
	{
		return 0f;
	}

	// Token: 0x0600351E RID: 13598 RVA: 0x0019A19D File Offset: 0x0019839D
	public virtual float GetStaminaCapacityFunc()
	{
		return 100f;
	}

	// Token: 0x0600351F RID: 13599 RVA: 0x0019A1A4 File Offset: 0x001983A4
	public virtual float GetHandsRestorationFunc()
	{
		return 0f;
	}

	// Token: 0x06003520 RID: 13600 RVA: 0x0019A1AB File Offset: 0x001983AB
	public virtual float GetHandsCapacityFunc()
	{
		return 100f;
	}

	// Token: 0x1700089F RID: 2207
	// (get) Token: 0x06003521 RID: 13601 RVA: 0x0019A1B2 File Offset: 0x001983B2
	public bool Boolean_0
	{
		get
		{
			return this.Overweight > 0f || this.WalkOverweight > 0f || this.WalkSpeedLimit < 1f || this.Float_3 > 0f;
		}
	}

	// Token: 0x170008A0 RID: 2208
	// (get) Token: 0x06003522 RID: 13602 RVA: 0x0019A1EA File Offset: 0x001983EA
	public bool BreathIsAudible
	{
		get
		{
			return !this.HoldingBreath && ((this.StaminaParameters.StaminaExhaustionStartsBreathSound && this.Stamina.Exhausted) || this.Oxygen.Exhausted);
		}
	}

	// Token: 0x06003523 RID: 13603 RVA: 0x003420E0 File Offset: 0x003402E0
	public virtual void Init(IPlayer iPlayer)
	{
		BasePhysicalClass.Class438 @class = new BasePhysicalClass.Class438();
		@class.BasePhysicalClass = this;
		Player player = iPlayer as Player;
		if (player == null)
		{
			if (iPlayer is ObservedPlayerView)
			{
				return;
			}
		}
		else
		{
			this.IobserverToPlayerBridge_0 = new BasePhysicalClass.PlayerBridge(player);
		}
		this.UpdateWeightLimits();
		this.Stamina = new GClass774(new GClass849<float>(new Func<float>(this.GetStaminaCapacityFunc)), new GClass849<float>(new Func<float>(this.GetStaminaRestorationFunc)));
		this.Oxygen = new GClass774(new GClass849<float>(new Func<float>(this.GetOxygenCapacityFunc)), new GClass849<float>(new Func<float>(this.GetOxygenRestorationFunc)));
		this.HandsStamina = new GClass774(new GClass849<float>(new Func<float>(this.GetHandsCapacityFunc)), new GClass849<float>(new Func<float>(this.GetHandsRestorationFunc)));
		this.PoseLevelIncreaseSpeed = new GClass849<float>(new Func<float>(@class.method_0));
		this.PoseLevelDecreaseSpeed = new GClass849<float>(new Func<float>(@class.method_1));
		@class.unsub = this.IobserverToPlayerBridge_0.Skills.Strength.OnLevelUp.Subscribe(new Action(this.OnWeightLimitsUpdated));
		this.IobserverToPlayerBridge_0.OnTotalWeightUpdated += this.method_1;
		this.IobserverToPlayerBridge_0.iPlayer.HealthController.EffectStartedEvent += this.method_6;
		this.IobserverToPlayerBridge_0.iPlayer.HealthController.EffectResidualEvent += this.method_6;
		this.IobserverToPlayerBridge_0.OnPhysicalConditionChanged += this.PhysicalConditionChanged;
		this.Action_6 = new Action(@class.method_2);
		this.MinStepSound = new GClass849<float>(new Func<float>(@class.method_3));
		this.TransitionSpeed = new GClass849<float>(new Func<float>(@class.method_4));
		this.Stamina.OnThresholdPass += this.method_8;
		if (this.IobserverToPlayerBridge_0.iPlayer.IsYourPlayer)
		{
			@class.unsub = (Action)Delegate.Combine(@class.unsub, GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3546>(new Action<GClass3546>(@class.method_5)));
		}
	}

	// Token: 0x06003524 RID: 13604 RVA: 0x0034230C File Offset: 0x0034050C
	public void LateUpdate()
	{
		if (this.Bool_1)
		{
			this.Bool_1 = false;
			float totalWeight = this.IobserverToPlayerBridge_0.TotalWeight;
			if (Math.Abs(this.PreviousWeight - totalWeight) > 0.01f)
			{
				this.OnWeightUpdated();
			}
		}
		if (this.Bool_3)
		{
			if (this.Stamina.Exhausted)
			{
				this.Fatigue += Time.deltaTime;
				if (this.Fatigue > this.StaminaParameters.FatigueAmountToCreateEffect)
				{
					this.IobserverToPlayerBridge_0.iPlayer.HealthController.AddFatigue();
					this.Fatigue = 0f;
					return;
				}
			}
			else if (this.Fatigue > 0f)
			{
				this.Fatigue -= this.StaminaParameters.FatigueRestorationRate * Time.deltaTime;
			}
		}
	}

	// Token: 0x06003525 RID: 13605 RVA: 0x0019A21D File Offset: 0x0019841D
	public void Unsubscribe()
	{
		Action action_ = this.Action_6;
		if (action_ != null)
		{
			action_();
		}
		this.Action_6 = null;
	}

	// Token: 0x06003526 RID: 13606 RVA: 0x0019A237 File Offset: 0x00198437
	public void method_0(GClass3546 invokedEvent)
	{
		if (this.IobserverToPlayerBridge_0.iPlayer.ProfileId == invokedEvent.PlayerProfileID)
		{
			this.Bool_3 = !invokedEvent.IsPaused;
		}
	}

	// Token: 0x06003527 RID: 13607 RVA: 0x0019A265 File Offset: 0x00198465
	public void method_1()
	{
		this.Bool_1 = true;
	}

	// Token: 0x06003528 RID: 13608 RVA: 0x0019A26E File Offset: 0x0019846E
	public virtual void PhysicalConditionChanged(EPhysicalCondition diff, EPhysicalCondition full)
	{
		if (diff == EPhysicalCondition.LeftLegDamaged || diff == EPhysicalCondition.RightLegDamaged)
		{
			this.MinStepSound.SetDirty();
		}
	}

	// Token: 0x06003529 RID: 13609 RVA: 0x0019A283 File Offset: 0x00198483
	public void method_2()
	{
		Action<bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this.Sprinting);
	}

	// Token: 0x0600352A RID: 13610 RVA: 0x0019A29B File Offset: 0x0019849B
	public virtual void InvokeInsufficient()
	{
		Action<bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(true);
	}

	// Token: 0x0600352B RID: 13611 RVA: 0x0019A2AE File Offset: 0x001984AE
	public void method_3()
	{
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600352C RID: 13612 RVA: 0x0019A2C0 File Offset: 0x001984C0
	public void method_4()
	{
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600352D RID: 13613 RVA: 0x0019A2D2 File Offset: 0x001984D2
	public void method_5()
	{
		Action action = this.action_5;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600352E RID: 13614 RVA: 0x0019A2E4 File Offset: 0x001984E4
	public void method_6(IEffect effect)
	{
		if (effect is GInterface375)
		{
			this.OnWeightLimitsUpdated();
		}
	}

	// Token: 0x0600352F RID: 13615 RVA: 0x0019A2F4 File Offset: 0x001984F4
	public void OnWeightLimitsUpdated()
	{
		this.UpdateWeightLimits();
		this.OnWeightUpdated();
	}

	// Token: 0x06003530 RID: 13616 RVA: 0x003423D4 File Offset: 0x003405D4
	public void UpdateWeightLimits()
	{
		if (!this.Bool_7 && !this.IobserverToPlayerBridge_0.iPlayer.IsAI)
		{
			BackendConfigSettingsClass.GClass1736 stamina = Singleton<BackendConfigSettingsClass>.Instance.Stamina;
			float d = this.IobserverToPlayerBridge_0.Skills.CarryingWeightRelativeModifier * this.IobserverToPlayerBridge_0.iPlayer.HealthController.CarryingWeightRelativeModifier;
			Vector2 b = new Vector2(this.IobserverToPlayerBridge_0.iPlayer.HealthController.CarryingWeightAbsoluteModifier, this.IobserverToPlayerBridge_0.iPlayer.HealthController.CarryingWeightAbsoluteModifier);
			BackendConfigSettingsClass.InertiaSettings inertia = Singleton<BackendConfigSettingsClass>.Instance.Inertia;
			Vector3 b2 = new Vector3(inertia.InertiaLimitsStep * (float)this.IobserverToPlayerBridge_0.Skills.Strength.SummaryLevel, inertia.InertiaLimitsStep * (float)this.IobserverToPlayerBridge_0.Skills.Strength.SummaryLevel, 0f);
			this.BaseInertiaLimits = inertia.InertiaLimits + b2;
			this.WalkOverweightLimits = stamina.WalkOverweightLimits * d + b;
			this.BaseOverweightLimits = stamina.BaseOverweightLimits * d + b;
			this.SprintOverweightLimits = stamina.SprintOverweightLimits * d + b;
			this.WalkSpeedOverweightLimits = stamina.WalkSpeedOverweightLimits * d + b;
			return;
		}
		this.WalkOverweightLimits.Set(9000f, 10000f);
		this.BaseOverweightLimits.Set(9000f, 10000f);
		this.SprintOverweightLimits.Set(9000f, 10000f);
		this.WalkSpeedOverweightLimits.Set(9000f, 10000f);
	}

	// Token: 0x06003531 RID: 13617 RVA: 0x00342580 File Offset: 0x00340780
	public float CalculateValue(Vector3 dependency, float weight)
	{
		float num = dependency.InverseLerp(weight);
		return Mathf.Lerp(num * num * num, num, dependency[2]);
	}

	// Token: 0x06003532 RID: 13618 RVA: 0x003425A8 File Offset: 0x003407A8
	public virtual void OnWeightUpdated()
	{
		float totalWeight = this.IobserverToPlayerBridge_0.TotalWeight;
		BackendConfigSettingsClass.InertiaSettings inertia = Singleton<BackendConfigSettingsClass>.Instance.Inertia;
		this.Inertia = this.CalculateValue(this.BaseInertiaLimits, totalWeight);
		this.SprintAcceleration = inertia.SprintAccelerationLimits.InverseLerp(this.Inertia);
		this.PreSprintAcceleration = inertia.PreSprintAccelerationLimits.Evaluate(this.Inertia);
		float time = Mathf.Lerp(inertia.MinMovementAccelerationRangeRight.x, inertia.MaxMovementAccelerationRangeRight.x, this.Inertia);
		float value = Mathf.Lerp(inertia.MinMovementAccelerationRangeRight.y, inertia.MaxMovementAccelerationRangeRight.y, this.Inertia);
		EFTHardSettings.Instance.MovementAccelerationRange.MoveKey(1, new Keyframe(time, value));
		this.Overweight = this.BaseOverweightLimits.InverseLerp(totalWeight);
		this.WalkOverweight = this.WalkOverweightLimits.InverseLerp(totalWeight);
		this.Float_3 = this.SprintOverweightLimits.InverseLerp(totalWeight);
		this.WalkSpeedLimit = 1f - this.WalkSpeedOverweightLimits.InverseLerp(totalWeight);
		this.MoveSideInertia = inertia.SideTime.Evaluate(this.Inertia);
		this.MoveDiagonalInertia = inertia.DiagonalTime.Evaluate(this.Inertia);
		if (this.IobserverToPlayerBridge_0.iPlayer.IsAI)
		{
			this.Float_3 = 0f;
		}
		this.FallDamageMultiplier = Mathf.Lerp(1f, this.StaminaParameters.FallDamageMultiplier, this.Overweight);
		this.SoundRadius = this.StaminaParameters.SoundRadius.Evaluate(this.Overweight);
		this.MinStepSound.SetDirty();
		this.TransitionSpeed.SetDirty();
		this.method_3();
		this.method_7(totalWeight);
	}

	// Token: 0x06003533 RID: 13619 RVA: 0x00342764 File Offset: 0x00340964
	public void method_7(float weight)
	{
		if (!this.IobserverToPlayerBridge_0.iPlayer.IsAI && !this.Bool_7)
		{
			bool boolean_ = this.Boolean_0;
			bool flag = this.Overweight >= 1f;
			if (this.Bool_5 != boolean_)
			{
				Action<bool> action = this.action_3;
				if (action != null)
				{
					action(boolean_);
				}
			}
			if (this.Bool_6 != flag)
			{
				Action<bool> action2 = this.action_4;
				if (action2 != null)
				{
					action2(flag);
				}
			}
			if (this.Bool_5 && weight > this.PreviousWeight)
			{
				this.method_4();
			}
			this.PreviousWeight = weight;
			this.Bool_5 = boolean_;
			this.Bool_6 = flag;
			return;
		}
		this.PreviousWeight = weight;
	}

	// Token: 0x06003534 RID: 13620 RVA: 0x0019A302 File Offset: 0x00198502
	public virtual void Sprint(bool target)
	{
		this.Bool_2 = target;
	}

	// Token: 0x06003535 RID: 13621 RVA: 0x0019A30B File Offset: 0x0019850B
	public virtual void Aim(float mass = 0f)
	{
	}

	// Token: 0x06003536 RID: 13622 RVA: 0x0019A30D File Offset: 0x0019850D
	public virtual void HoldBreath(bool enable)
	{
	}

	// Token: 0x06003537 RID: 13623 RVA: 0x0019A30F File Offset: 0x0019850F
	public virtual void Update(float dt)
	{
	}

	// Token: 0x06003538 RID: 13624 RVA: 0x0019A311 File Offset: 0x00198511
	public virtual void OnBreach()
	{
	}

	// Token: 0x06003539 RID: 13625 RVA: 0x0019A313 File Offset: 0x00198513
	public virtual void OnThrow(bool lowThrow)
	{
	}

	// Token: 0x0600353A RID: 13626 RVA: 0x0019A315 File Offset: 0x00198515
	public virtual void ConsumeAsMelee(float expense)
	{
	}

	// Token: 0x0600353B RID: 13627 RVA: 0x0019A317 File Offset: 0x00198517
	public virtual void OnJump(bool enabled)
	{
	}

	// Token: 0x0600353C RID: 13628 RVA: 0x0019A319 File Offset: 0x00198519
	public virtual void BulletHit(float staminaBurnRate)
	{
	}

	// Token: 0x0600353D RID: 13629 RVA: 0x0019A31B File Offset: 0x0019851B
	public virtual void StandUp()
	{
	}

	// Token: 0x0600353E RID: 13630 RVA: 0x0019A31D File Offset: 0x0019851D
	public virtual void ConsumePoseLevelChange(float notches)
	{
	}

	// Token: 0x0600353F RID: 13631 RVA: 0x0019A31F File Offset: 0x0019851F
	public virtual void OnWeaponSwitchFast(int weaponTypeMasteringLevel)
	{
	}

	// Token: 0x06003540 RID: 13632 RVA: 0x0019A321 File Offset: 0x00198521
	public virtual void OnVault()
	{
	}

	// Token: 0x06003541 RID: 13633 RVA: 0x0019A323 File Offset: 0x00198523
	public virtual void OnClimb()
	{
	}

	// Token: 0x06003542 RID: 13634 RVA: 0x00342810 File Offset: 0x00340A10
	public Action SubscribeToAudibleEffects(Action updateBreathStatus)
	{
		BasePhysicalClass.Class439 @class = new BasePhysicalClass.Class439();
		@class.BasePhysicalClass = this;
		@class.updateBreathStatus = updateBreathStatus;
		this.HoldBreathChanged += @class.updateBreathStatus;
		this.Oxygen.OnValueChanged += @class.updateBreathStatus;
		Action action = new Action(@class.method_0);
		if (this.StaminaParameters.StaminaExhaustionStartsBreathSound)
		{
			this.Stamina.OnValueChanged += @class.updateBreathStatus;
			action = (Action)Delegate.Combine(action, new Action(@class.method_1));
		}
		return action;
	}

	// Token: 0x06003543 RID: 13635 RVA: 0x0019A325 File Offset: 0x00198525
	public void method_8()
	{
		this.TransitionSpeed.SetDirty();
	}

	// Token: 0x0400291C RID: 10524
	[NonSerialized]
	public const float Float_0 = 0.6f;

	// Token: 0x0400291D RID: 10525
	[NonSerialized]
	public BasePhysicalClass.IObserverToPlayerBridge IobserverToPlayerBridge_0;

	// Token: 0x0400291E RID: 10526
	public float MaxPoseLevel = 1f;

	// Token: 0x0400291F RID: 10527
	public float Overweight;

	// Token: 0x04002920 RID: 10528
	public float WalkOverweight;

	// Token: 0x04002921 RID: 10529
	public float WalkSpeedLimit = 1f;

	// Token: 0x04002922 RID: 10530
	public float Inertia;

	// Token: 0x04002923 RID: 10531
	public float MoveSideInertia;

	// Token: 0x04002924 RID: 10532
	public float MoveDiagonalInertia;

	// Token: 0x04002925 RID: 10533
	public GClass849<float> MinStepSound;

	// Token: 0x04002926 RID: 10534
	public GClass849<float> TransitionSpeed;

	// Token: 0x04002927 RID: 10535
	public GClass849<float> PoseLevelIncreaseSpeed;

	// Token: 0x04002928 RID: 10536
	public GClass849<float> PoseLevelDecreaseSpeed;

	// Token: 0x04002929 RID: 10537
	public float SoundRadius = 1f;

	// Token: 0x0400292A RID: 10538
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400292B RID: 10539
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400292C RID: 10540
	public float Fatigue;

	// Token: 0x0400292D RID: 10541
	public GClass774 Stamina;

	// Token: 0x0400292E RID: 10542
	public GClass774 HandsStamina;

	// Token: 0x0400292F RID: 10543
	public GClass774 Oxygen;

	// Token: 0x04002930 RID: 10544
	public float CapacityBuff;

	// Token: 0x04002931 RID: 10545
	[NonSerialized]
	public float Float_2;

	// Token: 0x04002932 RID: 10546
	public float FallDamageMultiplier = 1f;

	// Token: 0x04002933 RID: 10547
	public float StaminaCapacity = Singleton<BackendConfigSettingsClass>.Instance.Stamina.Capacity;

	// Token: 0x04002934 RID: 10548
	public float StaminaRestoreRate = Singleton<BackendConfigSettingsClass>.Instance.Stamina.BaseRestorationRate;

	// Token: 0x04002935 RID: 10549
	public float HandsCapacity = Singleton<BackendConfigSettingsClass>.Instance.Stamina.HandsCapacity;

	// Token: 0x04002936 RID: 10550
	public float HandsRestoreRate = Singleton<BackendConfigSettingsClass>.Instance.Stamina.HandsRestoration;

	// Token: 0x04002937 RID: 10551
	public float OxygenCapacity = Singleton<BackendConfigSettingsClass>.Instance.Stamina.OxygenCapacity;

	// Token: 0x04002938 RID: 10552
	public float OxygenRestoreRate = Singleton<BackendConfigSettingsClass>.Instance.Stamina.OxygenRestoration;

	// Token: 0x04002939 RID: 10553
	public Vector2 WalkOverweightLimits;

	// Token: 0x0400293A RID: 10554
	public Vector2 BaseOverweightLimits;

	// Token: 0x0400293B RID: 10555
	public Vector3 BaseInertiaLimits;

	// Token: 0x0400293C RID: 10556
	public Vector2 SprintOverweightLimits;

	// Token: 0x0400293D RID: 10557
	public Vector2 WalkSpeedOverweightLimits;

	// Token: 0x0400293E RID: 10558
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400293F RID: 10559
	public float PreviousWeight;

	// Token: 0x04002940 RID: 10560
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04002941 RID: 10561
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04002942 RID: 10562
	[NonSerialized]
	public BasePhysicalClass.PhysicalStateStruct PhysicalStateStruct;

	// Token: 0x04002943 RID: 10563
	[NonSerialized]
	public bool Bool_3 = true;

	// Token: 0x04002944 RID: 10564
	[CompilerGenerated]
	private Action<bool> action_0;

	// Token: 0x04002945 RID: 10565
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04002946 RID: 10566
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x04002947 RID: 10567
	[CompilerGenerated]
	private Action<bool> action_3;

	// Token: 0x04002948 RID: 10568
	[CompilerGenerated]
	private Action<bool> action_4;

	// Token: 0x04002949 RID: 10569
	[CompilerGenerated]
	private Action action_5;

	// Token: 0x0400294A RID: 10570
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400294B RID: 10571
	public float SprintAcceleration;

	// Token: 0x0400294C RID: 10572
	public float PreSprintAcceleration;

	// Token: 0x0400294D RID: 10573
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400294E RID: 10574
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x0400294F RID: 10575
	[NonSerialized]
	public Action Action_6;

	// Token: 0x04002950 RID: 10576
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x020023E2 RID: 9186
	public interface IObserverToPlayerBridge
	{
		// Token: 0x17002D10 RID: 11536
		// (get) Token: 0x06011290 RID: 70288
		IPlayer iPlayer { get; }

		// Token: 0x17002D11 RID: 11537
		// (get) Token: 0x06011291 RID: 70289
		SkillManager Skills { get; }

		// Token: 0x17002D12 RID: 11538
		// (get) Token: 0x06011292 RID: 70290
		float TotalWeight { get; }

		// Token: 0x14000477 RID: 1143
		// (add) Token: 0x06011293 RID: 70291
		// (remove) Token: 0x06011294 RID: 70292
		event Action OnTotalWeightUpdated;

		// Token: 0x14000478 RID: 1144
		// (add) Token: 0x06011295 RID: 70293
		// (remove) Token: 0x06011296 RID: 70294
		event Action<EPhysicalCondition, EPhysicalCondition> OnPhysicalConditionChanged;

		// Token: 0x06011297 RID: 70295
		bool PhysicalConditionContainsAny(EPhysicalCondition c);
	}

	// Token: 0x020023E3 RID: 9187
	public class PlayerBridge : BasePhysicalClass.IObserverToPlayerBridge
	{
		// Token: 0x17002D13 RID: 11539
		// (get) Token: 0x06011298 RID: 70296 RVA: 0x002326D8 File Offset: 0x002308D8
		public IPlayer iPlayer
		{
			get
			{
				return this.Player_0;
			}
		}

		// Token: 0x17002D14 RID: 11540
		// (get) Token: 0x06011299 RID: 70297 RVA: 0x002326E0 File Offset: 0x002308E0
		public SkillManager Skills
		{
			get
			{
				return this.Player_0.Skills;
			}
		}

		// Token: 0x17002D15 RID: 11541
		// (get) Token: 0x0601129A RID: 70298 RVA: 0x006523D8 File Offset: 0x006505D8
		public float TotalWeight
		{
			get
			{
				return this.Player_0.Skills.StrengthBuffElite ? this.Player_0.InventoryController.Inventory.TotalWeightEliteSkill : this.Player_0.InventoryController.Inventory.TotalWeight;
			}
		}

		// Token: 0x14000479 RID: 1145
		// (add) Token: 0x0601129B RID: 70299 RVA: 0x00652430 File Offset: 0x00650630
		// (remove) Token: 0x0601129C RID: 70300 RVA: 0x00652468 File Offset: 0x00650668
		public event Action OnTotalWeightUpdated
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400047A RID: 1146
		// (add) Token: 0x0601129D RID: 70301 RVA: 0x006524A0 File Offset: 0x006506A0
		// (remove) Token: 0x0601129E RID: 70302 RVA: 0x006524D8 File Offset: 0x006506D8
		public event Action<EPhysicalCondition, EPhysicalCondition> OnPhysicalConditionChanged
		{
			[CompilerGenerated]
			add
			{
				Action<EPhysicalCondition, EPhysicalCondition> action = this.action_1;
				Action<EPhysicalCondition, EPhysicalCondition> action2;
				do
				{
					action2 = action;
					Action<EPhysicalCondition, EPhysicalCondition> value2 = (Action<EPhysicalCondition, EPhysicalCondition>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EPhysicalCondition, EPhysicalCondition>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EPhysicalCondition, EPhysicalCondition> action = this.action_1;
				Action<EPhysicalCondition, EPhysicalCondition> action2;
				do
				{
					action2 = action;
					Action<EPhysicalCondition, EPhysicalCondition> value2 = (Action<EPhysicalCondition, EPhysicalCondition>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EPhysicalCondition, EPhysicalCondition>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0601129F RID: 70303 RVA: 0x002326ED File Offset: 0x002308ED
		public bool PhysicalConditionContainsAny(EPhysicalCondition c)
		{
			return this.Player_0.MovementContext.PhysicalConditionContainsAny(c);
		}

		// Token: 0x060112A0 RID: 70304 RVA: 0x00652510 File Offset: 0x00650710
		public PlayerBridge(Player player)
		{
			this.Player_0 = player;
			this.action_0 = null;
			this.action_1 = null;
			player.InventoryController.Inventory.OnWeightUpdated.Subscribe(new Action(this.method_0));
			player.MovementContext.PhysicalConditionChanged += this.method_1;
		}

		// Token: 0x060112A1 RID: 70305 RVA: 0x00232700 File Offset: 0x00230900
		public void method_0()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x060112A2 RID: 70306 RVA: 0x00232712 File Offset: 0x00230912
		public void method_1(EPhysicalCondition adddedOrRemoved, EPhysicalCondition result)
		{
			Action<EPhysicalCondition, EPhysicalCondition> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(adddedOrRemoved, result);
		}

		// Token: 0x0400D5DF RID: 54751
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400D5E0 RID: 54752
		[CompilerGenerated]
		private Action<EPhysicalCondition, EPhysicalCondition> action_1;

		// Token: 0x0400D5E1 RID: 54753
		[NonSerialized]
		public Player Player_0;
	}

	// Token: 0x020023E4 RID: 9188
	public class ObserverBridge : BasePhysicalClass.IObserverToPlayerBridge
	{
		// Token: 0x17002D16 RID: 11542
		// (get) Token: 0x060112A3 RID: 70307 RVA: 0x00232726 File Offset: 0x00230926
		public IPlayer iPlayer
		{
			get
			{
				return this.ObservedPlayerView_0;
			}
		}

		// Token: 0x17002D17 RID: 11543
		// (get) Token: 0x060112A4 RID: 70308 RVA: 0x0023272E File Offset: 0x0023092E
		public SkillManager Skills
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17002D18 RID: 11544
		// (get) Token: 0x060112A5 RID: 70309 RVA: 0x00232731 File Offset: 0x00230931
		public float TotalWeight
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x1400047B RID: 1147
		// (add) Token: 0x060112A6 RID: 70310 RVA: 0x00652574 File Offset: 0x00650774
		// (remove) Token: 0x060112A7 RID: 70311 RVA: 0x006525AC File Offset: 0x006507AC
		public event Action OnTotalWeightUpdated
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400047C RID: 1148
		// (add) Token: 0x060112A8 RID: 70312 RVA: 0x006525E4 File Offset: 0x006507E4
		// (remove) Token: 0x060112A9 RID: 70313 RVA: 0x0065261C File Offset: 0x0065081C
		public event Action<EPhysicalCondition, EPhysicalCondition> OnPhysicalConditionChanged
		{
			[CompilerGenerated]
			add
			{
				Action<EPhysicalCondition, EPhysicalCondition> action = this.action_1;
				Action<EPhysicalCondition, EPhysicalCondition> action2;
				do
				{
					action2 = action;
					Action<EPhysicalCondition, EPhysicalCondition> value2 = (Action<EPhysicalCondition, EPhysicalCondition>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EPhysicalCondition, EPhysicalCondition>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EPhysicalCondition, EPhysicalCondition> action = this.action_1;
				Action<EPhysicalCondition, EPhysicalCondition> action2;
				do
				{
					action2 = action;
					Action<EPhysicalCondition, EPhysicalCondition> value2 = (Action<EPhysicalCondition, EPhysicalCondition>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EPhysicalCondition, EPhysicalCondition>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x060112AA RID: 70314 RVA: 0x00232738 File Offset: 0x00230938
		public bool PhysicalConditionContainsAny(EPhysicalCondition c)
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.HealthController.PhysicalConditionContainsAny(c);
		}

		// Token: 0x060112AB RID: 70315 RVA: 0x00232750 File Offset: 0x00230950
		public ObserverBridge(ObservedPlayerView player)
		{
			this.ObservedPlayerView_0 = player;
			this.action_0 = null;
			this.action_1 = null;
			this.ObservedPlayerView_0.ObservedPlayerController.HealthController.OnPhysicalConditionChanged += this.method_1;
		}

		// Token: 0x060112AC RID: 70316 RVA: 0x0023278E File Offset: 0x0023098E
		public void method_0()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x060112AD RID: 70317 RVA: 0x002327A0 File Offset: 0x002309A0
		public void method_1(EPhysicalCondition adddedOrRemoved, EPhysicalCondition result)
		{
			Action<EPhysicalCondition, EPhysicalCondition> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(adddedOrRemoved, result);
		}

		// Token: 0x0400D5E2 RID: 54754
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400D5E3 RID: 54755
		[CompilerGenerated]
		private Action<EPhysicalCondition, EPhysicalCondition> action_1;

		// Token: 0x0400D5E4 RID: 54756
		[NonSerialized]
		public ObservedPlayerView ObservedPlayerView_0;
	}

	// Token: 0x020023E5 RID: 9189
	public struct PhysicalStateStruct
	{
		// Token: 0x060112AE RID: 70318 RVA: 0x002327B4 File Offset: 0x002309B4
		public bool Equals(BasePhysicalClass.PhysicalStateStruct other)
		{
			return other.StaminaExhausted == this.StaminaExhausted && other.OxygenExhausted == this.OxygenExhausted && other.HandsExhausted == this.HandsExhausted;
		}

		// Token: 0x0400D5E5 RID: 54757
		public bool StaminaExhausted;

		// Token: 0x0400D5E6 RID: 54758
		public bool OxygenExhausted;

		// Token: 0x0400D5E7 RID: 54759
		public bool HandsExhausted;
	}

	// Token: 0x020023E6 RID: 9190
	[CompilerGenerated]
	public class Class438
	{
		// Token: 0x060112B0 RID: 70320 RVA: 0x00652654 File Offset: 0x00650854
		public float method_0()
		{
			return this.BasePhysicalClass.StaminaParameters.PoseLevelIncreaseSpeed.Evaluate(Mathf.Max(this.BasePhysicalClass.Overweight, this.BasePhysicalClass.Stamina.Exhausted ? 0.9f : 0f));
		}

		// Token: 0x060112B1 RID: 70321 RVA: 0x006526A4 File Offset: 0x006508A4
		public float method_1()
		{
			return this.BasePhysicalClass.StaminaParameters.PoseLevelDecreaseSpeed.Evaluate(Mathf.Max(this.BasePhysicalClass.Overweight, this.BasePhysicalClass.Stamina.Exhausted ? 0.9f : 0f));
		}

		// Token: 0x060112B2 RID: 70322 RVA: 0x006526F4 File Offset: 0x006508F4
		public void method_2()
		{
			this.BasePhysicalClass.IobserverToPlayerBridge_0.OnPhysicalConditionChanged -= this.BasePhysicalClass.PhysicalConditionChanged;
			this.unsub();
			this.BasePhysicalClass.IobserverToPlayerBridge_0.OnTotalWeightUpdated -= this.BasePhysicalClass.method_1;
			this.BasePhysicalClass.IobserverToPlayerBridge_0.iPlayer.HealthController.EffectStartedEvent -= this.BasePhysicalClass.method_6;
			this.BasePhysicalClass.IobserverToPlayerBridge_0.iPlayer.HealthController.EffectResidualEvent -= this.BasePhysicalClass.method_6;
			this.BasePhysicalClass.Stamina.OnThresholdPass -= this.BasePhysicalClass.method_8;
			this.BasePhysicalClass.TransitionSpeed.Dispose();
			this.BasePhysicalClass.MinStepSound.Dispose();
		}

		// Token: 0x060112B3 RID: 70323 RVA: 0x002327EA File Offset: 0x002309EA
		public float method_3()
		{
			if (!this.BasePhysicalClass.IobserverToPlayerBridge_0.PhysicalConditionContainsAny(EPhysicalCondition.LeftLegDamaged | EPhysicalCondition.RightLegDamaged))
			{
				return 0.6f * this.BasePhysicalClass.Overweight;
			}
			return 0.6f;
		}

		// Token: 0x060112B4 RID: 70324 RVA: 0x00232816 File Offset: 0x00230A16
		public float method_4()
		{
			return this.BasePhysicalClass.StaminaParameters.TransitionSpeed.Evaluate(Mathf.Max(this.BasePhysicalClass.Overweight, (float)(this.BasePhysicalClass.Stamina.Exhausted ? 1 : 0)));
		}

		// Token: 0x060112B5 RID: 70325 RVA: 0x00232854 File Offset: 0x00230A54
		public void method_5(GClass3546 calledEvent)
		{
			this.BasePhysicalClass.method_0(calledEvent);
		}

		// Token: 0x0400D5E8 RID: 54760
		public BasePhysicalClass BasePhysicalClass;

		// Token: 0x0400D5E9 RID: 54761
		public Action unsub;
	}

	// Token: 0x020023E7 RID: 9191
	[CompilerGenerated]
	public class Class439
	{
		// Token: 0x060112B7 RID: 70327 RVA: 0x0023286A File Offset: 0x00230A6A
		public void method_0()
		{
			this.BasePhysicalClass.Oxygen.OnValueChanged -= this.updateBreathStatus;
			this.BasePhysicalClass.HoldBreathChanged -= this.updateBreathStatus;
		}

		// Token: 0x060112B8 RID: 70328 RVA: 0x00232893 File Offset: 0x00230A93
		public void method_1()
		{
			this.BasePhysicalClass.Stamina.OnValueChanged -= this.updateBreathStatus;
		}

		// Token: 0x0400D5EA RID: 54762
		public BasePhysicalClass BasePhysicalClass;

		// Token: 0x0400D5EB RID: 54763
		public Action updateBreathStatus;
	}
}
