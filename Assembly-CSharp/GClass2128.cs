using System;
using EFT;
using UnityEngine;

// Token: 0x02001144 RID: 4420
public class GClass2128 : JumpStateClass
{
	// Token: 0x060089D6 RID: 35286 RVA: 0x001D3ED7 File Offset: 0x001D20D7
	public GClass2128(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x060089D7 RID: 35287 RVA: 0x001D3EE0 File Offset: 0x001D20E0
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.EjumpState_0 = JumpStateClass.EJumpState.Jump;
		this.Vector3_1 = Vector3.zero;
	}

	// Token: 0x060089D8 RID: 35288 RVA: 0x001D3EFB File Offset: 0x001D20FB
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.PlayerAnimatorEnableFallingDown(false);
	}
}
