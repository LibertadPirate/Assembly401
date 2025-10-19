using System;

// Token: 0x020014C9 RID: 5321
public class GClass2500 : GClass2497
{
	// Token: 0x0600AA4B RID: 43595 RVA: 0x001E94D3 File Offset: 0x001E76D3
	public override void ApplySingleChange(ISession session, string traderId, double? salesSum)
	{
		session.GetTrader(traderId).Info.SetSalesSum((long)salesSum.Value);
		base.ApplySingleChange(session, traderId, salesSum);
	}
}
