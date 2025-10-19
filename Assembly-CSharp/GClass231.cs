using System;
using EFT;

// Token: 0x02000192 RID: 402
public class GClass231 : GClass228
{
	// Token: 0x06000996 RID: 2454 RVA: 0x0017BDB5 File Offset: 0x00179FB5
	public GClass231(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x0017BDBE File Offset: 0x00179FBE
	public override void UpdateNodeByBrain(GClass31 data)
	{
		base.method_0(true);
		this.BotOwner_0.BewareBTR.UpdateByNode();
	}
}
