using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D91 RID: 7569
	public class LocationTransitGroupSize : BattleUIPanel
	{
		// Token: 0x0600E7DF RID: 59359 RVA: 0x005B1948 File Offset: 0x005AFB48
		public void method_0()
		{
			if (this.bool_0)
			{
				return;
			}
			this.image_0 = new Image[5];
			for (int i = 0; i < this.image_0.Length; i++)
			{
				Image image = UnityEngine.Object.Instantiate<Image>(this._template, this._container);
				image.gameObject.SetActive(true);
				image.sprite = this._offSprite;
				this.image_0[i] = image;
			}
			this.bool_0 = true;
		}

		// Token: 0x0600E7E0 RID: 59360 RVA: 0x005B19B8 File Offset: 0x005AFBB8
		public void Show(int size)
		{
			this.UI.Dispose();
			if (!this.bool_0)
			{
				this.method_0();
			}
			for (int i = 0; i < this.image_0.Length; i++)
			{
				this.image_0[i].sprite = ((i < size) ? this._onSprite : this._offSprite);
			}
		}

		// Token: 0x0400AF90 RID: 44944
		[SerializeField]
		private Image _template;

		// Token: 0x0400AF91 RID: 44945
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400AF92 RID: 44946
		[SerializeField]
		private Sprite _onSprite;

		// Token: 0x0400AF93 RID: 44947
		[SerializeField]
		private Sprite _offSprite;

		// Token: 0x0400AF94 RID: 44948
		private Image[] image_0;

		// Token: 0x0400AF95 RID: 44949
		private bool bool_0;
	}
}
