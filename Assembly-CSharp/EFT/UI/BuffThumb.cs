using System;

namespace EFT.UI
{
	// Token: 0x02001EA2 RID: 7842
	public class BuffThumb : UIElement
	{
		// Token: 0x0600F1C9 RID: 61897 RVA: 0x005D8914 File Offset: 0x005D6B14
		public void UpdateVisibility()
		{
			bool flag = (this.Buff.BuffType == SkillManager.EBuffType.Elite && !this.Skill.IsEliteLevel) || (this.Buff.BuffType == SkillManager.EBuffType.Plebian && this.Skill.IsEliteLevel) || this.Skill.SummaryLevel == 0 || this.Buff.HidenForPlayers;
			base.gameObject.SetActive(!flag);
		}

		// Token: 0x0400B85F RID: 47199
		protected SkillManager.SkillBuffAbstractClass Buff;

		// Token: 0x0400B860 RID: 47200
		protected SkillClass Skill;
	}
}
