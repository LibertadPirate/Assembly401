using System;
using EFT;

// Token: 0x02000176 RID: 374
public class GClass235 : GClass200<GClass26>
{
	// Token: 0x06000936 RID: 2358 RVA: 0x0017B9A0 File Offset: 0x00179BA0
	public GClass235(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000937 RID: 2359 RVA: 0x0017B9A9 File Offset: 0x00179BA9
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.SearchData.UpdateByNode();
	}
}
