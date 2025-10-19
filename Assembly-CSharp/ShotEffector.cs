using System;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.Animations;
using EFT.Animations.NewRecoil;
using EFT.Animations.Recoil;
using EFT.InventoryLogic;
using FitstPersonAnimations.WeaponAnimation.Effectors.Recoil;
using UnityEngine;

// Token: 0x0200076A RID: 1898
[Serializable]
public class ShotEffector : IEffector
{
	// Token: 0x170009D6 RID: 2518
	// (get) Token: 0x06003EF6 RID: 16118 RVA: 0x001A174F File Offset: 0x0019F94F
	// (set) Token: 0x06003EF7 RID: 16119 RVA: 0x001A177E File Offset: 0x0019F97E
	public IRecoilShotEffect CurrentRecoilEffect
	{
		get
		{
			if (this.CurrentRecoilEffect_1 == null)
			{
				if (this.RecoilPipeline == RecoilPipelineType.New)
				{
					this.SetNewRecoilMode();
				}
				else if (this.RecoilPipeline == RecoilPipelineType.Old)
				{
					this.SetOldRecoilMode();
				}
			}
			return this.CurrentRecoilEffect_1;
		}
		set
		{
			this.CurrentRecoilEffect_1 = value;
		}
	}

	// Token: 0x170009D7 RID: 2519
	// (get) Token: 0x06003EF8 RID: 16120 RVA: 0x001A1787 File Offset: 0x0019F987
	public BackendConfigSettingsClass.AimingConfiguration AimingConfiguration_0
	{
		get
		{
			if (this.AimingConfig == null)
			{
				this.AimingConfig = Singleton<BackendConfigSettingsClass>.Instance.Aiming;
			}
			return this.AimingConfig;
		}
	}

	// Token: 0x170009D8 RID: 2520
	// (get) Token: 0x06003EF9 RID: 16121 RVA: 0x001A17A7 File Offset: 0x0019F9A7
	// (set) Token: 0x06003EFA RID: 16122 RVA: 0x00367E34 File Offset: 0x00366034
	public int Pose
	{
		get
		{
			return this.Pose_1;
		}
		set
		{
			this.Pose_1 = value;
			float z = (this.Weapon == null) ? this.AimingConfiguration_0.RecoilZIntensityByPose[this.Pose_1] : Mathf.Min(this.Weapon.WeaponTemplate.RecoilPosZMult, this.AimingConfiguration_0.RecoilZIntensityByPose[this.Pose_1]);
			this.CurrentRecoilEffect.SeparateIntensityFactors = new Vector3(this.AimingConfiguration_0.RecoilXIntensityByPose[this.Pose_1], this.AimingConfiguration_0.RecoilYIntensityByPose[this.Pose_1], z);
		}
	}

	// Token: 0x06003EFB RID: 16123 RVA: 0x001A17AF File Offset: 0x0019F9AF
	public float ConvertFromTaxanomy(float f)
	{
		return f * 0.1399f;
	}

	// Token: 0x06003EFC RID: 16124 RVA: 0x00367ED4 File Offset: 0x003660D4
	public void Initialize(PlayerSpring playerSpring)
	{
		ShotEffector.RecoilShotVal[] shotRecoilProcessValues = this.OldShotRecoil.ShotRecoilProcessValues;
		for (int i = 0; i < shotRecoilProcessValues.Length; i++)
		{
			shotRecoilProcessValues[i].Initialize(this.OldShotRecoil);
		}
		this.OldShotRecoil.BasicRecoilRadian = this.OldShotRecoil.BasicPlayerRecoilDegreeRange * 0.017453292f;
		shotRecoilProcessValues = this.NewShotRecoil.ShotRecoilProcessValues;
		for (int i = 0; i < shotRecoilProcessValues.Length; i++)
		{
			shotRecoilProcessValues[i].Initialize(this.NewShotRecoil);
		}
		this.NewShotRecoil.BasicRecoilRadian = this.NewShotRecoil.BasicPlayerRecoilDegreeRange * 0.017453292f;
	}

	// Token: 0x06003EFD RID: 16125 RVA: 0x001A17B8 File Offset: 0x0019F9B8
	public void Process(float str = 1f)
	{
		this.CurrentRecoilEffect.AddRecoilForce(str);
	}

	// Token: 0x06003EFE RID: 16126 RVA: 0x00367F74 File Offset: 0x00366174
	public void method_0(IWeapon activeWeapon, SkillManager.GClass2250 buffInfo, Weapon mainWeaponInHands, Player.FirearmController firearms)
	{
		this.FirearmController = firearms;
		if (buffInfo != null)
		{
			this.Buffs = buffInfo;
		}
		if (this.Weapon != null)
		{
			this.Weapon.Item.Attributes.ElementAt(0).OnUpdate -= this.OnWeaponParametersChanged;
		}
		this.Weapon = activeWeapon;
		this.Weapon.Item.Attributes.ElementAt(0).OnUpdate += this.OnWeaponParametersChanged;
		this.Weapon.Item.UpdateAttributes();
		this.MainWeaponInHands = mainWeaponInHands;
		IRecoilShotEffect currentRecoilEffect = this.CurrentRecoilEffect;
		if (currentRecoilEffect == null)
		{
			return;
		}
		currentRecoilEffect.CalculateBaseRecoilParameters(this.Buffs.RecoilSupression.y, (float)this.Weapon.WeaponTemplate.RecoilAngle, (float)this.Weapon.WeaponTemplate.RecolDispersion, this.Weapon.WeaponTemplate.ShotsGroupSettings.ToList<ShotsGroupSettings>());
	}

