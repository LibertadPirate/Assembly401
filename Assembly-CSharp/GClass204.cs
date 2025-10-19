using System;
using EFT;

// Token: 0x02000147 RID: 327
public class GClass204 : GClass200<GClass26>
{
	// Token: 0x06000894 RID: 2196 RVA: 0x0017B122 File Offset: 0x00179322
	public GClass204(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000895 RID: 2197 RVA: 0x0017B12B File Offset: 0x0017932B
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.PlayerFollowData.UpdateFromNode();
	}
}
