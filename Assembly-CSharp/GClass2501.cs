using System;

// Token: 0x020014CA RID: 5322
public class GClass2501 : GClass2497
{
	// Token: 0x0600AA4D RID: 43597 RVA: 0x004FDD94 File Offset: 0x004FBF94
	public override void ApplySingleChange(ISession session, string traderId, double? salesSumDelta)
	{
		TraderClass trader = session.GetTrader(traderId);
		trader.Info.SetSalesSum(trader.Info.SalesSum + (long)salesSumDelta.Value);
		base.ApplySingleChange(session, traderId, salesSumDelta);
	}
}
