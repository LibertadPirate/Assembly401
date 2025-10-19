using System;
using EFT;

// Token: 0x0200035C RID: 860
public class GClass47 : GClass46
{
	// Token: 0x06001BC3 RID: 7107 RVA: 0x00189418 File Offset: 0x00187618
	public GClass47(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001BC4 RID: 7108 RVA: 0x00189422 File Offset: 0x00187622
	public override bool ShallUseNow()
	{
		return base.ShallUseNow() && this.BotOwner_0.Memory.LastEnemy != null;
	}
}
