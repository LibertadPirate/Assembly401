using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D78 RID: 7544
	public class AnswerRawView : UIElement
	{
		// Token: 0x170027D1 RID: 10193
		// (get) Token: 0x0600E6E3 RID: 59107 RVA: 0x00211B2B File Offset: 0x0020FD2B
		public Toggle Toggle
		{
			get
			{
				return this._toggle;
			}
		}

		// Token: 0x0600E6E4 RID: 59108 RVA: 0x00211B33 File Offset: 0x0020FD33
		public void Show(string text)
		{
			this._text.text = text.Localized(null);
			base.ShowGameObject();
		}

		// Token: 0x0600E6E5 RID: 59109 RVA: 0x00211B4D File Offset: 0x0020FD4D
		public void MarkAsChosen(bool chosen)
		{
			if (chosen)
			{
				this._toggle.SetIsOnWithoutNotify(true);
				this._canvasGroup.alpha = 1f;
				return;
			}
			this._toggle.SetIsOnWithoutNotify(false);
			this._canvasGroup.alpha = 0.3f;
		}

		// Token: 0x0600E6E6 RID: 59110 RVA: 0x00211B8B File Offset: 0x0020FD8B
		public void SetInteractable(bool interactable)
		{
			this._canvasGroup.interactable = interactable;
		}

		// Token: 0x0400AECD RID: 44749
		[SerializeField]
		private Toggle _toggle;

		// Token: 0x0400AECE RID: 44750
		[SerializeField]
		private TMP_Text _text;

		// Token: 0x0400AECF RID: 44751
		[SerializeField]
		private CanvasGroup _canvasGroup;
	}
}
