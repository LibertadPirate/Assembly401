using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000496 RID: 1174
public class BotScatteringDataClass : GClass429
{
	// Token: 0x170006B2 RID: 1714
	// (get) Token: 0x06002755 RID: 10069 RVA: 0x00190F37 File Offset: 0x0018F137
	// (set) Token: 0x06002756 RID: 10070 RVA: 0x00190F3F File Offset: 0x0018F13F
	public float YRecoil { get; set; }

	// Token: 0x170006B3 RID: 1715
	// (get) Token: 0x06002757 RID: 10071 RVA: 0x00190F48 File Offset: 0x0018F148
	// (set) Token: 0x06002758 RID: 10072 RVA: 0x0031049C File Offset: 0x0030E69C
	public float CurScatering
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			bool isPeace = this.BotOwner_0.Memory.IsPeace;
			float currentWorkingScatter = this.BotOwner_0.Settings.Current.CurrentWorkingScatter;
			float currentMinScatter = this.BotOwner_0.Settings.Current.CurrentMinScatter;
			float currentMaxScatter = this.BotOwner_0.Settings.Current.CurrentMaxScatter;
			if (isPeace)
			{
				this.IsMinScattering = false;
				if (currentWorkingScatter <= currentMaxScatter && currentWorkingScatter >= currentMinScatter)
				{
					this.Float_0 = Mathf.Clamp(value, currentWorkingScatter, currentMaxScatter);
					return;
				}
				this.Float_0 = Mathf.Clamp(value, currentMinScatter, currentMaxScatter);
				return;
			}
			else
			{
				if (value <= currentMinScatter)
				{
					this.IsMinScattering = true;
					this.Float_0 = currentMinScatter;
					return;
				}
				if (value >= currentMaxScatter)
				{
					this.IsMinScattering = false;
					this.Float_0 = currentMaxScatter;
					return;
				}
				this.IsMinScattering = false;
				this.Float_0 = value;
				return;
			}
		}
	}

	// Token: 0x170006B4 RID: 1716
	// (get) Token: 0x06002759 RID: 10073 RVA: 0x00190F50 File Offset: 0x0018F150
	// (set) Token: 0x0600275A RID: 10074 RVA: 0x00190F58 File Offset: 0x0018F158
	public bool IsMinScattering { get; set; }

	// Token: 0x0600275B RID: 10075 RVA: 0x00190F61 File Offset: 0x0018F161
	public BotScatteringDataClass([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600275C RID: 10076 RVA: 0x00310560 File Offset: 0x0030E760
	public void Activate()
	{
		float handDamageScatteringMinMax = this.BotOwner_0.Settings.FileSettings.Scattering.HandDamageScatteringMinMax;
		float handDamageAccuracySpeed = this.BotOwner_0.Settings.FileSettings.Scattering.HandDamageAccuracySpeed;
		this.BotOwner_0.Medecine.FirstAid.OnNoDamagedParts += this.method_0;
		this.BotLastBlindEffectModifierClass = new BotLastBlindEffectModifierClass(1f, handDamageAccuracySpeed, 1f, 1f, 1f, handDamageScatteringMinMax, 1f, 1f, 1f);
		this.Float_0 = this.BotOwner_0.Settings.Current.CurrentMaxScatter;
	}

	// Token: 0x0600275D RID: 10077 RVA: 0x00310610 File Offset: 0x0030E810
	public void ShootDone(Weapon weapon)
	{
		float recoilTotal = weapon.RecoilTotal;
		this.YRecoil += recoilTotal * this.BotOwner_0.Settings.FileSettings.Scattering.RecoilYCoef;
		float num = this.BotOwner_0.WeaponManager.IsNowAutomatic ? this.BotOwner_0.Settings.FileSettings.Scattering.RecoilControlCoefShootDoneAuto : this.BotOwner_0.Settings.FileSettings.Scattering.RecoilControlCoefShootDone;
		float num2 = recoilTotal * num;
		this.CurScatering += num2;
	}

	// Token: 0x0600275E RID: 10078 RVA: 0x003106A8 File Offset: 0x0030E8A8
	public void ManualUpdate(bool hardAim)
	{
		this.YRecoil = Mathf.Clamp(this.YRecoil + this.BotOwner_0.Settings.FileSettings.Scattering.RecoilYCoefSppedDown * Time.deltaTime, 0f, this.BotOwner_0.Settings.FileSettings.Scattering.RecoilYMax);
		if (this.BotOwner_0.FlashGrenade.IsFlashed || this.BotOwner_0.SmokeGrenade.IsInSmoke || (this.Bool_4 && this.Bool_5))
		{
			this.Bool_1 = true;
		}
		float num = 1f;
		if (hardAim)
		{
			num *= this.BotOwner_0.Settings.FileSettings.Scattering.SpeedUpAim;
		}
		if (this.Bool_0)
		{
			num *= this.BotOwner_0.Settings.FileSettings.Scattering.TracerCoef;
		}
		if (this.Bool_2)
		{
			num *= this.BotOwner_0.Settings.FileSettings.Scattering.MovingSlowCoef;
		}
		float num2;
		if (!this.BotOwner_0.Mover.Sprinting && !this.Bool_3)
		{
			num2 = this.BotOwner_0.Settings.Current.CurrentScatteringUp * num;
		}
		else
		{
			num2 = this.BotOwner_0.Settings.FileSettings.Scattering.SpeedDown;
		}
		if (num2 < 0f)
		{
			this.CurScatering -= num2 * Time.deltaTime;
		}
		else if (!this.Bool_1)
		{
			this.CurScatering -= num2 * Time.deltaTime;
		}
		this.Bool_1 = false;
		this.Bool_3 = false;
	}

	// Token: 0x0600275F RID: 10079 RVA: 0x00310850 File Offset: 0x0030EA50
	public void GetHit(DamageInfoStruct dmgInfo)
	{
		this.CurScatering += dmgInfo.Damage * this.BotOwner_0.Settings.FileSettings.Scattering.FromShot;
		if (!this.BotLastBlindEffectModifierClass.IsApplyed && (this.BotOwner_0.Medecine.FirstAid.IsPartDamaged(EBodyPart.LeftArm) || this.BotOwner_0.Medecine.FirstAid.IsPartDamaged(EBodyPart.RightArm)))
		{
			this.BotOwner_0.Settings.Current.Apply(this.BotLastBlindEffectModifierClass, -1f);
		}
		if (!this.Bool_4)
		{
			this.Bool_4 = (this.BotOwner_0.Medecine.FirstAid.IsPartDamaged(EBodyPart.LeftLeg) || this.BotOwner_0.Medecine.FirstAid.IsPartDamaged(EBodyPart.RightLeg));
		}
	}

	// Token: 0x06002760 RID: 10080 RVA: 0x00190F6A File Offset: 0x0018F16A
	public void RotateX(float angToRotate)
	{
		this.method_1(angToRotate);
	}

	// Token: 0x06002761 RID: 10081 RVA: 0x00190F73 File Offset: 0x0018F173
	public void RotateY(float angToRotate)
	{
	}

	// Token: 0x06002762 RID: 10082 RVA: 0x0031092C File Offset: 0x0030EB2C
	public void BotMove(float dist)
	{
		this.Bool_2 = false;
		float num = dist / Time.deltaTime;
		if (num > this.BotOwner_0.Settings.FileSettings.Scattering.ToUpBotSpeed)
		{
			this.Bool_5 = true;
			this.Bool_3 = true;
			return;
		}
		if (num > this.BotOwner_0.Settings.FileSettings.Scattering.ToLowBotSpeed)
		{
			this.Bool_5 = true;
			this.Bool_1 = true;
			return;
		}
		if (num > this.BotOwner_0.Settings.FileSettings.Scattering.ToSlowBotSpeed)
		{
			this.Bool_5 = true;
			this.Bool_2 = true;
			return;
		}
		this.Bool_5 = false;
	}

	// Token: 0x06002763 RID: 10083 RVA: 0x003109D4 File Offset: 0x0030EBD4
	public void DrawGizmosSelected()
	{
		Vector3 position = this.BotOwner_0.MyHead.position;
		Vector3 realTargetPoint = this.BotOwner_0.AimingManager.CurrentAiming.RealTargetPoint;
		float magnitude = (realTargetPoint - position).magnitude;
		Gizmos.color = new Color(1f, 1f, 0f, 0.6f);
		float radius = magnitude * this.BotOwner_0.Settings.Current.CurrentMaxScatter;
		Gizmos.DrawWireSphere(realTargetPoint, radius);
		Gizmos.color = new Color(0f, 1f, 1f);
		float radius2 = magnitude * this.BotOwner_0.Settings.Current.CurrentMinScatter;
		Gizmos.DrawWireSphere(realTargetPoint, radius2);
	}

	// Token: 0x06002764 RID: 10084 RVA: 0x00190F75 File Offset: 0x0018F175
	public void SetTracers(bool isTracers)
	{
		this.Bool_0 = isTracers;
	}

	// Token: 0x06002765 RID: 10085 RVA: 0x00190F7E File Offset: 0x0018F17E
	public void PoseChange(float f)
	{
		this.CurScatering += f * this.BotOwner_0.Settings.FileSettings.Scattering.PoseChnageCoef;
	}

	// Token: 0x06002766 RID: 10086 RVA: 0x00190FA9 File Offset: 0x0018F1A9
	public void Lay(bool b)
	{
		this.CurScatering += this.BotOwner_0.Settings.FileSettings.Scattering.LayFactor;
	}

	// Token: 0x06002767 RID: 10087 RVA: 0x00190FD2 File Offset: 0x0018F1D2
	public void method_0()
	{
		if (this.BotLastBlindEffectModifierClass.IsApplyed)
		{
			this.BotOwner_0.Settings.Current.Dismiss(this.BotLastBlindEffectModifierClass);
		}
		if (this.Bool_4)
		{
			this.Bool_4 = false;
		}
	}

	// Token: 0x06002768 RID: 10088 RVA: 0x00310A90 File Offset: 0x0030EC90
	public void method_1(float angToRotate)
	{
		float num = Mathf.Abs(angToRotate) / Time.deltaTime;
		if (num > this.BotOwner_0.Settings.FileSettings.Scattering.ToLowBotAngularSpeed)
		{
			this.Bool_3 = true;
			return;
		}
		if (num > this.BotOwner_0.Settings.FileSettings.Scattering.ToStopBotAngularSpeed)
		{
			this.Bool_1 = true;
		}
	}

	// Token: 0x06002769 RID: 10089 RVA: 0x0019100B File Offset: 0x0018F20B
	public void Dispose()
	{
		this.BotOwner_0.Medecine.FirstAid.OnNoDamagedParts -= this.method_0;
	}

	// Token: 0x04001B61 RID: 7009
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001B62 RID: 7010
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001B63 RID: 7011
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001B64 RID: 7012
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04001B65 RID: 7013
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04001B66 RID: 7014
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001B67 RID: 7015
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04001B68 RID: 7016
	[NonSerialized]
	public BotLastBlindEffectModifierClass BotLastBlindEffectModifierClass;

	// Token: 0x04001B69 RID: 7017
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001B6A RID: 7018
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_6;
}
