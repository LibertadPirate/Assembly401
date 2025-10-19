using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DD9 RID: 7641
	public class DisplayMoneyPanel : UIElement
	{
		// Token: 0x0600EA38 RID: 59960 RVA: 0x005B8E90 File Offset: 0x005B7090
		public void Show(IEnumerable<Item> inventoryItems)
		{
			base.ShowGameObject();
			GStruct445 moneyTuple = TradingPlayerPanel.GetMoneyTuple(GClass3373.GetMoneySums(inventoryItems));
			this._roubles.text = moneyTuple.Rubles;
			this._euros.text = moneyTuple.Euros;
			this._dollars.text = moneyTuple.Dollars;
		}

		// Token: 0x0400B1B8 RID: 45496
		[SerializeField]
		private CustomTextMeshProUGUI _roubles;

		// Token: 0x0400B1B9 RID: 45497
		[SerializeField]
		private CustomTextMeshProUGUI _euros;

		// Token: 0x0400B1BA RID: 45498
		[SerializeField]
		private CustomTextMeshProUGUI _dollars;
	}
}
