using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EDB RID: 7899
	public class TaskRewardsTooltip : Tooltip
	{
		// Token: 0x0600F2F9 RID: 62201 RVA: 0x0021B537 File Offset: 0x00219737
		public void Show(string title, IEnumerable<QuestRewardDataClass> rewards)
		{
			this._rewardsList.gameObject.DestroyAllChildren(false);
			this._rewardsList.Init(title, rewards, false, null);
			base.Show(new Vector2(10f, 10f), 0f);
		}

		// Token: 0x0400B9D2 RID: 47570
		[SerializeField]
		private QuestRewardList _rewardsList;
	}
}
