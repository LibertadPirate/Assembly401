using System;
using EFT;

// Token: 0x02000169 RID: 361
public class GClass219 : GClass200<GClass30>
{
	// Token: 0x0600090D RID: 2317 RVA: 0x0017B72A File Offset: 0x0017992A
	public GClass219(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x0028AD78 File Offset: 0x00288F78
	public override void UpdateNodeByBrain(GClass30 data)
	{
		base.method_0(true);
		if (data != null && !data.Used)
		{
			data.Used = true;
			this.BotOwner_0.GoToSomePointData.SetPoint(data.Point);
		}
		this.BotOwner_0.GoToSomePointData.UpdateToGo(this.BotOwner_0.Settings.FileSettings.Move.CAN_SPRINT_GO_TO_SOME_POINT, 1f, 1f);
	}
}
