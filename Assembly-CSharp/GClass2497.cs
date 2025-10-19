using System;

// Token: 0x020014CB RID: 5323
public abstract class GClass2497 : GClass2482
{
	// Token: 0x0600AA4F RID: 43599 RVA: 0x001E9507 File Offset: 0x001E7707
	public override void ApplySingleChange(ISession session, string traderId, double? _)
	{
		session.GetTrader(traderId).RefreshAssortment(false, true).HandleExceptions();
	}

	// Token: 0x0600AA50 RID: 43600 RVA: 0x001E951C File Offset: 0x001E771C
	public GClass2497()
	{
	}
}
