using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Animations.Recoil
{
	// Token: 0x020016E5 RID: 5861
	public interface IRecoilShotEffect
	{
		// Token: 0x17001D7C RID: 7548
		// (get) Token: 0x0600B8A9 RID: 47273
		RotationRecoilProcessBase HandRotationRecoilEffect { get; }

		// Token: 0x17001D7D RID: 7549
		// (get) Token: 0x0600B8AA RID: 47274
		RecoilProcessBase HandPositionRecoilEffect { get; }

		// Token: 0x17001D7E RID: 7550
		// (get) Token: 0x0600B8AB RID: 47275
		RecoilProcessBase CameraRotationRecoilEffect { get; }

		// Token: 0x17001D7F RID: 7551
		// (get) Token: 0x0600B8AC RID: 47276
		WeaponRecoil WeaponRecoilEffect { get; }

		// Token: 0x17001D80 RID: 7552
		// (get) Token: 0x0600B8AD RID: 47277
		// (set) Token: 0x0600B8AE RID: 47278
		Vector3 SeparateIntensityFactors { get; set; }

		// Token: 0x17001D81 RID: 7553
		// (get) Token: 0x0600B8AF RID: 47279
		// (set) Token: 0x0600B8B0 RID: 47280
		Vector2 RecoilRotationStrength { get; set; }

		// Token: 0x17001D82 RID: 7554
		// (get) Token: 0x0600B8B1 RID: 47281
		// (set) Token: 0x0600B8B2 RID: 47282
		Vector2 DegreeRecoil { get; set; }

		// Token: 0x17001D83 RID: 7555
		// (get) Token: 0x0600B8B3 RID: 47283
		// (set) Token: 0x0600B8B4 RID: 47284
		Vector2 RecoilRadian { get; set; }

		// Token: 0x17001D84 RID: 7556
		// (get) Token: 0x0600B8B5 RID: 47285
		// (set) Token: 0x0600B8B6 RID: 47286
		ShotEffector.RecoilShotVal[] RecoilProcessValues { get; set; }

		// Token: 0x0600B8B7 RID: 47287
		void FixedUpdate(float deltaTime);

		// Token: 0x0600B8B8 RID: 47288
		void AddRecoilForce(float incomingForce);

		// Token: 0x0600B8B9 RID: 47289
		void CalculateBaseRecoilParameters(float recoilSuspensionY, float weaponRecoilAngle, float weaponRecoilDispersion, List<ShotsGroupSettings> shotsGroupSettingsList);

		// Token: 0x0600B8BA RID: 47290
		void RecalculateRecoilParamsOnChangeWeapon(WeaponTemplate template, BackendConfigSettingsClass.AimingConfiguration AimingConfig, Player.FirearmController firearmController, float recoilSuppressionX, float recoilSuppressionY, float recoilSuppressionFactor, float modsFactorRecoil);

		// Token: 0x0600B8BB RID: 47291
		Vector3 GetHandRotationRecoil();

		// Token: 0x0600B8BC RID: 47292
		Vector3 GetHandPositionRecoil();

		// Token: 0x0600B8BD RID: 47293
		Vector3 GetCameraRotationRecoil();
	}
}
