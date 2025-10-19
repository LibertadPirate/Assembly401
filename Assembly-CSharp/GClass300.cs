using System;
using EFT;

// Token: 0x020001B7 RID: 439
public class GClass300 : GClass177<GClass26>
{
	// Token: 0x06000A1C RID: 2588 RVA: 0x0017C471 File Offset: 0x0017A671
	public GClass300(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A1D RID: 2589 RVA: 0x0017C485 File Offset: 0x0017A685
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.StopMove();
	}

	// Token: 0x0400087B RID: 2171
	public bool OffHead;

	// Token: 0x0400087C RID: 2172
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400087D RID: 2173
	[NonSerialized]
	public float Float_0 = -15f;

	// Token: 0x0400087E RID: 2174
	[NonSerialized]
	public float Float_1;
}
