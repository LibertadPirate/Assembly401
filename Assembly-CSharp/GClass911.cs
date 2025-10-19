using System;
using EFT;
using EFT.Animations;
using UnityEngine;

// Token: 0x02000770 RID: 1904
public class GClass911 : GInterface38
{
	// Token: 0x06003F3A RID: 16186 RVA: 0x001A19CE File Offset: 0x0019FBCE
	public void ApplyCameraTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
	}

	// Token: 0x06003F3B RID: 16187 RVA: 0x00368EA0 File Offset: 0x003670A0
	public void ProcessEffectors(ProceduralWeaponAnimation pwa, float deltaTime, int nFixedFrames = 1)
	{
		if (nFixedFrames >= 0 && !(pwa.HandsContainer.WeaponRootAnim == null) && pwa.enabled && !Mathf.Approximately(deltaTime, 0f))
		{
			deltaTime /= (float)nFixedFrames;
			for (int i = 0; i < nFixedFrames; i++)
			{
				if ((pwa.Mask & EProceduralAnimationMask.MotionReaction) != (EProceduralAnimationMask)0)
				{
					pwa.MotionReact.FixedTracking(deltaTime);
					pwa.MotionReact.Process(deltaTime);
				}
				if ((pwa.Mask & EProceduralAnimationMask.ForceReaction) != (EProceduralAnimationMask)0)
				{
					pwa.ForceReact.Process(deltaTime);
				}
				pwa.TurnAway.OverlapDepth = 0f;
				pwa.TurnAway.Process(deltaTime);
				pwa.HandsContainer.HandsPosition.FixedUpdate(deltaTime, 1);
				pwa.HandsContainer.HandsRotation.FixedUpdate(deltaTime, 1);
				pwa.HandsContainer.SwaySpring.Process(deltaTime);
				pwa.Shootingg.CurrentRecoilEffect.FixedUpdate(deltaTime);
				pwa.HandsContainer.CameraRotation.FixedUpdate(deltaTime, 1);
				pwa.HandsContainer.CameraPosition.FixedUpdate(deltaTime, 1);
			}
			return;
		}
	}

	// Token: 0x06003F3C RID: 16188 RVA: 0x001A19D0 File Offset: 0x0019FBD0
	public void ApplyTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
		pwa.ApplyStationaryWeaponPosition();
		pwa.ApplyComplexRotation(dt);
	}

	// Token: 0x06003F3D RID: 16189 RVA: 0x001A19DF File Offset: 0x0019FBDF
	public void LateTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
		if (pwa.PointOfView == EPointOfView.FirstPerson)
		{
			pwa.StationaryCamera(dt);
			pwa.LerpCamera(dt);
		}
	}

	// Token: 0x06003F3E RID: 16190 RVA: 0x001A19F7 File Offset: 0x0019FBF7
	public void ApplyFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player)
	{
		player.RibcageScaleCurrent = 1f;
	}

	// Token: 0x06003F3F RID: 16191 RVA: 0x00368FC0 File Offset: 0x003671C0
	public void ResetFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player)
	{
		if (Mathf.Approximately(player.PlayerBones.Ribcage.Original.localScale.z, 1f))
		{
			return;
		}
		player.PlayerBones.Ribcage.Original.localScale = Vector3.one;
		player.HandsController.HandsHierarchy.Self.localScale = Vector3.one;
	}

	// Token: 0x06003F40 RID: 16192 RVA: 0x001A1A04 File Offset: 0x0019FC04
	public void OpticCalibration(ProceduralWeaponAnimation proceduralWeaponAnimation, bool calibrate)
	{
		proceduralWeaponAnimation.AgsCalibrate(calibrate);
	}

	// Token: 0x06003F41 RID: 16193 RVA: 0x001A1A0D File Offset: 0x0019FC0D
	public float UpdatePossibleTilt(ProceduralWeaponAnimation proceduralWeaponAnimation, float smoothedCharacterMovementSpeed, float smoothedPoseLevel)
	{
		return 0f;
	}
}
