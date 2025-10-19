using System;
using EFT;
using EFT.Animations;
using UnityEngine;

// Token: 0x0200076F RID: 1903
public class GClass910 : GInterface38
{
	// Token: 0x06003F31 RID: 16177 RVA: 0x001A1984 File Offset: 0x0019FB84
	public void ApplyCameraTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
	}

	// Token: 0x06003F32 RID: 16178 RVA: 0x00368D20 File Offset: 0x00366F20
	public void ProcessEffectors(ProceduralWeaponAnimation pwa, float deltaTime, int nFixedFrames = 1)
	{
		if (nFixedFrames >= 0 && !(pwa.HandsContainer.WeaponRootAnim == null) && pwa.enabled && !Mathf.Approximately(deltaTime, 0f))
		{
			deltaTime /= (float)nFixedFrames;
			for (int i = 0; i < nFixedFrames; i++)
			{
				if (pwa.ActiveBlends.Count > 0 || (pwa.Mask & EProceduralAnimationMask.DrawDown) == (EProceduralAnimationMask)0)
				{
					pwa.TurnAway.OverlapDepth = 0f;
				}
				pwa.TurnAway.Process(deltaTime);
				if ((pwa.Mask & EProceduralAnimationMask.Aiming) != (EProceduralAnimationMask)0)
				{
					pwa.CustomEffector.Process(1f);
				}
				pwa.HandsContainer.HandsPosition.FixedUpdate(deltaTime, 1);
				pwa.HandsContainer.HandsRotation.FixedUpdate(deltaTime, 1);
				pwa.Shootingg.CurrentRecoilEffect.FixedUpdate(deltaTime);
			}
			return;
		}
	}

	// Token: 0x06003F33 RID: 16179 RVA: 0x001A1986 File Offset: 0x0019FB86
	public void ApplyTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
		pwa.ZeroAdjustments();
		pwa.UpdateAimWeight(dt);
		pwa.BlendAnimatorPose(dt);
		pwa.ApplyPosition();
		pwa.ApplySimpleRotation(dt);
		pwa.ApplyTacticalReloadTransformations();
		pwa.AvoidObstacles();
	}

	// Token: 0x06003F34 RID: 16180 RVA: 0x001A19B5 File Offset: 0x0019FBB5
	public void LateTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
	}

	// Token: 0x06003F35 RID: 16181 RVA: 0x001A19B7 File Offset: 0x0019FBB7
	public void ApplyFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player)
	{
		player.RibcageScaleCurrent = 1f;
	}

	// Token: 0x06003F36 RID: 16182 RVA: 0x00368E08 File Offset: 0x00367008
	public void ResetFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player)
	{
		if (Mathf.Approximately(player.PlayerBones.Ribcage.Original.localScale.z, 1f))
		{
			return;
		}
		player.PlayerBones.Ribcage.Original.localScale = Vector3.one;
		player.HandsController.HandsHierarchy.Self.localScale = Vector3.one;
	}

	// Token: 0x06003F37 RID: 16183 RVA: 0x001A19C4 File Offset: 0x0019FBC4
	public void OpticCalibration(ProceduralWeaponAnimation proceduralWeaponAnimation, bool calibrate)
	{
	}

	// Token: 0x06003F38 RID: 16184 RVA: 0x00368E70 File Offset: 0x00367070
	public float UpdatePossibleTilt(ProceduralWeaponAnimation proceduralWeaponAnimation, float smoothedCharacterMovementSpeed, float smoothedPoseLevel)
	{
		float value = proceduralWeaponAnimation.TiltBlender.Value;
		if (value < 1f)
		{
			return Mathf.Max(value, ProceduralWeaponAnimation.GClass2791.GetValue(smoothedCharacterMovementSpeed, smoothedPoseLevel));
		}
		return value;
	}
}
