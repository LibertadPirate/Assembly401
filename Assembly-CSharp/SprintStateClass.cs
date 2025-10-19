using System;
using EFT;
using UnityEngine;

// Token: 0x0200115B RID: 4443
public class SprintStateClass : RunStateClass
{
	// Token: 0x06008C78 RID: 35960 RVA: 0x001D5FED File Offset: 0x001D41ED
	public SprintStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x17001561 RID: 5473
	// (get) Token: 0x06008C79 RID: 35961 RVA: 0x001D5FF6 File Offset: 0x001D41F6
	public override float velocityThreshold
	{
		get
		{
			return 0.5f;
		}
	}

	// Token: 0x06008C7A RID: 35962 RVA: 0x001D5FFD File Offset: 0x001D41FD
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.MovementContext.SetPoseLevel(1f, false);
		this.method_9();
		this.MovementContext.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
	}

	// Token: 0x06008C7B RID: 35963 RVA: 0x001D602E File Offset: 0x001D422E
	public void method_9()
	{
		this.MovementContext.UpdateStateValues(ref this.StateSensitivity, ref this.RotationSpeedClamp);
		this.MovementContext.SetTilt(0f, false);
		this.MovementContext.UpdateSprintInertia();
		this.MovementContext.SubscribeToSprintResetAction();
	}

	// Token: 0x06008C7C RID: 35964 RVA: 0x0049FEC8 File Offset: 0x0049E0C8
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		if (!toSameState)
		{
			this.MovementContext.EnableSprint(false);
			if (!this.MovementContext.PlayerAnimatorGetIsVaulting())
			{
				this.MovementContext.PlayerAnimatorEnableSprint(false, false);
			}
			this.MovementContext.PlayerAnimatorEnableSprint(false, true);
		}
		this.MovementContext.ResetSpeedAfterSprint();
		this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(true);
		this.Bool_5 = false;
	}

	// Token: 0x06008C7D RID: 35965 RVA: 0x0049FF38 File Offset: 0x0049E138
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		if (this.Bool_0)
		{
			return;
		}
		if ((Math.Abs(base.Direction.y) < 1E-45f || this.Bool_5 || !this.MovementContext.CanWalk) && Time.frameCount > this.Int_0)
		{
			this.MovementContext.PlayerAnimatorEnableSprint(false, false);
			if (Mathf.Abs(base.Direction.x) < 1E-45f || this.Bool_5)
			{
				this.MovementContext.PlayerAnimatorEnableInert(false);
			}
		}
		else if (this.MovementContext.IsSprintEnabled)
		{
			this.MovementContext.ProcessSpeedLimits(deltaTime);
			this.MovementContext.MovementDirection = Vector2.Lerp(this.MovementContext.MovementDirection, base.Direction, deltaTime * EFTHardSettings.Instance.DIRECTION_LERP_SPEED);
			this.MovementContext.SetUpDiscreteDirection(GClass2076.ConvertToMovementDirection(base.Direction));
			base.Direction = Vector2.zero;
			this.Int_0 = Time.frameCount;
			this.MovementContext.SprintAcceleration(deltaTime);
			this.UpdateRotationAndPosition(deltaTime);
		}
		else
		{
			this.MovementContext.PlayerAnimatorEnableSprint(false, false);
		}
		if (!this.MovementContext.CanSprint)
		{
			this.MovementContext.PlayerAnimatorEnableSprint(false, false);
		}
		if (!this.MovementContext.PlayerAnimator.Animator.IsInTransition(0))
		{
			this.MovementContext.ObstacleCollisionFacade.RecalculateCollision(this.velocityThreshold);
		}
	}

	// Token: 0x06008C7E RID: 35966 RVA: 0x001D606E File Offset: 0x001D426E
	public override void Vaulting()
	{
		this.MovementContext.TryVaulting();
	}

	// Token: 0x06008C7F RID: 35967 RVA: 0x001D607C File Offset: 0x001D427C
	public override void EnableSprint(bool enabled, bool isToggle = false)
	{
		this.MovementContext.EnableSprint(enabled && this.MovementContext.CanSprint);
	}

	// Token: 0x06008C80 RID: 35968 RVA: 0x001D609A File Offset: 0x001D429A
	public override void SetTilt(float tilt)
	{
	}

	// Token: 0x06008C81 RID: 35969 RVA: 0x001D609C File Offset: 0x001D429C
	public override void ChangePose(float poseDelta)
	{
		if (poseDelta < 0f)
		{
			this.Bool_5 = true;
			this.MovementContext.PlayerAnimatorEnableInert(false);
			this.MovementContext.SetPoseLevel(0f, true);
		}
	}

	// Token: 0x06008C82 RID: 35970 RVA: 0x001D60CB File Offset: 0x001D42CB
	public override void ChangeSpeed(float speedDelta)
	{
	}

	// Token: 0x040073FA RID: 29690
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040073FB RID: 29691
	[NonSerialized]
	public int Int_0;
}
