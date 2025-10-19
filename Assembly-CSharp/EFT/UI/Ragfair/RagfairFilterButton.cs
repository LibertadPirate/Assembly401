using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020A8 RID: 8360
	public class RagfairFilterButton : FilterButton
	{
		// Token: 0x0601050B RID: 66827 RVA: 0x00623F10 File Offset: 0x00622110
		public void Show(Action<RagfairFilterButton> onClick)
		{
			RagfairFilterButton.Class3462 @class = new RagfairFilterButton.Class3462();
			@class.onClick = onClick;
			@class.ragfairFilterButton_0 = this;
			base.ShowGameObject();
			this.UI.SubscribeEvent(this._button.onClick, new UnityAction(@class.method_0));
		}

		// Token: 0x0601050C RID: 66828 RVA: 0x002298D0 File Offset: 0x00227AD0
		public void ShowLoader(bool finished)
		{
			this._loader.gameObject.SetActive(!finished);
			this._icon.gameObject.SetActive(finished);
		}

		// Token: 0x0400C8FE RID: 51454
		[SerializeField]
		private GameObject _loader;

		// Token: 0x02003805 RID: 14341
		[CompilerGenerated]
		public class Class3462
		{
			// Token: 0x060156A8 RID: 87720 RVA: 0x00261064 File Offset: 0x0025F264
			public void method_0()
			{
				this.onClick(this.ragfairFilterButton_0);
			}

			// Token: 0x0401228D RID: 74381
			public Action<RagfairFilterButton> onClick;

			// Token: 0x0401228E RID: 74382
			public RagfairFilterButton ragfairFilterButton_0;
		}
	}
}
