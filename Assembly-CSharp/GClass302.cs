using System;
using EFT;

// Token: 0x020001B8 RID: 440
public class GClass302 : GClass301
{
	// Token: 0x06000A1E RID: 2590 RVA: 0x0017C492 File Offset: 0x0017A692
	public GClass302(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x0017C49B File Offset: 0x0017A69B
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.BotLay.TryLay();
		base.UpdateNodeByBrain(data);
	}
}
