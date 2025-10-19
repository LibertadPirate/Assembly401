using System;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E77 RID: 7799
	public class PriceTooltip : SimpleTooltip
	{
		// Token: 0x0600F0B8 RID: 61624 RVA: 0x005D44B4 File Offset: 0x005D26B4
		public void Show(EOwnerType ownerType, string text, int price, MongoID? currencyTemplate)
		{
			base.Show(text, null, 0f, null);
			bool flag2;
			bool flag = !(flag2 = (currencyTemplate == null)) && price > 0;
			this._currencyIcon.gameObject.SetActive(flag);
			this._price.color = (flag ? this._priceColor : this._unbuyableColor);
			if (flag)
			{
				this._price.text = price.ToString();
				this._currencyIcon.sprite = EFTHardSettings.Instance.StaticIcons.GetSmallCurrencySign(currencyTemplate, false);
				this._currencyIcon.SetNativeSize();
				return;
			}
			if (flag2)
			{
				this._price.text = ((ownerType == EOwnerType.Trader) ? "The item has been sold".Localized(null) : "Trader can't buy this item".Localized(null));
				return;
			}
			this._price.text = string.Empty;
		}

		// Token: 0x0400B783 RID: 46979
		private const string string_0 = "Trader can't buy this item";

		// Token: 0x0400B784 RID: 46980
		private const string string_1 = "The item has been sold";

		// Token: 0x0400B785 RID: 46981
		[SerializeField]
		private Image _currencyIcon;

		// Token: 0x0400B786 RID: 46982
		[SerializeField]
		private TextMeshProUGUI _price;

		// Token: 0x0400B787 RID: 46983
		[SerializeField]
		private Color _priceColor;

		// Token: 0x0400B788 RID: 46984
		[SerializeField]
		private Color _unbuyableColor;
	}
}
