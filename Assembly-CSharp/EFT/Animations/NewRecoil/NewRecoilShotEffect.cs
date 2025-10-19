using System;
using System.Collections.Generic;
using EFT.Animations.Recoil;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Animations.NewRecoil
{
	// Token: 0x020016E4 RID: 5860
	[Serializable]
	public class NewRecoilShotEffect : IRecoilShotEffect
	{
		// Token: 0x17001D73 RID: 7539
		// (get) Token: 0x0600B88D RID: 47245 RVA: 0x001F16FF File Offset: 0x001EF8FF
		public RotationRecoilProcessBase HandRotationRecoilEffect
		{
			get
			{
				return this.HandRotationRecoil;
			}
		}

		// Token: 0x17001D74 RID: 7540
		// (get) Token: 0x0600B88E RID: 47246 RVA: 0x001F1707 File Offset: 0x001EF907
		public RecoilProcessBase HandPositionRecoilEffect
		{
			get
			{
				return this.HandPositionRecoil;
			}
		}

		// Token: 0x17001D75 RID: 7541
		// (get) Token: 0x0600B88F RID: 47247 RVA: 0x001F170F File Offset: 0x001EF90F
		public RecoilProcessBase CameraRotationRecoilEffect
		{
			get
			{
				return this.CameraRotationRecoil;
			}
		}

		// Token: 0x17001D76 RID: 7542
		// (get) Token: 0x0600B890 RID: 47248 RVA: 0x001F1717 File Offset: 0x001EF917
		public WeaponRecoil WeaponRecoilEffect
		{
			get
			{
				return this.WeaponRecoil;
			}
		}

		// Token: 0x17001D77 RID: 7543
		// (get) Token: 0x0600B891 RID: 47249 RVA: 0x001F171F File Offset: 0x001EF91F
		// (set) Token: 0x0600B892 RID: 47250 RVA: 0x001F1727 File Offset: 0x001EF927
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

		// Token: 0x17001D78 RID: 7544
		// (get) Token: 0x0600B893 RID: 47251 RVA: 0x001F1730 File Offset: 0x001EF930
		// (set) Token: 0x0600B894 RID: 47252 RVA: 0x001F1738 File Offset: 0x001EF938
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

		// Token: 0x17001D79 RID: 7545
		// (get) Token: 0x0600B895 RID: 47253 RVA: 0x001F1741 File Offset: 0x001EF941
		// (set) Token: 0x0600B896 RID: 47254 RVA: 0x001F1749 File Offset: 0x001EF949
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

		// Token: 0x17001D7A RID: 7546
		// (get) Token: 0x0600B897 RID: 47255 RVA: 0x001F1752 File Offset: 0x001EF952
		// (set) Token: 0x0600B898 RID: 47256 RVA: 0x001F175A File Offset: 0x001EF95A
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

		// Token: 0x17001D7B RID: 7547
		// (get) Token: 0x0600B899 RID: 47257 RVA: 0x001F1763 File Offset: 0x001EF963
		// (set) Token: 0x0600B89A RID: 47258 RVA: 0x001F176B File Offset: 0x001EF96B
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

		// Token: 0x0600B89B RID: 47259 RVA: 0x0052A9F8 File Offset: 0x00528BF8
		public void FixedUpdate(float deltaTime)
		{
			if (!this.RecoilEffectOn)
			{
				return;
			}
			this.method_5();
			if (!this.AutoFireOn)
			{
				this.AutoFireShotIndex = 0;
				this.HandRotationRecoil.SetStableMode(false);
			}
			this.method_4();
			this.HandPositionRecoil.CalculateRecoil(deltaTime);
			this.CameraRotationRecoil.CalculateRecoil(deltaTime);
			this.HandRotationRecoil.CalculateRecoil(deltaTime);
			this.WeaponRecoil.CalculateRecoil(deltaTime);
		}

		// Token: 0x0600B89C RID: 47260 RVA: 0x0052AA68 File Offset: 0x00528C68
		public void AddRecoilForce(float incomingForce)
		{
			this.AutoFireShotIndex++;
			if (this.AutoFireShotIndex == this.RecoilStableShotIndex)
			{
				this.HandRotationRecoil.SetStableMode(true);
			}
			this.HandRotationRecoil.MultiplayerByShotIndex = this.method_0();
			float rotationRecoilPower;
			float positionRecoilPower;
			this.method_2(incomingForce, out rotationRecoilPower, out positionRecoilPower);
			Vector2 finalRecoilRadian;
			this.method_3(out finalRecoilRadian);
			this.method_1(finalRecoilRadian, rotationRecoilPower, positionRecoilPower);
			ShotEffector.RecoilShotVal[] shotRecoilProcessValues = this.ShotRecoilProcessValues;
			for (int i = 0; i < shotRecoilProcessValues.Length; i++)
			{
				shotRecoilProcessValues[i].Process(this.RecoilDirection);
			}
			this.WeaponRecoil.OnShoot();
		}

		// Token: 0x0600B89D RID: 47261 RVA: 0x0052AB00 File Offset: 0x00528D00
		public float method_0()
		{
			float result = 1f;
			if (this.ProgressPowerOn && this.AutoFireShotIndex >= this.ProgressPowerShot)
			{
				int num = Mathf.Clamp(this.AutoFireShotIndex, 1, this.RecoilStableShotIndex);
				result = 1f / (float)this.RecoilStableShotIndex * (float)num;
			}
			return result;
		}

		// Token: 0x0600B89E RID: 47262 RVA: 0x0052AB50 File Offset: 0x00528D50
		public void method_1(Vector2 finalRecoilRadian, float rotationRecoilPower, float positionRecoilPower)
		{
			float f = UnityEngine.Random.Range(finalRecoilRadian.x, finalRecoilRadian.y);
			this.RecoilDirection = new Vector3(-Mathf.Sin(f) * rotationRecoilPower * this.IntensitySeparateFactors.x, Mathf.Cos(f) * rotationRecoilPower * this.IntensitySeparateFactors.y, positionRecoilPower * this.IntensitySeparateFactors.z) * this.HandPositionRecoil.Intensity;
			Vector2 overheatBarrelMove = this.OverheatBarrelMove;
			float barrelMoveMult = this.BarrelMoveMult;
			float num = (this.BasicRecoilRadian.x + this.BasicRecoilRadian.y) / 2f * ((this.BasicPlayerRecoilRotationStrength.x + this.BasicPlayerRecoilRotationStrength.y) / 2f) * barrelMoveMult;
			this.RecoilDirection.x = this.RecoilDirection.x + overheatBarrelMove.x * num;
			this.RecoilDirection.y = this.RecoilDirection.y + overheatBarrelMove.y * num;
		}

		// Token: 0x0600B89F RID: 47263 RVA: 0x0052AC3C File Offset: 0x00528E3C
		public void method_2(float incomingForce, out float rotationRecoilPower, out float positionRecoilPower)
		{
			Vector2 vector = default(Vector2);
			Vector2 vector2 = default(Vector2);
			foreach (ShotsGroupSettings shotsGroupSettings in this.ShotsGroupsSettings)
			{
				if (shotsGroupSettings.IsShotIndexInRange(this.AutoFireShotIndex))
				{
					vector += shotsGroupSettings.ShotRecoilRotationStrength;
					vector2 += shotsGroupSettings.ShotRecoilPositionStrength;
				}
			}
			Vector2 vector3 = this.BasicPlayerRecoilRotationStrength + vector;
			Vector2 vector4 = this.BasicPlayerRecoilPositionStrength + vector2;
			rotationRecoilPower = UnityEngine.Random.Range(vector3.x, vector3.y) * incomingForce;
			positionRecoilPower = UnityEngine.Random.Range(vector4.x, vector4.y) * incomingForce;
		}

		// Token: 0x0600B8A0 RID: 47264 RVA: 0x0052AD0C File Offset: 0x00528F0C
		public void method_3(out Vector2 recoilRadian)
		{
			Vector2 a = default(Vector2);
			foreach (ShotsGroupSettings shotsGroupSettings in this.ShotsGroupsSettings)
			{
				if (shotsGroupSettings.IsShotIndexInRange(this.AutoFireShotIndex))
				{
					a += shotsGroupSettings.ShotRecoilRadianRange;
				}
			}
			if (this.HandRotationRecoil.StableOn)
			{
				this.HandRotationRecoil.CurrentAngleAdd += this.HandRotationRecoil.StableAngleIncreaseStep;
				this.HandRotationRecoil.CurrentAngleAdd = Mathf.Clamp(this.HandRotationRecoil.CurrentAngleAdd, this.HandRotationRecoil.ProgressRecoilAngleOnStable.x, this.HandRotationRecoil.ProgressRecoilAngleOnStable.y);
				a += new Vector2(-this.HandRotationRecoil.CurrentAngleAdd, this.HandRotationRecoil.CurrentAngleAdd);
			}
			recoilRadian = this.BasicRecoilRadian + a * 0.017453292f;
		}

		// Token: 0x0600B8A1 RID: 47265 RVA: 0x0052AE20 File Offset: 0x00529020
		public void CalculateBaseRecoilParameters(float recoilSuspensionY, float weaponRecoilAngle, float weaponRecoilDispersion, List<ShotsGroupSettings> shotsGroupSettingsList)
		{
			if (shotsGroupSettingsList != null)
			{
				this.ShotsGroupsSettings = shotsGroupSettingsList;
			}
			float num = Mathf.LerpAngle(weaponRecoilAngle, (float)this.HandRotationRecoil.MaxRecoilRotationAngle, recoilSuspensionY);
			float num2 = weaponRecoilDispersion / (1f + recoilSuspensionY);
			this.BasicPlayerRecoilDegreeRange = new Vector2(num - num2, num + num2);
			this.BasicRecoilRadian = this.BasicPlayerRecoilDegreeRange * 0.017453292f;
		}

		// Token: 0x0600B8A2 RID: 47266 RVA: 0x0052AE80 File Offset: 0x00529080
		public void RecalculateRecoilParamsOnChangeWeapon(WeaponTemplate template, BackendConfigSettingsClass.AimingConfiguration AimingConfig, Player.FirearmController firearmController, float recoilSuppressionX, float recoilSuppressionY, float recoilSuppressionFactor, float modsFactorRecoil)
		{
			this.FirearmController = firearmController;
			this.RecoilStableShotIndex = template.RecoilStableIndexShot;
			this.HandRotationRecoil.RecoilReturnTrajectoryOffset = template.RecoilReturnPathOffsetHandRotation;
			this.HandRotationRecoil.StableAngleIncreaseStep = template.RecoilStableAngleIncreaseStep;
			this.HandRotationRecoil.AfterRecoilOffsetVerticalRange = template.PostRecoilVerticalRangeHandRotation;
			this.HandRotationRecoil.AfterRecoilOffsetHorizontalRange = template.PostRecoilHorizontalRangeHandRotation;
			this.HandRotationRecoil.ProgressRecoilAngleOnStable = template.ProgressRecoilAngleOnStable;
			this.HandRotationRecoil.ReturnTrajectoryDumping = template.RecoilReturnPathDampingHandRotation;
			this.HandRotationRecoil.CategoryIntensityMultiplier = template.RecoilCategoryMultiplierHandRotation;
			this.HandRotationRecoil.MountVerticalRecoilMultiplier = template.MountVerticalRecoilMultiplier;
			this.HandRotationRecoil.MountHorizontalRecoilMultiplier = template.MountHorizontalRecoilMultiplier;
			this.HandRotationRecoil.ResetAfterShot = template.ResetAfterShot;
			float num = Mathf.Max(0f, (1f + modsFactorRecoil) * (1f - recoilSuppressionX - recoilSuppressionY * recoilSuppressionFactor));
			this.BasicPlayerRecoilRotationStrength = this.BasicRecoilRotationStrengthRange * ((template.RecoilForceUp * num + AimingConfig.RecoilVertBonus) * this.IncomingRotationStrengthMultiplier);
			this.BasicPlayerRecoilPositionStrength = this.BasicRecoilPositionStrengthRange * ((template.RecoilForceBack * num + AimingConfig.RecoilBackBonus) * this.IncomingRotationStrengthMultiplier);
			float recoilCamera = template.RecoilCamera;
			this.ShotRecoilProcessValues[3].IntensityMultiplicator = recoilCamera;
			this.ShotRecoilProcessValues[4].IntensityMultiplicator = -recoilCamera;
			if (firearmController != null && firearmController.HasBipod)
			{
				this.HandRotationRecoil.BipodRecoilMultiplier = firearmController.Bipod.BipodRecoilMultiplier;
			}
			this.HandRotationRecoil.Reset();
		}

		// Token: 0x0600B8A3 RID: 47267 RVA: 0x001F1774 File Offset: 0x001EF974
		public void method_4()
		{
			this.HandPositionRecoil.UseOffset = this.UseOffset;
			this.CameraRotationRecoil.UseOffset = this.UseOffset;
			this.HandPositionRecoil.UseOffset = this.UseOffset;
		}

		// Token: 0x0600B8A4 RID: 47268 RVA: 0x001F17A9 File Offset: 0x001EF9A9
		public void method_5()
		{
			if (this.FirearmController != null)
			{
				this.AutoFireOn = this.FirearmController.autoFireOn;
				this.HandRotationRecoil.SetAutoFireMode(this.AutoFireOn);
			}
		}

		// Token: 0x0600B8A5 RID: 47269 RVA: 0x001F17DB File Offset: 0x001EF9DB
		public Vector3 GetHandRotationRecoil()
		{
			return this.HandRotationRecoil.GetRecoil(this.UseOffset);
		}

		// Token: 0x0600B8A6 RID: 47270 RVA: 0x001F17EE File Offset: 0x001EF9EE
		public Vector3 GetHandPositionRecoil()
		{
			return this.HandPositionRecoil.GetRecoil(this.UseOffset);
		}

		// Token: 0x0600B8A7 RID: 47271 RVA: 0x001F1801 File Offset: 0x001EFA01
		public Vector3 GetCameraRotationRecoil()
		{
			return this.CameraRotationRecoil.GetRecoil(false);
		}

		// Token: 0x04009469 RID: 37993
		[Tooltip("Влияние внешних пассивных еффектов смещения, напр Эффект Дыхания")]
		public bool UseOffset;

		// Token: 0x0400946A RID: 37994
		[Tooltip("Задействовать отдачу")]
		public bool RecoilEffectOn;

		// Token: 0x0400946B RID: 37995
		public bool ProgressPowerOn = true;

		// Token: 0x0400946C RID: 37996
		[Tooltip("С какого выстрела по счету начинаеться прогрессирование силы выстрела до полной")]
		public int ProgressPowerShot = 1;

		// Token: 0x0400946D RID: 37997
		[Tooltip("Мультипликатор  входящих параметров разброса вращения")]
		public float IncomingRotationStrengthMultiplier = 0.1399f;

		// Token: 0x0400946E RID: 37998
		[Tooltip("Настройки влияния на оси вращения смещения во время выстрела, здесь можно усилить ослабить кажду ось.")]
		public ShotEffector.RecoilShotVal[] ShotRecoilProcessValues;

		// Token: 0x0400946F RID: 37999
		[Tooltip("Настройки групп выстрелов, если один и тот же выстрел попадает в разные группы, то значения из этих групп суммируются при расчетах. Приходит из таксы")]
		public List<ShotsGroupSettings> ShotsGroupsSettings;

		// Token: 0x04009470 RID: 38000
		[Tooltip("Базовый расброс силы вращения, все расчеты ведутся от нее")]
		public Vector2 BasicRecoilRotationStrengthRange = new Vector2(0.9f, 1.15f);

		// Token: 0x04009471 RID: 38001
		[Tooltip("Базовый расброс силы смещения позиции, все расчеты ведутся от нее")]
		public Vector2 BasicRecoilPositionStrengthRange = new Vector2(0.65f, 1.05f);

		// Token: 0x04009472 RID: 38002
		[Tooltip("Номер выстрела стабилизации во время автоматического огня")]
		public int RecoilStableShotIndex = 3;

		// Token: 0x04009473 RID: 38003
		public NewRotationRecoilProcess HandRotationRecoil;

		// Token: 0x04009474 RID: 38004
		public RecoilProcessBase HandPositionRecoil;

		// Token: 0x04009475 RID: 38005
		public RecoilProcessBase CameraRotationRecoil;

		// Token: 0x04009476 RID: 38006
		public WeaponRecoil WeaponRecoil;

		// Token: 0x04009477 RID: 38007
		[HideInInspector]
		public Vector2 BasicPlayerRecoilRotationStrength;

		// Token: 0x04009478 RID: 38008
		[HideInInspector]
		public Vector2 BasicPlayerRecoilPositionStrength;

		// Token: 0x04009479 RID: 38009
		[HideInInspector]
		public Vector2 BasicPlayerRecoilDegreeRange;

		// Token: 0x0400947A RID: 38010
		[HideInInspector]
		public Vector3 RecoilDirection;

		// Token: 0x0400947B RID: 38011
		[HideInInspector]
		public Vector2 BasicRecoilRadian;

		// Token: 0x0400947C RID: 38012
		[HideInInspector]
		public Vector3 IntensitySeparateFactors = new Vector3(1f, 1f, 1f);

		// Token: 0x0400947D RID: 38013
		[HideInInspector]
		public Vector2 OverheatBarrelMove;

		// Token: 0x0400947E RID: 38014
		[HideInInspector]
		public float BarrelMoveMult;

		// Token: 0x0400947F RID: 38015
		[NonSerialized]
		public Player.FirearmController FirearmController;

		// Token: 0x04009480 RID: 38016
		[NonSerialized]
		public int AutoFireShotIndex;

		// Token: 0x04009481 RID: 38017
		[NonSerialized]
		public bool AutoFireOn;
	}
}
