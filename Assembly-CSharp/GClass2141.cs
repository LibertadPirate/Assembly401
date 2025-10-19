using System;
using EFT;
using UnityEngine;

// Token: 0x02001672 RID: 5746
public class GClass2141 : IdleZombieStateClass
{
	// Token: 0x0600B63C RID: 46652 RVA: 0x001F012D File Offset: 0x001EE32D
	public GClass2141(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x0600B63D RID: 46653 RVA: 0x00521444 File Offset: 0x0051F644
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		deltaRotation.x = 0f;
		if (!ignoreClamp)
		{
			deltaRotation = base.ClampRotation(deltaRotation);
		}
		this.MovementContext.CachedRotation += deltaRotation;
		this.MovementContext.Rotation += deltaRotation;
	}

	// Token: 0x0600B63E RID: 46654 RVA: 0x005214A4 File Offset: 0x0051F6A4
	public override void ProcessRotation(float deltaTime)
	{
		this.MovementContext.ApplyRotation(this.MovementContext.TransformRotation * this.MovementContext.AnimatorDeltaRotation);
		this.MovementContext.Rotation = new Vector2(this.MovementContext.TransformRotation.eulerAngles.y, this.MovementContext.Pitch);
		this.MovementContext.UpdateDeltaAngle();
	}

	// Token: 0x0600B63F RID: 46655 RVA: 0x001F0136 File Offset: 0x001EE336
	public override void Enter(bool isFromSameState)
	{
	}

	// Token: 0x0600B640 RID: 46656 RVA: 0x001F0138 File Offset: 0x001EE338
	public override void Exit(bool toSameState)
	{
		this.MovementContext.PlayerAnimator.SetTurning(false);
	}
}
