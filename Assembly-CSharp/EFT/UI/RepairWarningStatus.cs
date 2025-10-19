using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E39 RID: 7737
	public class RepairWarningStatus : UIElement
	{
		// Token: 0x0600ED94 RID: 60820 RVA: 0x00217399 File Offset: 0x00215599
		public void Show(string text)
		{
			base.ShowGameObject();
			this._label.text = text;
		}

		// Token: 0x0600ED95 RID: 60821 RVA: 0x002173AD File Offset: 0x002155AD
		public override void Close()
		{
			base.Close();
			UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x0400B491 RID: 46225
		[SerializeField]
		private CustomTextMeshProUGUI _label;
	}
}
