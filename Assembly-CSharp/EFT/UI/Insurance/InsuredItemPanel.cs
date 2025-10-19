using System;
using TMPro;
using UnityEngine;

namespace EFT.UI.Insurance
{
	// Token: 0x020020BA RID: 8378
	public class InsuredItemPanel : UIElement
	{
		// Token: 0x060105D3 RID: 67027 RVA: 0x0022A1C2 File Offset: 0x002283C2
		public void Show(string itemName, string insurerName, EItemType itemType)
		{
			base.ShowGameObject();
			this._itemNameLabel.text = itemName.Localized(null);
			this._insurerNamePanel.text = insurerName;
			this._itemType.Show(itemType);
		}

		// Token: 0x0400C9A8 RID: 51624
		[SerializeField]
		private TextMeshProUGUI _itemNameLabel;

		// Token: 0x0400C9A9 RID: 51625
		[SerializeField]
		private TextMeshProUGUI _insurerNamePanel;

		// Token: 0x0400C9AA RID: 51626
		[SerializeField]
		private TradeItemType _itemType;
	}
}
