using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Animations;
using EFT.Interactive;
using EFT.MovingPlatforms;
using EFT.WeaponMounting;
using UnityEngine;

// Token: 0x020015E1 RID: 5601
public class GClass2667 : IWeaponMountingComponent, IDisposable
{
	// Token: 0x0600B18C RID: 45452 RVA: 0x00515E74 File Offset: 0x00514074
	public GClass2667(WeaponMountingView view, MovementContext movementContext, ProceduralWeaponAnimation proceduralWeaponAnimation, IMountingPointDetectionSettings mountingPointDetectionSettings, IMountingMovementSettings mountingMovementSettings, PlayerSpring playerSpring)
	{
		this.WeaponMountingView_0 = view;
		this.MovementContext_0 = movementContext;
		this.ProceduralWeaponAnimation_0 = proceduralWeaponAnimation;
		this.PlayerSpring_0 = playerSpring;
		this.MountingPointDetectionSettings = mountingPointDetectionSettings;
		this.MountingMovementSettings = mountingMovementSettings;
		this.Gclass2666_0 = new GClass2666(this.MountingPointDetectionSettings, this.WeaponMountingView_0);
		GClass2666 gclass2666_ = this.Gclass2666_0;
		gclass2666_.OnMountingPointFound = (Action<MountPointData>)Delegate.Combine(gclass2666_.OnMountingPointFound, new Action<MountPointData>(this.method_1));
		GClass2666 gclass2666_2 = this.Gclass2666_0;
		gclass2666_2.OnNoPointFound = (Action)Delegate.Combine(gclass2666_2.OnNoPointFound, new Action(this.method_0));
	}

	// Token: 0x0600B18D RID: 45453 RVA: 0x001EDEEF File Offset: 0x001EC0EF
	public void method_0()
	{
		Action onNothingFound = this.OnNothingFound;
		if (onNothingFound == null)
		{
			return;
		}
		onNothingFound();
	}

	// Token: 0x17001B71 RID: 7025
	// (get) Token: 0x0600B18E RID: 45454 RVA: 0x001EDF01 File Offset: 0x001EC101
	public IMountingPointDetectionSettings MountingPointDetectionSettings { get; }

	// Token: 0x17001B72 RID: 7026
	// (get) Token: 0x0600B18F RID: 45455 RVA: 0x001EDF09 File Offset: 0x001EC109
	public IMountingMovementSettings MountingMovementSettings { get; }

	// Token: 0x17001B73 RID: 7027
	// (get) Token: 0x0600B190 RID: 45456 RVA: 0x001EDF11 File Offset: 0x001EC111
	// (set) Token: 0x0600B191 RID: 45457 RVA: 0x001EDF19 File Offset: 0x001EC119
	public Action OnNothingFound { get; set; }

	// Token: 0x0600B192 RID: 45458 RVA: 0x00515F9C File Offset: 0x0051419C
	public void TryMountWeapon(Player.FirearmController controller)
	{
		if (this.MovementContext_0.IsInMountedState)
		{
			this.MovementContext_0.StartExitingMountedState();
			return;
		}
		this.FirearmController_0 = controller;
		if (!this.MovementContext_0.IsInPronePose)
		{
			this.Gclass2666_0.FindMountingPoint(this.MovementContext_0.Yaw, this.MovementContext_0.TransformPosition.y, this.FirearmController_0.BipodState ? this.PlayerSpring_0.MountingRotationCenterBipods.z : this.PlayerSpring_0.MountingRotationCenter.z, this.PlayerSpring_0.MountingRotationCenter.z, true);
			return;
		}
		if (this.FirearmController_0.BipodState && this.MovementContext_0.Step == 0 && this.MovementContext_0.InputMotion.Equals(Vector3.zero))
		{
			this.Gclass2666_0.FindMountingPointProne(this.MovementContext_0.Yaw, Mathf.Abs(this.PlayerSpring_0.MountingRotationCenterBipods.y), Mathf.Abs(this.PlayerSpring_0.MountingRotationCenterBipods.z), this.MovementContext_0.SurfacePitch);
			return;
		}
		this.method_0();
	}

