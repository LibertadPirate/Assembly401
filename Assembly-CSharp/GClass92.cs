using System;
using EFT;

// Token: 0x02000332 RID: 818
public class GClass92 : GClass91
{
	// Token: 0x0600197C RID: 6524 RVA: 0x001870B6 File Offset: 0x001852B6
	public GClass92(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass453_0 = new GClass453<GClass441>(bot);
		this.Gclass453_0.FindBoss(null);
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x001870D8 File Offset: 0x001852D8
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.Gclass453_0.HaveLogic())
		{
			data.PlaceInfo = this.Gclass453_0.BossLogic.AreaId;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x040011CD RID: 4557
	[NonSerialized]
	public GClass453<GClass441> Gclass453_0;
}
