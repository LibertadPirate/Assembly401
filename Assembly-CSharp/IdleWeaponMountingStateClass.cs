using System;
using Comfort.Common;
using EFT;
using EFT.WeaponMounting;
using UnityEngine;

// Token: 0x02001673 RID: 5747
public class IdleWeaponMountingStateClass : MovementState
{
	// Token: 0x0600B641 RID: 46657 RVA: 0x00521518 File Offset: 0x0051F718
	public IdleWeaponMountingStateClass(MovementContext movementContext, Player player) : base(movementContext)
	{
		this.ImountingMovementSettings_0 = Singleton<BackendConfigSettingsClass>.Instance.MountingSettings.MovementSettings;
		this.Player_0 = player;
		this.RotationSpeedClamp = this.ImountingMovementSettings_0.RotationSpeedClamp;
		this.StateSensitivity = this.ImountingMovementSettings_0.SensitivityMultiplier;
	}

	// Token: 0x17001CF6 RID: 7414
	// (get) Token: 0x0600B642 RID: 46658 RVA: 0x001F014B File Offset: 0x001EE34B
	public float Single_0
	{
		get
		{
			return this.PlayerMountingPointData_0.PitchLimit.x;
		}
	}

	// Token: 0x17001CF7 RID: 7415
	// (get) Token: 0x0600B643 RID: 46659 RVA: 0x001F015D File Offset: 0x001EE35D
	public float Single_1
	{
		get
		{
			return this.Float_12;
		}
	}

