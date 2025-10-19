using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000633 RID: 1587
public class Prone2StandStateClass : IdleStateClass
{
	// Token: 0x06003588 RID: 13704 RVA: 0x0019A7DD File Offset: 0x001989DD
	public Prone2StandStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06003589 RID: 13705 RVA: 0x00343428 File Offset: 0x00341628
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		float normalizedTime = this.NormalizedTime;
		if (normalizedTime > this.Float_1)
		{
			float normalTime = (normalizedTime - this.Float_1) / (1f - this.Float_1);
			this.MovementContext.RestoreDefaultAlignment(normalTime);
			this.MovementContext.GrounderSetActive(true);
		}
		base.ManualAnimatorMoveUpdate(deltaTime);
	}

	// Token: 0x0600358A RID: 13706 RVA: 0x0019A7F1 File Offset: 0x001989F1
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.MovementContext.AdjustCharacterController(false);
		this.MovementContext.PlayerAnimatorTransitionSpeed = this.MovementContext.TransitionSpeed;
		this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
	}

	// Token: 0x0600358B RID: 13707 RVA: 0x0019A82D File Offset: 0x00198A2D
	public override void Pickup(bool enabled, [CanBeNull] Action action)
	{
	}

	// Token: 0x0600358C RID: 13708 RVA: 0x0019A82F File Offset: 0x00198A2F
	public override void Jump()
	{
	}

	// Token: 0x0600358D RID: 13709 RVA: 0x0034347C File Offset: 0x0034167C
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.RestoreDefaultAlignment(1f);
		this.MovementContext.GrounderSetActive(true);
		this.MovementContext.SetRotationLimit(Player.PlayerMovementConstantsClass.FULL_YAW_RANGE, Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE);
		this.MovementContext.TrunkRotationLimit = EFTHardSettings.Instance.HANDS_TO_BODY_MAX_ANGLE;
		this.MovementContext.SetPOMCollider(PlayerOverlapManager.EExtrusionCollider.Default);
	}

	// Token: 0x04002981 RID: 10625
	[NonSerialized]
	public float Float_1 = 0.3f;
}
