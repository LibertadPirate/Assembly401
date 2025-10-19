using System;
using EFT;
using UnityEngine;

// Token: 0x0200018B RID: 395
public class GClass247 : GClass200<GClass26>
{
	// Token: 0x06000988 RID: 2440 RVA: 0x0028CAE0 File Offset: 0x0028ACE0
	public GClass247(BotOwner bot) : base(bot)
	{
		this.Gclass264_0 = new GClass264(bot);
		this.Gclass265_0 = new GClass265(bot);
		this.Gclass270_0 = new GClass270(bot);
		this.Gclass218_0 = new GClass218(bot);
		this.Gclass184_0 = new GClass184(bot);
	}

	// Token: 0x06000989 RID: 2441 RVA: 0x0028CB38 File Offset: 0x0028AD38
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		if (this.BotOwner_0.PatrollingData.CurPatrolPoint == null)
		{
			this.BotOwner_0.PatrollingData.FindNextPoint(true, false, null);
			return;
		}
		float num;
		if (this.BotOwner_0.PatrollingData.Status == PatrolStatus.go && GClass510.IsCome(this.BotOwner_0, new Vector3?(this.BotOwner_0.PatrollingData.CurPatrolPoint.Position), false, out num))
		{
			this.BotOwner_0.PatrollingData.ComeToPoint();
		}
		this.BotOwner_0.PatrollingData.ReserveGoNextPoint();
		if (this.BotOwner_0.PatrollingData.Status == PatrolStatus.stay)
		{
			if (this.BotOwner_0.PatrollingData.CurPatrolPoint.ActionData == null)
			{
				this.Gclass270_0.UpdateNodeByBrain(data);
				return;
			}
			switch (this.BotOwner_0.PatrollingData.CurPatrolPoint.ActionData.ManualUpdate(this.BotOwner_0))
			{
			case ReserveWayResult.stay:
				this.Gclass270_0.UpdateNodeByBrain(data);
				return;
			case ReserveWayResult.move:
				this.Gclass218_0.UpdateNodeByBrain(data);
				return;
			case ReserveWayResult.shoot:
				this.Gclass184_0.UpdateNodeByBrain(data as GClass27);
				return;
			case ReserveWayResult.looting:
				this.Gclass265_0.UpdateNodeByBrain(data);
				return;
			case ReserveWayResult.drop:
				this.Gclass264_0.UpdateNodeByBrain(data);
				return;
			}
		}
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.PatrollingData.ManualUpdate(this.CanLookAround);
		this.BotOwner_0.PatrollingData.MoveUpdate();
	}

	// Token: 0x04000800 RID: 2048
	public bool CanLookAround = true;

	// Token: 0x04000801 RID: 2049
	[NonSerialized]
	public GClass270 Gclass270_0;

	// Token: 0x04000802 RID: 2050
	[NonSerialized]
	public GClass218 Gclass218_0;

	// Token: 0x04000803 RID: 2051
	[NonSerialized]
	public GClass184 Gclass184_0;

	// Token: 0x04000804 RID: 2052
	[NonSerialized]
	public GClass265 Gclass265_0;

	// Token: 0x04000805 RID: 2053
	[NonSerialized]
	public GClass264 Gclass264_0;
}
