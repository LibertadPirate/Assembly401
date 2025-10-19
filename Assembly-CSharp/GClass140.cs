using System;
using EFT;
using UnityEngine;

// Token: 0x02000381 RID: 897
public class GClass140 : GClass139
{
	// Token: 0x06001D1E RID: 7454 RVA: 0x0018A3C4 File Offset: 0x001885C4
	public GClass140(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001D1F RID: 7455 RVA: 0x002E93E4 File Offset: 0x002E75E4
	public override bool ShallUseNow()
	{
		if (!base.ShallUseNow())
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || Time.time - goalEnemy.PersonalLastSeenTime > 15f;
	}
}
