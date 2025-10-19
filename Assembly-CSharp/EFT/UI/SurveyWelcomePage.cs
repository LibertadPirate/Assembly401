using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E9C RID: 7836
	public class SurveyWelcomePage : SurveyPage<WelcomePageData>
	{
		// Token: 0x0600F1B3 RID: 61875 RVA: 0x005D849C File Offset: 0x005D669C
		public override void Show(WelcomePageData data)
		{
			this._title.text = data.titleLocaleKey.Localized(null);
			this._time.text = data.timeLocaleKey.Localized(null);
			this._description.text = data.descriptionLocaleKey.Localized(null);
			base.ShowGameObject();
		}

		// Token: 0x0400B850 RID: 47184
		[SerializeField]
		private TMP_Text _title;

		// Token: 0x0400B851 RID: 47185
		[SerializeField]
		private TMP_Text _time;

		// Token: 0x0400B852 RID: 47186
		[SerializeField]
		private TMP_Text _description;
	}
}
