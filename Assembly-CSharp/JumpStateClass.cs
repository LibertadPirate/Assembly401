using System;
using EFT;
using UnityEngine;

// Token: 0x02001147 RID: 4423
public class JumpStateClass : MovementState
{
	// Token: 0x060089EE RID: 35310 RVA: 0x001D40CA File Offset: 0x001D22CA
	public JumpStateClass(MovementContext movementContext) : base(movementContext)
	{
		this.StickToGround = false;
	}

	// Token: 0x060089EF RID: 35311 RVA: 0x00497D88 File Offset: 0x00495F88
	public override void Enter(bool isFromSameState)
	{
		this.Vector2_0 = Vector2.zero;
		this.Vector3_2 = Vector3.zero;
		this.Float_5 = this.MovementContext.SkillManager.StrengthBuffJumpHeightInc + 1f;
		this.MovementContext.HoldBreath(false);
		this.MovementContext.OnJump();
		this.MovementContext.PlayerAnimator.SetDoClimb(false);
		this.MovementContext.PlayerAnimator.SetDoVault(false);
		this.Float_2 = 0f;
		this.Int_0 = 0;
		this.Float_7 = this.MovementContext.SmoothedCharacterMovementSpeed;
		this.Bool_0 = (this.MovementContext.PreviousState is SprintStateClass);
		this.EjumpState_0 = JumpStateClass.EJumpState.PushingFromTheGround;
		Vector3 inputMotionBeforeLimit = this.MovementContext.InputMotionBeforeLimit;
		Vector3 vector = (this.MovementContext.PreviousState is RunStateClass) ? this.MovementContext.AbsoluteMovementDirection.normalized : Vector3.zero;
		inputMotionBeforeLimit = new Vector3((Mathf.Abs(inputMotionBeforeLimit.x) > Mathf.Abs(vector.x)) ? inputMotionBeforeLimit.x : vector.x, 0f, (Mathf.Abs(inputMotionBeforeLimit.z) > Mathf.Abs(vector.z)) ? inputMotionBeforeLimit.z : vector.z);
		this.Float_1 = inputMotionBeforeLimit.magnitude;
		this.Float_0 = this.Float_1;
		this.Vector3_0 = ((this.Float_1 > 0.1f) ? inputMotionBeforeLimit.normalized : this.MovementContext.TransformForwardVector);
		this.Float_9 = this.MovementContext.TransformPosition.y;
		this.Float_10 = 0f;
		float num = (!this.MovementContext.PhysicalConditionContainsAny(EPhysicalCondition.LeftLegDamaged | EPhysicalCondition.RightLegDamaged) || this.MovementContext.PhysicalConditionIs(EPhysicalCondition.OnPainkillers)) ? Mathf.Lerp(1f, 0.66f, this.MovementContext.Overweight) : 0.66f;
		this.Vector3_1 = EFTHardSettings.Instance.LIFT_VELOCITY_BY_SPEED.Evaluate(this.Float_1) * num * Vector3.up;
		this.Float_3 = EFTHardSettings.Instance.JUMP_DELAY_BY_SPEED.Evaluate(this.Float_1);
		this.MovementContext.PlayerAnimatorEnableLanding(false);
		base.Enter(isFromSameState);
		this.MovementContext.SetTilt(0f, false);
		this.MovementContext.ObstacleCollisionFacade.Reset();
		this.MovementContext.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
	}

