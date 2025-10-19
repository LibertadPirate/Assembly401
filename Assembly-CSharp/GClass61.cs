using System;
using EFT;

// Token: 0x0200031C RID: 796
public class GClass61 : GClass60
{
	// Token: 0x0600187C RID: 6268 RVA: 0x00186577 File Offset: 0x00184777
	public GClass61(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600187D RID: 6269 RVA: 0x00186581 File Offset: 0x00184781
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.BotsController.EventsController.BotHalloweenWithZombies.InfectionPercentage > 0;
	}

	// Token: 0x0600187E RID: 6270 RVA: 0x001865A0 File Offset: 0x001847A0
	public override void OnActivate()
	{
		int infectionPercentage = this.BotOwner_0.BotsController.EventsController.BotHalloweenWithZombies.InfectionPercentage;
		base.OnActivate();
	}

	// Token: 0x0600187F RID: 6271 RVA: 0x001865C3 File Offset: 0x001847C3
	public override string Name()
	{
		return "HideHW";
	}
}
