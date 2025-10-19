using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Ragfair
{
	// Token: 0x020020AB RID: 8363
	public class OfferItemPriceBarter : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x06010539 RID: 66873 RVA: 0x00625390 File Offset: 0x00623590
		public void Show(IExchangeRequirement requirement, ItemTooltip tooltip, Offer offer, InventoryController inventoryController, ItemUiContext itemUiContext, InsuranceCompanyClass insuranceCompany, int index, bool expanded)
		{
			this.iexchangeRequirement_0 = requirement;
			this.itemTooltip_0 = tooltip;
			this.offer_0 = offer;
			this.inventoryController_0 = inventoryController;
			this.itemUiContext_0 = itemUiContext;
			this.insuranceCompanyClass = insuranceCompany;
			this.bool_0 = expanded;
			this._barterIcon.SetActive(!this.bool_0);
			this._requirementName.gameObject.SetActive(this.bool_0);
			if (this.bool_0)
			{
				this._requirementName.text = requirement.ItemName.Localized(null) + " (" + GClass3932.GetMoneyString((long)requirement.IntCount) + ")";
			}
			if (this._separator != null)
			{
				this._separator.SetActive(index > 0);
			}
			base.ShowGameObject();
		}

		// Token: 0x0601053A RID: 66874 RVA: 0x0062545C File Offset: 0x0062365C
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			Item item = this.iexchangeRequirement_0.Item;
			DogtagComponent itemComponent = item.GetItemComponent<DogtagComponent>();
			HandoverRequirement handoverRequirement = this.iexchangeRequirement_0 as HandoverRequirement;
			string text;
			if (handoverRequirement != null)
			{
				text = ((itemComponent != null) ? string.Concat(new string[]
				{
					"Dogtag".Localized(null),
					" ≥ ",
					handoverRequirement.Level.ToString(),
					" ",
					"LVLKILLLIST".Localized(null),
					((handoverRequirement.Side != EDogtagExchangeSide.Any) ? (", " + handoverRequirement.Side.ToString()) : "").ToUpper()
				}) : (handoverRequirement.ItemName + " <b>(" + this.iexchangeRequirement_0.IntCount.ToString() + ")</b>"));
			}
			else
			{
				text = this.iexchangeRequirement_0.ItemName + " <b>(" + this.iexchangeRequirement_0.IntCount.ToString() + ")</b>";
			}
			if (item is CompoundItem && this.iexchangeRequirement_0.OnlyFunctional)
			{
				text = text + "\n(" + "ragfair/Only functional".Localized(null) + ")";
			}
			this.itemTooltip_0.Show(text, 0.5f, this.offer_0, item, this.inventoryController_0, this.itemUiContext_0, this.insuranceCompanyClass);
		}

		// Token: 0x0601053B RID: 66875 RVA: 0x00229A22 File Offset: 0x00227C22
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.itemTooltip_0.Close();
		}

		// Token: 0x0601053C RID: 66876 RVA: 0x006255C4 File Offset: 0x006237C4
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Right)
			{
				return;
			}
			if (this.itemTooltip_0.gameObject.activeSelf)
			{
				this.itemTooltip_0.Close();
			}
			if (this.itemTooltip_0.ItemView == null)
			{
				return;
			}
			this.itemUiContext_0.ShowContextMenu(this.itemTooltip_0.ItemView.ItemContext, eventData.pressPosition);
		}

		// Token: 0x0400C931 RID: 51505
		[SerializeField]
		private GameObject _separator;

		// Token: 0x0400C932 RID: 51506
		[SerializeField]
		private GameObject _barterIcon;

		// Token: 0x0400C933 RID: 51507
		[SerializeField]
		private TextMeshProUGUI _requirementName;

		// Token: 0x0400C934 RID: 51508
		private IExchangeRequirement iexchangeRequirement_0;

		// Token: 0x0400C935 RID: 51509
		private ItemTooltip itemTooltip_0;

		// Token: 0x0400C936 RID: 51510
		private Offer offer_0;

		// Token: 0x0400C937 RID: 51511
		private InventoryController inventoryController_0;

		// Token: 0x0400C938 RID: 51512
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C939 RID: 51513
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C93A RID: 51514
		private bool bool_0;
	}
}
