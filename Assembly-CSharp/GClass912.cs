using System;
using System.Collections.Generic;
using EFT;
using EFT.Animations;
using UnityEngine;

// Token: 0x02000771 RID: 1905
public class GClass912 : GInterface38
{
	// Token: 0x06003F43 RID: 16195 RVA: 0x001A1A1C File Offset: 0x0019FC1C
	public void ApplyCameraTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
	}

	// Token: 0x06003F44 RID: 16196 RVA: 0x00369028 File Offset: 0x00367228
	public void ApplyFovAdjustments(ProceduralWeaponAnimation pwa, Player player)
	{
		if (pwa.PointOfView != EPointOfView.FirstPerson)
		{
			player.RibcageScaleCurrent = 1f;
			return;
		}
		pwa.PreCalibrate();
		player.RibcageScaleCurrent = ((Mathf.Abs(player.RibcageScaleCurrent - player.RibcageScaleCurrentTarget) > 0.0025f) ? Mathf.Lerp(player.RibcageScaleCurrent, player.RibcageScaleCurrentTarget, Time.deltaTime * 2f) : player.RibcageScaleCurrentTarget);
		if (Math.Abs(player.RibcageScaleCurrent - player.PlayerBones.Ribcage.Original.localScale.z) > Mathf.Epsilon)
		{
			foreach (Transform transform in player.PlayerBones.FovSpecialTransforms)
			{
				this.List_0.Add(new GClass912.Struct107
				{
					StoredTransform = transform,
					Position = transform.position,
					Rotation = transform.rotation
				});
			}
			player.PlayerBones.Ribcage.Original.rotation = player.HandsRotation;
			foreach (GClass912.Struct107 @struct in this.List_0)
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

	// Token: 0x06003F45 RID: 16197 RVA: 0x001A1A1E File Offset: 0x0019FC1E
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

	// Token: 0x06003F46 RID: 16198 RVA: 0x001A1A4D File Offset: 0x0019FC4D
	public void LateTransformations(ProceduralWeaponAnimation pwa, float dt)
	{
		if (pwa.PointOfView == EPointOfView.FirstPerson)
		{
			pwa.UpdateCurrentScopeBoneTarget();
			pwa.MountedWeaponCamera(dt);
		}
	}

	// Token: 0x06003F47 RID: 16199 RVA: 0x001A1A64 File Offset: 0x0019FC64
	public void OpticCalibration(ProceduralWeaponAnimation proceduralWeaponAnimation, bool calibrate)
	{
		proceduralWeaponAnimation.OpticCalibrationSwitch(calibrate);
	}

	// Token: 0x06003F48 RID: 16200 RVA: 0x00369224 File Offset: 0x00367424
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

	// Token: 0x06003F49 RID: 16201 RVA: 0x0036936C File Offset: 0x0036756C
	public void ResetFovAdjustments(ProceduralWeaponAnimation pwa, Player player)
	{
		if (pwa.PointOfView == EPointOfView.FirstPerson && !Mathf.Approximately(player.PlayerBones.Ribcage.Original.localScale.z, 1f))
		{
			player.PlayerBones.Ribcage.Original.localScale = Vector3.one;
			player.HandsController.HandsHierarchy.Self.localScale = Vector3.one;
			return;
		}
	}

	// Token: 0x06003F4A RID: 16202 RVA: 0x003693DC File Offset: 0x003675DC
	public float UpdatePossibleTilt(ProceduralWeaponAnimation proceduralWeaponAnimation, float smoothedCharacterMovementSpeed, float smoothedPoseLevel)
	{
		float value = proceduralWeaponAnimation.TiltBlender.Value;
		if (value < 1f)
		{
			return Mathf.Max(value, ProceduralWeaponAnimation.GClass2791.GetValue(smoothedCharacterMovementSpeed, smoothedPoseLevel));
		}
		return value;
	}

	// Token: 0x04003386 RID: 13190
	[NonSerialized]
	public List<GClass912.Struct107> List_0 = new List<GClass912.Struct107>();

	// Token: 0x020024B0 RID: 9392
	public struct Struct107
	{
		// Token: 0x0400D910 RID: 55568
		public Transform StoredTransform;

		// Token: 0x0400D911 RID: 55569
		public Vector3 Position;

		// Token: 0x0400D912 RID: 55570
		public Quaternion Rotation;
	}
}
