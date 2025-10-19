using System;
using EFT;

// Token: 0x0200017C RID: 380
public class GClass261 : GClass177<GClass26>
{
	// Token: 0x06000968 RID: 2408 RVA: 0x0017BB74 File Offset: 0x00179D74
	public GClass261(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000969 RID: 2409 RVA: 0x0017BB7D File Offset: 0x00179D7D
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.EatDrinkData.ManualUpdate();
	}
}
