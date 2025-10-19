using System;
using EFT.Console.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D5B RID: 7515
	public class ConsoleAutoCompleteItem : MonoBehaviour
	{
		// Token: 0x170027BE RID: 10174
		// (get) Token: 0x0600E5FA RID: 58874 RVA: 0x00210F6C File Offset: 0x0020F16C
		// (set) Token: 0x0600E5FB RID: 58875 RVA: 0x00210F74 File Offset: 0x0020F174
		public bool IsSelected
		{
			get
			{
				return this.bool_0;
			}
			set
			{
				if (this.bool_0 == value)
				{
					return;
				}
				this.bool_0 = value;
				this._background.color = (this.bool_0 ? this._activeColor : this._inactiveColor);
			}
		}

		// Token: 0x0600E5FC RID: 58876 RVA: 0x00210FA8 File Offset: 0x0020F1A8
		public void Setup(AutoCompleteItem item)
		{
			this._text.text = item.Title;
		}

		// Token: 0x0400AE1F RID: 44575
		[SerializeField]
		private Color _activeColor;

		// Token: 0x0400AE20 RID: 44576
		[SerializeField]
		private Color _inactiveColor;

		// Token: 0x0400AE21 RID: 44577
		[SerializeField]
		private TMP_Text _text;

		// Token: 0x0400AE22 RID: 44578
		[SerializeField]
		private Image _background;

		// Token: 0x0400AE23 RID: 44579
		private bool bool_0;
	}
}
