using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000312 RID: 786
public class GClass64 : GClass62
{
	// Token: 0x06001837 RID: 6199 RVA: 0x001862D0 File Offset: 0x001844D0
	public GClass64([NotNull] BotOwner owner, int priority) : base(owner, priority)
	{
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x001862DA File Offset: 0x001844DA
	public void SetBoss(GClass435 gluhar)
	{
		this.Gclass435_0 = gluhar;
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x001862E3 File Offset: 0x001844E3
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.Gclass435_0 != null && this.Gclass435_0.AssaultFollowersShallAttack && this.BotOwner_0.BotFollower.HaveBoss;
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x0018631E File Offset: 0x0018451E
	public override string Name()
	{
		return "GluharKilla";
	}

	// Token: 0x04001151 RID: 4433
	[NonSerialized]
	public GClass435 Gclass435_0;
}
