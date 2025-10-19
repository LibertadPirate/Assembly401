using System;

// Token: 0x020014C7 RID: 5319
public class GClass2498 : GClass2497
{
	// Token: 0x0600AA47 RID: 43591 RVA: 0x001E949E File Offset: 0x001E769E
	public override void ApplySingleChange(ISession session, string traderId, double? standing)
	{
		session.GetTrader(traderId).Info.SetStanding((double)((float)standing.Value));
		base.ApplySingleChange(session, traderId, standing);
	}
}
