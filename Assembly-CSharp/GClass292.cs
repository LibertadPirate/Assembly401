using System;
using EFT;

// Token: 0x020001AA RID: 426
public class GClass292 : GClass177<GClass26>
{
	// Token: 0x060009F7 RID: 2551 RVA: 0x0017C2E6 File Offset: 0x0017A4E6
	public GClass292(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x0017C2EF File Offset: 0x0017A4EF
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.ItemTaker.ManualUpdate();
	}
}
