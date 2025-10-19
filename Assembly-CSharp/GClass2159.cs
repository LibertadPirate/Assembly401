using System;

// Token: 0x0200176C RID: 5996
public class GClass2159 : GClass2146
{
	// Token: 0x0600BC91 RID: 48273 RVA: 0x001F4E41 File Offset: 0x001F3041
	public GClass2159(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC92 RID: 48274 RVA: 0x001F4E4A File Offset: 0x001F304A
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		model.EnableJump(false);
		model.EnableLanding(true);
		if (command != EPlayerState.JumpLanding && command != EPlayerState.Jump)
		{
			model.EnableInert(command == EPlayerState.Run);
			model.EnableSprint(command == EPlayerState.Sprint);
		}
		return model;
	}
}
