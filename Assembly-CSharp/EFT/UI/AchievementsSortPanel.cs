using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E9E RID: 7838
	public class AchievementsSortPanel : BaseSortPanel<EAchievementsSortType>
	{
		// Token: 0x0600F1B7 RID: 61879 RVA: 0x0021A586 File Offset: 0x00218786
		public void Show(EAchievementsSortType defaultSortingType, bool defaultAscending)
		{
			base.Show(this._buttons, defaultSortingType, defaultAscending);
		}

		// Token: 0x0400B853 RID: 47187
		[SerializeField]
		private AchievementsSortPanel.AchievementsSortToButtonDictionary _buttons;

		// Token: 0x02003591 RID: 13713
		[Serializable]
		public class AchievementsSortToButtonDictionary : SerializableEnumDictionary<EAchievementsSortType, FilterButton>
		{
		}
	}
}
