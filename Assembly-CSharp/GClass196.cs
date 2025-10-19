using System;
using EFT;

// Token: 0x0200014C RID: 332
public class GClass196 : GClass177<GClass26>
{
	// Token: 0x060008A3 RID: 2211 RVA: 0x0017B1D2 File Offset: 0x001793D2
	public GClass196(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x0017B1DB File Offset: 0x001793DB
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.HealAnotherTarget.ManualUpdate();
	}
}
