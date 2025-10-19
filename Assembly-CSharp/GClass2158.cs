using System;

// Token: 0x0200176B RID: 5995
public class GClass2158 : GClass2146
{
	// Token: 0x0600BC8F RID: 48271 RVA: 0x001F4E25 File Offset: 0x001F3025
	public GClass2158(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC90 RID: 48272 RVA: 0x001F4E2E File Offset: 0x001F302E
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command == EPlayerState.Run || command == EPlayerState.Sprint)
		{
			model.EnableInert(true);
		}
		return model;
	}
}
