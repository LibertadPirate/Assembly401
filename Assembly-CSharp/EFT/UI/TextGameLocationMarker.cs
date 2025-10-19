using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D63 RID: 7523
	public class TextGameLocationMarker : UIElement
	{
		// Token: 0x0600E66A RID: 58986 RVA: 0x00211616 File Offset: 0x0020F816
		public void Show(string locationName)
		{
			base.ShowGameObject();
			this._name.text = locationName.Localized(null);
		}

		// Token: 0x0400AE68 RID: 44648
		[SerializeField]
		private TextMeshProUGUI _name;
	}
}
