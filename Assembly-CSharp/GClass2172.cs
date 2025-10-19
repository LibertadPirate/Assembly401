using System;

// Token: 0x020017E7 RID: 6119
public class GClass2172 : GClass2146
{
	// Token: 0x0600C1A0 RID: 49568 RVA: 0x001F8681 File Offset: 0x001F6881
	public GClass2172(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600C1A1 RID: 49569 RVA: 0x0053F7D8 File Offset: 0x0053D9D8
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
