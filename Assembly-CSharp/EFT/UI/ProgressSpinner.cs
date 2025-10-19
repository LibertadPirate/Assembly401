using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E79 RID: 7801
	public class ProgressSpinner : UIElement
	{
		// Token: 0x0600F0C0 RID: 61632 RVA: 0x0021985A File Offset: 0x00217A5A
		public void Show()
		{
			base.ShowGameObject();
			this.SetProgress(0f);
		}

		// Token: 0x0600F0C1 RID: 61633 RVA: 0x0021986D File Offset: 0x00217A6D
		public void SetProgress(float progress)
		{
			if (this._fillImage != null)
			{
				this._fillImage.fillAmount = progress;
			}
		}

		// Token: 0x0600F0C2 RID: 61634 RVA: 0x00219889 File Offset: 0x00217A89
		public void SetColor(Color color)
		{
			this._fillImage.color = color;
			this._backgroundImage.color = color;
		}

		// Token: 0x0400B78E RID: 46990
		[SerializeField]
		private Image _fillImage;

		// Token: 0x0400B78F RID: 46991
		[SerializeField]
		private Image _backgroundImage;
	}
}
