using System;
using EFT;

// Token: 0x0200016E RID: 366
public class GClass210 : GClass208
{
	// Token: 0x06000920 RID: 2336 RVA: 0x0017B90C File Offset: 0x00179B0C
	public GClass210(BotOwner bot) : base(bot, 30f)
	{
	}

	// Token: 0x06000921 RID: 2337 RVA: 0x0017B91A File Offset: 0x00179B1A
	public override void UpdateNodeByBrain(GClass29 data)
	{
		this.BotOwner_0.Steering.LookToMovingDirection();
		base.UpdateNodeByBrain(data);
	}
}
