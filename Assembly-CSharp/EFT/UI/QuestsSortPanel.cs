using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EC5 RID: 7877
	public class QuestsSortPanel : BaseSortPanel<EQuestsSortType>
	{
		// Token: 0x0600F2A8 RID: 62120 RVA: 0x0021B0E7 File Offset: 0x002192E7
		public void Show(EQuestsSortType defaultSortingType, bool defaultAscending)
		{
			base.Show(this._buttons, defaultSortingType, defaultAscending);
		}

		// Token: 0x0400B969 RID: 47465
		[SerializeField]
		private QuestsSortPanel.QuestSortToButtonDictionary _buttons;

		// Token: 0x020035BB RID: 13755
		[Serializable]
		public class QuestSortToButtonDictionary : SerializableEnumDictionary<EQuestsSortType, FilterButton>
		{
		}
	}
}
