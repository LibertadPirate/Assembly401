using System;

// Token: 0x020017E8 RID: 6120
public class GClass2173 : GClass2146
{
	// Token: 0x0600C1A2 RID: 49570 RVA: 0x001F868A File Offset: 0x001F688A
	public GClass2173(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600C1A3 RID: 49571 RVA: 0x0053F82C File Offset: 0x0053DA2C
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command != EPlayerState.Idle)
		{
			switch (command)
			{
			case EPlayerState.MoveZombieState:
			case EPlayerState.StartMoveZombieState:
				this.Ginterface319_0.PlayerAnimator.EnableInert(true);
				return model;
			case EPlayerState.TurnZombieState:
				break;
			default:
				return model;
			}
		}
		this.Ginterface319_0.PlayerAnimator.EnableInert(false);
		return model;
	}

	// Token: 0x0600C1A4 RID: 49572 RVA: 0x001F8693 File Offset: 0x001F6893
	public override void OnStateExit(float stateInfoNormalizedTime)
	{
		base.OnStateExit(stateInfoNormalizedTime);
		this.Ginterface319_0.PlayerAnimator.SetTurning(false);
	}
}
