using System;

// Token: 0x020017E5 RID: 6117
public class GClass2170 : GClass2146
{
	// Token: 0x0600C199 RID: 49561 RVA: 0x001F8617 File Offset: 0x001F6817
	public GClass2170(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600C19A RID: 49562 RVA: 0x001F8620 File Offset: 0x001F6820
	public override void OnStateEnter(float stateInfoNormalizedTime)
	{
		base.OnStateEnter(stateInfoNormalizedTime);
		this.Ginterface319_0.PlayerAnimator.SetLayerWeight(2, 1f);
	}

	// Token: 0x0600C19B RID: 49563 RVA: 0x001F863F File Offset: 0x001F683F
	public override void OnStateExit(float stateInfoNormalizedTime)
	{
		base.OnStateExit(stateInfoNormalizedTime);
		this.Ginterface319_0.PlayerAnimator.SetLayerWeight(2, 0f);
	}

	// Token: 0x0600C19C RID: 49564 RVA: 0x0053F70C File Offset: 0x0053D90C
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command != EPlayerState.BreachDoor)
		{
			switch (command)
			{
			case EPlayerState.IdleZombieState:
				this.method_0();
				return model;
			case EPlayerState.MoveZombieState:
			case EPlayerState.StartMoveZombieState:
			case EPlayerState.DoorInteractionZombieState:
				break;
			case EPlayerState.TurnZombieState:
				this.Ginterface319_0.PlayerAnimator.SetTurning(true);
				return model;
			case EPlayerState.EndMoveZombieState:
				return model;
			default:
				return model;
			}
		}
		this.Ginterface319_0.PlayerAnimator.EnableInert(true);
		this.Ginterface319_0.PlayerAnimator.SetLayerWeight(2, 0f);
		return model;
	}

	// Token: 0x0600C19D RID: 49565 RVA: 0x001F865E File Offset: 0x001F685E
	public void method_0()
	{
		this.Ginterface319_0.EnableKick(false);
		this.Ginterface319_0.EnableKickSucceed(false);
	}
}