	// Token: 0x06003EFF RID: 16127 RVA: 0x00368060 File Offset: 0x00366260
	public float method_1()
	{
		float num = this.Weapon.RecoilDelta;
		if (this.Weapon.IsUnderbarrelWeapon)
		{
			num += this.MainWeaponInHands.StockRecoilDelta;
		}
		return num;
	}

	// Token: 0x06003F00 RID: 16128 RVA: 0x00368098 File Offset: 0x00366298
	public void OnWeaponParametersChanged()
	{
		IRecoilShotEffect currentRecoilEffect = this.CurrentRecoilEffect;
		if (currentRecoilEffect == null)
		{
			return;
		}
		currentRecoilEffect.RecalculateRecoilParamsOnChangeWeapon(this.Weapon.WeaponTemplate, this.AimingConfiguration_0, this.FirearmController, this.Buffs.RecoilSupression.x, this.Buffs.RecoilSupression.y, 0.1f, this.method_1());
	}

	// Token: 0x06003F01 RID: 16129 RVA: 0x001A17C6 File Offset: 0x0019F9C6
	public string DebugOutput()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06003F02 RID: 16130 RVA: 0x001A17CD File Offset: 0x0019F9CD
	public void SetOldRecoilMode()
	{
		this.NewShotRecoil.RecoilEffectOn = false;
		this.CurrentRecoilEffect = this.OldShotRecoil;
		this.OldShotRecoil.RecoilEffectOn = true;
	}

	// Token: 0x06003F03 RID: 16131 RVA: 0x001A17F3 File Offset: 0x0019F9F3
	public void SetNewRecoilMode()
	{
		this.OldShotRecoil.RecoilEffectOn = false;
		this.CurrentRecoilEffect = this.NewShotRecoil;
		this.NewShotRecoil.RecoilEffectOn = true;
	}

	// Token: 0x06003F04 RID: 16132 RVA: 0x003680F8 File Offset: 0x003662F8
	public void CalculateRecoilParameters()
	{
		this.CurrentRecoilEffect.CalculateBaseRecoilParameters(this.Buffs.RecoilSupression.y, (float)this.Weapon.WeaponTemplate.RecoilAngle, (float)this.Weapon.WeaponTemplate.RecolDispersion, this.Weapon.WeaponTemplate.ShotsGroupSettings.ToList<ShotsGroupSettings>());
	}

	// Token: 0x04003346 RID: 13126
	public RecoilPipelineType RecoilPipeline = RecoilPipelineType.New;

	// Token: 0x04003347 RID: 13127
	public OldRecoilShotEffect OldShotRecoil;

	// Token: 0x04003348 RID: 13128
	public NewRecoilShotEffect NewShotRecoil;

	// Token: 0x04003349 RID: 13129
	[NonSerialized]
	public IRecoilShotEffect CurrentRecoilEffect_1;

	// Token: 0x0400334A RID: 13130
	[NonSerialized]
	public Player.FirearmController FirearmController;

	// Token: 0x0400334B RID: 13131
	[NonSerialized]
	public const float RECOIL_SUPPRESSION_FACTOR = 0.1f;

	// Token: 0x0400334C RID: 13132
	[NonSerialized]
	public IWeapon Weapon;

	// Token: 0x0400334D RID: 13133
	[NonSerialized]
	public Weapon MainWeaponInHands;

	// Token: 0x0400334E RID: 13134
	[NonSerialized]
	public BackendConfigSettingsClass.AimingConfiguration AimingConfig;

	// Token: 0x0400334F RID: 13135
	[NonSerialized]
	public SkillManager.GClass2250 Buffs = new SkillManager.GClass2250();

	// Token: 0x04003350 RID: 13136
	[NonSerialized]
	public int Pose_1 = -1;

	// Token: 0x020024AB RID: 9387
	[Serializable]
	public class RecoilShotVal
	{
		// Token: 0x06011511 RID: 70929 RVA: 0x00233FE8 File Offset: 0x002321E8
		public void Initialize(IRecoilShotEffect recoilShotEffect)
		{
			this.RecoilShotEffectTarget = recoilShotEffect;
			this.Component = (int)this.ToAxis;
			this.From = (int)this.FromAxis;
		}

		// Token: 0x06011512 RID: 70930 RVA: 0x00658338 File Offset: 0x00656538
		public void Process(Vector3 rnd)
		{
			if (this.RecoilShotEffectTarget == null)
			{
				return;
			}
			if (this.ProcessType == global::Target.HandsPosition)
			{
				this.RecoilShotEffectTarget.HandPositionRecoilEffect.AddAccelerationLimitless(this.Component, rnd[this.From] * this.IntensityMultiplicator);
				return;
			}
			if (this.ProcessType == global::Target.HandsRotation)
			{
				this.RecoilShotEffectTarget.HandRotationRecoilEffect.AddAccelerationLimitless(this.Component, rnd[this.From] * this.IntensityMultiplicator);
				return;
			}
			if (this.ProcessType == global::Target.CameraRotation)
			{
				this.RecoilShotEffectTarget.CameraRotationRecoilEffect.AddAccelerationLimitless(this.Component, rnd[this.From] * this.IntensityMultiplicator);
			}
		}

		// Token: 0x0400D8F3 RID: 55539
		public global::ComponentType FromAxis;

		// Token: 0x0400D8F4 RID: 55540
		public global::Target ProcessType;

		// Token: 0x0400D8F5 RID: 55541
		public global::ComponentType ToAxis;

		// Token: 0x0400D8F6 RID: 55542
		public float IntensityMultiplicator;

		// Token: 0x0400D8F7 RID: 55543
		[NonSerialized]
		public IRecoilShotEffect RecoilShotEffectTarget;

		// Token: 0x0400D8F8 RID: 55544
		[NonSerialized]
		public int Component;

		// Token: 0x0400D8F9 RID: 55545
		[NonSerialized]
		public int From;
	}
}
