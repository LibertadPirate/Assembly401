using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020A5 RID: 8357
	public class OfferViewResourceCounter : UIElement
	{
		// Token: 0x06010500 RID: 66816 RVA: 0x002297EB File Offset: 0x002279EB
		public void Show(Sprite icon, string resource, out PointerEventsProxy pointerEventsProxy)
		{
			this._resourceIcon.sprite = icon;
			this._resourceCount.text = resource;
			base.gameObject.SetActive(true);
			pointerEventsProxy = base.gameObject.AddComponent<PointerEventsProxy>();
		}

		// Token: 0x0400C8F0 RID: 51440
		[SerializeField]
		private Image _resourceIcon;

		// Token: 0x0400C8F1 RID: 51441
		[SerializeField]
		private TextMeshProUGUI _resourceCount;
	}
}
