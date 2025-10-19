using System;
using EFT;

// Token: 0x02000322 RID: 802
public class GClass101 : GClass100
{
	// Token: 0x060018B9 RID: 6329 RVA: 0x00186765 File Offset: 0x00184965
	public GClass101(BotOwner bot, int priority, Func<bool> shallUse) : base(bot, priority, shallUse)
	{
	}

	// Token: 0x060018BA RID: 6330 RVA: 0x00186770 File Offset: 0x00184970
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.Func_0();
	}

	// Token: 0x060018BB RID: 6331 RVA: 0x00186791 File Offset: 0x00184991
	public override string Name()
	{
		return "HoldOrCoverF";
	}
}
