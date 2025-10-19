using System;
using EFT.Quests;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EF5 RID: 7925
	public class QuestRequirementsView : UIElement
	{
		// Token: 0x0600F3B6 RID: 62390 RVA: 0x005E1200 File Offset: 0x005DF400
		public void Show(QuestBookClass questBook, QuestClass quest, GClass1631 conditions)
		{
			base.ShowGameObject();
			this._container.DestroyAllChildren(true);
			foreach (Condition condition in conditions)
			{
				if (!quest.ProgressCheckers[condition].Test())
				{
					this._container.InstantiatePrefab(this._itemPrefab).Init(questBook, quest, condition);
				}
			}
		}

		// Token: 0x0400BAA1 RID: 47777
		[SerializeField]
		private GameObject _itemPrefab;

		// Token: 0x0400BAA2 RID: 47778
		[SerializeField]
		private GameObject _container;
	}
}
