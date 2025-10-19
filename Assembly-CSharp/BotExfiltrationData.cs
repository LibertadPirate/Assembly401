using System;
using Comfort.Common;
using EFT;

// Token: 0x0200028A RID: 650
public class BotExfiltrationData : GClass429
{
	// Token: 0x17000410 RID: 1040
	// (get) Token: 0x06001172 RID: 4466 RVA: 0x0018148F File Offset: 0x0017F68F
	public float LeaveTime
	{
		get
		{
			return this.LeaveTime_1;
		}
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x002AE5FC File Offset: 0x002AC7FC
	public BotExfiltrationData(BotOwner owner) : base(owner)
	{
		float a = this.MIN_SEC_TO_EXFILTRATION;
		float b = this.MAX_SEC_TO_EXFILTRATION;
		if (this.BotOwner_0.BotsController.BotLocationModifier != null && (this.BotOwner_0.BotsController.BotLocationModifier.MinExfiltrationTime > 0f || this.BotOwner_0.BotsController.BotLocationModifier.MaxExfiltrationTime > 0f))
		{
			a = this.BotOwner_0.BotsController.BotLocationModifier.MinExfiltrationTime;
			b = this.BotOwner_0.BotsController.BotLocationModifier.MaxExfiltrationTime;
		}
		this.TimeToExfiltration = GClass856.Random(a, b);
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x00181497 File Offset: 0x0017F697
	public bool BotInExfiltrationArea()
	{
		return this.LeaveTime_1 > 0f && this.LeaveTime_1 < float.MaxValue;
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x001814B5 File Offset: 0x0017F6B5
	public void SetLeaveTime(float time)
	{
		this.LeaveTime_1 = time;
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x001814BE File Offset: 0x0017F6BE
	public void ResetLeaveTime()
	{
		this.LeaveTime_1 = float.MaxValue;
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x002AE6C4 File Offset: 0x002AC8C4
	public bool WannaLeave()
	{
		AbstractGame instance = Singleton<AbstractGame>.Instance;
		return !(instance == null) && instance.GameTimer.PastTimeSeconds() > this.TimeToExfiltration;
	}

	// Token: 0x04000DDA RID: 3546
	[NonSerialized]
	public float MIN_SEC_TO_EXFILTRATION = 1200f;

	// Token: 0x04000DDB RID: 3547
	[NonSerialized]
	public float MAX_SEC_TO_EXFILTRATION = 1200f;

	// Token: 0x04000DDC RID: 3548
	[NonSerialized]
	public float TimeToExfiltration;

	// Token: 0x04000DDD RID: 3549
	[NonSerialized]
	public float LeaveTime_1 = float.MaxValue;
}
