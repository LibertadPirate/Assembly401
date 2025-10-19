using System;
using EFT;

// Token: 0x0200031A RID: 794
public abstract class GClass95 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004B4 RID: 1204
	// (get) Token: 0x06001872 RID: 6258 RVA: 0x002CF044 File Offset: 0x002CD244
	public GClass444 GClass444_0
	{
		get
		{
			try
			{
				if (this.BotOwner_0.Boss.IamBoss)
				{
					return this.BotOwner_0.Boss.BossLogic as GClass444;
				}
				return this.BotOwner_0.BotFollower.BossToFollow.GetBossLogic() as GClass444;
			}
			catch (Exception)
			{
			}
			return null;
		}
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x00186549 File Offset: 0x00184749
	public GClass95(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001874 RID: 6260 RVA: 0x00186553 File Offset: 0x00184753
	public override void OnActivate()
	{
		base.OnActivate();
	}
}
