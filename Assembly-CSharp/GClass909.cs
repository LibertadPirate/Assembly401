using System;
using System.Collections.Generic;
using EFT;
using EFT.Animations;
using UnityEngine;

// Token: 0x0200076E RID: 1902
public class GClass909 : GInterface38
{
	// Token: 0x06003F28 RID: 16168 RVA: 0x00368900 File Offset: 0x00366B00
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
				if ((pwa.Mask & EProceduralAnimationMask.Breathing) != (EProceduralAnimationMask)0)
				{
					pwa.Breath.Process(deltaTime);
				}
				if ((pwa.Mask & EProceduralAnimationMask.Walking) != (EProceduralAnimationMask)0)
				{
					pwa.Walk.Process(deltaTime);
				}
				if ((pwa.Mask & EProceduralAnimationMask.HandShake) != (EProceduralAnimationMask)0)
				{
					pwa.HandShakeEffector.Process(deltaTime);
				}
				if ((pwa.Mask & EProceduralAnimationMask.DrawDown) == (EProceduralAnimationMask)0 || pwa.ActiveBlends.Count > 0)
				{
					pwa.TurnAway.OverlapDepth = 0f;
				}
				pwa.TurnAway.LeftStance = pwa.LeftStance;
				pwa.TurnAway.InMountState = pwa.IsMountedState;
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

	// Token: 0x06003F29 RID: 16169 RVA: 0x001A1922 File Offset: 0x0019FB22
	public void ApplyTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
		pwa.ZeroAdjustments();
		pwa.UpdateAimWeight(dt);
		pwa.BlendAnimatorPose(dt);
		pwa.ApplyPosition();
		pwa.ApplyComplexRotation(dt);
		pwa.ApplyTacticalReloadTransformations();
		pwa.AvoidObstacles();
	}

	// Token: 0x06003F2A RID: 16170 RVA: 0x001A1951 File Offset: 0x0019FB51
	public void ApplyCameraTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
		pwa.UpdateCurrentScopeBoneTarget();
		pwa.CalculateCameraPosition();
		pwa.LerpCamera(dt);
	}

	// Token: 0x06003F2B RID: 16171 RVA: 0x001A1966 File Offset: 0x0019FB66
	public void LateTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
	}

	// Token: 0x06003F2C RID: 16172 RVA: 0x00368AA0 File Offset: 0x00366CA0
	public void ApplyFovAdjustments(ProceduralWeaponAnimation pwa, Player player)
	{
		pwa.PreCalibrate();
		player.RibcageScaleCurrent = ((Mathf.Abs(player.RibcageScaleCurrent - player.RibcageScaleCurrentTarget) > 0.0025f) ? Mathf.Lerp(player.RibcageScaleCurrent, player.RibcageScaleCurrentTarget, Time.deltaTime * 2f) : player.RibcageScaleCurrentTarget);
		if (Math.Abs(player.RibcageScaleCurrent - player.PlayerBones.Ribcage.Original.localScale.z) > Mathf.Epsilon)
		{
			foreach (Transform transform in player.PlayerBones.FovSpecialTransforms)
			{
				this.List_0.Add(new GClass909.Struct106
				{
					StoredTransform = transform,
					Position = transform.position,
					Rotation = transform.rotation
				});
			}
			player.PlayerBones.Ribcage.Original.rotation = player.HandsRotation;
			foreach (GClass909.Struct106 @struct in this.List_0)
			{
				@struct.StoredTransform.position = @struct.Position;
				@struct.StoredTransform.rotation = @struct.Rotation;
			}
			this.List_0.Clear();
			player.PlayerBones.Ribcage.Original.localScale = new Vector3(1f, 1f, player.RibcageScaleCurrent);
			player.HandsController.HandsHierarchy.Self.localScale = new Vector3(1f, 1f, player.RibcageScaleCurrent);
			player.PlayerBones.Weapon_Root_Third.localScale = new Vector3(1f, 1f, player.RibcageScaleCurrent);
		}
		pwa.Calibrate();
	}

	// Token: 0x06003F2D RID: 16173 RVA: 0x00368C88 File Offset: 0x00366E88
	public void ResetFovAdjustments(ProceduralWeaponAnimation proceduralWeaponAnimation, Player player)
	{
		if (Mathf.Approximately(player.PlayerBones.Ribcage.Original.localScale.z, 1f))
		{
			return;
		}
		player.PlayerBones.Ribcage.Original.localScale = Vector3.one;
		player.HandsController.HandsHierarchy.Self.localScale = Vector3.one;
	}

	// Token: 0x06003F2E RID: 16174 RVA: 0x001A1968 File Offset: 0x0019FB68
	public void OpticCalibration(ProceduralWeaponAnimation proceduralWeaponAnimation, bool calibrate)
	{
		proceduralWeaponAnimation.OpticCalibrationSwitch(calibrate);
	}

	// Token: 0x06003F2F RID: 16175 RVA: 0x00368CF0 File Offset: 0x00366EF0
	public float UpdatePossibleTilt(ProceduralWeaponAnimation proceduralWeaponAnimation, float smoothedCharacterMovementSpeed, float smoothedPoseLevel)
	{
		float value = proceduralWeaponAnimation.TiltBlender.Value;
		if (value < 1f)
		{
			return Mathf.Max(value, ProceduralWeaponAnimation.GClass2791.GetValue(smoothedCharacterMovementSpeed, smoothedPoseLevel));
		}
		return value;
	}

	// Token: 0x04003385 RID: 13189
	[NonSerialized]
	public List<GClass909.Struct106> List_0 = new List<GClass909.Struct106>();

	// Token: 0x020024AF RID: 9391
	public struct Struct106
	{
		// Token: 0x0400D90D RID: 55565
		public Transform StoredTransform;

		// Token: 0x0400D90E RID: 55566
		public Vector3 Position;

		// Token: 0x0400D90F RID: 55567
		public Quaternion Rotation;
	}
}
