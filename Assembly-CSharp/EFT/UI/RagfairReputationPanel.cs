using System;
using EFT.UI.Ragfair;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E7C RID: 7804
	public class RagfairReputationPanel : UIElement
	{
		// Token: 0x0600F0CA RID: 61642 RVA: 0x005D46BC File Offset: 0x005D28BC
		public void UpdateRagfairRating(float rating, bool isRatingGrowing, RagFairClass ragfair)
		{
			this.ragFairClass = ragfair;
			this._myRagfairRating.text = rating.ToString("F2");
			this._myRagfairRating.color = ((rating < 0f) ? Color.red : Color.white);
			this._positiveReputation.SetActive(isRatingGrowing);
			this._negativeReputation.SetActive(!isRatingGrowing);
			this.UpdateMyOffersCount(EViewListType.MyOffers);
		}

		// Token: 0x0600F0CB RID: 61643 RVA: 0x005D4728 File Offset: 0x005D2928
		public void UpdateMyOffersCount(EViewListType type)
		{
			if (type != EViewListType.MyOffers)
			{
				return;
			}
			this.int_0 = this.ragFairClass.GetMaxOffersCount(this.ragFairClass.MyRating);
			this._myOffersCount.text = this.ragFairClass.MyOffersCount.ToString() + "/" + this.int_0.ToString();
		}

		// Token: 0x0400B798 RID: 47000
		[SerializeField]
		private TextMeshProUGUI _myRagfairRating;

		// Token: 0x0400B799 RID: 47001
		[SerializeField]
		private GameObject _positiveReputation;

		// Token: 0x0400B79A RID: 47002
		[SerializeField]
		private GameObject _negativeReputation;

		// Token: 0x0400B79B RID: 47003
		[SerializeField]
		private TextMeshProUGUI _myOffersCount;

		// Token: 0x0400B79C RID: 47004
		private RagFairClass ragFairClass;

		// Token: 0x0400B79D RID: 47005
		private int int_0;
	}
}
