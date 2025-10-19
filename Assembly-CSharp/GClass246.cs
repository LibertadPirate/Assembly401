using System;
using EFT;

// Token: 0x0200018A RID: 394
public class GClass246 : GClass200<GClass26>
{
	// Token: 0x06000986 RID: 2438 RVA: 0x0017BCF1 File Offset: 0x00179EF1
	public GClass246(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x0017BCFA File Offset: 0x00179EFA
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.PriorityAxeTarget.ManualUpdate();
	}
}
