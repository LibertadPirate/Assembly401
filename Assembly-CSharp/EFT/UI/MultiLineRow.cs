using System;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F7C RID: 8060
	public class MultiLineRow : UIElement
	{
		// Token: 0x0600F889 RID: 63625 RVA: 0x0021FBD5 File Offset: 0x0021DDD5
		public void method_0()
		{
			this._label.gameObject.SetActive(false);
			this._value.gameObject.SetActive(false);
			this._line.gameObject.SetActive(false);
		}

		// Token: 0x0600F88A RID: 63626 RVA: 0x005F0778 File Offset: 0x005EE978
		public void Show(GClass3842 rowInfo)
		{
			base.ShowGameObject();
			this.method_0();
			if (rowInfo == null)
			{
				this._line.gameObject.SetActive(true);
				return;
			}
			if (!string.IsNullOrEmpty(rowInfo.Label))
			{
				this._label.gameObject.SetActive(true);
				this._label.text = rowInfo.Label.Localized(null);
			}
			if (!string.IsNullOrEmpty(rowInfo.Value))
			{
				this._value.gameObject.SetActive(true);
				this._value.text = rowInfo.Value.Localized(null);
			}
		}

		// Token: 0x0400BE6C RID: 48748
		[SerializeField]
		private TextMeshProUGUI _label;

		// Token: 0x0400BE6D RID: 48749
		[SerializeField]
		private TextMeshProUGUI _value;

		// Token: 0x0400BE6E RID: 48750
		[SerializeField]
		private GameObject _line;
	}
}
