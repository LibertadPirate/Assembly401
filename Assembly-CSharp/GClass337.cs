using System;
using EFT;
using UnityEngine;

// Token: 0x02000391 RID: 913
public abstract class GClass337 : BaseBrain
{
	// Token: 0x06001D7C RID: 7548 RVA: 0x0018A832 File Offset: 0x00188A32
	public GClass337(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001D7D RID: 7549 RVA: 0x002EAFC8 File Offset: 0x002E91C8
	public virtual void SubFindBoss(IBossToFollow bossToFollow)
	{
		GClass435 gclass = bossToFollow.Player().AIData.BotOwner.Boss.BossLogic as GClass435;
		if (gclass != null)
		{
			this.SetBoss(gclass);
			return;
		}
		UnityEngine.Debug.LogError("Can't find boss gluhar");
	}

	// Token: 0x06001D7E RID: 7550 RVA: 0x0018A83B File Offset: 0x00188A3B
	public virtual void SetBoss(GClass435 gluhar)
	{
		this.Gclass435_0 = gluhar;
	}

	// Token: 0x040014FC RID: 5372
	[NonSerialized]
	public GClass435 Gclass435_0;
}
