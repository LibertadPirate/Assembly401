using System;
using EFT;
using UnityEngine;

// Token: 0x0200037F RID: 895
public class GClass85 : GClass84
{
	// Token: 0x06001D12 RID: 7442 RVA: 0x0018A344 File Offset: 0x00188544
	public GClass85(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001D13 RID: 7443 RVA: 0x002E8FE0 File Offset: 0x002E71E0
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
