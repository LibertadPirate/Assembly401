using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F7A RID: 8058
	public class CompoundTooltipHeader : UIElement
	{
		// Token: 0x0600F885 RID: 63621 RVA: 0x0021FB9D File Offset: 0x0021DD9D
		public void Show(string text)
		{
			base.ShowGameObject();
			this._header.text = text;
		}

		// Token: 0x0400BE6A RID: 48746
		[SerializeField]
		private TextMeshProUGUI _header;
	}
}
