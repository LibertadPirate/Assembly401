using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DDC RID: 7644
	public class ContextMenuButton : SimpleContextMenuButton
	{
		// Token: 0x0600EA41 RID: 59969 RVA: 0x005B9128 File Offset: 0x005B7328
		public override void Show(string caption, string imageText, Sprite sprite, Action onClicked, Action onHover, bool subMenu = false, bool hideIcon = false)
		{
			base.Show(caption, imageText, sprite, onClicked, onHover, subMenu, false);
			this._text.text = (caption ?? imageText).Localized(EStringCase.Upper);
			if (this._loader != null)
			{
				this._loader.SetActive(onClicked == null);
			}
			if (this._icon == null)
			{
				return;
			}
			if (sprite != null)
			{
				this._icon.sprite = sprite;
			}
			if (this._iconContainer != null)
			{
				this._iconContainer.SetActive(!hideIcon);
			}
			this._icon.gameObject.SetActive(sprite != null);
			if (this._iconLabel != null)
			{
				this._iconLabel.text = imageText;
			}
		}

		// Token: 0x0400B1BF RID: 45503
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B1C0 RID: 45504
		[SerializeField]
		private GameObject _iconContainer;

		// Token: 0x0400B1C1 RID: 45505
		[SerializeField]
		private TextMeshProUGUI _text;

		// Token: 0x0400B1C2 RID: 45506
		[SerializeField]
		private TextMeshProUGUI _iconLabel;

		// Token: 0x0400B1C3 RID: 45507
		[SerializeField]
		private GameObject _loader;
	}
}
