using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001ECA RID: 7882
	public class SkillLevelPanel : UIElement
	{
		// Token: 0x0600F2BC RID: 62140 RVA: 0x005DCE9C File Offset: 0x005DB09C
		public void SetLevel(SkillClass skill)
		{
			if (this._eliteIcon == null)
			{
				return;
			}
			bool isEliteLevel = skill.IsEliteLevel;
			this._eliteIcon.SetActive(isEliteLevel);
			this._level.gameObject.SetActive(!isEliteLevel);
			this._level.text = skill.SummaryLevel.ToString();
		}

		// Token: 0x0400B980 RID: 47488
		[SerializeField]
		private GameObject _eliteIcon;

		// Token: 0x0400B981 RID: 47489
		[SerializeField]
		private CustomTextMeshProUGUI _level;
	}
}
