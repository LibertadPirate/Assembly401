using System;
using EFT;

// Token: 0x020014BE RID: 5310
public class GClass2488 : GClass2482
{
	// Token: 0x0600AA2F RID: 43567 RVA: 0x004FDBB8 File Offset: 0x004FBDB8
	public override void ApplySingleChange(ISession session, string skillName, double? skillPointsDelta)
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
		skill.SetCurrent(skill.Current + (float)skillPointsDelta.Value, false);
	}
}
