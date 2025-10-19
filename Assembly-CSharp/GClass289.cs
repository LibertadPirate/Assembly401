using System;
using EFT;

// Token: 0x020001A4 RID: 420
public class GClass289 : GClass177<GClass26>
{
	// Token: 0x17000275 RID: 629
	// (get) Token: 0x060009DB RID: 2523 RVA: 0x0017C0C8 File Offset: 0x0017A2C8
	public WarnPlayerRequest WarnPlayerRequest_0
	{
		get
		{
			return this.BotOwner_0.WarnData.WarnPlayerRequest;
		}
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x0017C0DA File Offset: 0x0017A2DA
	public GClass289(BotOwner bot) : base(bot)
	{
		this.Gclass251_0 = new GClass251(bot);
		this.Gclass189_0 = new GClass189(bot);
		this.Gclass290_0 = new GClass290(bot);
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x0028EC68 File Offset: 0x0028CE68
	public override void UpdateNodeByBrain(GClass26 data)
	{
		WarnPlayerRequest warnPlayerRequest_ = this.WarnPlayerRequest_0;
		if (warnPlayerRequest_ == null)
		{
			return;
		}
		switch (warnPlayerRequest_.StateWarnPlayer)
		{
		case StateWarnPlayer.goTo:
			if (warnPlayerRequest_.ShouldWarnFromCurrentPosition())
			{
				warnPlayerRequest_.SetWarnStarted();
				warnPlayerRequest_.StateWarnPlayer = StateWarnPlayer.stay;
				return;
			}
			this.Gclass251_0.UpdateNodeByBrain(data);
			return;
		case StateWarnPlayer.say1:
			warnPlayerRequest_.SetWarnStarted();
			this.Gclass290_0.UpdateNodeByBrain(data);
			warnPlayerRequest_.UpdateSay(true);
			return;
		case StateWarnPlayer.wait:
			break;
		case StateWarnPlayer.shoot:
			warnPlayerRequest_.SetWarnStarted();
			this.Gclass189_0.UpdateNodeByBrain(data as GClass27);
			warnPlayerRequest_.UpdateSay(true);
			return;
		case StateWarnPlayer.stay:
			if (this.WarnPlayerRequest_0.ShallEndStay())
			{
				this.WarnPlayerRequest_0.NextState();
			}
			if (this.Gclass189_0.IsReady)
			{
				warnPlayerRequest_.UpdateSay(false);
			}
			warnPlayerRequest_.UpdateSay(true);
			break;
		default:
			return;
		}
	}

	// Token: 0x04000836 RID: 2102
	[NonSerialized]
	public GClass251 Gclass251_0;

	// Token: 0x04000837 RID: 2103
	[NonSerialized]
	public GClass189 Gclass189_0;

	// Token: 0x04000838 RID: 2104
	[NonSerialized]
	public GClass290 Gclass290_0;
}
