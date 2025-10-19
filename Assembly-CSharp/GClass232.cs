using System;
using EFT;

// Token: 0x02000193 RID: 403
public class GClass232 : GClass228
{
	// Token: 0x06000998 RID: 2456 RVA: 0x0017BDD8 File Offset: 0x00179FD8
	public GClass232(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x0017BDE1 File Offset: 0x00179FE1
	public override void UpdateNodeByBrain(GClass31 data)
	{
		base.method_0(true);
		this.BotOwner_0.BewareGrenade.UpdateByNode();
	}
}
