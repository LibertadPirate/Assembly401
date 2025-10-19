using System;

// Token: 0x020017E6 RID: 6118
public class GClass2171 : GClass2146
{
	// Token: 0x0600C19E RID: 49566 RVA: 0x001F8678 File Offset: 0x001F6878
	public GClass2171(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600C19F RID: 49567 RVA: 0x0053F784 File Offset: 0x0053D984
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		switch (command)
		{
		case EPlayerState.IdleZombieState:
		case EPlayerState.EndMoveZombieState:
			this.Ginterface319_0.PlayerAnimator.EnableInert(false);
			break;
		case EPlayerState.MoveZombieState:
		case EPlayerState.StartMoveZombieState:
			this.Ginterface319_0.PlayerAnimator.EnableInert(true);
			break;
		}
		return model;
	}
}
