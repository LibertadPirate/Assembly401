using System;
using EFT;

// Token: 0x02000368 RID: 872
public abstract class GClass167 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001C93 RID: 7315 RVA: 0x00189D6D File Offset: 0x00187F6D
	public GClass167(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001C94 RID: 7316 RVA: 0x002E7200 File Offset: 0x002E5400
	public ZyriachyBossLogicClass method_13()
	{
		if (this.ZyriachyBossLogicClass != null)
		{
			return this.ZyriachyBossLogicClass;
		}
		if (this.BotOwner_0.Boss.IamBoss)
		{
			this.ZyriachyBossLogicClass = (this.BotOwner_0.Boss.BossLogic as ZyriachyBossLogicClass);
		}
		else
		{
			this.ZyriachyBossLogicClass = (this.BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner.Boss.BossLogic as ZyriachyBossLogicClass);
		}
		return this.ZyriachyBossLogicClass;
	}

	// Token: 0x0400139B RID: 5019
	[NonSerialized]
	public ZyriachyBossLogicClass ZyriachyBossLogicClass;
}
