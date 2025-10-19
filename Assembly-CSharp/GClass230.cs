using System;
using EFT;

// Token: 0x02000191 RID: 401
public class GClass230 : GClass228
{
	// Token: 0x06000994 RID: 2452 RVA: 0x0017BD92 File Offset: 0x00179F92
	public GClass230(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x0017BD9B File Offset: 0x00179F9B
	public override void UpdateNodeByBrain(GClass31 data)
	{
		base.method_0(true);
		this.BotOwner_0.BewareArtillery.UpdateByNode();
	}
}
