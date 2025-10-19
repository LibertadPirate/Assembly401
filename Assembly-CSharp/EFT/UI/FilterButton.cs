using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DEF RID: 7663
	public class FilterButton : UIElement
	{
		// Token: 0x1700282E RID: 10286
		// (get) Token: 0x0600EACF RID: 60111 RVA: 0x00214E59 File Offset: 0x00213059
		public Button.ButtonClickedEvent OnClicked
		{
			get
			{
				return this._button.onClick;
			}
		}

		// Token: 0x0600EAD0 RID: 60112 RVA: 0x00214E66 File Offset: 0x00213066
		public void Show()
		{
			base.ShowGameObject();
		}

		// Token: 0x0600EAD1 RID: 60113 RVA: 0x00214E6E File Offset: 0x0021306E
		public void ApplyAscend()
		{
			this._icon.sprite = this._on;
		}

		// Token: 0x0600EAD2 RID: 60114 RVA: 0x00214E81 File Offset: 0x00213081
		public void ApplyDescend()
		{
			this._icon.sprite = this._off;
		}

		// Token: 0x0600EAD3 RID: 60115 RVA: 0x00214E94 File Offset: 0x00213094
		public void ShowIcon()
		{
			this._icon.gameObject.SetActive(true);
		}

		// Token: 0x0600EAD4 RID: 60116 RVA: 0x00214EA7 File Offset: 0x002130A7
		public void HideIcon()
		{
			this._icon.gameObject.SetActive(false);
		}

		// Token: 0x0400B278 RID: 45688
		[SerializeField]
		protected Button _button;

		// Token: 0x0400B279 RID: 45689
		[SerializeField]
		protected Image _icon;

		// Token: 0x0400B27A RID: 45690
		[SerializeField]
		protected Sprite _on;

		// Token: 0x0400B27B RID: 45691
		[SerializeField]
		protected Sprite _off;
	}
}