	// Token: 0x0600B193 RID: 45459 RVA: 0x001EDF22 File Offset: 0x001EC122
	public void CancelFindingPoint()
	{
		this.FirearmController_0 = null;
		this.Gclass2666_0.CancelFindingPoint();
	}

	// Token: 0x0600B194 RID: 45460 RVA: 0x005160C4 File Offset: 0x005142C4
	public void method_1(MountPointData mountPointData)
	{
		MovingPlatform movingPlatform;
		if (this.method_2(mountPointData.MountPoint, out movingPlatform))
		{
			this.MovementContext_0.PlayerMountingPointData.SetMovingPlatform(movingPlatform);
		}
		WorldInteractiveObject worldInteractiveObject;
		if (this.method_3(mountPointData.MountPoint, out worldInteractiveObject))
		{
			if (worldInteractiveObject.DoorState == EDoorState.Interacting)
			{
				return;
			}
			this.MovementContext_0.PlayerMountingPointData.SetCurrentInteractive(worldInteractiveObject);
		}
		if (this.method_4(mountPointData))
		{
			int aimIndex = this.ProceduralWeaponAnimation_0.AimIndex;
			if (Mathf.Abs(this.ProceduralWeaponAnimation_0.ScopeAimTransforms[aimIndex].Rotation) >= EFTHardSettings.Instance.SCOPE_ROTATION_THRESHOLD)
			{
				for (int i = 0; i < this.ProceduralWeaponAnimation_0.ScopeAimTransforms.Count; i++)
				{
					if (Mathf.Abs(this.ProceduralWeaponAnimation_0.ScopeAimTransforms[i].Rotation) < EFTHardSettings.Instance.SCOPE_ROTATION_THRESHOLD)
					{
						this.FirearmController_0.ChangeAimingMode(i);
						break;
					}
				}
			}
			this.MovementContext_0.EnterMountedState();
			return;
		}
		this.MovementContext_0.PlayerMountingPointData.ClearData();
		this.method_0();
	}

