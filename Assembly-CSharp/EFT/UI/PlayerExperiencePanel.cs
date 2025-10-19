using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E6C RID: 7788
	public class PlayerExperiencePanel : UIElement
	{
		// Token: 0x0600F042 RID: 61506 RVA: 0x005D2C94 File Offset: 0x005D0E94
		public void Set(int baseTotal, int targetExperience)
		{
			int obj = targetExperience - baseTotal;
			int level = InfoClass.GetLevel(targetExperience);
			int experience = InfoClass.GetExperience(level);
			int experience2 = InfoClass.GetExperience(level + 1);
			int num = targetExperience - experience;
			this._currentLevel.Set(level, ESideType.Pmc);
			this._nextLevel.Set(level + 1, ESideType.Pmc);
			this._currentExperience.text = string.Format("<color=#949286>{0}</color> " + targetExperience.ToThousandsString(), "current:".Localized(null));
			this._remainingExperience.text = string.Format("<color=#949286>{0}</color> " + (experience2 - targetExperience).ToThousandsString(), "remaining:".Localized(null));
			this._newExperience.text = "+" + obj.ToThousandsString();
			int num2 = baseTotal - experience;
			this._experienceBar.SetBase(((num2 >= 0) ? ((float)num2) : 0f) / (float)(experience2 - experience));
			this._experienceBar.SetNew((float)num / (float)(experience2 - experience));
		}

		// Token: 0x0400B708 RID: 46856
		[SerializeField]
		private PlayerLevelPanel _currentLevel;

		// Token: 0x0400B709 RID: 46857
		[SerializeField]
		private PlayerLevelPanel _nextLevel;

		// Token: 0x0400B70A RID: 46858
		[SerializeField]
		private CustomTextMeshProUGUI _currentExperience;

		// Token: 0x0400B70B RID: 46859
		[SerializeField]
		private CustomTextMeshProUGUI _remainingExperience;

		// Token: 0x0400B70C RID: 46860
		[SerializeField]
		private CustomTextMeshProUGUI _newExperience;

		// Token: 0x0400B70D RID: 46861
		[SerializeField]
		private TwoValueBar _experienceBar;
	}
}