	// Token: 0x060089F0 RID: 35312 RVA: 0x00498000 File Offset: 0x00496200
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		if (this.MovementContext.IsInPronePose)
		{
			this.MovementContext.IsInPronePose = this.MovementContext.CanProne;
		}
		this.MovementContext.SetTilt(0f, false);
		this.MovementContext.OnJumpEnd();
		this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
	}

	// Token: 0x060089F1 RID: 35313 RVA: 0x00498064 File Offset: 0x00496264
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		this.MovementContext.PlayerAnimatorEnableInert(this.Vector2_0.magnitude > 0.1f);
		if (this.EjumpState_0 == JumpStateClass.EJumpState.PushingFromTheGround)
		{
			if (!this.MovementContext.HeadBump(this.Vector3_2.y * deltaTime) && this.Float_2 <= 2f + this.Float_3)
			{
				if (!this.MovementContext.IsGrounded && this.Float_2 > this.Float_3)
				{
					this.EjumpState_0 = JumpStateClass.EJumpState.Jump;
				}
			}
			else
			{
				this.method_0();
			}
		}
		else if (this.EjumpState_0 == JumpStateClass.EJumpState.Jump)
		{
			if (this.Float_10 > EFTHardSettings.Instance.JumpTimeDescendingForStateExit && this.MovementContext.IsGrounded)
			{
				this.MovementContext.PlayerAnimatorEnableJump(false);
				this.MovementContext.PlayerAnimatorEnableLanding(true);
				if (this.Vector2_0.sqrMagnitude > 0.1f && this.MovementContext.CanWalk)
				{
					this.MovementContext.EnableSprint(this.Bool_0 && this.Vector2_0.y > 0.1f);
					this.MovementContext.PlayerAnimatorEnableSprint(this.MovementContext.IsSprintEnabled, true);
					this.MovementContext.MovementDirection = this.Vector2_0;
					this.MovementContext.PlayerAnimatorEnableInert(true);
				}
				else
				{
					this.MovementContext.PlayerAnimatorEnableInert(false);
				}
			}
			if (this.MovementContext.HeadBump(this.Vector3_2.y * deltaTime))
			{
				this.method_0();
			}
			if (this.Bool_1)
			{
				if (Mathf.Abs(this.MovementContext.TransformPosition.y - this.Float_8) < 0.0001f)
				{
					this.Int_0++;
					base.FreefallTime = deltaTime;
					if (this.Int_0 > 3)
					{
						this.method_0();
					}
				}
				else
				{
					this.Int_0 = 0;
				}
			}
		}
		if (!this.MovementContext.IsGrounded)
		{
			base.FreefallTime += deltaTime;
			this.Float_8 = this.MovementContext.TransformPosition.y;
			this.Bool_1 = true;
		}
		else
		{
			base.FreefallTime = deltaTime;
			this.Bool_1 = false;
		}
		this.Float_2 += deltaTime;
		this.ApplyMovementAndRotation(deltaTime);
	}

	// Token: 0x060089F2 RID: 35314 RVA: 0x001D40E5 File Offset: 0x001D22E5
	public void method_0()
	{
		this.MovementContext.PlayerAnimatorEnableJump(false);
		this.MovementContext.PlayerAnimatorEnableLanding(true);
		this.EjumpState_0 = JumpStateClass.EJumpState.Bumbped;
	}

	// Token: 0x060089F3 RID: 35315 RVA: 0x004982A4 File Offset: 0x004964A4
	public virtual void ApplyMovementAndRotation(float deltaTime)
	{
		Quaternion rotation = Quaternion.Lerp(this.MovementContext.TransformRotation, Quaternion.AngleAxis(this.MovementContext.Yaw, Vector3.up), EFTHardSettings.Instance.TRANSFORM_ROTATION_LERP_SPEED * deltaTime);
		this.MovementContext.ApplyRotation(rotation);
		this.method_1(deltaTime);
		this.MovementContext.PlayerAnimatorSetAimAngle(this.MovementContext.Pitch);
	}

	// Token: 0x060089F4 RID: 35316 RVA: 0x001D4106 File Offset: 0x001D2306
	public override void EnableSprint(bool enable, bool isToggle = false)
	{
		this.Bool_0 &= (enable && this.MovementContext.CanSprint);
	}

	// Token: 0x060089F5 RID: 35317 RVA: 0x0049830C File Offset: 0x0049650C
	public void method_1(float deltaTime)
	{
		float d = this.Float_2 - this.Float_3;
		this.Vector3_2 = ((this.Float_2 < this.Float_3) ? Vector3.zero : (this.Vector3_1 * this.Float_5 + Physics.gravity * d));
		Vector3 rhs = this.Vector2_0.IsZero() ? Vector3.zero : this.MovementContext.TransformVector(new Vector3(this.Vector2_0.x, 0f, this.Vector2_0.y).normalized);
		float num = Vector3.Dot(this.Vector3_0, rhs);
		if (this.MovementContext.TransformPosition.y < this.Float_9)
		{
			this.Vector3_2.y = this.Vector3_2.y + (this.Float_9 - this.MovementContext.TransformPosition.y) / deltaTime * 0.9f;
		}
		float b;
		if (num < -0.966f)
		{
			b = this.Float_1 * EFTHardSettings.Instance.AIR_CONTROL_BACK_DIR;
		}
		else if (num > 0.966f)
		{
			b = Mathf.Max(EFTHardSettings.Instance.AIR_MIN_SPEED, this.Float_1 * EFTHardSettings.Instance.AIR_CONTROL_SAME_DIR);
		}
		else
		{
			b = this.Float_1 * EFTHardSettings.Instance.AIR_CONTROL_NONE_OR_ORT_DIR;
		}
		if (this.EjumpState_0 == JumpStateClass.EJumpState.Jump)
		{
			this.Float_0 = Mathf.Lerp(this.Float_0, b, deltaTime * EFTHardSettings.Instance.AIR_LERP);
		}
		Vector3 vector = (this.Vector3_0 * this.Float_0 + this.Vector3_2) * deltaTime;
		if (this.EjumpState_0 == JumpStateClass.EJumpState.Bumbped)
		{
			vector.y = Mathf.Min(vector.y, 0f);
		}
		float y = this.MovementContext.TransformPosition.y;
		this.Float_9 = this.MovementContext.TransformPosition.y + this.Vector3_2.y * deltaTime;
		this.LimitMotion(ref vector, deltaTime);
		this.MovementContext.ApplyMotion(vector, deltaTime);
		if (this.MovementContext.TransformPosition.y - y < 0.001f || this.Vector3_2.y < 0f)
		{
			this.Float_10 += deltaTime;
		}
	}

	// Token: 0x060089F6 RID: 35318 RVA: 0x001D4126 File Offset: 0x001D2326
	public override void Move(Vector2 direction)
	{
		this.Vector2_0 = direction;
	}

	// Token: 0x060089F7 RID: 35319 RVA: 0x001D412F File Offset: 0x001D232F
	public override void SetTilt(float tilt)
	{
	}

	// Token: 0x040072AC RID: 29356
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x040072AD RID: 29357
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040072AE RID: 29358
	[NonSerialized]
	public float Float_0;

	// Token: 0x040072AF RID: 29359
	[NonSerialized]
	public float Float_1;

	// Token: 0x040072B0 RID: 29360
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x040072B1 RID: 29361
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040072B2 RID: 29362
	[NonSerialized]
	public float Float_2;

	// Token: 0x040072B3 RID: 29363
	[NonSerialized]
	public float Float_3;

	// Token: 0x040072B4 RID: 29364
	[NonSerialized]
	public JumpStateClass.EJumpState EjumpState_0;

	// Token: 0x040072B5 RID: 29365
	[NonSerialized]
	public float Float_4;

	// Token: 0x040072B6 RID: 29366
	[NonSerialized]
	public float Float_5 = 1f;

	// Token: 0x040072B7 RID: 29367
	[NonSerialized]
	public int Int_0;

	// Token: 0x040072B8 RID: 29368
	[NonSerialized]
	public const float Float_6 = 0.1f;

	// Token: 0x040072B9 RID: 29369
	[NonSerialized]
	public const int Int_1 = 3;

	// Token: 0x040072BA RID: 29370
	[NonSerialized]
	public LayerMask LayerMask_0;

	// Token: 0x040072BB RID: 29371
	[NonSerialized]
	public float Float_7;

	// Token: 0x040072BC RID: 29372
	[NonSerialized]
	public float Float_8;

	// Token: 0x040072BD RID: 29373
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040072BE RID: 29374
	[NonSerialized]
	public float Float_9;

	// Token: 0x040072BF RID: 29375
	[NonSerialized]
	public float Float_10;

	// Token: 0x040072C0 RID: 29376
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x02002A1A RID: 10778
	public enum EJumpState
	{
		// Token: 0x0400EFA0 RID: 61344
		PushingFromTheGround,
		// Token: 0x0400EFA1 RID: 61345
		Jump,
		// Token: 0x0400EFA2 RID: 61346
		Bumbped
	}
}
