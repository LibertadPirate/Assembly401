using System;
using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x0200142D RID: 5165
	public class RequirementFulfilledStatus : UIElement
	{
		// Token: 0x0600A5E4 RID: 42468 RVA: 0x001E61A8 File Offset: 0x001E43A8
		public void Show(bool fulfilled)
		{
			base.ShowGameObject();
			this._requirementIcon.sprite = (fulfilled ? this._fulfilledSprite : this._failedSprite);
		}

		// Token: 0x04008650 RID: 34384
		[SerializeField]
		private Image _requirementIcon;

		// Token: 0x04008651 RID: 34385
		[SerializeField]
		private Sprite _fulfilledSprite;

		// Token: 0x04008652 RID: 34386
		[SerializeField]
		private Sprite _failedSprite;
	}
}
