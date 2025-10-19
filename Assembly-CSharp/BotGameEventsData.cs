using System;
using EFT;

// Token: 0x0200028C RID: 652
public class BotGameEventsData : GClass429
{
	// Token: 0x17000413 RID: 1043
	// (get) Token: 0x06001184 RID: 4484 RVA: 0x00181534 File Offset: 0x0017F734
	public KhorovodBotGameEvent KhorovodGameEvent { get; }

	// Token: 0x17000414 RID: 1044
	// (get) Token: 0x06001185 RID: 4485 RVA: 0x0018153C File Offset: 0x0017F73C
	public BotHalloweenWithZombiesGameEvent HalloweenGameEvent { get; }

	// Token: 0x06001186 RID: 4486 RVA: 0x00181544 File Offset: 0x0017F744
	public BotGameEventsData(BotOwner owner) : base(owner)
	{
		this.KhorovodGameEvent = new KhorovodBotGameEvent(owner);
		this.HalloweenGameEvent = new BotHalloweenWithZombiesGameEvent(owner);
	}
}
