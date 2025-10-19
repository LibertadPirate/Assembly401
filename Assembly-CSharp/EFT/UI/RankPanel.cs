using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F0A RID: 7946
	public class RankPanel : UIElement
	{
		// Token: 0x0600F47A RID: 62586 RVA: 0x0021C89C File Offset: 0x0021AA9C
		public void Show(int rankLevel, int maxRank)
		{
			base.ShowGameObject();
			this._rank.gameObject.SetActive(rankLevel < maxRank);
			this._eliteRank.SetActive(rankLevel >= maxRank);
			this._rank.text = GClass3932.GetTraderRankString(rankLevel);
		}

		// Token: 0x0400BB34 RID: 47924
		[SerializeField]
		private CustomTextMeshProUGUI _rank;

		// Token: 0x0400BB35 RID: 47925
		[SerializeField]
		private GameObject _eliteRank;
	}
}
