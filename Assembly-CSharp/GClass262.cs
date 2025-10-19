using System;
using EFT;

// Token: 0x0200017D RID: 381
public class GClass262 : GClass177<GClass26>
{
	// Token: 0x0600096A RID: 2410 RVA: 0x0017BB8F File Offset: 0x00179D8F
	public GClass262(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600096B RID: 2411 RVA: 0x0017BB98 File Offset: 0x00179D98
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.FriendlyTilt.ManualUpdate();
	}
}
