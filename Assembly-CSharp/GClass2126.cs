using System;
using EFT;

// Token: 0x02000637 RID: 1591
public class GClass2126 : JumpLandingStateClass
{
	// Token: 0x0600359F RID: 13727 RVA: 0x0019A8F5 File Offset: 0x00198AF5
	public GClass2126(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x060035A0 RID: 13728 RVA: 0x0019A8FE File Offset: 0x00198AFE
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
	}

	// Token: 0x060035A1 RID: 13729 RVA: 0x0019A907 File Offset: 0x00198B07
	public override void Exit(bool toSameState)
	{
		this.MovementContext.PlayerAnimator.SetIsVaulting(false);
		base.Exit(toSameState);
	}
}
