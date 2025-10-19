using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x0200114F RID: 4431
public class RunStateClass : MovementState
{
	// Token: 0x06008C02 RID: 35842 RVA: 0x001D5A5B File Offset: 0x001D3C5B
	public RunStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x17001557 RID: 5463
	// (get) Token: 0x06008C03 RID: 35843 RVA: 0x001D5A90 File Offset: 0x001D3C90
	public virtual float velocityThreshold { get; } = 0.2f;

	// Token: 0x17001558 RID: 5464
	// (get) Token: 0x06008C04 RID: 35844 RVA: 0x001D5A98 File Offset: 0x001D3C98
	// (set) Token: 0x06008C05 RID: 35845 RVA: 0x001D5AA0 File Offset: 0x001D3CA0
	public virtual bool velocityThresholdReached { get; set; }

	// Token: 0x17001559 RID: 5465
	// (get) Token: 0x06008C06 RID: 35846 RVA: 0x001D5AA9 File Offset: 0x001D3CA9
	public bool FirstNonZeroDirection
	{
		get
		{
			return !base.Direction.IsZero() && this.Vector2_1.IsZero();
		}
	}

	// Token: 0x1700155A RID: 5466
	// (get) Token: 0x06008C07 RID: 35847 RVA: 0x001D5AC5 File Offset: 0x001D3CC5
	public bool FirstZeroDirection
	{
		get
		{
			return !this.Vector2_2.IsZero() && base.Direction.IsZero();
		}
	}

