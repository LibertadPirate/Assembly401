using System;
using EFT;
using UnityEngine;

// Token: 0x0200013E RID: 318
public class GClass184 : GClass178
{
	// Token: 0x06000876 RID: 2166 RVA: 0x0017AF0F File Offset: 0x0017910F
	public GClass184(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x0017AF18 File Offset: 0x00179118
	public override Vector3? GetTarget()
	{
		return new Vector3?(this.BotOwner_0.PatrollingData.CurPatrolPoint.TargetPoint.ActionData.LookShootTo);
	}
}
