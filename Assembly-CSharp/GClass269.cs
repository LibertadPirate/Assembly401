using System;
using EFT;
using UnityEngine;

// Token: 0x02000187 RID: 391
public class GClass269 : GClass177<GClass26>
{
	// Token: 0x06000980 RID: 2432 RVA: 0x0017BCC4 File Offset: 0x00179EC4
	public GClass269(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x0028CA28 File Offset: 0x0028AC28
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.StopMove();
		Vector3 lookShootTo = this.BotOwner_0.PatrollingData.CurPatrolPoint.ActionData.LookShootTo;
		this.BotOwner_0.Steering.LookToPoint(lookShootTo);
	}
}
