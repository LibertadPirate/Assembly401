using System;
using EFT;

// Token: 0x0200015F RID: 351
public class GClass213 : GClass200<GClass26>
{
	// Token: 0x060008EA RID: 2282 RVA: 0x0017B4F4 File Offset: 0x001796F4
	public GClass213(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x0017B4FD File Offset: 0x001796FD
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.SearchData.UpdateByNode();
	}
}