	// Token: 0x0600B195 RID: 45461 RVA: 0x005161D0 File Offset: 0x005143D0
	public bool method_2(Vector3 mountPoint, out MovingPlatform movingPlatform)
	{
		int num = Physics.OverlapSphereNonAlloc(mountPoint, this.MountingPointDetectionSettings.PointVerticalMountOffset * 2f, this.Collider_0, LayerMaskClass.TriggersMask);
		movingPlatform = null;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				MovingPlatform movingPlatform2;
				if (this.Collider_0[i].gameObject.TryGetComponent<MovingPlatform>(out movingPlatform2))
				{
					movingPlatform = movingPlatform2;
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600B196 RID: 45462 RVA: 0x00516238 File Offset: 0x00514438
	public bool method_3(Vector3 mountPoint, out WorldInteractiveObject interactive)
	{
		int num = Physics.OverlapSphereNonAlloc(mountPoint, this.MountingPointDetectionSettings.PointVerticalMountOffset * 2f, this.Collider_0, LayerMaskClass.InteractiveMask);
		interactive = null;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				WorldInteractiveObject worldInteractiveObject;
				if (this.Collider_0[i].gameObject.TryGetComponent<WorldInteractiveObject>(out worldInteractiveObject))
				{
					interactive = worldInteractiveObject;
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600B197 RID: 45463 RVA: 0x005162A0 File Offset: 0x005144A0
	public bool method_4(MountPointData mountPointData)
	{
		Vector3 mountPoint = mountPointData.MountPoint;
		mountPoint.y = 0f;
		Vector3 vector = (mountPointData.MountSideDirection != EMountSideDirection.Forward || !this.FirearmController_0.BipodState) ? this.PlayerSpring_0.MountingRotationCenter : this.PlayerSpring_0.MountingRotationCenterBipods;
		float num = Mathf.Abs(vector.y);
		float num2 = 57.29578f * Mathf.Atan(this.MountingMovementSettings.TiltPositionOffset / num) - 1f;
		int mountSideDirection = (int)mountPointData.MountSideDirection;
		Vector2 vector2 = (mountPointData.MountSideDirection != EMountSideDirection.Forward) ? this.MountingMovementSettings.PitchLimitVertical : (this.FirearmController_0.BipodState ? this.MountingMovementSettings.PitchLimitHorizontalBipod : this.MountingMovementSettings.PitchLimitHorizontal);
		if (this.MovementContext_0.Pitch < vector2.x - this.MountingMovementSettings.MaxPitchLimitExcess || this.MovementContext_0.Pitch > vector2.y + this.MountingMovementSettings.MaxPitchLimitExcess)
		{
			return false;
		}
		Vector2 vector3;
		float num7;
		Quaternion targetBodyRotation;
		if (mountPointData.MountSideDirection != EMountSideDirection.Forward)
		{
			Quaternion quaternion = Quaternion.LookRotation(mountPointData.MountDirection);
			float x = Mathf.Min(quaternion.eulerAngles.y, quaternion.eulerAngles.y + (float)mountSideDirection * this.MountingMovementSettings.MaxVerticalMountAngle);
			float y = Mathf.Max(quaternion.eulerAngles.y, quaternion.eulerAngles.y + (float)mountSideDirection * this.MountingMovementSettings.MaxVerticalMountAngle);
			vector3 = new Vector2(x, y);
			if (vector3.x <= 360f && vector3.y <= 360f)
			{
				if (vector3.x < -360f || vector3.y < -360f)
				{
					vector3 = new Vector2(vector3.x + 360f, vector3.y + 360f);
				}
			}
			else
			{
				vector3 = new Vector2(vector3.x - 360f, vector3.y - 360f);
			}
			float y2 = Quaternion.LookRotation(Quaternion.Euler(0f, (float)((mountPointData.MountSideDirection == EMountSideDirection.Right) ? 90 : -90), 0f) * mountPointData.MountDirection).eulerAngles.y;
			float num3 = Mathf.Abs(Mathf.DeltaAngle(y2, vector3.x));
			float num4 = Mathf.Abs(Mathf.DeltaAngle(y2, vector3.y));
			float num5 = this.MovementContext_0.Yaw;
			if (num5 < -360f)
			{
				num5 += 360f;
			}
			if (num5 > 360f)
			{
				num5 -= 360f;
			}
			float num6 = (num5 > 0f) ? (num5 - 360f) : (num5 + 360f);
			if ((num5 < vector3.x - this.MountingMovementSettings.MaxYawLimitExcess || num5 > vector3.y + this.MountingMovementSettings.MaxYawLimitExcess) && (num6 < vector3.x - this.MountingMovementSettings.MaxYawLimitExcess || num6 > vector3.y + this.MountingMovementSettings.MaxYawLimitExcess))
			{
				return false;
			}
			num7 = ((num3 < num4) ? vector3.x : vector3.y);
			targetBodyRotation = quaternion;
		}
		else
		{
			targetBodyRotation = Quaternion.AngleAxis(this.MovementContext_0.Yaw, Vector3.up);
			num7 = this.MovementContext_0.Yaw;
			float x2 = num7 - num2;
			float y3 = num7 + num2;
			vector3 = new Vector2(x2, y3);
			if (vector3.x <= 360f && vector3.y <= 360f)
			{
				if (vector3.x < -360f || vector3.y < -360f)
				{
					vector3 = new Vector2(vector3.x + 360f, vector3.y + 360f);
				}
			}
			else
			{
				vector3 = new Vector2(vector3.x - 360f, vector3.y - 360f);
			}
		}
		Vector3 vector4;
		if (this.MovementContext_0.IsInPronePose)
		{
			vector4 = this.MovementContext_0.TransformPosition;
			this.MovementContext_0.PlayerMountingPointData.SetData(mountPointData, vector4, this.MovementContext_0.PoseLevel, num7, this.MountingMovementSettings.MinApproachTime, targetBodyRotation, new Vector2(0f, 0f), this.FirearmController_0.Bipod.PitchLimitProneBipod, new Vector2(num7 + this.FirearmController_0.Bipod.YawLimitProneBipod.x, num7 + this.FirearmController_0.Bipod.YawLimitProneBipod.y));
			return true;
		}
		Vector3 b = Vector3.Lerp(this.Vector3_1, this.Vector3_0, this.MovementContext_0.PoseLevel);
		Quaternion rotation = Quaternion.Euler(0f, num7, 0f);
		Vector3 vector5 = Vector3.forward * num + b;
		vector5 = rotation * vector5;
		vector4 = mountPoint - vector5;
		vector4.y = mountPointData.MountPoint.y;
		RaycastHit raycastHit;
		vector4.y = (Physics.Raycast(vector4, Vector3.down, out raycastHit, 3f, LayerMaskClass.PlayerStaticCollisionsMask) ? raycastHit.point.y : this.MovementContext_0.TransformPosition.y);
		if (!this.method_5(vector4, targetBodyRotation))
		{
			return false;
		}
		float value = mountPointData.MountPoint.y - vector4.y - vector.z;
		float num8 = Mathf.InverseLerp(this.MountingPointDetectionSettings.GridMinHeight, this.MountingPointDetectionSettings.GridMaxHeight, value);
		float num9 = Mathf.Clamp(num8 - vector2.x / 50f, 0f, 1f);
		float num10 = Mathf.Clamp(num8 - vector2.y / 50f, 0f, 1f);
		Vector2 vector6 = new Vector2(num10, num9);
		float x3 = -(num8 - num10) * 50f;
		float y4 = (num9 - num8) * 50f;
		vector2 = new Vector2(x3, y4);
		float t = Mathf.InverseLerp(vector2.x, vector2.y, this.MovementContext_0.Pitch);
		num8 = Mathf.Lerp(vector6.x, vector6.y, t);
		float t2 = Mathf.InverseLerp(0f, this.MountingPointDetectionSettings.EdgeDetectionDistance, (this.MovementContext_0.TransformPosition - vector4).magnitude);
		float num11 = Mathf.Lerp(this.MountingMovementSettings.MinApproachTime, this.MountingMovementSettings.MaxApproachTime, t2);
		if (this.MovementContext_0.Pitch < vector2.x || this.MovementContext_0.Pitch > vector2.y)
		{
			float num12 = (Mathf.Abs(this.MovementContext_0.Pitch - vector2.x) <= Mathf.Abs(this.MovementContext_0.Pitch - vector2.y)) ? vector2.x : vector2.y;
			float num13 = (mountPointData.MountSideDirection == EMountSideDirection.Forward) ? Mathf.Abs(this.MovementContext_0.Pitch) : Mathf.Abs(this.MovementContext_0.Pitch - num12);
			float num14 = Mathf.Abs(this.MovementContext_0.Yaw - num7);
			num11 *= 1f + (num13 + num14) * this.MountingMovementSettings.ApproachTimeDeltaAngleModifier;
		}
		num11 = Mathf.Clamp(num11, this.MountingMovementSettings.MinApproachTime, this.MountingMovementSettings.MaxApproachTime);
		this.MovementContext_0.PlayerMountingPointData.SetData(mountPointData, vector4, num8, num7, num11, targetBodyRotation, vector6, vector2, vector3);
		return true;
	}

	// Token: 0x0600B198 RID: 45464 RVA: 0x00516A2C File Offset: 0x00514C2C
	public bool method_5(Vector3 targetPos, Quaternion targetBodyRotation)
	{
		if (!this.MovementContext_0.IsGrounded)
		{
			return false;
		}
		float stepOffset = this.MovementContext_0.CharacterController.stepOffset;
		float num = this.MovementContext_0.CharacterController.radius + this.MovementContext_0.CharacterController.skinWidth;
		LayerMask playerStaticCollisionsMask = LayerMaskClass.PlayerStaticCollisionsMask;
		ICharacterController characterController = this.MovementContext_0.CharacterController;
		Vector3 vector = targetPos - this.MovementContext_0.TransformPosition;
		float maxDistance = vector.magnitude + num / 4f;
		Vector3 center = this.MovementContext_0.TransformPosition + Vector3.up * stepOffset + characterController.center;
		float num2 = Mathf.Sqrt(num / 2f);
		Vector3 halfExtents = new Vector3(num2 / 2f, (characterController.height - stepOffset / 2f) / 2f, num2 / 2f);
		return Physics.BoxCastNonAlloc(center, halfExtents, vector.normalized, this.RaycastHit_0, targetBodyRotation, maxDistance, playerStaticCollisionsMask) == 0;
	}

	// Token: 0x0600B199 RID: 45465 RVA: 0x00516B30 File Offset: 0x00514D30
	public void Dispose()
	{
		this.FirearmController_0 = null;
		if (this.Gclass2666_0 == null)
		{
			return;
		}
		GClass2666 gclass2666_ = this.Gclass2666_0;
		gclass2666_.OnNoPointFound = (Action)Delegate.Remove(gclass2666_.OnNoPointFound, new Action(this.method_0));
		GClass2666 gclass2666_2 = this.Gclass2666_0;
		gclass2666_2.OnMountingPointFound = (Action<MountPointData>)Delegate.Remove(gclass2666_2.OnMountingPointFound, new Action<MountPointData>(this.method_1));
		this.Gclass2666_0.Dispose();
		this.Gclass2666_0 = null;
	}

	// Token: 0x04008F79 RID: 36729
	[NonSerialized]
	public const float Float_0 = 50f;

	// Token: 0x04008F7A RID: 36730
	[NonSerialized]
	public Vector3 Vector3_0 = new Vector3(0.1849f, 0f, 0.074f);

	// Token: 0x04008F7B RID: 36731
	[NonSerialized]
	public Vector3 Vector3_1 = new Vector3(0.1866f, 0f, 0.2853f);

	// Token: 0x04008F7C RID: 36732
	[NonSerialized]
	public Vector3 Vector3_2 = new Vector3(-0.0198f, 0f, 0.1225f);

	// Token: 0x04008F7D RID: 36733
	[NonSerialized]
	public Vector3 Vector3_3 = new Vector3(-0.05f, 0f, 0.263f);

	// Token: 0x04008F7E RID: 36734
	[NonSerialized]
	public WeaponMountingView WeaponMountingView_0;

	// Token: 0x04008F7F RID: 36735
	[NonSerialized]
	public MovementContext MovementContext_0;

	// Token: 0x04008F80 RID: 36736
	[NonSerialized]
	public ProceduralWeaponAnimation ProceduralWeaponAnimation_0;

	// Token: 0x04008F81 RID: 36737
	[NonSerialized]
	public PlayerSpring PlayerSpring_0;

	// Token: 0x04008F82 RID: 36738
	[NonSerialized]
	public GClass2666 Gclass2666_0;

	// Token: 0x04008F83 RID: 36739
	[NonSerialized]
	public Collider[] Collider_0 = new Collider[8];

	// Token: 0x04008F84 RID: 36740
	[NonSerialized]
	public RaycastHit[] RaycastHit_0 = new RaycastHit[1];

	// Token: 0x04008F85 RID: 36741
	[NonSerialized]
	public Player.FirearmController FirearmController_0;

	// Token: 0x04008F86 RID: 36742
	[CompilerGenerated]
	[NonSerialized]
	public IMountingPointDetectionSettings ImountingPointDetectionSettings_0;

	// Token: 0x04008F87 RID: 36743
	[CompilerGenerated]
	[NonSerialized]
	public IMountingMovementSettings ImountingMovementSettings_0;

	// Token: 0x04008F88 RID: 36744
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_0;
}
