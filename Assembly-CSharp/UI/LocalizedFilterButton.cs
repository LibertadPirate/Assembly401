using System;
using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	// Token: 0x020009D0 RID: 2512
	public class LocalizedFilterButton : UIElement
	{
		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06005241 RID: 21057 RVA: 0x001AED9C File Offset: 0x001ACF9C
		public string LocalizationKey
		{
			get
			{
				return this._localizationKey;
			}
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06005242 RID: 21058 RVA: 0x001AEDA4 File Offset: 0x001ACFA4
		public Button.ButtonClickedEvent OnClick
		{
			get
			{
				return this._button.onClick;
			}
		}

		// Token: 0x040048BB RID: 18619
		[SerializeField]
		private Button _button;

		// Token: 0x040048BC RID: 18620
		[SerializeField]
		private string _localizationKey;
	}
}
