using System;
using EFT;

// Token: 0x0200014A RID: 330
public class GClass194 : GClass177<GClass26>
{
	// Token: 0x0600089F RID: 2207 RVA: 0x0017B196 File Offset: 0x00179396
	public GClass194(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x0017B19F File Offset: 0x0017939F
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.GrenadeSuicide.UpdateByNode();
	}
}
