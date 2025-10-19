using System;
using EFT;

// Token: 0x020014BD RID: 5309
public class GClass2487 : GClass2482
{
	// Token: 0x0600AA2D RID: 43565 RVA: 0x004FDB70 File Offset: 0x004FBD70
	public override void ApplySingleChange(ISession session, string skillName, double? skillPoints)
	{
		if (session.Profile == null)
		{
			return;
		}
		ESkillId skillId;
		if (!Enum.TryParse<ESkillId>(skillName, out skillId))
		{
			return;
		}
		SkillClass skill = session.Profile.Skills.GetSkill(skillId);
		if (skill == null)
		{
			return;
		}
		skill.SetCurrent((float)skillPoints.Value, false);
	}
}
