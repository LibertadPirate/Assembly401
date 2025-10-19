using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EF0 RID: 7920
	public class PriceRow : UIElement
	{
		// Token: 0x0600F394 RID: 62356 RVA: 0x0021BCF3 File Offset: 0x00219EF3
		public void method_0()
		{
			this._amount.gameObject.SetActive(false);
			this._extraLabel.gameObject.SetActive(false);
		}

		// Token: 0x0600F395 RID: 62357 RVA: 0x005E0774 File Offset: 0x005DE974
		public void Show(GClass3842 rowInfo)
		{
			base.ShowGameObject();
			this.method_0();
			if (!string.IsNullOrEmpty(rowInfo.Label))
			{
				this._amount.gameObject.SetActive(true);
				this._amount.text = rowInfo.Label;
			}
			if (!string.IsNullOrEmpty(rowInfo.Value))
			{
				this._extraLabel.gameObject.SetActive(true);
				this._extraLabel.text = rowInfo.Value;
			}
		}

		// Token: 0x0400BA7B RID: 47739
		[SerializeField]
		private TextMeshProUGUI _amount;

		// Token: 0x0400BA7C RID: 47740
		[SerializeField]
		private TextMeshProUGUI _extraLabel;
	}
}
