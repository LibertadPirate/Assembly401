using System;
using EFT;

// Token: 0x02000186 RID: 390
public class GClass268 : GClass177<GClass26>
{
	// Token: 0x0600097E RID: 2430 RVA: 0x0017BCA9 File Offset: 0x00179EA9
	public GClass268(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x0017BCB2 File Offset: 0x00179EB2
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.PeaceLook.ManualUpdate();
	}
}
