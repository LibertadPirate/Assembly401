using System;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Ragfair;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E46 RID: 7750
	public class ItemTooltip : SimpleTooltip
	{
		// Token: 0x170028A3 RID: 10403
		// (get) Token: 0x0600EE04 RID: 60932 RVA: 0x002178D9 File Offset: 0x00215AD9
		public RagfairOfferItemView ItemView
		{
			get
			{
				return this._itemView;
			}
		}

		// Token: 0x0600EE05 RID: 60933 RVA: 0x005C91C0 File Offset: 0x005C73C0
		public void Show(string text, float delay, Offer offer, Item item, InventoryController inventoryController, ItemUiContext itemUiContext, InsuranceCompanyClass insuranceCompany)
		{
			base.Show(text, null, delay, null);
			this._itemObject.gameObject.SetActive(true);
			this._itemView.Show(offer, item, ItemRotation.Horizontal, true, inventoryController, inventoryController, itemUiContext, insuranceCompany);
		}

		// Token: 0x0600EE06 RID: 60934 RVA: 0x002178E1 File Offset: 0x00215AE1
		public override void Close()
		{
			base.Close();
			this._itemObject.gameObject.SetActive(false);
		}

		// Token: 0x0400B524 RID: 46372
		[SerializeField]
		private GameObject _itemObject;

		// Token: 0x0400B525 RID: 46373
		[SerializeField]
		private RagfairOfferItemView _itemView;
	}
}
