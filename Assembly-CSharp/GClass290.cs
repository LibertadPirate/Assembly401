using System;
using EFT;

// Token: 0x020001A6 RID: 422
public class GClass290 : GClass177<GClass26>
{
	// Token: 0x17000277 RID: 631
	// (get) Token: 0x060009E1 RID: 2529 RVA: 0x0017C134 File Offset: 0x0017A334
	public WarnPlayerRequest WarnPlayerRequest_0
	{
		get
		{
			return this.BotOwner_0.WarnData.WarnPlayerRequest;
		}
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x0017C146 File Offset: 0x0017A346
	public GClass290(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x0017C14F File Offset: 0x0017A34F
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.WarnPlayerRequest_0.UpdateSay(false))
		{
			this.WarnPlayerRequest_0.NextState();
		}
	}
}
