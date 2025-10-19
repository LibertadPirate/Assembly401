using System;
using EFT;
using EFT.Animations;

// Token: 0x0200076D RID: 1901
public interface GInterface38
{
	// Token: 0x06003F20 RID: 16160
	void ApplyCameraTransformations(ProceduralWeaponAnimation pwa, float dt);

	// Token: 0x06003F21 RID: 16161
	void ProcessEffectors(ProceduralWeaponAnimation pwa, float deltaTime, int nFixedFrames = 1);

	// Token: 0x06003F22 RID: 16162
	void ApplyTransformations(ProceduralWeaponAnimation pwa, float dt);

	// Token: 0x06003F23 RID: 16163
	void LateTransformations(ProceduralWeaponAnimation pwa, float dt);

	// Token: 0x06003F24 RID: 16164
	void ApplyFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player);

	// Token: 0x06003F25 RID: 16165
	void ResetFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player);

	// Token: 0x06003F26 RID: 16166
	void OpticCalibration(ProceduralWeaponAnimation proceduralWeaponAnimation, bool calibrate);

	// Token: 0x06003F27 RID: 16167
	float UpdatePossibleTilt(ProceduralWeaponAnimation proceduralWeaponAnimation, float smoothedCharacterMovementSpeed, float smoothedPoseLevel);
}
