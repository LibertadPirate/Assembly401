using System;
using EFT;
using UnityEngine;

// Token: 0x02000309 RID: 777
public class GClass143 : GClass142
{
	// Token: 0x060017CE RID: 6094 RVA: 0x00185E7F File Offset: 0x0018407F
	public GClass143(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060017CF RID: 6095 RVA: 0x00185E89 File Offset: 0x00184089
	public override string Name()
	{
		return "Follower bully";
	}

	// Token: 0x060017D0 RID: 6096 RVA: 0x002CBF4C File Offset: 0x002CA14C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		AICoreActionEndStruct aicoreActionEndStruct = base.EndHoldPosition();
		if (aicoreActionEndStruct.Value)
		{
			return aicoreActionEndStruct;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && Time.time - goalEnemy.GroupInfo.LastChangeVisionTime > 1.5f && (this.ProtectWantKill() & this.ProtectCareKill()))
		{
			return new AICoreActionEndStruct("shall kill", true);
		}
		return this.AICoreActionEndStruct_1;
	}
}
