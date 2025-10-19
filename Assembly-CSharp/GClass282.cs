using System;
using EFT;

// Token: 0x0200019D RID: 413
public class GClass282 : GClass177<GClass26>
{
	// Token: 0x060009C1 RID: 2497 RVA: 0x0017BF29 File Offset: 0x0017A129
	public GClass282(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x0017BF32 File Offset: 0x0017A132
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.StandBy.UpdateNode();
	}
}
