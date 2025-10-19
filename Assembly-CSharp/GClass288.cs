using System;
using EFT;

// Token: 0x020001A3 RID: 419
public class GClass288 : GClass177<GClass26>
{
	// Token: 0x060009D9 RID: 2521 RVA: 0x0017C09B File Offset: 0x0017A29B
	public GClass288(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x0017C0A4 File Offset: 0x0017A2A4
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.BotOwner_0.BotTurnAwayLight.IsActive)
		{
			this.BotOwner_0.BotTurnAwayLight.Update();
		}
	}
}
