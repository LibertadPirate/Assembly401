using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001145 RID: 4421
public class IdleStateClass : MovementState
{
	// Token: 0x060089D9 RID: 35289 RVA: 0x001D3F10 File Offset: 0x001D2110
	public static bool smethod_0(Vector2 direction)
	{
		return direction.x > 1E-05f || direction.y > 1E-05f || direction.x < -1E-05f || direction.y < -1E-05f;
	}

	// Token: 0x060089DA RID: 35290 RVA: 0x001D3F48 File Offset: 0x001D2148
	public IdleStateClass(MovementContext movementContext) : base(movementContext)
	{
		if (!this.MovementContext.IsAI)
		{
			this.Gclass777_0 = new GClass777();
			this.Gclass777_0.Init(movementContext);
		}
	}

	// Token: 0x060089DB RID: 35291 RVA: 0x001D3F75 File Offset: 0x001D2175
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.HoldBreath(false);
		this.Bool_1 = false;
		this.Bool_0 = false;
	}

	// Token: 0x060089DC RID: 35292 RVA: 0x001D3F98 File Offset: 0x001D2198
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.MovementContext.EnableSprint(false);
		this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
		GClass777 gclass777_ = this.Gclass777_0;
		if (gclass777_ == null)
		{
			return;
		}
		gclass777_.Enter();
	}

	// Token: 0x060089DD RID: 35293 RVA: 0x001D3FCE File Offset: 0x001D21CE
	public override void BlindFire(int b)
	{
		this.MovementContext.SetBlindFire(b);
	}

	// Token: 0x060089DE RID: 35294 RVA: 0x001D3FDC File Offset: 0x001D21DC
	public override void BlendMotion(ref Vector3 motion, float deltaTime)
	{
		motion = Vector3.Lerp(motion, this.MovementContext.LastBlendMotionDelta * deltaTime, EFTHardSettings.Instance.IdleStateMotionPreservation);
	}

	// Token: 0x060089DF RID: 35295 RVA: 0x001D400A File Offset: 0x001D220A
	public override void Pickup(bool enabled, [CanBeNull] Action action)
	{
		this.MovementContext.OverrideState(this.MovementContext.PickUpState);
		this.MovementContext.PickupAction = action;
	}

	// Token: 0x060089E0 RID: 35296 RVA: 0x00497A6C File Offset: 0x00495C6C
	public override void Plant(bool enabled, bool multitool, float plantTime, Action<bool> action)
	{
		PlantStateClass plantStateClass = this.MovementContext.PlantState as PlantStateClass;
		if (plantStateClass != null)
		{
			plantStateClass.PlantMultitool = multitool;
			plantStateClass.PlantTime = plantTime;
		}
		this.MovementContext.OverrideState(this.MovementContext.PlantState);
		this.MovementContext.PlantAction = action;
	}

	// Token: 0x060089E1 RID: 35297 RVA: 0x001D402E File Offset: 0x001D222E
	public override void Examine(bool enabled, [CanBeNull] Action action)
	{
		this.MovementContext.OverrideState(this.MovementContext.PickUpState);
		this.MovementContext.PickupAction = action;
	}

	// Token: 0x060089E2 RID: 35298 RVA: 0x00497AC0 File Offset: 0x00495CC0
	public override void Move(Vector2 direction)
	{
		if (IdleStateClass.smethod_0(direction))
		{
			direction.x = (float)Math.Sign(direction.x);
			direction.y = (float)Math.Sign(direction.y);
			this.MovementContext.MovementDirection = direction * 0.01f;
			if (this.MovementContext.CanWalk)
			{
				this.MovementContext.EnableSprint(this.Bool_0 && direction.y > 0.1f);
				if (this.MovementContext.IsSprintEnabled)
				{
					this.MovementContext.SetPoseLevel(1f, false);
					if (this.MovementContext.PoseLevel > 0.9f && this.MovementContext.SmoothedCharacterMovementSpeed >= 1f)
					{
						this.MovementContext.PlayerAnimatorEnableSprint(true, false);
					}
				}
				this.MovementContext.PlayerAnimatorEnableInert(true);
				return;
			}
		}
		else
		{
			this.MovementContext.MovementDirection = Vector2.zero;
		}
	}

	// Token: 0x060089E3 RID: 35299 RVA: 0x00497BB4 File Offset: 0x00495DB4
	public override void Jump()
	{
		if (this.MovementContext.PoseLevel > 0.6f && this.MovementContext.IsGrounded)
		{
			this.MovementContext.TryJump();
			return;
		}
		this.ChangePose(1f - this.MovementContext.PoseLevel);
	}

	// Token: 0x060089E4 RID: 35300 RVA: 0x001D4052 File Offset: 0x001D2252
	public override void Vaulting()
	{
		this.MovementContext.TryVaulting();
	}

	// Token: 0x060089E5 RID: 35301 RVA: 0x001D4060 File Offset: 0x001D2260
	public override void EnableSprint(bool enable, bool isToggle = false)
	{
		if (!isToggle)
		{
			this.Bool_0 = (enable && this.MovementContext.CanSprint);
		}
	}

	// Token: 0x060089E6 RID: 35302 RVA: 0x001D407C File Offset: 0x001D227C
	public override void EnableBreath(bool enable)
	{
		this.MovementContext.HoldBreath(enable);
	}

	// Token: 0x060089E7 RID: 35303 RVA: 0x001D408A File Offset: 0x001D228A
	public override void Kick()
	{
		this.MovementContext.PlayerAnimatorEnableKick(true);
	}

	// Token: 0x060089E8 RID: 35304 RVA: 0x00497C04 File Offset: 0x00495E04
	public override void SetStep(int step)
	{
		if (Mathf.Abs(step) > 0)
		{
			Vector3 a = new Vector3(this.MovementContext.TransformForwardVector.z, 0f, -this.MovementContext.TransformForwardVector.x);
			if (this.MovementContext.OverlapOrHasNoGround(0.3f, new Vector3?(a * Mathf.Sign((float)step)), 0.2f, 3f, 0f))
			{
				this.MovementContext.Step = 0;
				return;
			}
		}
		this.MovementContext.Step = step;
	}

	// Token: 0x060089E9 RID: 35305 RVA: 0x001D4098 File Offset: 0x001D2298
	public void method_0(float deltaTime)
	{
		GClass777 gclass777_ = this.Gclass777_0;
		if (gclass777_ == null)
		{
			return;
		}
		gclass777_.ProcessAnimatorStep(deltaTime, this.Type);
	}

	// Token: 0x040072A2 RID: 29346
	[NonSerialized]
	public const float Float_0 = 1E-05f;

	// Token: 0x040072A3 RID: 29347
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040072A4 RID: 29348
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040072A5 RID: 29349
	[NonSerialized]
	public int Int_0;

	// Token: 0x040072A6 RID: 29350
	[NonSerialized]
	public GClass777 Gclass777_0;
}
