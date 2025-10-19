using System;
using System.Globalization;
using EFT.Customization;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT
{
	// Token: 0x020012E2 RID: 4834
	public class RequiredItem : UIElement
	{
		// Token: 0x06009C23 RID: 39971 RVA: 0x004D4840 File Offset: 0x004D2A40
		public void Show(ItemRequirements requirement, Color goodColor, Color badColor, Func<bool> available, Sprite sprite)
		{
			this.numberFormatInfo_0 = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
			this.numberFormatInfo_0.NumberGroupSeparator = " ";
			this.color_1 = goodColor;
			this.color_0 = badColor;
			this.itemRequirements_0 = requirement;
			this.func_0 = available;
			this.sprite_0 = sprite;
			base.ShowGameObject();
			this.UpdateView();
		}

		// Token: 0x06009C24 RID: 39972 RVA: 0x004D48A8 File Offset: 0x004D2AA8
		public void UpdateView()
		{
			this._text.color = (this.func_0() ? this.color_1 : this.color_0);
			this._text.text = this.itemRequirements_0.count.ToString("#,0.", this.numberFormatInfo_0);
			this._image.sprite = this.sprite_0;
			this._image.gameObject.SetActive(this.sprite_0 != null);
		}

		// Token: 0x04007E93 RID: 32403
		private const string string_0 = " ";

		// Token: 0x04007E94 RID: 32404
		[SerializeField]
		private TextMeshProUGUI _text;

		// Token: 0x04007E95 RID: 32405
		[SerializeField]
		private Image _image;

		// Token: 0x04007E96 RID: 32406
		private NumberFormatInfo numberFormatInfo_0;

		// Token: 0x04007E97 RID: 32407
		private ItemRequirements itemRequirements_0;

		// Token: 0x04007E98 RID: 32408
		private Func<bool> func_0;

		// Token: 0x04007E99 RID: 32409
		private Sprite sprite_0;

		// Token: 0x04007E9A RID: 32410
		private Color color_0;

		// Token: 0x04007E9B RID: 32411
		private Color color_1;
	}
}
