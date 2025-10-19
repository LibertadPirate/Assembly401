using System;
using EFT;

// Token: 0x020014C0 RID: 5312
public class GClass2490 : GClass2482
{
	// Token: 0x0600AA33 RID: 43571 RVA: 0x004FDC00 File Offset: 0x004FBE00
	public override void ApplySingleChange(ISession session, string masteringGroup, double? masteringPointsDelta)
	{
		if (session.Profile == null)
		{
			return;
		}
		SkillManager skills = session.Profile.Skills;
		MasterSkillClass masteringGroup2 = skills.GetMasteringGroup(masteringGroup);
		float? num = (masteringGroup2 != null) ? new float?(masteringGroup2.Current) : null;
		double num2 = ((num != null) ? ((double)num.GetValueOrDefault()) : 0.0) + masteringPointsDelta.Value;
		skills.ChangeMasteringLevel(masteringGroup, (float)num2, false);
	}
}
