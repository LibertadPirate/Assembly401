using System;

namespace EFT
{
	// Token: 0x020011D7 RID: 4567
	public class FakeSkill : SkillClass
	{
		// Token: 0x06008F63 RID: 36707 RVA: 0x001D801A File Offset: 0x001D621A
		public FakeSkill(SkillClass skill, int overrideLevel) : base(skill.SkillManager, skill.Id, skill.Class, skill.Actions, skill.Buffs)
		{
			this.OverrideLevel = overrideLevel;
		}

		// Token: 0x06008F64 RID: 36708 RVA: 0x001D8047 File Offset: 0x001D6247
		public override int GetLevelForValue(float value)
		{
			return this.OverrideLevel;
		}

		// Token: 0x0400785B RID: 30811
		[NonSerialized]
		public int OverrideLevel;
	}
}