	// Token: 0x0600B644 RID: 46660 RVA: 0x0052156C File Offset: 0x0051F76C
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.Player_0.CurrentLeanType = Player.LeanType.SlowLean;
		this.PlayerMountingPointData_0 = this.MovementContext.PlayerMountingPointData;
		this.Float_12 = this.PlayerMountingPointData_0.PitchLimit.y;
		this.Bool_2 = false;
		this.Float_7 = this.MovementContext.SmoothedTilt;
		this.MovementContext.SetTilt(0f, false);
		this.MovementContext.Step = 0;
		this.MovementContext.MountedSmoothedTilt = 0f;
		this.MovementContext.MountedSmoothedTiltForCamera = 0f;
		if (this.MovementContext.LeftStanceController.LeftStance)
		{
			this.MovementContext.LeftStanceController.ToggleLeftStance();
		}
		if (Mathf.Abs(this.Player_0.ProceduralWeaponAnimation.CurrentScope.Rotation) > EFTHardSettings.Instance.SCOPE_ROTATION_THRESHOLD)
		{
			this.MovementContext.ToggleFirearmAimByBodyAction();
		}
		this.Vector3_0 = this.MovementContext.TransformPosition;
		this.Vector2_0 = this.MovementContext.Rotation;
		this.Quaternion_0 = this.MovementContext.TransformRotation;
		this.Float_4 = 0f;
		this.Float_10 = 0f;
		this.Float_6 = this.PlayerMountingPointData_0.TargetHandsRotation;
		this.Float_9 = 0f;
		this.Float_8 = 0f;
		this.Int_0 = (int)this.PlayerMountingPointData_0.MountPointData.MountSideDirection;
		this.Float_11 = Mathf.Abs(Mathf.DeltaAngle(this.PlayerMountingPointData_0.YawLimit.x, this.PlayerMountingPointData_0.YawLimit.y));
		if (this.PlayerMountingPointData_0.MountPointData.MountSideDirection == EMountSideDirection.Forward)
		{
			this.Float_11 /= 2f;
		}
		if (this.PlayerMountingPointData_0.MountPointData.MountSideDirection != EMountSideDirection.Forward)
		{
			float num = this.MovementContext.Yaw;
			if (num < -360f)
			{
				num += 360f;
			}
			if (num > 360f)
			{
				num -= 360f;
			}
			float num2 = (num > 0f) ? (num - 360f) : (num + 360f);
			if (num < this.PlayerMountingPointData_0.YawLimit.x || num > this.PlayerMountingPointData_0.YawLimit.y)
			{
				num = num2;
			}
			if (num >= this.PlayerMountingPointData_0.YawLimit.x && num <= this.PlayerMountingPointData_0.YawLimit.y)
			{
				this.Float_6 = this.MovementContext.Yaw;
			}
			else
			{
				this.Float_6 = ((this.MovementContext.Yaw < this.PlayerMountingPointData_0.YawLimit.x) ? this.PlayerMountingPointData_0.YawLimit.x : this.PlayerMountingPointData_0.YawLimit.y);
			}
			this.Float_9 = (Mathf.Approximately(this.PlayerMountingPointData_0.TargetHandsRotation, this.PlayerMountingPointData_0.YawLimit.x) ? (this.Float_6 - this.PlayerMountingPointData_0.YawLimit.x) : (this.Float_6 - this.PlayerMountingPointData_0.YawLimit.y));
			float f = ((float)this.Int_0 * this.Float_9 < 0f) ? ((float)this.Int_0) : ((this.Int_0 == 0) ? (-this.Float_9) : 0f);
			float t = Mathf.Abs(this.Float_9) / this.Float_11;
			this.Float_8 = Mathf.Sign(f) * Mathf.Lerp(0f, 5f, t);
		}
		this.PlayerMountingPointData_0.TransitionMounting = true;
		this.PlayerMountingPointData_0.TransitionProgress = 0f;
		this.MovementContext.method_26();
		this.MovementContext.RotationAction = MovementContext.MountingRotationFunction;
		this.MovementContext.SetPitchSmoothly(this.Single_0, this.Single_1);
		this.Bool_0 = this.MovementContext.CanUseProp.Value;
		this.Bool_1 = false;
		this.Player_0.OnMounting(MountingPacketStruct.EMountingCommand.Enter);
		this.Float_5 = ((this.PlayerMountingPointData_0.MountPointData.MountSideDirection != EMountSideDirection.Forward || this.MovementContext.IsInPronePose) ? ((this.MovementContext.Pitch < this.MovementContext.PitchLimit.x) ? this.Single_0 : ((this.MovementContext.Pitch > this.MovementContext.PitchLimit.y) ? this.MovementContext.PitchLimit.y : this.MovementContext.Pitch)) : 0f);
		float t2 = Mathf.InverseLerp(this.Single_0, this.Single_1, this.Float_5);
		float poseLevel = Mathf.Lerp(this.PlayerMountingPointData_0.PoseLimit.x, this.PlayerMountingPointData_0.PoseLimit.y, t2);
		this.MovementContext.SetPoseLevel(poseLevel, false);
		Action<float> onEnterMountedState = this.PlayerMountingPointData_0.OnEnterMountedState;
		if (onEnterMountedState == null)
		{
			return;
		}
		onEnterMountedState(this.PlayerMountingPointData_0.CurrentApproachTime);
	}

	// Token: 0x0600B645 RID: 46661 RVA: 0x00521A68 File Offset: 0x0051FC68
	public void StartExiting()
	{
		if (this.Bool_1)
		{
			return;
		}
		this.Bool_1 = true;
		this.Float_4 = 0f;
		this.PlayerMountingPointData_0.TransitionMounting = true;
		this.PlayerMountingPointData_0.TransitionProgress = 1f;
		if (this.PlayerMountingPointData_0.MountPointData.MountSideDirection != EMountSideDirection.Forward)
		{
			this.MovementContext.PlayerAnimatorSetTilt(this.MovementContext.MountedSmoothedTilt);
		}
		this.Player_0.OnMounting(MountingPacketStruct.EMountingCommand.StartLeaving);
		Action<float> onExitMountedState = this.PlayerMountingPointData_0.OnExitMountedState;
		if (onExitMountedState == null)
		{
			return;
		}
		onExitMountedState(this.ImountingMovementSettings_0.ExitTime);
	}

	// Token: 0x0600B646 RID: 46662 RVA: 0x00521B00 File Offset: 0x0051FD00
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		if (this.PlayerMountingPointData_0.MountPointData.MountSideDirection == EMountSideDirection.Forward)
		{
			this.MovementContext.SetTilt(0f, false);
		}
		else
		{
			this.MovementContext.SetTilt(this.MovementContext.MountedSmoothedTilt, true);
			this.MovementContext.PlayerAnimatorSetTilt(this.MovementContext.MountedSmoothedTilt);
		}
		this.MovementContext.IgnoreDeltaMovement = false;
		this.MovementContext.MountedSmoothedTilt = 0f;
		this.MovementContext.MountedSmoothedTiltForCamera = 0f;
		this.MovementContext.SetYawLimit(Player.PlayerMovementConstantsClass.FULL_YAW_RANGE);
		this.MovementContext.SetPitchSmoothly(this.MovementContext.IsInPronePose ? Player.PlayerMovementConstantsClass.PRONE_POSE_ROTATION_PITCH_RANGE : Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE);
		this.MovementContext.RotationAction = MovementContext.DefaultRotationFunction;
		this.MovementContext.CanUseProp.Value = this.Bool_0;
		this.Player_0.ProceduralWeaponAnimation.SetStrategy(this.Player_0.PointOfView);
		Action<float> onExitMountedState = this.PlayerMountingPointData_0.OnExitMountedState;
		if (onExitMountedState == null)
		{
			return;
		}
		onExitMountedState(0f);
	}

	// Token: 0x0600B647 RID: 46663 RVA: 0x00521C24 File Offset: 0x0051FE24
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		this.MovementContext.CanUseProp.Value = false;
		if (this.Bool_1)
		{
			if (this.Float_4 > this.ImountingMovementSettings_0.ExitTime)
			{
				this.MovementContext.ExitMountedState();
			}
			if (this.Float_4 <= this.ImountingMovementSettings_0.ExitTime)
			{
				this.Float_4 += deltaTime * Time.timeScale;
				this.PlayerMountingPointData_0.TransitionProgress = 1f - this.Float_4 / this.ImountingMovementSettings_0.ExitTime;
			}
			return;
		}
		if (this.Float_4 <= this.PlayerMountingPointData_0.CurrentApproachTime)
		{
			this.method_2(deltaTime * Time.timeScale);
			this.Player_0.OnMounting(MountingPacketStruct.EMountingCommand.Update);
			return;
		}
		if ((this.MovementContext.TransformPosition - this.PlayerMountingPointData_0.PlayerTargetPos).sqrMagnitude > 0.008f)
		{
			this.MovementContext.StartExitingMountedState();
			return;
		}
		this.MovementContext.SetYawLimit(this.PlayerMountingPointData_0.YawLimit);
		this.MovementContext.SetPitchSmoothly(this.Single_0, this.Single_1);
		this.method_0();
		this.Player_0.OnMounting(MountingPacketStruct.EMountingCommand.Update);
	}

	// Token: 0x0600B648 RID: 46664 RVA: 0x00521D58 File Offset: 0x0051FF58
	public void method_0()
	{
		float num = Mathf.Abs(this.Float_10) / this.Float_11;
		if (!this.MovementContext.IsInPronePose)
		{
			this.method_3(num);
			this.method_1();
		}
		if (this.Int_0 != 0)
		{
			this.PlayerMountingPointData_0.CurrentMountingPointVerticalOffset = -0.1f * num;
		}
	}

	// Token: 0x0600B649 RID: 46665 RVA: 0x00521DAC File Offset: 0x0051FFAC
	public void method_1()
	{
		float t = Mathf.InverseLerp(this.Single_0, this.Single_1, this.MovementContext.Pitch);
		float poseLevel = Mathf.Lerp(this.PlayerMountingPointData_0.PoseLimit.x, this.PlayerMountingPointData_0.PoseLimit.y, t);
		this.MovementContext.SetPoseLevel(poseLevel, false);
	}

	// Token: 0x0600B64A RID: 46666 RVA: 0x00521E0C File Offset: 0x0052000C
	public void method_2(float deltaTime)
	{
		this.MovementContext.IgnoreDeltaMovement = true;
		this.Float_4 += deltaTime;
		float num = this.Float_4 / this.PlayerMountingPointData_0.CurrentApproachTime;
		this.PlayerMountingPointData_0.TransitionProgress = num;
		this.Float_10 = Mathf.LerpAngle(0f, this.Float_9, num);
		float x = Mathf.LerpAngle(this.Vector2_0.x, this.Float_6, num);
		float y = Mathf.LerpAngle(this.Vector2_0.y, this.Float_5, num);
		this.MovementContext.ApplyRotation(Quaternion.Lerp(this.Quaternion_0, this.PlayerMountingPointData_0.TargetBodyRotation, num));
		this.MovementContext.Rotation = Vector2.Lerp(this.Vector2_0, new Vector2(x, y), num);
		if (!this.MovementContext.IsInPronePose)
		{
			float num2 = Mathf.Lerp(this.Float_7, this.Float_8, num);
			this.MovementContext.SetTilt(num2, false);
			this.MovementContext.MountedSmoothedTilt = num2;
			if (this.PlayerMountingPointData_0.MountPointData.MountSideDirection != EMountSideDirection.Forward)
			{
				this.MovementContext.MountedSmoothedTiltForCamera = num2;
				this.MovementContext.PlayerAnimatorSetTilt(num2);
				this.PlayerMountingPointData_0.CurrentMountingPointVerticalOffset = -0.1f * Mathf.Abs(this.Float_10) / this.Float_11;
			}
		}
		Vector3 motion = Vector3.Lerp(this.Vector3_0, this.PlayerMountingPointData_0.PlayerTargetPos, num) - this.MovementContext.TransformPosition;
		motion.y = 0f;
		Vector3 vector = (this.MovementContext.TransformPosition - this.PlayerMountingPointData_0.PlayerTargetPos).XZ();
		if (motion.sqrMagnitude > 0f)
		{
			if (!this.MovementContext.CanWalk)
			{
				this.MovementContext.ExitMountedState();
				return;
			}
			this.MovementContext.ApplyMotion(motion, deltaTime);
			Vector3 vector2 = this.MovementContext.InverseTransformVector(motion.normalized);
			this.MovementContext.MovementDirection = new Vector2(vector2.x, vector2.z);
			this.MovementContext.PlayerAnimatorEnableInert(vector.sqrMagnitude > 0.0005f);
		}
		if (this.Float_4 > this.PlayerMountingPointData_0.CurrentApproachTime)
		{
			if (vector.sqrMagnitude > 0.008f)
			{
				this.MovementContext.ExitMountedState();
				return;
			}
			this.MovementContext.TransformPosition = this.PlayerMountingPointData_0.PlayerTargetPos;
			this.MovementContext.ApplyMotion(Vector3.zero, deltaTime);
			this.MovementContext.PlayerAnimatorEnableInert(false);
			this.PlayerMountingPointData_0.TransitionMounting = false;
		}
	}

	// Token: 0x0600B64B RID: 46667 RVA: 0x005220A8 File Offset: 0x005202A8
	public void method_3(float currentRotationFactor)
	{
		if ((float)this.Int_0 * this.Float_10 < 0f || this.Int_0 == 0)
		{
			float num = Mathf.Sign(((float)this.Int_0 * this.Float_10 < 0f) ? ((float)this.Int_0) : ((this.Int_0 == 0) ? (-this.Float_10) : 0f)) * Mathf.Lerp(0f, 5f, currentRotationFactor);
			this.MovementContext.SetTilt(num, false);
			this.MovementContext.MountedSmoothedTilt = num;
			if (this.PlayerMountingPointData_0.MountPointData.MountSideDirection != EMountSideDirection.Forward)
			{
				this.MovementContext.MountedSmoothedTiltForCamera = num;
				this.MovementContext.PlayerAnimatorSetTilt(num);
			}
		}
	}

	// Token: 0x0600B64C RID: 46668 RVA: 0x00522164 File Offset: 0x00520364
	public void method_4()
	{
		if (this.PlayerMountingPointData_0.MountPointData.MountSideDirection != EMountSideDirection.Forward)
		{
			return;
		}
		if ((double)this.Player_0.MovementContext.OverlapDepth >= 0.01)
		{
			this.Float_12 = this.MovementContext.Rotation.y;
			return;
		}
		this.Float_12 = this.PlayerMountingPointData_0.PitchLimit.y;
	}

	// Token: 0x0600B64D RID: 46669 RVA: 0x005221D0 File Offset: 0x005203D0
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		if (this.Float_4 > this.PlayerMountingPointData_0.CurrentApproachTime && !this.Bool_1)
		{
			if (this.PlayerMountingPointData_0.MountPointData.MountSideDirection == EMountSideDirection.Forward)
			{
				this.method_4();
				this.MovementContext.SetPitchForce(this.Single_0, this.Single_1);
			}
			if (!ignoreClamp)
			{
				deltaRotation = base.ClampRotation(deltaRotation);
			}
			float min = (this.Int_0 > 0) ? (-this.Float_11) : 0f;
			float max = (this.Int_0 > 0) ? 0f : this.Float_11;
			if (this.Int_0 == 0)
			{
				min = -this.Float_11;
				max = this.Float_11;
			}
			float float_ = this.Float_10;
			this.Float_10 = Mathf.Clamp(this.Float_10 + deltaRotation.x, min, max);
			if (Mathf.Abs(this.Float_10) > Mathf.Abs(float_))
			{
				float num = Mathf.Abs(this.Float_10) / this.Float_11;
				float num2 = ((float)this.Int_0 * this.Float_10 < 0f) ? ((float)this.Int_0) : ((this.Int_0 == 0) ? Mathf.Sign(-this.Float_10) : 0f);
				if (!this.MovementContext.RotationOverlapPrediction(this.MovementContext.PlayerTransform.right * (num2 * num * this.ImountingMovementSettings_0.TiltPositionOffset), Quaternion.Euler(0f, 2f * deltaRotation.x, 0f), this.MovementContext.PlayerTransform.Original).Equals(Vector3.zero))
				{
					this.Float_10 = float_;
					deltaRotation.x = 0f;
				}
			}
			this.MovementContext.Rotation += deltaRotation;
			this.MovementContext.UpdateDeltaAngle();
			return;
		}
	}

	// Token: 0x0600B64E RID: 46670 RVA: 0x001F0165 File Offset: 0x001EE365
	public override void Move(Vector2 direction)
	{
		if (direction.sqrMagnitude > 0f)
		{
			this.MovementContext.StartExitingMountedState();
		}
	}

	// Token: 0x0600B64F RID: 46671 RVA: 0x001F0180 File Offset: 0x001EE380
	public override void SetTilt(float tilt)
	{
		if (tilt != 0f)
		{
			this.MovementContext.StartExitingMountedState();
		}
	}

	// Token: 0x0600B650 RID: 46672 RVA: 0x001F0195 File Offset: 0x001EE395
	public override void EnableBreath(bool enable)
	{
		this.MovementContext.HoldBreath(enable);
	}

	// Token: 0x0600B651 RID: 46673 RVA: 0x005223B4 File Offset: 0x005205B4
	public override void Jump()
	{
		this.MovementContext.StartExitingMountedState();
		MovementState movementState = this.MovementContext.CurrentState as MovementState;
		if (movementState != null)
		{
			movementState.Jump();
		}
	}

	// Token: 0x0600B652 RID: 46674 RVA: 0x005223E8 File Offset: 0x005205E8
	public override void Prone()
	{
		this.MovementContext.ExitMountedState();
		MovementState movementState = this.MovementContext.CurrentState as MovementState;
		if (movementState != null)
		{
			movementState.Prone();
		}
	}

	// Token: 0x0600B653 RID: 46675 RVA: 0x0052241C File Offset: 0x0052061C
	public override void BlindFire(int b)
	{
		this.MovementContext.StartExitingMountedState();
		MovementState movementState = this.MovementContext.CurrentState as MovementState;
		if (movementState != null)
		{
			movementState.BlindFire(b);
		}
	}

	// Token: 0x0600B654 RID: 46676 RVA: 0x00522450 File Offset: 0x00520650
	public override void ChangePose(float poseDelta)
	{
		this.MovementContext.StartExitingMountedState();
		MovementState movementState = this.MovementContext.CurrentState as MovementState;
		if (movementState != null)
		{
			movementState.ChangePose(poseDelta);
		}
	}

	// Token: 0x0600B655 RID: 46677 RVA: 0x00522484 File Offset: 0x00520684
	public override void SetStep(int step)
	{
		this.MovementContext.StartExitingMountedState();
		MovementState movementState = this.MovementContext.CurrentState as MovementState;
		if (movementState != null)
		{
			movementState.SetStep(step);
		}
	}

	// Token: 0x0600B656 RID: 46678 RVA: 0x005224B8 File Offset: 0x005206B8
	public override void Vaulting()
	{
		this.MovementContext.ExitMountedState();
		MovementState movementState = this.MovementContext.CurrentState as MovementState;
		if (movementState != null)
		{
			movementState.Vaulting();
		}
	}

	// Token: 0x0600B657 RID: 46679 RVA: 0x001F01A3 File Offset: 0x001EE3A3
	public override void EnableSprint(bool enable, bool isToggle = false)
	{
	}

	// Token: 0x0600B658 RID: 46680 RVA: 0x001F01A5 File Offset: 0x001EE3A5
	public override void ChangeSpeed(float speedDelta)
	{
	}

	// Token: 0x0600B659 RID: 46681 RVA: 0x001F01A7 File Offset: 0x001EE3A7
	public override void SetBlindFireAnim(float blindFire)
	{
	}

	// Token: 0x04009275 RID: 37493
	[NonSerialized]
	public IMountingMovementSettings ImountingMovementSettings_0;

	// Token: 0x04009276 RID: 37494
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04009277 RID: 37495
	[NonSerialized]
	public const float Float_0 = -0.1f;

	// Token: 0x04009278 RID: 37496
	[NonSerialized]
	public const float Float_1 = 0.008f;

	// Token: 0x04009279 RID: 37497
	[NonSerialized]
	public const float Float_2 = 0.04f;

	// Token: 0x0400927A RID: 37498
	[NonSerialized]
	public const float Float_3 = 2f;

	// Token: 0x0400927B RID: 37499
	[NonSerialized]
	public PlayerMountingPointData PlayerMountingPointData_0;

	// Token: 0x0400927C RID: 37500
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x0400927D RID: 37501
	[NonSerialized]
	public Quaternion Quaternion_0;

	// Token: 0x0400927E RID: 37502
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400927F RID: 37503
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04009280 RID: 37504
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009281 RID: 37505
	[NonSerialized]
	public float Float_5;

	// Token: 0x04009282 RID: 37506
	[NonSerialized]
	public float Float_6;

	// Token: 0x04009283 RID: 37507
	[NonSerialized]
	public float Float_7;

	// Token: 0x04009284 RID: 37508
	[NonSerialized]
	public float Float_8;

	// Token: 0x04009285 RID: 37509
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009286 RID: 37510
	[NonSerialized]
	public float Float_9;

	// Token: 0x04009287 RID: 37511
	[NonSerialized]
	public float Float_10;

	// Token: 0x04009288 RID: 37512
	[NonSerialized]
	public float Float_11;

	// Token: 0x04009289 RID: 37513
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400928A RID: 37514
	[NonSerialized]
	public float Float_12;

	// Token: 0x0400928B RID: 37515
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400928C RID: 37516
	[NonSerialized]
	public Ray Ray_0;
}
