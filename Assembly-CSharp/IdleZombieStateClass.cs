using System;
using EFT;
using UnityEngine;

// Token: 0x0200166F RID: 5743
public class IdleZombieStateClass : MovementState
{
	// Token: 0x0600B62B RID: 46635 RVA: 0x001F004D File Offset: 0x001EE24D
	public IdleZombieStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x0600B62C RID: 46636 RVA: 0x001F0056 File Offset: 0x001EE256
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		if (!isFromSameState)
		{
			this.MovementContext.PlayerAnimator.SetLayerWeight(2, 1f);
		}
	}

	// Token: 0x0600B62D RID: 46637 RVA: 0x001F0078 File Offset: 0x001EE278
	public override void Exit(bool toSameState)
	{
		if (!toSameState)
		{
			this.MovementContext.PlayerAnimator.SetLayerWeight(2, 0f);
		}
	}

	// Token: 0x0600B62E RID: 46638 RVA: 0x0052116C File Offset: 0x0051F36C
	public override void Move(Vector2 direction)
	{
		if (direction.y > 0f || !this.MovementContext.InteractionInfo.WorldInteractiveObject)
		{
			direction.x = 0f;
			direction.y = (float)Math.Sign(direction.y);
			this.MovementContext.MovementDirection = direction * 0.01f;
			if (this.MovementContext.CanWalk)
			{
				this.MovementContext.PlayerAnimatorEnableInert(true);
			}
		}
	}

	// Token: 0x0600B62F RID: 46639 RVA: 0x005211EC File Offset: 0x0051F3EC
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		if (!ignoreClamp)
		{
			deltaRotation = base.ClampRotation(deltaRotation);
		}
		Vector2 vector = this.MovementContext.Rotation + deltaRotation;
		float num = Mathf.DeltaAngle(360f + this.MovementContext.TransformRotation.eulerAngles.y, 360f + vector.x);
		this.MovementContext.CachedRotation += deltaRotation;
		this.MovementContext.Rotation += deltaRotation;
		if (Mathf.Abs(num) > 15f)
		{
			this.MovementContext.SetTurnDeltaAngle(num);
			if (this.MovementContext.PlayerAnimator.GetTurning())
			{
				return;
			}
			this.MovementContext.PlayerAnimator.SetTurning(true);
		}
	}

	// Token: 0x0600B630 RID: 46640 RVA: 0x001F0093 File Offset: 0x001EE293
	public override void BlendMotion(ref Vector3 motion, float deltaTime)
	{
		motion = Vector3.Lerp(motion, this.MovementContext.LastBlendMotionDelta * deltaTime, EFTHardSettings.Instance.IdleStateMotionPreservation);
	}

	// Token: 0x0600B631 RID: 46641 RVA: 0x001F00C1 File Offset: 0x001EE2C1
	public override void ChangeSpeed(float speedDelta)
	{
	}

	// Token: 0x04009272 RID: 37490
	[NonSerialized]
	public const float Float_0 = 15f;
}
