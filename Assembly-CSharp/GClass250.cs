using System;
using EFT;

// Token: 0x0200018E RID: 398
public class GClass250 : GClass200<GClass26>
{
	// Token: 0x0600098E RID: 2446 RVA: 0x0017BD55 File Offset: 0x00179F55
	public GClass250(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x0028CD8C File Offset: 0x0028AF8C
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.BotLay.GetUp(true);
		if (this.BotOwner_0.PatrollingData.CurPatrolPoint == null)
		{
			this.BotOwner_0.PatrollingData.FindNextPoint(true, false, null);
			return;
		}
		this.BotOwner_0.PatrollingData.ManualUpdate(this.Bool_0);
		this.BotOwner_0.PatrollingData.MoveUpdate();
		this.Gclass395_0.Update(this.BotOwner_0);
	}

	// Token: 0x04000806 RID: 2054
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000807 RID: 2055
	[NonSerialized]
	public GClass395 Gclass395_0 = new GClass395();
}
