using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D8F RID: 7567
	public class GesturesQuickPanelItem : UIElement
	{
		// Token: 0x0600E7C3 RID: 59331 RVA: 0x002126BA File Offset: 0x002108BA
		public void Show(EPhraseTrigger trigger)
		{
			base.ShowGameObject();
			this._label.text = trigger.LocalizedShort(EStringCase.Upper);
		}

		// Token: 0x0600E7C4 RID: 59332 RVA: 0x002126D4 File Offset: 0x002108D4
		public void Select()
		{
			this._background.color = this._selectedBackground;
			this._label.color = this._selectedText;
			this._yObject.SetActive(true);
		}

		// Token: 0x0600E7C5 RID: 59333 RVA: 0x00212704 File Offset: 0x00210904
		public void Deselect()
		{
			this._background.color = this._defaultBackground;
			this._label.color = this._defaultText;
			this._yObject.SetActive(false);
		}

		// Token: 0x0600E7C6 RID: 59334 RVA: 0x00212734 File Offset: 0x00210934
		public override void Close()
		{
			this.Deselect();
			base.Close();
		}

		// Token: 0x0400AF89 RID: 44937
		[SerializeField]
		private CustomTextMeshProUGUI _label;

		// Token: 0x0400AF8A RID: 44938
		[SerializeField]
		private Image _background;

		// Token: 0x0400AF8B RID: 44939
		[SerializeField]
		private GameObject _yObject;

		// Token: 0x0400AF8C RID: 44940
		[SerializeField]
		private Color _defaultBackground;

		// Token: 0x0400AF8D RID: 44941
		[SerializeField]
		private Color _selectedBackground;

		// Token: 0x0400AF8E RID: 44942
		[SerializeField]
		private Color _defaultText;

		// Token: 0x0400AF8F RID: 44943
		[SerializeField]
		private Color _selectedText;
	}
}
