using System;
using EFT;

// Token: 0x02000167 RID: 359
public class GClass218 : GClass200<GClass26>
{
	// Token: 0x0600090A RID: 2314 RVA: 0x0017B6F2 File Offset: 0x001798F2
	public GClass218(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x0017B6FB File Offset: 0x001798FB
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.PatrollingData.MoveByReservWay.Update();
	}
}
