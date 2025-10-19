using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020A6 RID: 8358
	public class PageButton : UIElement
	{
		// Token: 0x06010502 RID: 66818 RVA: 0x00229826 File Offset: 0x00227A26
		public void Awake()
		{
			this._button.onClick.AddListener(new UnityAction(this.method_0));
		}

		// Token: 0x06010503 RID: 66819 RVA: 0x00623E5C File Offset: 0x0062205C
		public void Show(bool pageSelected, int page, Action<int> onClick)
		{
			this.bool_0 = pageSelected;
			this.int_0 = page;
			this.action_0 = onClick;
			this._label.text = (page + 1).ToString();
			this._buttonImage.color = (pageSelected ? this._selectedColor : this._nonSelectedColor);
			base.ShowGameObject();
		}

		// Token: 0x06010505 RID: 66821 RVA: 0x0022984C File Offset: 0x00227A4C
		[CompilerGenerated]
		public void method_0()
		{
			if (this.bool_0)
			{
				return;
			}
			if (this.action_0 != null)
			{
				this.action_0(this.int_0);
			}
		}

		// Token: 0x0400C8F2 RID: 51442
		[SerializeField]
		private Image _buttonImage;

		// Token: 0x0400C8F3 RID: 51443
		[SerializeField]
		private Color _selectedColor;

		// Token: 0x0400C8F4 RID: 51444
		[SerializeField]
		private Color _nonSelectedColor;

		// Token: 0x0400C8F5 RID: 51445
		[SerializeField]
		private Button _button;

		// Token: 0x0400C8F6 RID: 51446
		[SerializeField]
		private TextMeshProUGUI _label;

		// Token: 0x0400C8F7 RID: 51447
		private bool bool_0;

		// Token: 0x0400C8F8 RID: 51448
		private int int_0;

		// Token: 0x0400C8F9 RID: 51449
		private Action<int> action_0;
	}
}
