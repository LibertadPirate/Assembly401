using System;
using EFT;
using UnityEngine;

// Token: 0x02000180 RID: 384
public class GClass244 : GClass200<GClass26>
{
	// Token: 0x06000970 RID: 2416 RVA: 0x0017BBF1 File Offset: 0x00179DF1
	public GClass244(BotOwner bot) : base(bot)
	{
		this.Gclass25_0 = new GClass25(5f, new Action(this.method_5), false);
	}

	// Token: 0x06000971 RID: 2417 RVA: 0x0028C778 File Offset: 0x0028A978
	public void method_5()
	{
		Vector3 position = this.BotOwner_0.PatrollingData.ExfiltrationData.CachedExfiltrationPoint.GetPosition(this.BotOwner_0);
		this.BotOwner_0.GoToPoint(position, true, -1f, false, true, true, false, false);
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x0028C7C0 File Offset: 0x0028A9C0
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		PatrolExfiltrationPointsData exfiltrationData = this.BotOwner_0.PatrollingData.ExfiltrationData;
		AIExfiltrationPoint cachedExfiltrationPoint = exfiltrationData.CachedExfiltrationPoint;
		Vector3 position = this.BotOwner_0.PatrollingData.ExfiltrationData.CachedExfiltrationPoint.GetPosition(this.BotOwner_0);
		float num = this.BotOwner_0.Position.SqrDistance(position);
		if (num < 1f)
		{
			this.BotOwner_0.StopMove();
			this.BotOwner_0.Steering.LookToPoint(this.Vector3_0);
			exfiltrationData.ComeToExfiltrationPoint();
		}
		else
		{
			this.BotOwner_0.Sprint(true, true);
			this.Gclass25_0.Update();
			this.Vector3_0 = this.BotOwner_0.Position + BotOwner.STAY_HEIGHT;
		}
		if (num < 1f)
		{
			if (this.BotOwner_0.Exfiltration.LeaveTime > Time.time + 99999f)
			{
				this.BotOwner_0.Exfiltration.SetLeaveTime(Time.time + cachedExfiltrationPoint.ExfiltrationTime);
			}
			if (Time.time > this.BotOwner_0.Exfiltration.LeaveTime)
			{
				this.BotOwner_0.LeaveData.RemoveFromMap();
				return;
			}
		}
		else
		{
			this.BotOwner_0.Exfiltration.ResetLeaveTime();
		}
	}

	// Token: 0x040007FC RID: 2044
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x040007FD RID: 2045
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x040007FE RID: 2046
	[NonSerialized]
	public Vector3 Vector3_0;
}
