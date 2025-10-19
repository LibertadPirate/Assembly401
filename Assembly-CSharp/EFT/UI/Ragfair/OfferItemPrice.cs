using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020A0 RID: 8352
	public class OfferItemPrice : UIElement
	{
		// Token: 0x060104A1 RID: 66721 RVA: 0x006215FC File Offset: 0x0061F7FC
		public void Show(Offer offer, ItemTooltip tooltip, InventoryController inventoryController, ItemUiContext itemUiContext, InsuranceCompanyClass insuranceCompany, bool expanded)
		{
			OfferItemPrice.Class3457 @class = new OfferItemPrice.Class3457();
			@class.tooltip = tooltip;
			@class.offer = offer;
			@class.inventoryController = inventoryController;
			@class.itemUiContext = itemUiContext;
			@class.insuranceCompany = insuranceCompany;
			@class.expanded = expanded;
			if (@class.offer.NotAvailable)
			{
				return;
			}
			base.ShowGameObject();
			bool onlyMoney = @class.offer.OnlyMoney;
			this._priceLabel.gameObject.SetActive(onlyMoney);
			this._estimatedPriceObject.gameObject.SetActive(!onlyMoney);
			this._priceIcon.gameObject.SetActive(onlyMoney);
			if (onlyMoney)
			{
				this._priceLabel.text = @class.offer.Requirements[0].IntCount.FormatSeparate(" ");
				string templateId = @class.offer.Requirements[0].TemplateId;
				this._priceIcon.sprite = EFTHardSettings.Instance.StaticIcons.GetBigCurrencySign(templateId);
				ECurrencyType currencyTypeById = GClass3130.GetCurrencyTypeById(templateId);
				Color color;
				GClass3130.CurrencyColors.TryGetValue(currencyTypeById, out color);
				this._priceIcon.color = color;
			}
			else
			{
				this._estimatedPriceLabel.text = "(" + "ragfair/EST.".Localized(null) + " " + @class.offer.SummaryCost.FormatSeparate(" ");
				@class.i = 0;
				GClass3822<IExchangeRequirement, OfferItemPriceBarter> gclass = this.gclass3822_0;
				if (gclass != null)
				{
					gclass.Dispose();
				}
				this.gclass3822_0 = this.UI.AddViewList<IExchangeRequirement, OfferItemPriceBarter>(@class.offer.Requirements, this._barterRequirementView, this._barterRequirementsContainer, new Action<IExchangeRequirement, OfferItemPriceBarter>(@class.method_0));
				if (this._gridLayout != null)
				{
					this._gridLayout.constraintCount = Mathf.Clamp(@class.i, 0, 3);
				}
			}
			this._barterRequirementsContainer.gameObject.SetActive(!onlyMoney);
			this._packLabel.text = ((!@class.offer.SellInOnePiece || @class.offer.Quantity <= 1) ? "ragfair/per item".Localized(null) : string.Format("ragfair/per pack (<b>{0}</b> items)".Localized(null), @class.offer.Quantity));
		}

		// Token: 0x0400C869 RID: 51305
		[SerializeField]
		private OfferItemPriceBarter _barterRequirementView;

		// Token: 0x0400C86A RID: 51306
		[SerializeField]
		private RectTransform _barterRequirementsContainer;

		// Token: 0x0400C86B RID: 51307
		[SerializeField]
		private TextMeshProUGUI _priceLabel;

		// Token: 0x0400C86C RID: 51308
		[SerializeField]
		private Image _priceIcon;

		// Token: 0x0400C86D RID: 51309
		[SerializeField]
		private GameObject _estimatedPriceObject;

		// Token: 0x0400C86E RID: 51310
		[SerializeField]
		private TextMeshProUGUI _estimatedPriceLabel;

		// Token: 0x0400C86F RID: 51311
		[SerializeField]
		private TextMeshProUGUI _packLabel;

		// Token: 0x0400C870 RID: 51312
		[SerializeField]
		private GridLayoutGroup _gridLayout;

		// Token: 0x0400C871 RID: 51313
		private GClass3822<IExchangeRequirement, OfferItemPriceBarter> gclass3822_0;

		// Token: 0x020037FE RID: 14334
		[CompilerGenerated]
		public class Class3457
		{
			// Token: 0x0601568B RID: 87691 RVA: 0x00714A98 File Offset: 0x00712C98
			public void method_0(IExchangeRequirement item, OfferItemPriceBarter view)
			{
				view.Show(item, this.tooltip, this.offer, this.inventoryController, this.itemUiContext, this.insuranceCompany, this.i, this.expanded);
				int num = this.i;
				this.i = num + 1;
			}

			// Token: 0x04012268 RID: 74344
			public ItemTooltip tooltip;

			// Token: 0x04012269 RID: 74345
			public Offer offer;

			// Token: 0x0401226A RID: 74346
			public InventoryController inventoryController;

			// Token: 0x0401226B RID: 74347
			public ItemUiContext itemUiContext;

			// Token: 0x0401226C RID: 74348
			public InsuranceCompanyClass insuranceCompany;

			// Token: 0x0401226D RID: 74349
			public bool expanded;

			// Token: 0x0401226E RID: 74350
			public int i;
		}
	}
}
