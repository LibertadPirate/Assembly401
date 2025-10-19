using System;
using EFT;

// Token: 0x02000184 RID: 388
public class GClass266 : GClass177<GClass26>
{
	// Token: 0x0600097A RID: 2426 RVA: 0x0017BC73 File Offset: 0x00179E73
	public GClass266(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x0017BC7C File Offset: 0x00179E7C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.PeacefulActions.UpdateAction();
	}
}
