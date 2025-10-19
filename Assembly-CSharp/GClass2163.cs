using System;

// Token: 0x02001770 RID: 6000
public class GClass2163 : GClass2146
{
	// Token: 0x0600BC9C RID: 48284 RVA: 0x001F4F19 File Offset: 0x001F3119
	public GClass2163(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC9D RID: 48285 RVA: 0x001F4F22 File Offset: 0x001F3122
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command == EPlayerState.Jump)
		{
			model.EnableJump(true);
		}
		if (command == EPlayerState.Run)
		{
			model.EnableInert(true);
		}
		return model;
	}
}
