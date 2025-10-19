using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E54 RID: 7764
	public class LocationLabel : UIElement
	{
		// Token: 0x0600EEED RID: 61165 RVA: 0x005CCEE8 File Offset: 0x005CB0E8
		public void Show(LocationSettingsClass.Location location, bool selected)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this._headerLabel.text = location.LocalizedName.ToUpper();
			this._headerLabel.fontSize = 25f;
			this._headerLabel.color = (selected ? this._selectedColor : this._idleColor);
			RectTransform rectTransform = (RectTransform)base.transform;
			rectTransform.anchorMax = (rectTransform.anchorMin = location.RelativeMapPos);
			rectTransform.anchoredPosition = Vector2.zero;
			bool locked = location.Locked;
			this._availableIcon.SetActive(!locked);
			this._lockedIcon.SetActive(locked);
			this._iconImage.color = (selected ? this._selectedColor : this._idleColor);
		}

		// Token: 0x0400B5CF RID: 46543
		[SerializeField]
		private CustomTextMeshProUGUI _headerLabel;

		// Token: 0x0400B5D0 RID: 46544
		[SerializeField]
		private GameObject _availableIcon;

		// Token: 0x0400B5D1 RID: 46545
		[SerializeField]
		private GameObject _lockedIcon;

		// Token: 0x0400B5D2 RID: 46546
		[SerializeField]
		private Image _iconImage;

		// Token: 0x0400B5D3 RID: 46547
		[SerializeField]
		private Color _selectedColor;

		// Token: 0x0400B5D4 RID: 46548
		[SerializeField]
		private Color _idleColor;
	}
}
