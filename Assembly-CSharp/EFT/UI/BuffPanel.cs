using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EA1 RID: 7841
	public class BuffPanel : BuffThumb
	{
		// Token: 0x0600F1C6 RID: 61894 RVA: 0x0021A618 File Offset: 0x00218818
		public void Show(SkillClass skill, SkillManager.SkillBuffAbstractClass buff)
		{
			base.ShowGameObject();
			this.Skill = skill;
			this.Buff = buff;
			this._icon.Show(buff, skill);
			this.UI.AddDisposable<BuffIcon>(this._icon);
		}

		// Token: 0x0600F1C7 RID: 61895 RVA: 0x005D88A0 File Offset: 0x005D6AA0
		public void UpdateBuff()
		{
			bool flag = this.Buff.BuffType == SkillManager.EBuffType.Elite || (this.Skill.IsEliteLevel && this.Buff.BuffType == SkillManager.EBuffType.Switching);
			this._description.text = (flag ? "<color=#c78b2c>ELITE</color> " : "") + BuffIcon.GetBuffDescription(this.Buff);
			this._icon.UpdateBuff();
		}

		// Token: 0x0400B85D RID: 47197
		[SerializeField]
		private BuffIcon _icon;

		// Token: 0x0400B85E RID: 47198
		[SerializeField]
		private CustomTextMeshProUGUI _description;
	}
}
