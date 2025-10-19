using System;
using EFT;

// Token: 0x02000316 RID: 790
public class GClass88 : GClass87
{
	// Token: 0x0600184F RID: 6223 RVA: 0x001863E7 File Offset: 0x001845E7
	public GClass88(BotOwner bot, int priority) : base(bot, priority, -1f, -1f)
	{
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x001863FB File Offset: 0x001845FB
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy || (this.BotOwner_0.CalledData != null && this.BotOwner_0.CalledData.Target != null);
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x00186433 File Offset: 0x00184633
	public override string Name()
	{
		return "GroupForce";
	}
}