	// Token: 0x06008C08 RID: 35848 RVA: 0x0049E350 File Offset: 0x0049C550
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.velocityThresholdReached = false;
		if (this.MovementContext.IsHoldingBreath())
		{
			this.MovementContext.EnableSprint(true);
		}
		this.Float_17 = 0f;
		this.Vector2_6 = Vector2.zero;
		this.Vector2_7 = Vector2.zero;
		base.Direction = this.MovementContext.MovementDirection;
		this.Vector2_0 = this.method_7(base.Direction);
		this.Vector2_1 = Vector2.zero;
		this.Float_11 = this.MovementContext.GetSidestep();
		this.Float_2 = 0f;
		this.Float_6 = this.MovementContext.ClampedSpeed;
		this.Float_3 = this.MovementContext.TransformRotation.eulerAngles.y;
		this.Bool_0 = false;
		this.Vector2_3 = ((this.MovementContext.PreviousState.Name == EPlayerState.Sprint) ? new Vector2(0f, 1f) : Vector2.zero);
		this.Float_8 = Mathf.Max(0f, this.MovementContext.ClampedSpeed - EFTHardSettings.Instance.MovementAccelerationRange.Evaluate(this.MovementContext.WalkInertia));
		this.Float_15 = Singleton<BackendConfigSettingsClass>.Instance.Inertia.DiagonalStayTimeRange.Evaluate(this.MovementContext.Inertia);
		this.Float_14 = 0f;
		this.EmovementDirection_0 = EMovementDirection.None;
		if (this.MovementContext.IsInPronePose)
		{
			BackendConfigSettingsClass.InertiaSettings inertia = Singleton<BackendConfigSettingsClass>.Instance.Inertia;
			this.Float_9 = inertia.ProneSpeedAccelerationRange.Evaluate(this.MovementContext.Inertia);
			this.Float_10 = inertia.ProneDirectionAccelerationRange.Evaluate(this.MovementContext.Inertia);
		}
		else
		{
			this.Float_9 = 1f;
			this.Float_10 = 1f;
		}
		this.Float_12 = 0f;
		if (Mathf.Abs(this.Float_11) > Mathf.Epsilon)
		{
			this.Bool_3 = true;
			this.Float_13 = EFTHardSettings.Instance.SIDESTEP_TO_MOVE_DURATION;
		}
		else
		{
			this.Bool_3 = false;
		}
		if (!this.MovementContext.IsSprintEnabled && !this.MovementContext.IsInPronePose)
		{
			this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
		}
	}

	// Token: 0x06008C09 RID: 35849 RVA: 0x001D5AE1 File Offset: 0x001D3CE1
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.Bool_0 = true;
	}

	// Token: 0x06008C0A RID: 35850 RVA: 0x0049E594 File Offset: 0x0049C794
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		if (this.Bool_0)
		{
			return;
		}
		this.method_1(deltaTime);
		if (this.Bool_3)
		{
			this.MovementContext.SetSidestep(Mathf.Lerp(this.Float_11, 0f, this.Float_12 / this.Float_13));
			this.Float_12 += deltaTime;
			if (this.Float_12 > this.Float_13)
			{
				this.MovementContext.SetSidestep(0f);
				this.Bool_3 = false;
			}
		}
		if (!this.HasNoInputForLongTime() && !(this.MovementContext.InteractionInfo.WorldInteractiveObject != null) && this.MovementContext.CanWalk)
		{
			this.UpdateRotationAndPosition(deltaTime);
		}
		else
		{
			this.MovementContext.PlayerAnimatorEnableInert(false);
			this.UpdateRotationAndPosition(deltaTime);
		}
		if (!this.MovementContext.PlayerAnimator.Animator.IsInTransition(0))
		{
			this.MovementContext.ObstacleCollisionFacade.RecalculateCollision(this.velocityThreshold);
		}
		if (this.MovementContext.MovementDirection.y <= 0.1f)
		{
			return;
		}
		if (this.Bool_1)
		{
			this.MovementContext.EnableSprint(true);
			this.Bool_1 = false;
		}
		if (this.MovementContext.IsSprintEnabled && this.MovementContext.PoseLevel > 0.9f && this.MovementContext.SmoothedCharacterMovementSpeed >= 1f)
		{
			this.MovementContext.PlayerAnimatorEnableSprint(true, false);
		}
	}

	// Token: 0x06008C0B RID: 35851 RVA: 0x0049E6FC File Offset: 0x0049C8FC
	public virtual bool HasNoInputForLongTime()
	{
		return this.Float_2 > Singleton<BackendConfigSettingsClass>.Instance.Inertia.MaxTimeWithoutInput.Evaluate(this.MovementContext.Inertia) && this.Vector2_3.magnitude < Singleton<BackendConfigSettingsClass>.Instance.Inertia.ExitMovementStateSpeedThreshold.Evaluate(this.MovementContext.Inertia) && this.Float_17 <= 0f;
	}

	// Token: 0x06008C0C RID: 35852 RVA: 0x001D5AF1 File Offset: 0x001D3CF1
	public virtual void UpdateRotationAndPosition(float deltaTime)
	{
		this.method_0(deltaTime);
		this.UpdatePosition(deltaTime);
	}

	// Token: 0x06008C0D RID: 35853 RVA: 0x0049E770 File Offset: 0x0049C970
	public void method_0(float deltaTime)
	{
		base.UpdateRotationSpeed(deltaTime);
		float f = Mathf.DeltaAngle(this.MovementContext.Yaw, this.Float_3);
		float num = Mathf.InverseLerp(10f, 45f, Mathf.Abs(f)) + 1f;
		this.Float_3 = Mathf.LerpAngle(this.Float_3, this.MovementContext.Yaw, EFTHardSettings.Instance.TRANSFORM_ROTATION_LERP_SPEED * deltaTime * num);
		this.MovementContext.ApplyRotation(Quaternion.AngleAxis(this.Float_3, Vector3.up) * this.MovementContext.AnimatorDeltaRotation);
	}

	// Token: 0x06008C0E RID: 35854 RVA: 0x0049E80C File Offset: 0x0049CA0C
	public virtual void UpdatePosition(float deltaTime)
	{
		Vector3 playerAnimatorDeltaPosition = this.MovementContext.PlayerAnimatorDeltaPosition;
		this.ApplyMotion(ref playerAnimatorDeltaPosition, deltaTime);
		if (!this.MovementContext.IsGrounded)
		{
			this.MovementContext.PlayerAnimatorEnableFallingDown(true);
		}
	}

	// Token: 0x06008C0F RID: 35855 RVA: 0x0049E848 File Offset: 0x0049CA48
	public void method_1(float deltaTime)
	{
		bool flag = !base.Direction.y.IsZero();
		bool flag2 = !base.Direction.x.IsZero();
		float num;
		if (flag)
		{
			if (flag2)
			{
				num = this.MovementContext.MoveDiagonalInertia;
			}
			else
			{
				num = 1f;
			}
		}
		else if (flag2)
		{
			num = this.MovementContext.MoveSideInertia;
		}
		else
		{
			num = 1f;
		}
		if (!this.Vector2_7.IsZero() && !base.Direction.IsZero() && this.Float_17 <= 0f && Vector2.Dot(this.Vector2_7.normalized, base.Direction.normalized) < 0f)
		{
			this.Vector2_6 = base.Direction;
			this.Float_17 = Singleton<BackendConfigSettingsClass>.Instance.Inertia.MoveTimeRange.Evaluate(this.MovementContext.Inertia);
		}
		if (this.Float_17 > 0f)
		{
			base.Direction = Vector2.zero;
			this.Float_17 -= deltaTime;
			if (this.Float_17 < 0f)
			{
				this.Float_17 = 0f;
				base.Direction = this.Vector2_6;
				this.MovementContext.PlayerAnimatorEnableInert(false);
				return;
			}
		}
		this.Vector2_7 = (base.Direction.IsZero() ? this.Vector2_7 : base.Direction);
		this.method_5();
		this.Float_7 = Mathf.Clamp(this.MovementContext.ClampedSpeed, 0.01f, 1f);
		float d = Mathf.Lerp(1f, Singleton<BackendConfigSettingsClass>.Instance.Inertia.CrouchSpeedAccelerationRange.Evaluate(this.MovementContext.ClampedSpeed), EFTHardSettings.Instance.CrouchAccelerationWeightRange.Evaluate(1f - this.MovementContext.PoseLevel));
		Vector2 vector = base.Direction.normalized * this.Float_7 * this.Float_9 * d;
		if (this.FirstZeroDirection)
		{
			this.Float_1 = this.MovementContext.SmoothedCharacterMovementSpeed;
		}
		else if (this.FirstNonZeroDirection)
		{
			this.Float_1 = this.Float_7;
		}
		else if (!this.Float_6.Equals(this.Float_7))
		{
			this.Float_8 = Mathf.Max(0f, this.MovementContext.ClampedSpeed - EFTHardSettings.Instance.MovementAccelerationRange.Evaluate(this.MovementContext.WalkInertia));
			this.Float_1 = Mathf.Abs(this.Float_7 - this.Vector2_3.magnitude);
		}
		this.Float_6 = this.Float_7;
		float num2 = this.Float_1 * this.MovementContext.WalkInertia * num;
		if (this.Float_7 < this.MovementContext.SmoothedCharacterMovementSpeed || base.Direction.IsZero())
		{
			num2 /= EFTHardSettings.Instance.DecelerationSpeed;
		}
		this.Vector2_3 = Vector2.SmoothDamp(this.Vector2_3, vector, ref this.Vector2_4, num2, EFTHardSettings.Instance.InertiaInputMaxSpeed);
		float num3 = this.Vector2_3.magnitude;
		if (num3 < this.Float_8)
		{
			this.Vector2_3 = vector / this.Float_7 * this.Float_8;
			num3 = this.Float_8;
		}
		if (!this.MovementContext.IsSprintEnabled)
		{
			if (this.MovementContext.IsAI)
			{
				this.MovementContext.SmoothedCharacterMovementSpeed = this.Float_7;
			}
			else
			{
				this.MovementContext.SmoothedCharacterMovementSpeed = (num3.LowAccuracyApprox(this.MovementContext.SmoothedCharacterMovementSpeed) ? num3 : Mathf.Lerp(this.MovementContext.SmoothedCharacterMovementSpeed, num3, Singleton<BackendConfigSettingsClass>.Instance.Inertia.SuddenChangesSmoothness * deltaTime));
			}
		}
		this.method_2(deltaTime, num2);
		if (base.Direction.IsZero())
		{
			this.Float_2 += deltaTime;
		}
		else
		{
			this.Float_2 = 0f;
		}
		if (this.Bool_2)
		{
			this.Float_5 = 0f;
		}
		else
		{
			this.Float_5 += deltaTime;
		}
		this.Bool_2 = false;
		if (this.Float_5 > RunStateClass.Float_0)
		{
			base.Direction = Vector2.zero;
		}
	}

	// Token: 0x06008C10 RID: 35856 RVA: 0x0049EC74 File Offset: 0x0049CE74
	public void method_2(float deltaTime, float smoothTime)
	{
		this.Vector2_2 = base.Direction;
		if (!base.Direction.IsZero())
		{
			this.Vector2_1 = base.Direction;
		}
		this.Vector2_0 = Vector2.SmoothDamp(this.Vector2_0, base.Direction, ref this.Vector2_5, Mathf.Max(Singleton<BackendConfigSettingsClass>.Instance.Inertia.MinDirectionBlendTime, smoothTime) / this.Float_10, EFTHardSettings.Instance.InertiaInputMaxSpeed, deltaTime);
		this.method_6(this.Vector2_0);
		Vector2 movementDirection = base.Direction.IsZero() ? this.MovementContext.MovementDirection : base.Direction;
		this.method_3(GClass2076.ConvertToMovementDirection(movementDirection), deltaTime);
	}

	// Token: 0x06008C11 RID: 35857 RVA: 0x001D5B01 File Offset: 0x001D3D01
	public override void Move(Vector2 direction)
	{
		this.Bool_2 = false;
		base.Direction = direction;
	}

	// Token: 0x06008C12 RID: 35858 RVA: 0x0049ED2C File Offset: 0x0049CF2C
	public override void EnableSprint(bool enabled, bool isToggle = false)
	{
		if (!this.MovementContext.CanSprint)
		{
			return;
		}
		if (this.MovementContext.MovementDirection.y > 0.1f)
		{
			this.MovementContext.EnableSprint(enabled);
			if (!this.MovementContext.IsSprintEnabled || !this.MovementContext.SetPoseLevel(1f, false))
			{
				this.MovementContext.EnableSprint(false);
				this.MovementContext.ResetSpeedAfterSprint();
				return;
			}
		}
		else if (!isToggle)
		{
			this.Bool_1 = enabled;
		}
	}

	// Token: 0x06008C13 RID: 35859 RVA: 0x0049EDAC File Offset: 0x0049CFAC
	public override void Jump()
	{
		if (this.MovementContext.PoseLevel > 0.6f && this.MovementContext.IsGrounded)
		{
			this.MovementContext.TryJump();
			return;
		}
		this.ChangePose(1f - this.MovementContext.PoseLevel);
	}

	// Token: 0x06008C14 RID: 35860 RVA: 0x001D5B11 File Offset: 0x001D3D11
	public override void Vaulting()
	{
		this.MovementContext.TryVaulting();
	}

	// Token: 0x06008C15 RID: 35861 RVA: 0x001D5B1F File Offset: 0x001D3D1F
	public override void ChangePose(float poseDelta)
	{
		this.MovementContext.SetPoseLevel(this.MovementContext.PoseLevel + poseDelta, false);
		if (this.MovementContext.PoseLevel < 0.9f)
		{
			this.MovementContext.EnableSprint(false);
		}
	}

	// Token: 0x06008C16 RID: 35862 RVA: 0x0049EDFC File Offset: 0x0049CFFC
	public void method_3(EMovementDirection direction, float deltaTime)
	{
		if (this.Float_14 > 0f)
		{
			this.Float_14 -= deltaTime;
			if (this.Float_14 > 0f)
			{
				return;
			}
		}
		EMovementDirection emovementDirection = EMovementDirection.None;
		switch (this.EmovementDirection_0)
		{
		case EMovementDirection.Right:
			if (direction == EMovementDirection.Back)
			{
				goto IL_84;
			}
			if (direction != EMovementDirection.Front)
			{
				goto IL_90;
			}
			break;
		case EMovementDirection.FrontRight:
		case EMovementDirection.FrontLeft:
		case EMovementDirection.BackLeft:
			goto IL_90;
		case EMovementDirection.Front:
			if (direction == EMovementDirection.Left)
			{
				goto IL_7C;
			}
			if (direction != EMovementDirection.Right)
			{
				goto IL_90;
			}
			break;
		case EMovementDirection.Left:
			if (direction == EMovementDirection.Back)
			{
				goto IL_8E;
			}
			if (direction != EMovementDirection.Front)
			{
				goto IL_90;
			}
			goto IL_7C;
		case EMovementDirection.Back:
			if (direction == EMovementDirection.Right)
			{
				goto IL_84;
			}
			if (direction != EMovementDirection.Left)
			{
				goto IL_90;
			}
			goto IL_8E;
		default:
			goto IL_90;
		}
		emovementDirection = EMovementDirection.FrontRight;
		goto IL_90;
		IL_7C:
		emovementDirection = EMovementDirection.FrontLeft;
		goto IL_90;
		IL_84:
		emovementDirection = EMovementDirection.BackRight;
		goto IL_90;
		IL_8E:
		emovementDirection = EMovementDirection.BackLeft;
		IL_90:
		if (this.MovementContext.DiscreteDirection != direction && emovementDirection == EMovementDirection.None && (direction == EMovementDirection.BackLeft || direction == EMovementDirection.BackRight || direction == EMovementDirection.FrontLeft || direction == EMovementDirection.FrontRight))
		{
			emovementDirection = direction;
		}
		if (emovementDirection != EMovementDirection.None)
		{
			this.Float_14 = this.Float_15;
			this.method_4(emovementDirection);
			return;
		}
		if (this.MovementContext.MovementDirection.magnitude > 0.7f || direction == EMovementDirection.None || this.EmovementDirection_0 == EMovementDirection.None || (this.MovementContext.DiscreteDirection == EMovementDirection.None && !direction.IsDiagonal()))
		{
			this.Float_14 = 0f;
			this.method_4(direction);
		}
	}

	// Token: 0x06008C17 RID: 35863 RVA: 0x001D5B59 File Offset: 0x001D3D59
	public void method_4(EMovementDirection direction)
	{
		this.MovementContext.SetUpDiscreteDirection(direction);
		if (direction != EMovementDirection.None)
		{
			this.EmovementDirection_0 = direction;
		}
	}

	// Token: 0x06008C18 RID: 35864 RVA: 0x001D5B71 File Offset: 0x001D3D71
	public void method_5()
	{
		this.Vector3_0 = base.Direction;
		base.Direction = this.method_7(base.Direction);
	}

	// Token: 0x06008C19 RID: 35865 RVA: 0x001D5B96 File Offset: 0x001D3D96
	public void method_6(Vector3 inertia)
	{
		base.Direction = this.Vector3_0;
		this.MovementContext.MovementDirection = this.method_8(new Vector2(inertia.x, inertia.y));
	}

	// Token: 0x06008C1A RID: 35866 RVA: 0x0049EF20 File Offset: 0x0049D120
	public Vector2 method_7(Vector2 direction)
	{
		Vector3 vector = this.MovementContext.PlayerTransform.TransformVector(new Vector3(direction.x, 0f, direction.y));
		return new Vector2(vector.x, vector.z);
	}

	// Token: 0x06008C1B RID: 35867 RVA: 0x0049EF68 File Offset: 0x0049D168
	public Vector2 method_8(Vector2 direction)
	{
		Vector3 vector = this.MovementContext.PlayerTransform.InverseTransformVector(new Vector3(direction.x, 0f, direction.y));
		return new Vector2(vector.x, vector.z);
	}

	// Token: 0x040073B3 RID: 29619
	[NonSerialized]
	public static float Float_0 = 0.2f;

	// Token: 0x040073B4 RID: 29620
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040073B5 RID: 29621
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x040073B6 RID: 29622
	[NonSerialized]
	public Vector2 Vector2_1;

	// Token: 0x040073B7 RID: 29623
	[NonSerialized]
	public Vector2 Vector2_2;

	// Token: 0x040073B8 RID: 29624
	[NonSerialized]
	public float Float_1 = 1f;

	// Token: 0x040073B9 RID: 29625
	[NonSerialized]
	public float Float_2;

	// Token: 0x040073BA RID: 29626
	[NonSerialized]
	public float Float_3;

	// Token: 0x040073BB RID: 29627
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040073BC RID: 29628
	[NonSerialized]
	public const float Float_4 = 0.9f;

	// Token: 0x040073BD RID: 29629
	[NonSerialized]
	public float Float_5;

	// Token: 0x040073BE RID: 29630
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040073BF RID: 29631
	[NonSerialized]
	public Vector2 Vector2_3;

	// Token: 0x040073C0 RID: 29632
	[NonSerialized]
	public Vector2 Vector2_4;

	// Token: 0x040073C1 RID: 29633
	[NonSerialized]
	public Vector2 Vector2_5;

	// Token: 0x040073C2 RID: 29634
	[NonSerialized]
	public float Float_6;

	// Token: 0x040073C3 RID: 29635
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040073C4 RID: 29636
	[NonSerialized]
	public float Float_7;

	// Token: 0x040073C5 RID: 29637
	[NonSerialized]
	public float Float_8;

	// Token: 0x040073C6 RID: 29638
	[NonSerialized]
	public float Float_9 = 1f;

	// Token: 0x040073C7 RID: 29639
	[NonSerialized]
	public float Float_10 = 1f;

	// Token: 0x040073C8 RID: 29640
	[NonSerialized]
	public float Float_11;

	// Token: 0x040073C9 RID: 29641
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x040073CA RID: 29642
	[NonSerialized]
	public float Float_12;

	// Token: 0x040073CB RID: 29643
	[NonSerialized]
	public float Float_13;

	// Token: 0x040073CC RID: 29644
	[NonSerialized]
	public EMovementDirection EmovementDirection_0;

	// Token: 0x040073CD RID: 29645
	[NonSerialized]
	public float Float_14;

	// Token: 0x040073CE RID: 29646
	[NonSerialized]
	public float Float_15;

	// Token: 0x040073CF RID: 29647
	[CompilerGenerated]
	[NonSerialized]
	public float Float_16;

	// Token: 0x040073D0 RID: 29648
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040073D1 RID: 29649
	[NonSerialized]
	public float Float_17;

	// Token: 0x040073D2 RID: 29650
	[NonSerialized]
	public Vector2 Vector2_6;

	// Token: 0x040073D3 RID: 29651
	[NonSerialized]
	public Vector2 Vector2_7;
}
