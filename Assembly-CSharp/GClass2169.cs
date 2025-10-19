using System;

// Token: 0x020017E4 RID: 6116
public class GClass2169 : GClass2146
{
	// Token: 0x0600C197 RID: 49559 RVA: 0x001F860E File Offset: 0x001F680E
	public GClass2169(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600C198 RID: 49560 RVA: 0x0053F698 File Offset: 0x0053D898
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		switch (command)
		{
		case EPlayerState.IdleZombieState:
			this.Ginterface319_0.PlayerAnimator.EnableInert(false);
			break;
		case EPlayerState.TurnZombieState:
			this.Ginterface319_0.PlayerAnimator.EnableInert(false);
			this.Ginterface319_0.PlayerAnimator.SetTurning(true);
			break;
		case EPlayerState.StartMoveZombieState:
			this.Ginterface319_0.PlayerAnimator.EnableInert(true);
			break;
		}
		return model;
	}
}
