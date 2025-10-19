using System;

// Token: 0x02001774 RID: 6004
public class GClass2167 : GClass2146
{
	// Token: 0x0600BCA7 RID: 48295 RVA: 0x001F4FA9 File Offset: 0x001F31A9
	public GClass2167(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BCA8 RID: 48296 RVA: 0x001F4FB2 File Offset: 0x001F31B2
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command == EPlayerState.Run)
		{
			model.EnableInert(true);
		}
		return model;
	}
}
