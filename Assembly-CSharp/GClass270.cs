using System;
using EFT;
using UnityEngine;

// Token: 0x02000188 RID: 392
public class GClass270 : GClass177<GClass26>
{
	// Token: 0x06000982 RID: 2434 RVA: 0x0017BCCD File Offset: 0x00179ECD
	public GClass270(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000983 RID: 2435 RVA: 0x0028CA6C File Offset: 0x0028AC6C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.StopMove();
		if (this.BotOwner_0.PatrollingData.CurPatrolPoint.ActionData != null)
		{
			Vector3 lookShootTo = this.BotOwner_0.PatrollingData.CurPatrolPoint.ActionData.LookShootTo;
			this.BotOwner_0.Steering.LookToPoint(lookShootTo);
		}
		this.BotOwner_0.SetPose(0f);
	}
}
