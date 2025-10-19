using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E97 RID: 7831
	public class SurveyFarewellPage : SurveyPage<FarewellPageData>
	{
		// Token: 0x0600F18C RID: 61836 RVA: 0x0021A403 File Offset: 0x00218603
		public override void Show(FarewellPageData data)
		{
			this._text.text = data.textLocaleKey.Localized(null);
			base.ShowGameObject();
		}

		// Token: 0x0400B838 RID: 47160
		[SerializeField]
		private TMP_Text _text;
	}
}
