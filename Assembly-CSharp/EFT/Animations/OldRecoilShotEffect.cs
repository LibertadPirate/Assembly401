using System;
using System.Collections.Generic;
using EFT.Animations.Recoil;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016D5 RID: 5845
	[Serializable]
	public class OldRecoilShotEffect : IRecoilShotEffect
	{
		// Token: 0x17001D44 RID: 7492
		// (get) Token: 0x0600B7B1 RID: 47025 RVA: 0x001F0D5F File Offset: 0x001EEF5F
		public RotationRecoilProcessBase HandRotationRecoilEffect
		{
			get
			{
				return this.HandRotationRecoil;
			}
		}

		// Token: 0x17001D45 RID: 7493
		// (get) Token: 0x0600B7B2 RID: 47026 RVA: 0x001F0D67 File Offset: 0x001EEF67
		public RecoilProcessBase HandPositionRecoilEffect
		{
			get
			{
				return this.HandPositionRecoil;
			}
		}

		// Token: 0x17001D46 RID: 7494
		// (get) Token: 0x0600B7B3 RID: 47027 RVA: 0x001F0D6F File Offset: 0x001EEF6F
		public RecoilProcessBase CameraRotationRecoilEffect
		{
			get
			{
				return this.CameraRotationRecoil;
			}
		}

		// Token: 0x17001D47 RID: 7495
		// (get) Token: 0x0600B7B4 RID: 47028 RVA: 0x001F0D77 File Offset: 0x001EEF77
		public WeaponRecoil WeaponRecoilEffect
		{
			get
			{
				return this.WeaponRecoil;
			}
		}

		// Token: 0x17001D48 RID: 7496
		// (get) Token: 0x0600B7B5 RID: 47029 RVA: 0x001F0D7F File Offset: 0x001EEF7F
		// (set) Token: 0x0600B7B6 RID: 47030 RVA: 0x001F0D87 File Offset: 0x001EEF87
		public ShotEffector.RecoilShotVal[] RecoilProcessValues
		{
			get
			{
				return this.ShotRecoilProcessValues;
			}
			set
			{
				this.ShotRecoilProcessValues = value;
			}
		}

		// Token: 0x17001D49 RID: 7497
		// (get) Token: 0x0600B7B7 RID: 47031 RVA: 0x001F0D90 File Offset: 0x001EEF90
		// (set) Token: 0x0600B7B8 RID: 47032 RVA: 0x001F0D98 File Offset: 0x001EEF98
		public Vector2 RecoilRotationStrength
		{
			get
			{
				return this.BasicPlayerRecoilRotationStrength;
			}
			set
			{
				this.BasicPlayerRecoilRotationStrength = value;
			}
		}

		// Token: 0x17001D4A RID: 7498
		// (get) Token: 0x0600B7B9 RID: 47033 RVA: 0x001F0DA1 File Offset: 0x001EEFA1
		// (set) Token: 0x0600B7BA RID: 47034 RVA: 0x001F0DA9 File Offset: 0x001EEFA9
		public Vector3 SeparateIntensityFactors
		{
			get
			{
				return this.IntensitySeparateFactors;
			}
			set
			{
				this.IntensitySeparateFactors = value;
			}
		}

		// Token: 0x17001D4B RID: 7499
		// (get) Token: 0x0600B7BB RID: 47035 RVA: 0x001F0DB2 File Offset: 0x001EEFB2
		// (set) Token: 0x0600B7BC RID: 47036 RVA: 0x001F0DBA File Offset: 0x001EEFBA
		public Vector2 DegreeRecoil
		{
			get
			{
				return this.BasicPlayerRecoilDegreeRange;
			}
			set
			{
				this.BasicPlayerRecoilDegreeRange = value;
			}
		}

		// Token: 0x17001D4C RID: 7500
		// (get) Token: 0x0600B7BD RID: 47037 RVA: 0x001F0DC3 File Offset: 0x001EEFC3
		// (set) Token: 0x0600B7BE RID: 47038 RVA: 0x001F0DCB File Offset: 0x001EEFCB
		public Vector2 RecoilRadian
		{
			get
			{
				return this.BasicRecoilRadian;
			}
			set
			{
				this.BasicRecoilRadian = value;
			}
		}

		// Token: 0x0600B7BF RID: 47039 RVA: 0x001F0DD4 File Offset: 0x001EEFD4
		public void FixedUpdate(float deltaTime)
		{
			if (!this.RecoilEffectOn)
			{
				return;
			}
			this.HandPositionRecoil.CalculateRecoil(deltaTime);
			this.CameraRotationRecoil.CalculateRecoil(deltaTime);
			this.HandRotationRecoil.CalculateRecoil(deltaTime);
		}

		// Token: 0x0600B7C0 RID: 47040 RVA: 0x0052534C File Offset: 0x0052354C
		public void AddRecoilForce(float incomingForce)
		{
			this.BasicRecoilRadian = this.BasicPlayerRecoilDegreeRange * 0.017453292f;
			float f = UnityEngine.Random.Range(this.BasicRecoilRadian.x, this.BasicRecoilRadian.y);
			float num = UnityEngine.Random.Range(this.BasicPlayerRecoilRotationStrength.x, this.BasicPlayerRecoilRotationStrength.y) * incomingForce;
			float num2 = UnityEngine.Random.Range(this.BasicPlayerRecoilPositionStrength.x, this.BasicPlayerRecoilPositionStrength.y) * incomingForce;
			this.RecoilDirection = new Vector3(-Mathf.Sin(f) * num * this.IntensitySeparateFactors.x, Mathf.Cos(f) * num * this.IntensitySeparateFactors.y, num2 * this.IntensitySeparateFactors.z) * this.HandPositionRecoil.Intensity;
			Vector2 overheatBarrelMove = this.OverheatBarrelMove;
			float barrelMoveMult = this.BarrelMoveMult;
			float num3 = (this.BasicRecoilRadian.x + this.BasicRecoilRadian.y) / 2f * ((this.BasicPlayerRecoilRotationStrength.x + this.BasicPlayerRecoilRotationStrength.y) / 2f) * barrelMoveMult;
			this.RecoilDirection.x = this.RecoilDirection.x + overheatBarrelMove.x * num3;
			this.RecoilDirection.y = this.RecoilDirection.y + overheatBarrelMove.y * num3;
			ShotEffector.RecoilShotVal[] shotRecoilProcessValues = this.ShotRecoilProcessValues;
			for (int i = 0; i < shotRecoilProcessValues.Length; i++)
			{
				shotRecoilProcessValues[i].Process(this.RecoilDirection);
			}
		}

		// Token: 0x0600B7C1 RID: 47041 RVA: 0x005254C4 File Offset: 0x005236C4
		public void CalculateBaseRecoilParameters(float recoilSuspensionY, float weaponRecoilAngle, float weaponRecoilDispersion, List<ShotsGroupSettings> shotsGroupSettingsList)
		{
			float num = Mathf.LerpAngle(weaponRecoilAngle, (float)this.HandRotationRecoil.MaxRecoilRotationAngle, recoilSuspensionY);
			float num2 = weaponRecoilDispersion / (1f + recoilSuspensionY);
			this.BasicPlayerRecoilDegreeRange = new Vector2(num - num2, num + num2);
			this.BasicRecoilRadian = this.BasicPlayerRecoilDegreeRange * 0.017453292f;
		}

		// Token: 0x0600B7C2 RID: 47042 RVA: 0x00525518 File Offset: 0x00523718
		public void RecalculateRecoilParamsOnChangeWeapon(WeaponTemplate template, BackendConfigSettingsClass.AimingConfiguration AimingConfig, Player.FirearmController firearmController, float recoilSuppressionX, float recoilSuppressionY, float recoilSuppressionFactor, float modsFactorRecoil)
		{
			this.FirearmController = firearmController;
			float num = Mathf.Max(0f, 1f + modsFactorRecoil * (1f - recoilSuppressionX - recoilSuppressionY * recoilSuppressionFactor));
			this.BasicPlayerRecoilRotationStrength = this.BasicRecoilRotationStrength * this.ConvertFromTaxanomy(template.RecoilForceUp * num + AimingConfig.RecoilVertBonus);
			this.BasicPlayerRecoilPositionStrength = this.BasicRecoilPositionStrength * this.ConvertFromTaxanomy(template.RecoilForceBack * num + AimingConfig.RecoilBackBonus);
			float recoilCamera = template.RecoilCamera;
			this.ShotRecoilProcessValues[3].IntensityMultiplicator = recoilCamera;
			this.ShotRecoilProcessValues[4].IntensityMultiplicator = -recoilCamera;
		}

		// Token: 0x0600B7C3 RID: 47043 RVA: 0x001F0E03 File Offset: 0x001EF003
		public float ConvertFromTaxanomy(float f)
		{
			return f * 0.1399f;
		}

		// Token: 0x0600B7C4 RID: 47044 RVA: 0x001F0E0C File Offset: 0x001EF00C
		public Vector3 GetHandRotationRecoil()
		{
			return this.HandRotationRecoil.GetRecoil(this.UseOffset);
		}

		// Token: 0x0600B7C5 RID: 47045 RVA: 0x001F0E1F File Offset: 0x001EF01F
		public Vector3 GetHandPositionRecoil()
		{
			return this.HandPositionRecoil.GetRecoil(this.UseOffset);
		}

		// Token: 0x0600B7C6 RID: 47046 RVA: 0x001F0E32 File Offset: 0x001EF032
		public Vector3 GetCameraRotationRecoil()
		{
			return this.CameraRotationRecoil.GetRecoil(false);
		}

		// Token: 0x0600B7C7 RID: 47047 RVA: 0x001F0E40 File Offset: 0x001EF040
		public Vector3 GetWeaponRotationRecoil()
		{
			return Vector3.zero;
		}

		// Token: 0x0600B7C8 RID: 47048 RVA: 0x001F0E47 File Offset: 0x001EF047
		public Vector3 GetWeaponPositionRecoil()
		{
			return Vector3.zero;
		}

		// Token: 0x04009360 RID: 37728
		[Tooltip("Влияние внешних пассивных еффектов смещения, напр Эффект Дыхания")]
		public bool UseOffset;

		// Token: 0x04009361 RID: 37729
		[Tooltip("Задействовать отдачу")]
		public bool RecoilEffectOn;

		// Token: 0x04009362 RID: 37730
		[Tooltip("Настройки влияния на оси вращения смещения во время выстрела, здесь можно усилить ослабить кажду ось.")]
		public ShotEffector.RecoilShotVal[] ShotRecoilProcessValues;

		// Token: 0x04009363 RID: 37731
		[Tooltip("Базовый расброс силы вращения, все расчеты ведутся от нее")]
		public Vector2 BasicRecoilRotationStrength = new Vector2(0.9f, 1.15f);

		// Token: 0x04009364 RID: 37732
		[Tooltip("Базовый расброс силы смещения позиции, все расчеты ведутся от нее")]
		public Vector2 BasicRecoilPositionStrength = new Vector2(0.65f, 1.05f);

		// Token: 0x04009365 RID: 37733
		public OldRotationRecoilProcess HandRotationRecoil;

		// Token: 0x04009366 RID: 37734
		public RecoilProcessBase HandPositionRecoil;

		// Token: 0x04009367 RID: 37735
		public RecoilProcessBase CameraRotationRecoil;

		// Token: 0x04009368 RID: 37736
		public WeaponRecoil WeaponRecoil;

		// Token: 0x04009369 RID: 37737
		[HideInInspector]
		public Vector2 BasicPlayerRecoilRotationStrength;

		// Token: 0x0400936A RID: 37738
		[HideInInspector]
		public Vector2 BasicPlayerRecoilPositionStrength;

		// Token: 0x0400936B RID: 37739
		[HideInInspector]
		public Vector2 BasicPlayerRecoilDegreeRange;

		// Token: 0x0400936C RID: 37740
		[HideInInspector]
		public Vector3 RecoilDirection;

		// Token: 0x0400936D RID: 37741
		[HideInInspector]
		public Vector2 BasicRecoilRadian;

		// Token: 0x0400936E RID: 37742
		[HideInInspector]
		public Vector3 IntensitySeparateFactors = new Vector3(1f, 1f, 1f);

		// Token: 0x0400936F RID: 37743
		[HideInInspector]
		public Vector2 OverheatBarrelMove;

		// Token: 0x04009370 RID: 37744
		[HideInInspector]
		public float BarrelMoveMult;

		// Token: 0x04009371 RID: 37745
		[NonSerialized]
		public Player.FirearmController FirearmController;
	}
}
