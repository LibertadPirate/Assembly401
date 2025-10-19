using System;

// Token: 0x020014BF RID: 5311
public class GClass2489 : GClass2482
{
	// Token: 0x0600AA31 RID: 43569 RVA: 0x001E93E0 File Offset: 0x001E75E0
	public override void ApplySingleChange(ISession session, string masteringGroup, double? masteringPoints)
	{
		if (session.Profile == null)
		{
			return;
		}
		session.Profile.Skills.ChangeMasteringLevel(masteringGroup, (float)masteringPoints.Value, false);
	}
}
