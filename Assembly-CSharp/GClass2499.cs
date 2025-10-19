using System;

// Token: 0x020014C8 RID: 5320
public class GClass2499 : GClass2497
{
	// Token: 0x0600AA49 RID: 43593 RVA: 0x004FDD54 File Offset: 0x004FBF54
	public override void ApplySingleChange(ISession session, string traderId, double? standingDelta)
	{
		TraderClass trader = session.GetTrader(traderId);
		trader.Info.SetStanding(trader.Info.Standing + (double)((float)standingDelta.Value));
		base.ApplySingleChange(session, traderId, standingDelta);
	}
}
