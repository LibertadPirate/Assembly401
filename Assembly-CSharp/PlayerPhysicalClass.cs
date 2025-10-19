using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.WeaponMounting;
using UnityEngine;

// Token: 0x02000627 RID: 1575
public class PlayerPhysicalClass : BasePhysicalClass
{
	// Token: 0x1700087C RID: 2172
	// (get) Token: 0x060034AC RID: 13484 RVA: 0x00199C6D File Offset: 0x00197E6D
	public override bool Exhausted
	{
		get
		{
			return this.Stamina.Current < 15f || this.Oxygen.Current < 15f;
		}
	}

	// Token: 0x1700087D RID: 2173
	// (get) Token: 0x060034AD RID: 13485 RVA: 0x00199C95 File Offset: 0x00197E95
	public override bool CanSprint
	{
		get
		{
			return this.Stamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.Sprint]);
		}
	}

	// Token: 0x1700087E RID: 2174
	// (get) Token: 0x060034AE RID: 13486 RVA: 0x00199CAE File Offset: 0x00197EAE
	public override bool Sprinting
	{
		get
		{
			return this.Bool_8;
		}
	}

	// Token: 0x1700087F RID: 2175
	// (get) Token: 0x060034AF RID: 13487 RVA: 0x00199CB6 File Offset: 0x00197EB6
	public override bool HoldingBreath
	{
		get
		{
			return this.Oxygen.Consumptions.Contains(this.Consumptions[PlayerPhysicalClass.EConsumptionType.HoldBreath]);
		}
	}

	// Token: 0x17000880 RID: 2176
	// (get) Token: 0x060034B0 RID: 13488 RVA: 0x00199CD4 File Offset: 0x00197ED4
	public override bool CanJump
	{
		get
		{
			return this.Stamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.Jump]);
		}
	}

	// Token: 0x17000881 RID: 2177
	// (get) Token: 0x060034B1 RID: 13489 RVA: 0x0034058C File Offset: 0x0033E78C
	public override bool CanVault
	{
		get
		{
			if (this.Player_0.VaultingParameters.VaultingHeight > Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.VaultSettings.MaxWithoutHandHeight)
			{
				return this.Stamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultLegs]) && this.HandsStamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultHands]);
			}
			return this.Stamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultLegs]);
		}
	}

	// Token: 0x17000882 RID: 2178
	// (get) Token: 0x060034B2 RID: 13490 RVA: 0x00340614 File Offset: 0x0033E814
	public override bool CanClimb
	{
		get
		{
			if (this.Player_0.VaultingParameters.VaultingHeight > Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.ClimbSettings.MaxWithoutHandHeight)
			{
				return this.Stamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbLegs]) && this.HandsStamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbHands]);
			}
			return this.Stamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbLegs]);
		}
	}

	// Token: 0x17000883 RID: 2179
	// (get) Token: 0x060034B3 RID: 13491 RVA: 0x00199CED File Offset: 0x00197EED
	public override bool CanMeleeHit
	{
		get
		{
			return this.Stamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.Melee]) || this.HandsStamina.CanAdd(this.Consumptions[PlayerPhysicalClass.EConsumptionType.Melee]);
		}
	}

	// Token: 0x17000884 RID: 2180
	// (set) Token: 0x060034B4 RID: 13492 RVA: 0x00199D21 File Offset: 0x00197F21
	public override bool BerserkRestorationFactor
	{
		set
		{
			this.HandsStamina.ForceMode = value;
			this.Stamina.ForceMode = value;
		}
	}

	// Token: 0x17000885 RID: 2181
	// (get) Token: 0x060034B5 RID: 13493 RVA: 0x00199D3B File Offset: 0x00197F3B
	public override float FastWeaponSwitchStaminaLack
	{
		get
		{
			return this.Float_14;
		}
	}

	// Token: 0x17000886 RID: 2182
	// (get) Token: 0x060034B6 RID: 13494 RVA: 0x0034069C File Offset: 0x0033E89C
	public float Single_0
	{
		get
		{
			return Singleton<BackendConfigSettingsClass>.Instance.StaminaDrain.GetAt(this.Player_0.HealthController.Hydration.Normalized);
		}
	}

	// Token: 0x060034B7 RID: 13495 RVA: 0x003406D0 File Offset: 0x0033E8D0
	public PlayerPhysicalClass()
	{
		BackendConfigSettingsClass.GClass1736 stamina = Singleton<BackendConfigSettingsClass>.Instance.Stamina;
		this.Float_6 = stamina.AimConsumptionByPose.ToArray();
		this.Float_7 = stamina.RestorationMultiplierByPose.ToArray();
		this.Float_8 = stamina.OverweightConsumptionByPose.ToArray();
	}

	// Token: 0x060034B8 RID: 13496 RVA: 0x00340754 File Offset: 0x0033E954
	public override void Init(IPlayer player)
	{
		PlayerPhysicalClass.Class436 @class = new PlayerPhysicalClass.Class436();
		@class.PlayerPhysicalClass = this;
		Player player2 = player as Player;
		if (player2 != null)
		{
			this.Player_0 = player2;
			base.Init(player);
			this.Player_0.HealthController.EnergyChangedEvent += this.method_19;
			@class.unsub = this.IobserverToPlayerBridge_0.Skills.Endurance.OnLevelUp.Subscribe(new Action(this.method_18));
			@class.unsub = (Action)Delegate.Combine(@class.unsub, this.Player_0.Skills.Strength.OnLevelUp.Subscribe(new Action(this.method_10)));
			this.Player_0.HealthController.HydrationChangedEvent += this.method_20;
			this.Player_0.MovementContext.OnStateChanged += this.method_16;
			this.Player_0.MovementContext.OnPoseChanged += this.method_17;
			this.Stamina.OnChanged += this.method_15;
			this.Stamina.OnValueChanged += this.method_14;
			this.Stamina.OnThresholdPass += this.method_9;
			this.Stamina.OnExpired += this.method_12;
			this.HandsStamina.OnExpired += this.method_11;
			this.Oxygen.OnExpired += this.method_13;
			this.Action_6 = (Action)Delegate.Combine(this.Action_6, new Action(@class.method_0));
			this.Gclass773_0.Delta = new GClass848<float>(new Func<float>(@class.method_1));
			this.Consumptions.Clear();
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Jump] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.Jump)
			{
				Availability = new GClass848<bool>(new Func<bool>(@class.method_2)),
				Delta = new GClass848<float>(new Func<float>(@class.method_3)),
				StartThreshold = 15f,
				Downtime = 1f,
				PrimaryTarget = (PlayerPhysicalClass.EConsumptionTarget.Base | PlayerPhysicalClass.EConsumptionTarget.Oxygen)
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Melee] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.Melee)
			{
				StartThreshold = 10f,
				Downtime = 0.5f,
				Delta = new GClass848<float>(new Func<float>(@class.method_4)),
				PrimaryTarget = (PlayerPhysicalClass.EConsumptionTarget.Hands | PlayerPhysicalClass.EConsumptionTarget.Oxygen)
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Wound] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.Wound)
			{
				Delta = new GClass848<float>(new Func<float>(@class.method_5)),
				AllowsRestoration = true,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Base
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.StandUp] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.StandUp)
			{
				Downtime = 1.5f,
				Delta = new GClass848<float>(new Func<float>(@class.method_6)),
				PrimaryTarget = (PlayerPhysicalClass.EConsumptionTarget.Base | PlayerPhysicalClass.EConsumptionTarget.Hands | PlayerPhysicalClass.EConsumptionTarget.Oxygen),
				AllowsRestoration = (this.Overweight >= 1f)
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Walk] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.Walk)
			{
				Delta = new GClass849<float>(new Func<float>(@class.method_7)),
				Downtime = 0.1f,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Base
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Sprint] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.Sprint)
			{
				Availability = new GClass848<bool>(new Func<bool>(@class.method_8)),
				Delta = new GClass849<float>(new Func<float>(@class.method_9)),
				Requires = PlayerPhysicalClass.EConsumptionTarget.Base,
				Downtime = 1f,
				StartThreshold = 15f,
				PrimaryTarget = (PlayerPhysicalClass.EConsumptionTarget.Base | PlayerPhysicalClass.EConsumptionTarget.Oxygen)
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Aim] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.Aim)
			{
				Delta = new GClass849<float>(new Func<float>(@class.method_10)),
				Requires = PlayerPhysicalClass.EConsumptionTarget.None,
				AllowsRestoration = false,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Hands
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.OverweightIdle] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.OverweightIdle)
			{
				Delta = new GClass849<float>(new Func<float>(@class.method_11)),
				AllowsRestoration = true,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Base
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.HoldBreath] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.HoldBreath)
			{
				Delta = new GClass848<float>(new Func<float>(@class.method_12)),
				StartThreshold = 15f,
				Requires = PlayerPhysicalClass.EConsumptionTarget.Oxygen,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Oxygen
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Prone] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.Prone)
			{
				Delta = new GClass849<float>(new Func<float>(@class.method_13)),
				Downtime = 0.5f,
				PrimaryTarget = (PlayerPhysicalClass.EConsumptionTarget.Base | PlayerPhysicalClass.EConsumptionTarget.Hands | PlayerPhysicalClass.EConsumptionTarget.Oxygen)
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.SitToStand] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.SitToStand)
			{
				Delta = new GClass848<float>(new Func<float>(@class.method_14)),
				Downtime = 0.5f,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Base,
				AllowsRestoration = (this.Overweight >= 1f)
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.FastWeaponSwitch] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.FastWeaponSwitch)
			{
				Delta = new GClass848<float>(new Func<float>(@class.method_15)),
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Hands
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultLegs] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.VaultLegs)
			{
				Delta = new GClass849<float>(new Func<float>(@class.method_16)),
				StartThreshold = 15f,
				Downtime = 0.1f,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Base
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbLegs] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.ClimbLegs)
			{
				Delta = new GClass849<float>(new Func<float>(@class.method_17)),
				StartThreshold = 15f,
				Downtime = 0.1f,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Base
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultHands] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.VaultHands)
			{
				Delta = new GClass849<float>(new Func<float>(@class.method_18)),
				StartThreshold = 15f,
				Downtime = 0.1f,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Hands
			};
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbHands] = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.ClimbHands)
			{
				Delta = new GClass849<float>(new Func<float>(@class.method_19)),
				StartThreshold = 15f,
				Downtime = 0.1f,
				PrimaryTarget = PlayerPhysicalClass.EConsumptionTarget.Hands
			};
			return;
		}
	}

	// Token: 0x060034B9 RID: 13497 RVA: 0x00199D43 File Offset: 0x00197F43
	public void method_9()
	{
		this.PoseLevelIncreaseSpeed.SetDirty();
		this.PoseLevelDecreaseSpeed.SetDirty();
	}

	// Token: 0x060034BA RID: 13498 RVA: 0x00199D5B File Offset: 0x00197F5B
	public void method_10()
	{
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Aim].Delta.SetDirty();
	}

	// Token: 0x060034BB RID: 13499 RVA: 0x00340D98 File Offset: 0x0033EF98
	public void method_11()
	{
		for (int i = this.Oxygen.Consumptions.Count - 1; i >= 0; i--)
		{
			if ((this.Oxygen.Consumptions[i].Requires & PlayerPhysicalClass.EConsumptionTarget.Hands) != (PlayerPhysicalClass.EConsumptionTarget)0)
			{
				this.Oxygen.Consumptions[i].SetActive(this, false);
			}
		}
	}

	// Token: 0x060034BC RID: 13500 RVA: 0x00340DF4 File Offset: 0x0033EFF4
	public void method_12()
	{
		for (int i = this.Stamina.Consumptions.Count - 1; i >= 0; i--)
		{
			if ((this.Stamina.Consumptions[i].Requires & PlayerPhysicalClass.EConsumptionTarget.Base) != (PlayerPhysicalClass.EConsumptionTarget)0)
			{
				this.Stamina.Consumptions[i].SetActive(this, false);
			}
		}
	}

	// Token: 0x060034BD RID: 13501 RVA: 0x00340E50 File Offset: 0x0033F050
	public void method_13()
	{
		for (int i = this.Oxygen.Consumptions.Count - 1; i >= 0; i--)
		{
			if ((this.Oxygen.Consumptions[i].Requires & PlayerPhysicalClass.EConsumptionTarget.Oxygen) != (PlayerPhysicalClass.EConsumptionTarget)0)
			{
				this.Oxygen.Consumptions[i].SetActive(this, false);
			}
		}
	}

	// Token: 0x060034BE RID: 13502 RVA: 0x00199D73 File Offset: 0x00197F73
	public void method_14()
	{
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.HoldBreath].Delta.SetDirty();
	}

	// Token: 0x060034BF RID: 13503 RVA: 0x00199D8B File Offset: 0x00197F8B
	public override void StandUp()
	{
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.StandUp].Consume(this, false);
	}

	// Token: 0x060034C0 RID: 13504 RVA: 0x00199DA0 File Offset: 0x00197FA0
	public void method_15()
	{
		this.Bool_8 = this.Stamina.Consumptions.Contains(this.Consumptions[PlayerPhysicalClass.EConsumptionType.Sprint]);
		base.method_2();
	}

	// Token: 0x060034C1 RID: 13505 RVA: 0x00340EAC File Offset: 0x0033F0AC
	public void method_16(EPlayerState previousState, EPlayerState nextState)
	{
		if (nextState != EPlayerState.ProneMove)
		{
			if (nextState == EPlayerState.Run)
			{
				this.Consumptions[PlayerPhysicalClass.EConsumptionType.Walk].SetActive(this, true);
			}
		}
		else if (this.Overweight >= 1f)
		{
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Prone].SetActive(this, true);
		}
		if (previousState != EPlayerState.ProneMove)
		{
			if (previousState == EPlayerState.Run)
			{
				this.Consumptions[PlayerPhysicalClass.EConsumptionType.Walk].SetActive(this, false);
				return;
			}
		}
		else
		{
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Prone].SetActive(this, false);
		}
	}

	// Token: 0x060034C2 RID: 13506 RVA: 0x00199DCA File Offset: 0x00197FCA
	public override void PhysicalConditionChanged(EPhysicalCondition diff, EPhysicalCondition full)
	{
		if (diff > EPhysicalCondition.RightLegDamaged)
		{
			if (diff != EPhysicalCondition.LeftArmDamaged)
			{
				if (diff != EPhysicalCondition.RightArmDamaged)
				{
					return;
				}
			}
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Aim].Delta.SetDirty();
			return;
		}
		if (diff != EPhysicalCondition.LeftLegDamaged && diff != EPhysicalCondition.RightLegDamaged)
		{
			return;
		}
		this.MinStepSound.SetDirty();
	}

	// Token: 0x060034C3 RID: 13507 RVA: 0x00340F28 File Offset: 0x0033F128
	public void method_17(int i)
	{
		PlayerPhysicalClass.EPose epose_ = this.Epose_0;
		this.Epose_0 = (PlayerPhysicalClass.EPose)i;
		if (this.Epose_0 == epose_)
		{
			return;
		}
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.OverweightIdle].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Aim].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Walk].Delta.SetDirty();
		this.Stamina.SelfRestoration.SetDirty();
		this.HandsStamina.SelfRestoration.SetDirty();
	}

	// Token: 0x060034C4 RID: 13508 RVA: 0x00340FB0 File Offset: 0x0033F1B0
	public override void OnWeightUpdated()
	{
		BackendConfigSettingsClass.InertiaSettings inertia = Singleton<BackendConfigSettingsClass>.Instance.Inertia;
		float num = this.IobserverToPlayerBridge_0.Skills.StrengthBuffElite ? this.Player_0.InventoryController.Inventory.TotalWeightEliteSkill : this.Player_0.InventoryController.Inventory.TotalWeight;
		this.Inertia = base.CalculateValue(this.BaseInertiaLimits, num);
		this.SprintAcceleration = inertia.SprintAccelerationLimits.InverseLerp(this.Inertia);
		this.PreSprintAcceleration = inertia.PreSprintAccelerationLimits.Evaluate(this.Inertia);
		float time = Mathf.Lerp(inertia.MinMovementAccelerationRangeRight.x, inertia.MaxMovementAccelerationRangeRight.x, this.Inertia);
		float value = Mathf.Lerp(inertia.MinMovementAccelerationRangeRight.y, inertia.MaxMovementAccelerationRangeRight.y, this.Inertia);
		EFTHardSettings.Instance.MovementAccelerationRange.MoveKey(1, new Keyframe(time, value));
		this.Overweight = this.BaseOverweightLimits.InverseLerp(num);
		this.WalkOverweight = this.WalkOverweightLimits.InverseLerp(num);
		this.WalkSpeedLimit = 1f - this.WalkSpeedOverweightLimits.InverseLerp(num);
		this.Float_3 = this.SprintOverweightLimits.InverseLerp(num);
		this.MoveSideInertia = inertia.SideTime.Evaluate(this.Inertia);
		this.MoveDiagonalInertia = inertia.DiagonalTime.Evaluate(this.Inertia);
		if (this.Player_0.IsAI)
		{
			this.Float_3 = 0f;
		}
		this.MaxPoseLevel = ((this.Overweight >= 1f) ? 0.9f : 1f);
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.OverweightIdle].SetActive(this, this.Overweight >= 1f);
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.OverweightIdle].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.SitToStand].AllowsRestoration = (this.Overweight >= 1f);
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.StandUp].AllowsRestoration = (this.Overweight >= 1f);
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Walk].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Sprint].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultLegs].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultHands].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbLegs].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbHands].Delta.SetDirty();
		this.TransitionSpeed.SetDirty();
		this.PoseLevelDecreaseSpeed.SetDirty();
		this.PoseLevelIncreaseSpeed.SetDirty();
		this.FallDamageMultiplier = Mathf.Lerp(1f, base.StaminaParameters.FallDamageMultiplier, this.Overweight);
		this.SoundRadius = base.StaminaParameters.SoundRadius.Evaluate(this.Overweight);
		this.MinStepSound.SetDirty();
		base.method_3();
		base.method_7(num);
	}

	// Token: 0x060034C5 RID: 13509 RVA: 0x003412DC File Offset: 0x0033F4DC
	public void method_18()
	{
		this.Stamina.SelfRestoration.SetDirty();
		this.HandsStamina.SelfRestoration.SetDirty();
		this.Stamina.TotalCapacity.SetDirty();
		this.Oxygen.TotalCapacity.SetDirty();
		this.Oxygen.SelfRestoration.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.OverweightIdle].Delta.SetDirty();
	}

	// Token: 0x060034C6 RID: 13510 RVA: 0x00341350 File Offset: 0x0033F550
	public void method_19(float delta)
	{
		this.Stamina.SelfRestoration.SetDirty();
		this.HandsStamina.SelfRestoration.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.OverweightIdle].Delta.SetDirty();
		this.Oxygen.TotalCapacity.SetDirty();
	}

	// Token: 0x060034C7 RID: 13511 RVA: 0x003413A4 File Offset: 0x0033F5A4
	public void method_20(float delta)
	{
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Jump].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Sprint].Delta.SetDirty();
		this.Stamina.SelfRestoration.SetDirty();
		this.HandsStamina.SelfRestoration.SetDirty();
	}

	// Token: 0x060034C8 RID: 13512 RVA: 0x00199E09 File Offset: 0x00198009
	public override float GetStaminaRestorationFunc()
	{
		return this.method_21(this.StaminaRestoreRate);
	}

	// Token: 0x060034C9 RID: 13513 RVA: 0x00199E17 File Offset: 0x00198017
	public override float GetHandsRestorationFunc()
	{
		return this.method_21(this.HandsRestoreRate);
	}

	// Token: 0x060034CA RID: 13514 RVA: 0x00341400 File Offset: 0x0033F600
	public float method_21(float baseValue)
	{
		return baseValue * this.Float_7[(int)this.Epose_0] * Singleton<BackendConfigSettingsClass>.Instance.StaminaRestoration.GetAt(this.Player_0.HealthController.Energy.Normalized) * (this.IobserverToPlayerBridge_0.Skills.EnduranceBuffRestoration + 1f) / this.Single_0;
	}

	// Token: 0x060034CB RID: 13515 RVA: 0x00199E25 File Offset: 0x00198025
	public override float GetStaminaCapacityFunc()
	{
		return this.method_22(this.StaminaCapacity);
	}

	// Token: 0x060034CC RID: 13516 RVA: 0x00199E33 File Offset: 0x00198033
	public override float GetHandsCapacityFunc()
	{
		return this.method_23(this.HandsCapacity);
	}

	// Token: 0x060034CD RID: 13517 RVA: 0x00199E41 File Offset: 0x00198041
	public float method_22(float baseValue)
	{
		return Mathf.Max(1f, baseValue + baseValue * this.IobserverToPlayerBridge_0.Skills.EnduranceBuffEnduranceInc + this.CapacityBuff);
	}

	// Token: 0x060034CE RID: 13518 RVA: 0x00199E6D File Offset: 0x0019806D
	public float method_23(float baseValue)
	{
		return Mathf.Max(1f, baseValue + baseValue * this.IobserverToPlayerBridge_0.Skills.EnduranceHands + this.CapacityBuff);
	}

	// Token: 0x060034CF RID: 13519 RVA: 0x00199E99 File Offset: 0x00198099
	public override float GetOxygenRestorationFunc()
	{
		return this.OxygenRestoreRate + this.OxygenRestoreRate * this.IobserverToPlayerBridge_0.Skills.EnduranceBuffRestoration;
	}

	// Token: 0x060034D0 RID: 13520 RVA: 0x00341468 File Offset: 0x0033F668
	public override float GetOxygenCapacityFunc()
	{
		return this.OxygenCapacity * (0.5f + 0.5f * Mathf.Max(this.Player_0.HealthController.Energy.Normalized, this.IobserverToPlayerBridge_0.Skills.EnduranceBreathElite) * (2f * this.IobserverToPlayerBridge_0.Skills.EnduranceBuffBreathTimeInc + this.Player_0.HealthController.GetBodyPartHealth(EBodyPart.Common, false).Normalized));
	}

	// Token: 0x060034D1 RID: 13521 RVA: 0x003414F4 File Offset: 0x0033F6F4
	public override void Sprint(bool target)
	{
		if (target == this.Sprinting)
		{
			return;
		}
		bool flag;
		if ((flag = (target && this.CanSprint)) == this.Sprinting)
		{
			return;
		}
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Sprint].SetActive(this, flag);
		if (flag)
		{
			this.Stamina.Consume(this.Gclass773_0, false);
		}
	}

	// Token: 0x060034D2 RID: 13522 RVA: 0x00199EBE File Offset: 0x001980BE
	public void method_24()
	{
		this.Stamina.Overuse = 0f;
		this.HandsStamina.Overuse = 0f;
		this.Oxygen.Overuse = 0f;
	}

	// Token: 0x060034D3 RID: 13523 RVA: 0x0034154C File Offset: 0x0033F74C
	public override void Aim(float mass = 0f)
	{
		this.Float_5 = mass;
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Aim].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Aim].SetActive(this, this.Float_5 > 0f);
		if (this.Float_5 <= 0f)
		{
			this.Stamina.RemoveConsumption(this.Consumptions[PlayerPhysicalClass.EConsumptionType.Aim]);
		}
	}

	// Token: 0x060034D4 RID: 13524 RVA: 0x003415BC File Offset: 0x0033F7BC
	public override void HoldBreath(bool enable)
	{
		if (this.Stamina.Exhausted && enable)
		{
			return;
		}
		bool holdingBreath = this.HoldingBreath;
		PlayerPhysicalClass.GClass773 gclass = this.Consumptions[PlayerPhysicalClass.EConsumptionType.HoldBreath];
		bool flag = enable && this.Oxygen.CanAdd(gclass);
		gclass.SetActive(this, flag);
		if (flag != holdingBreath)
		{
			base.method_5();
		}
	}

	// Token: 0x060034D5 RID: 13525 RVA: 0x00199EF0 File Offset: 0x001980F0
	public override void Update(float dt)
	{
		this.Stamina.Process(dt);
		this.HandsStamina.Process(dt);
		this.Oxygen.Process(dt);
	}

	// Token: 0x060034D6 RID: 13526 RVA: 0x00199F16 File Offset: 0x00198116
	public override void OnBreach()
	{
		this.OnJump(true);
	}

	// Token: 0x060034D7 RID: 13527 RVA: 0x00199F1F File Offset: 0x0019811F
	public override void OnThrow(bool lowThrow)
	{
		this.ConsumeAsMelee(this.IobserverToPlayerBridge_0.Skills.GetBuffedGrenadeExpense(lowThrow ? base.StaminaParameters.GrenadeLowThrow : base.StaminaParameters.GrenadeHighThrow));
	}

	// Token: 0x060034D8 RID: 13528 RVA: 0x00199F52 File Offset: 0x00198152
	public override void ConsumePoseLevelChange(float notches)
	{
		this.Float_11 = notches;
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.SitToStand].Consume(this, false);
	}

	// Token: 0x060034D9 RID: 13529 RVA: 0x00199F6F File Offset: 0x0019816F
	public override void ConsumeAsMelee(float expense)
	{
		if (expense <= 0f)
		{
			return;
		}
		this.Float_9 = expense;
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Melee].Consume(this, false);
	}

	// Token: 0x060034DA RID: 13530 RVA: 0x00199F94 File Offset: 0x00198194
	public override void OnJump(bool enabled)
	{
		if (enabled)
		{
			this.Consumptions[PlayerPhysicalClass.EConsumptionType.Jump].Consume(this, false);
		}
	}

	// Token: 0x060034DB RID: 13531 RVA: 0x00341614 File Offset: 0x0033F814
	public override void OnVault()
	{
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultLegs].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultHands].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultLegs].Consume(this, false);
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.VaultHands].Consume(this, false);
	}

	// Token: 0x060034DC RID: 13532 RVA: 0x00341678 File Offset: 0x0033F878
	public override void OnClimb()
	{
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbLegs].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbHands].Delta.SetDirty();
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbLegs].Consume(this, false);
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.ClimbHands].Consume(this, false);
	}

	// Token: 0x060034DD RID: 13533 RVA: 0x00199FAC File Offset: 0x001981AC
	public override void BulletHit(float staminaBurnRate)
	{
		this.Float_10 = staminaBurnRate;
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.Wound].Consume(this, true);
	}

	// Token: 0x060034DE RID: 13534 RVA: 0x00199FC8 File Offset: 0x001981C8
	public override void OnWeaponSwitchFast(int level)
	{
		this.Int_0 = level;
		this.Consumptions[PlayerPhysicalClass.EConsumptionType.FastWeaponSwitch].Consume(this, false);
	}

	// Token: 0x040028FB RID: 10491
	[NonSerialized]
	public const float Float_4 = 0.9f;

	// Token: 0x040028FC RID: 10492
	public readonly Dictionary<PlayerPhysicalClass.EConsumptionType, PlayerPhysicalClass.GClass773> Consumptions = GClass866<PlayerPhysicalClass.EConsumptionType>.GetDictWith<PlayerPhysicalClass.GClass773>();

	// Token: 0x040028FD RID: 10493
	public float BaseHoldBreathConsumption = Singleton<BackendConfigSettingsClass>.Instance.Stamina.BaseHoldBreathConsumption;

	// Token: 0x040028FE RID: 10494
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x040028FF RID: 10495
	[NonSerialized]
	public PlayerPhysicalClass.EPose Epose_0 = PlayerPhysicalClass.EPose.Stand;

	// Token: 0x04002900 RID: 10496
	[NonSerialized]
	public float Float_5;

	// Token: 0x04002901 RID: 10497
	[NonSerialized]
	public float[] Float_6;

	// Token: 0x04002902 RID: 10498
	[NonSerialized]
	public float[] Float_7;

	// Token: 0x04002903 RID: 10499
	[NonSerialized]
	public float[] Float_8;

	// Token: 0x04002904 RID: 10500
	[NonSerialized]
	public float Float_9;

	// Token: 0x04002905 RID: 10501
	[NonSerialized]
	public float Float_10;

	// Token: 0x04002906 RID: 10502
	[NonSerialized]
	public float Float_11;

	// Token: 0x04002907 RID: 10503
	[NonSerialized]
	public float Float_12;

	// Token: 0x04002908 RID: 10504
	[NonSerialized]
	public float Float_13;

	// Token: 0x04002909 RID: 10505
	[NonSerialized]
	public float Float_14;

	// Token: 0x0400290A RID: 10506
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400290B RID: 10507
	[NonSerialized]
	public PlayerPhysicalClass.GClass773 Gclass773_0 = new PlayerPhysicalClass.GClass773(PlayerPhysicalClass.EConsumptionType.Sprint);

	// Token: 0x0400290C RID: 10508
	[NonSerialized]
	public Player Player_0;

	// Token: 0x020023DC RID: 9180
	public enum EConsumptionType
	{
		// Token: 0x0400D5B9 RID: 54713
		OverweightIdle,
		// Token: 0x0400D5BA RID: 54714
		Sprint,
		// Token: 0x0400D5BB RID: 54715
		Walk,
		// Token: 0x0400D5BC RID: 54716
		Jump,
		// Token: 0x0400D5BD RID: 54717
		Aim,
		// Token: 0x0400D5BE RID: 54718
		Melee,
		// Token: 0x0400D5BF RID: 54719
		HoldBreath,
		// Token: 0x0400D5C0 RID: 54720
		Wound,
		// Token: 0x0400D5C1 RID: 54721
		StandUp,
		// Token: 0x0400D5C2 RID: 54722
		Prone,
		// Token: 0x0400D5C3 RID: 54723
		SitToStand,
		// Token: 0x0400D5C4 RID: 54724
		FastWeaponSwitch,
		// Token: 0x0400D5C5 RID: 54725
		VaultLegs,
		// Token: 0x0400D5C6 RID: 54726
		ClimbLegs,
		// Token: 0x0400D5C7 RID: 54727
		VaultHands,
		// Token: 0x0400D5C8 RID: 54728
		ClimbHands
	}

	// Token: 0x020023DD RID: 9181
	public enum EPose
	{
		// Token: 0x0400D5CA RID: 54730
		Prone,
		// Token: 0x0400D5CB RID: 54731
		Sit,
		// Token: 0x0400D5CC RID: 54732
		Stand
	}

	// Token: 0x020023DE RID: 9182
	[Flags]
	public enum EConsumptionTarget
	{
		// Token: 0x0400D5CE RID: 54734
		Base = 1,
		// Token: 0x0400D5CF RID: 54735
		Hands = 2,
		// Token: 0x0400D5D0 RID: 54736
		Oxygen = 4,
		// Token: 0x0400D5D1 RID: 54737
		None = 8
	}

	// Token: 0x020023DF RID: 9183
	public class GClass773
	{
		// Token: 0x06011275 RID: 70261 RVA: 0x0023258B File Offset: 0x0023078B
		public GClass773(PlayerPhysicalClass.EConsumptionType consumptionType)
		{
			this.ConsumptionType = consumptionType;
		}

		// Token: 0x06011276 RID: 70262 RVA: 0x002325A1 File Offset: 0x002307A1
		public void SetActive(BasePhysicalClass physical, bool isActive)
		{
			if (isActive)
			{
				this.method_0(physical);
				return;
			}
			Action action_ = this.Action_0;
			if (action_ != null)
			{
				action_();
			}
			this.Action_0 = null;
		}

		// Token: 0x06011277 RID: 70263 RVA: 0x00651924 File Offset: 0x0064FB24
		public void Consume(BasePhysicalClass physical, bool fromHit = false)
		{
			if ((this.PrimaryTarget & PlayerPhysicalClass.EConsumptionTarget.Base) != (PlayerPhysicalClass.EConsumptionTarget)0)
			{
				physical.Stamina.Consume(this, fromHit);
			}
			if ((this.PrimaryTarget & PlayerPhysicalClass.EConsumptionTarget.Hands) != (PlayerPhysicalClass.EConsumptionTarget)0 && physical.HandsStamina.Consume(this, false) > 0f)
			{
				physical.Stamina.Consume(this, fromHit);
			}
			if ((this.PrimaryTarget & PlayerPhysicalClass.EConsumptionTarget.Oxygen) != (PlayerPhysicalClass.EConsumptionTarget)0)
			{
				physical.Oxygen.Consume(this, false);
			}
		}

		// Token: 0x06011278 RID: 70264 RVA: 0x00651990 File Offset: 0x0064FB90
		public void method_0(BasePhysicalClass physical)
		{
			PlayerPhysicalClass.GClass773.Class435 @class = new PlayerPhysicalClass.GClass773.Class435();
			@class.gclass773_0 = this;
			@class.physical = physical;
			if ((this.PrimaryTarget & PlayerPhysicalClass.EConsumptionTarget.Base) != (PlayerPhysicalClass.EConsumptionTarget)0)
			{
				this.Action_0 = (Action)Delegate.Combine(this.Action_0, @class.physical.Stamina.AddConsumption(this));
			}
			if ((this.PrimaryTarget & PlayerPhysicalClass.EConsumptionTarget.Hands) != (PlayerPhysicalClass.EConsumptionTarget)0)
			{
				this.Action_0 = (Action)Delegate.Combine(this.Action_0, @class.physical.HandsStamina.AddConsumption(this));
				if (@class.physical.HandsStamina.Current <= 0f)
				{
					@class.method_0();
				}
				else
				{
					@class.physical.HandsStamina.OnExpired += @class.method_0;
					this.Action_0 = (Action)Delegate.Combine(this.Action_0, new Action(@class.method_1));
				}
			}
			if ((this.PrimaryTarget & PlayerPhysicalClass.EConsumptionTarget.Oxygen) != (PlayerPhysicalClass.EConsumptionTarget)0)
			{
				this.Action_0 = (Action)Delegate.Combine(this.Action_0, @class.physical.Oxygen.AddConsumption(this));
			}
		}

		// Token: 0x0400D5D2 RID: 54738
		public readonly PlayerPhysicalClass.EConsumptionType ConsumptionType;

		// Token: 0x0400D5D3 RID: 54739
		public GClass848<float> Delta;

		// Token: 0x0400D5D4 RID: 54740
		public GClass848<bool> Availability;

		// Token: 0x0400D5D5 RID: 54741
		public float StartThreshold;

		// Token: 0x0400D5D6 RID: 54742
		public PlayerPhysicalClass.EConsumptionTarget Requires = PlayerPhysicalClass.EConsumptionTarget.None;

		// Token: 0x0400D5D7 RID: 54743
		public float Downtime;

		// Token: 0x0400D5D8 RID: 54744
		public bool AllowsRestoration;

		// Token: 0x0400D5D9 RID: 54745
		public PlayerPhysicalClass.EConsumptionTarget PrimaryTarget;

		// Token: 0x0400D5DA RID: 54746
		[NonSerialized]
		public Action Action_0;

		// Token: 0x0200393C RID: 14652
		[CompilerGenerated]
		public class Class435
		{
			// Token: 0x06015A24 RID: 88612 RVA: 0x00721AE0 File Offset: 0x0071FCE0
			public void method_0()
			{
				this.gclass773_0.Action_0 = (Action)Delegate.Combine(this.gclass773_0.Action_0, this.physical.Stamina.AddConsumption(this.gclass773_0));
				this.gclass773_0.Action_0 = (Action)Delegate.Combine(this.gclass773_0.Action_0, this.physical.Oxygen.AddConsumption(this.gclass773_0));
			}

			// Token: 0x06015A25 RID: 88613 RVA: 0x002638E4 File Offset: 0x00261AE4
			public void method_1()
			{
				this.physical.HandsStamina.OnExpired -= this.method_0;
			}

			// Token: 0x040126AC RID: 75436
			public PlayerPhysicalClass.GClass773 gclass773_0;

			// Token: 0x040126AD RID: 75437
			public BasePhysicalClass physical;
		}
	}

	// Token: 0x020023E0 RID: 9184
	[CompilerGenerated]
	public class Class436
	{
		// Token: 0x0601127A RID: 70266 RVA: 0x00651AA4 File Offset: 0x0064FCA4
		public void method_0()
		{
			this.PlayerPhysicalClass.Player_0.HealthController.EnergyChangedEvent -= this.PlayerPhysicalClass.method_19;
			this.unsub();
			this.PlayerPhysicalClass.Player_0.HealthController.HydrationChangedEvent -= this.PlayerPhysicalClass.method_20;
			this.PlayerPhysicalClass.Player_0.MovementContext.OnStateChanged -= this.PlayerPhysicalClass.method_16;
			this.PlayerPhysicalClass.Player_0.MovementContext.OnPoseChanged -= this.PlayerPhysicalClass.method_17;
			this.PlayerPhysicalClass.Stamina.OnChanged -= this.PlayerPhysicalClass.method_15;
			this.PlayerPhysicalClass.Stamina.OnValueChanged -= this.PlayerPhysicalClass.method_14;
			this.PlayerPhysicalClass.Stamina.OnThresholdPass -= this.PlayerPhysicalClass.method_9;
			this.PlayerPhysicalClass.Stamina.OnExpired -= this.PlayerPhysicalClass.method_12;
			this.PlayerPhysicalClass.HandsStamina.OnExpired -= this.PlayerPhysicalClass.method_11;
			this.PlayerPhysicalClass.Oxygen.OnExpired -= this.PlayerPhysicalClass.method_13;
			this.PlayerPhysicalClass.PoseLevelIncreaseSpeed.Dispose();
			this.PlayerPhysicalClass.PoseLevelDecreaseSpeed.Dispose();
		}

		// Token: 0x0601127B RID: 70267 RVA: 0x00651C3C File Offset: 0x0064FE3C
		public float method_1()
		{
			if (this.PlayerPhysicalClass.Float_13 < Time.time)
			{
				this.PlayerPhysicalClass.Float_12 = 0f;
				this.PlayerPhysicalClass.Float_13 = Time.time + 2f;
				return 0f;
			}
			this.PlayerPhysicalClass.Float_13 = Time.time + 2f;
			this.PlayerPhysicalClass.Float_12 = Mathf.Min(this.PlayerPhysicalClass.Float_12 + 0.5f, 5f);
			return this.PlayerPhysicalClass.Float_12;
		}

		// Token: 0x0601127C RID: 70268 RVA: 0x00651CD0 File Offset: 0x0064FED0
		public bool method_2()
		{
			if (this.PlayerPhysicalClass.Player_0.MovementContext.Slope.sqrMagnitude <= 0f)
			{
				return true;
			}
			Vector3 slope = this.PlayerPhysicalClass.Player_0.MovementContext.Slope;
			slope.y = 0f;
			return Vector3.Dot(slope.normalized.normalized, this.PlayerPhysicalClass.Player_0.MovementContext.AbsoluteMovementDirection) < 0.8f;
		}

		// Token: 0x0601127D RID: 70269 RVA: 0x00651D58 File Offset: 0x0064FF58
		public float method_3()
		{
			float num = (this.PlayerPhysicalClass.Overweight + this.PlayerPhysicalClass.Single_0) * this.PlayerPhysicalClass.StaminaParameters.JumpConsumption * (1f - this.PlayerPhysicalClass.IobserverToPlayerBridge_0.Skills.EnduranceBuffJumpCostRed);
			if (this.PlayerPhysicalClass.Player_0.MovementContext.PhysicalConditionContainsAny(EPhysicalCondition.LeftLegDamaged | EPhysicalCondition.RightLegDamaged))
			{
				num *= 2f;
			}
			if (this.PlayerPhysicalClass.Player_0.MovementContext.PhysicalConditionContainsAny(EPhysicalCondition.Panic) && Singleton<BackendConfigSettingsClass>.Instantiated)
			{
				num *= Singleton<BackendConfigSettingsClass>.Instance.EventSettings.StaminaMultiplier;
			}
			return num;
		}

		// Token: 0x0601127E RID: 70270 RVA: 0x002325CE File Offset: 0x002307CE
		public float method_4()
		{
			return this.PlayerPhysicalClass.Float_9 * (1f + this.PlayerPhysicalClass.Overweight);
		}

		// Token: 0x0601127F RID: 70271 RVA: 0x002325ED File Offset: 0x002307ED
		public float method_5()
		{
			return this.PlayerPhysicalClass.Float_10;
		}

		// Token: 0x06011280 RID: 70272 RVA: 0x002325FA File Offset: 0x002307FA
		public float method_6()
		{
			return Singleton<BackendConfigSettingsClass>.Instance.Stamina.StandupConsumption.Evaluate(this.PlayerPhysicalClass.Overweight);
		}

		// Token: 0x06011281 RID: 70273 RVA: 0x00651E08 File Offset: 0x00650008
		public float method_7()
		{
			PlayerPhysicalClass.EPose epose_ = this.PlayerPhysicalClass.Epose_0;
			if (epose_ == PlayerPhysicalClass.EPose.Sit)
			{
				return this.PlayerPhysicalClass.StaminaParameters.CrouchConsumption.Evaluate(this.PlayerPhysicalClass.Overweight);
			}
			if (epose_ != PlayerPhysicalClass.EPose.Stand)
			{
				return 0f;
			}
			if (this.PlayerPhysicalClass.WalkOverweight > 0f)
			{
				return this.PlayerPhysicalClass.StaminaParameters.WalkConsumption.Evaluate(this.PlayerPhysicalClass.WalkOverweight);
			}
			return 0f;
		}

		// Token: 0x06011282 RID: 70274 RVA: 0x00651E88 File Offset: 0x00650088
		public bool method_8()
		{
			return !this.PlayerPhysicalClass.Player_0.IsInPronePose && this.PlayerPhysicalClass.Overweight < 1f && !this.PlayerPhysicalClass.Player_0.MovementContext.PhysicalConditionContainsAny(EPhysicalCondition.UsingMeds | EPhysicalCondition.SprintDisabled) && (!this.PlayerPhysicalClass.Player_0.MovementContext.PhysicalConditionContainsAny(EPhysicalCondition.LeftLegDamaged | EPhysicalCondition.RightLegDamaged) || this.PlayerPhysicalClass.Player_0.MovementContext.PhysicalConditionIs(EPhysicalCondition.OnPainkillers));
		}

		// Token: 0x06011283 RID: 70275 RVA: 0x00651F10 File Offset: 0x00650110
		public float method_9()
		{
			float num = (this.PlayerPhysicalClass.Overweight + this.PlayerPhysicalClass.Single_0) * this.PlayerPhysicalClass.StaminaParameters.SprintDrainRate;
			if (this.PlayerPhysicalClass.Player_0.MovementContext.PhysicalConditionContainsAny(EPhysicalCondition.Panic) && Singleton<BackendConfigSettingsClass>.Instantiated)
			{
				num *= Singleton<BackendConfigSettingsClass>.Instance.EventSettings.StaminaMultiplier;
			}
			return num;
		}

		// Token: 0x06011284 RID: 70276 RVA: 0x00651F7C File Offset: 0x0065017C
		public float method_10()
		{
			MovementContext movementContext = this.PlayerPhysicalClass.Player_0.MovementContext;
			float num = movementContext.PhysicalConditionIs(EPhysicalCondition.OnPainkillers) ? 1f : (movementContext.PhysicalConditionIs(EPhysicalCondition.LeftArmDamaged | EPhysicalCondition.RightArmDamaged) ? 2f : (movementContext.PhysicalConditionContainsAny(EPhysicalCondition.LeftArmDamaged | EPhysicalCondition.RightArmDamaged) ? 1.5f : 1f));
			float num2 = this.PlayerPhysicalClass.StaminaParameters.AimDrainRate;
			if (this.PlayerPhysicalClass.Player_0.HandsController is PortableRangeFinderController)
			{
				num2 = this.PlayerPhysicalClass.StaminaParameters.AimRangeFinderDrainRate;
			}
			float num3 = 1f;
			if (movementContext.IsInMountedState)
			{
				Player.FirearmController firearmController = this.PlayerPhysicalClass.Player_0.HandsController as Player.FirearmController;
				if (firearmController != null)
				{
					num3 = ((movementContext.PlayerMountingPointData.MountPointData.MountSideDirection == EMountSideDirection.Forward) ? (firearmController.BipodState ? this.PlayerPhysicalClass.StaminaParameters.BipodAimDrainRateMultiplier : this.PlayerPhysicalClass.StaminaParameters.MountingHorizontalAimDrainRateMultiplier) : this.PlayerPhysicalClass.StaminaParameters.MountingVerticalAimDrainRateMultiplier);
				}
			}
			return Mathf.Sqrt(this.PlayerPhysicalClass.Float_5) * num2 * num * this.PlayerPhysicalClass.Float_6[(int)this.PlayerPhysicalClass.Epose_0] * (1f - this.PlayerPhysicalClass.Player_0.Skills.StrengthBuffAimFatigue) * this.PlayerPhysicalClass.Single_0 * num3;
		}

		// Token: 0x06011285 RID: 70277 RVA: 0x0023261B File Offset: 0x0023081B
		public float method_11()
		{
			return this.PlayerPhysicalClass.Stamina.SelfRestoration + this.PlayerPhysicalClass.Float_8[(int)this.PlayerPhysicalClass.Epose_0];
		}

		// Token: 0x06011286 RID: 70278 RVA: 0x0023264A File Offset: 0x0023084A
		public float method_12()
		{
			return this.PlayerPhysicalClass.BaseHoldBreathConsumption * this.PlayerPhysicalClass.StaminaParameters.HoldBreathStaminaMultiplier.Evaluate(this.PlayerPhysicalClass.Stamina.NormalValue);
		}

		// Token: 0x06011287 RID: 70279 RVA: 0x0023267D File Offset: 0x0023087D
		public float method_13()
		{
			return this.PlayerPhysicalClass.StaminaParameters.ProneConsumption;
		}

		// Token: 0x06011288 RID: 70280 RVA: 0x0023268F File Offset: 0x0023088F
		public float method_14()
		{
			return this.PlayerPhysicalClass.StaminaParameters.PoseLevelConsumptionPerNotch.Evaluate(this.PlayerPhysicalClass.Overweight) * this.PlayerPhysicalClass.Float_11;
		}

		// Token: 0x06011289 RID: 70281 RVA: 0x006520E0 File Offset: 0x006502E0
		public float method_15()
		{
			float num = this.PlayerPhysicalClass.StaminaParameters.WeaponFastSwitchConsumption / (float)(this.PlayerPhysicalClass.Int_0 / 50 + 1);
			float a = this.PlayerPhysicalClass.HandsStamina.Current - num;
			this.PlayerPhysicalClass.Float_14 = Mathf.Abs(Mathf.Min(a, 0f));
			return num;
		}

		// Token: 0x0601128A RID: 70282 RVA: 0x00652140 File Offset: 0x00650340
		public float method_16()
		{
			PlayerPhysicalClass.EPose epose_ = this.PlayerPhysicalClass.Epose_0;
			if (epose_ == PlayerPhysicalClass.EPose.Sit)
			{
				return this.PlayerPhysicalClass.StaminaParameters.VaultLegsConsumption.Evaluate(this.PlayerPhysicalClass.Overweight);
			}
			if (epose_ != PlayerPhysicalClass.EPose.Stand)
			{
				return 0f;
			}
			if (this.PlayerPhysicalClass.WalkOverweight > 0f)
			{
				return this.PlayerPhysicalClass.StaminaParameters.VaultLegsConsumption.Evaluate(this.PlayerPhysicalClass.WalkOverweight);
			}
			return 0f;
		}

		// Token: 0x0601128B RID: 70283 RVA: 0x006521C0 File Offset: 0x006503C0
		public float method_17()
		{
			PlayerPhysicalClass.EPose epose_ = this.PlayerPhysicalClass.Epose_0;
			if (epose_ == PlayerPhysicalClass.EPose.Sit)
			{
				return this.PlayerPhysicalClass.StaminaParameters.ClimbLegsConsumption.Evaluate(this.PlayerPhysicalClass.Overweight);
			}
			if (epose_ != PlayerPhysicalClass.EPose.Stand)
			{
				return 0f;
			}
			return this.PlayerPhysicalClass.StaminaParameters.ClimbLegsConsumption.Evaluate(this.PlayerPhysicalClass.WalkOverweight);
		}

		// Token: 0x0601128C RID: 70284 RVA: 0x00652228 File Offset: 0x00650428
		public float method_18()
		{
			if (this.PlayerPhysicalClass.Player_0.MovementContext.PlayerAnimatorGetObstacleHeight() > Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.VaultSettings.MaxWithoutHandHeight)
			{
				PlayerPhysicalClass.EPose epose_ = this.PlayerPhysicalClass.Epose_0;
				if (epose_ == PlayerPhysicalClass.EPose.Sit)
				{
					return this.PlayerPhysicalClass.StaminaParameters.VaultOneHandConsumption.Evaluate(this.PlayerPhysicalClass.Overweight);
				}
				if (epose_ == PlayerPhysicalClass.EPose.Stand)
				{
					return this.PlayerPhysicalClass.StaminaParameters.VaultOneHandConsumption.Evaluate(this.PlayerPhysicalClass.WalkOverweight);
				}
			}
			return 0f;
		}

		// Token: 0x0601128D RID: 70285 RVA: 0x006522C4 File Offset: 0x006504C4
		public float method_19()
		{
			float num = this.PlayerPhysicalClass.Player_0.MovementContext.PlayerAnimatorGetObstacleHeight();
			if (num > Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.ClimbSettings.MaxOneHandHeight)
			{
				PlayerPhysicalClass.EPose epose_ = this.PlayerPhysicalClass.Epose_0;
				if (epose_ == PlayerPhysicalClass.EPose.Sit)
				{
					return this.PlayerPhysicalClass.StaminaParameters.ClimbTwoHandsConsumption.Evaluate(this.PlayerPhysicalClass.Overweight);
				}
				if (epose_ == PlayerPhysicalClass.EPose.Stand)
				{
					return this.PlayerPhysicalClass.StaminaParameters.ClimbTwoHandsConsumption.Evaluate(this.PlayerPhysicalClass.WalkOverweight);
				}
			}
			else if (num > Singleton<BackendConfigSettingsClass>.Instance.VaultingSettings.MovesSettings.ClimbSettings.MaxWithoutHandHeight)
			{
				PlayerPhysicalClass.EPose epose_ = this.PlayerPhysicalClass.Epose_0;
				if (epose_ == PlayerPhysicalClass.EPose.Sit)
				{
					return this.PlayerPhysicalClass.StaminaParameters.ClimbOneHandConsumption.Evaluate(this.PlayerPhysicalClass.Overweight);
				}
				if (epose_ == PlayerPhysicalClass.EPose.Stand)
				{
					return this.PlayerPhysicalClass.StaminaParameters.ClimbOneHandConsumption.Evaluate(this.PlayerPhysicalClass.WalkOverweight);
				}
			}
			return 0f;
		}

		// Token: 0x0400D5DB RID: 54747
		public PlayerPhysicalClass PlayerPhysicalClass;

		// Token: 0x0400D5DC RID: 54748
		public Action unsub;
	}
}
