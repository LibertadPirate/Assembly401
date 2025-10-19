using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DDA RID: 7642
	public class DisplayMoneyPanelTMPText : UIElement
	{
		// Token: 0x0600EA3A RID: 59962 RVA: 0x005B8EE4 File Offset: 0x005B70E4
		public void Show(IEnumerable<Item> inventoryItems)
		{
			base.ShowGameObject();
			GStruct445 moneyTuple = TradingPlayerPanel.GetMoneyTuple(GClass3373.GetMoneySums(inventoryItems));
			this._roubles.text = GClass3130.GetCurrencyChar(ECurrencyType.RUB) + " " + moneyTuple.Rubles;
			this._euros.text = GClass3130.GetCurrencyChar(ECurrencyType.EUR) + " " + moneyTuple.Euros;
			this._dollars.text = GClass3130.GetCurrencyChar(ECurrencyType.USD) + " " + moneyTuple.Dollars;
		}

		// Token: 0x0400B1BB RID: 45499
		[SerializeField]
		private TMP_Text _roubles;

		// Token: 0x0400B1BC RID: 45500
		[SerializeField]
		private TMP_Text _euros;

		// Token: 0x0400B1BD RID: 45501
		[SerializeField]
		private TMP_Text _dollars;
	}
}
