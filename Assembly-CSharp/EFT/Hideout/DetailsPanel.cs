using System;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x02001435 RID: 5173
	public class DetailsPanel : UIElement
	{
		// Token: 0x0600A636 RID: 42550 RVA: 0x001E6573 File Offset: 0x001E4773
		public void SetIcon(Sprite icon)
		{
			this._detailsIcon.sprite = icon;
			this._detailsIcon.SetNativeSize();
		}

		// Token: 0x0600A637 RID: 42551 RVA: 0x001E658C File Offset: 0x001E478C
		public void SetBackgroundColor(Color color)
		{
			this._colorPanel.color = color;
		}

		// Token: 0x0600A638 RID: 42552 RVA: 0x001E659A File Offset: 0x001E479A
		public void SetText(string text)
		{
			this._detailsStatus.SetMonospaceText(text, true);
		}

		// Token: 0x04008691 RID: 34449
		[SerializeField]
		private Image _colorPanel;

		// Token: 0x04008692 RID: 34450
		[SerializeField]
		private Image _detailsIcon;

		// Token: 0x04008693 RID: 34451
		[SerializeField]
		private TextMeshProUGUI _detailsStatus;
	}
}
