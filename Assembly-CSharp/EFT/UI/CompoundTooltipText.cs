using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F7B RID: 8059
	public class CompoundTooltipText : UIElement
	{
		// Token: 0x0600F887 RID: 63623 RVA: 0x0021FBB9 File Offset: 0x0021DDB9
		public void Show(string text)
		{
			base.ShowGameObject();
			this._bodyText.text = text;
		}

		// Token: 0x0400BE6B RID: 48747
		[SerializeField]
		private TextMeshProUGUI _bodyText;
	}
}
