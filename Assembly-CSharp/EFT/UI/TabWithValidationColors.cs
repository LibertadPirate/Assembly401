using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001ED9 RID: 7897
	public class TabWithValidationColors : Tab
	{
		// Token: 0x0600F2F3 RID: 62195 RVA: 0x0021B501 File Offset: 0x00219701
		public override void Init(GInterface486 controller)
		{
			base.Init(controller);
			this.SetValidationColor(true);
		}

		// Token: 0x0600F2F4 RID: 62196 RVA: 0x005DDBAC File Offset: 0x005DBDAC
		public void SetValidationColor(bool active)
		{
			this.bool_1 = active;
			if (this._uiSelected)
			{
				this._selectedImage.sprite = (active ? this._positiveSelected : this._negativeSelected);
				return;
			}
			this._normalImage.sprite = (active ? this._positiveIdle : this._negativeIdle);
		}

		// Token: 0x0600F2F5 RID: 62197 RVA: 0x0021B511 File Offset: 0x00219711
		public override void UpdateVisual(bool selected, bool uiOnly = false)
		{
			base.UpdateVisual(selected, uiOnly);
			this.SetValidationColor(this.bool_1);
		}

		// Token: 0x0400B9CB RID: 47563
		[SerializeField]
		private Image _normalImage;

		// Token: 0x0400B9CC RID: 47564
		[SerializeField]
		private Image _selectedImage;

		// Token: 0x0400B9CD RID: 47565
		[SerializeField]
		private Sprite _positiveSelected;

		// Token: 0x0400B9CE RID: 47566
		[SerializeField]
		private Sprite _positiveIdle;

		// Token: 0x0400B9CF RID: 47567
		[SerializeField]
		private Sprite _negativeSelected;

		// Token: 0x0400B9D0 RID: 47568
		[SerializeField]
		private Sprite _negativeIdle;

		// Token: 0x0400B9D1 RID: 47569
		private bool bool_1;
	}
}
