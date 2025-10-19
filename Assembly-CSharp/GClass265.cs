using System;
using EFT;

// Token: 0x02000183 RID: 387
public class GClass265 : GClass177<GClass26>
{
	// Token: 0x06000978 RID: 2424 RVA: 0x0017BC58 File Offset: 0x00179E58
	public GClass265(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x0017BC61 File Offset: 0x00179E61
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.ItemTaker.ManualUpdate();
	}
}
