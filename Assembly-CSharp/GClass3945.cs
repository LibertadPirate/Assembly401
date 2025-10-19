using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Ragfair;

// Token: 0x0200209C RID: 8348
public class GClass3945 : GClass3944
{
	// Token: 0x17002B1A RID: 11034
	// (get) Token: 0x0601048D RID: 66701 RVA: 0x002292C3 File Offset: 0x002274C3
	public override ERagFairOfferDataType DataType
	{
		get
		{
			return ERagFairOfferDataType.OfferData;
		}
	}

	// Token: 0x0400C84A RID: 51274
	public HandbookClass Handbook;

	// Token: 0x0400C84B RID: 51275
	public string ProfileId;

	// Token: 0x0400C84C RID: 51276
	public Offer Offer;

	// Token: 0x0400C84D RID: 51277
	public Profile.TraderInfo TraderInfo;

	// Token: 0x0400C84E RID: 51278
	public ItemUiContext ItemUiContext;

	// Token: 0x0400C84F RID: 51279
	public RagFairClass Ragfair;

	// Token: 0x0400C850 RID: 51280
	public InventoryController InventoryController;

	// Token: 0x0400C851 RID: 51281
	public InsuranceCompanyClass InsuranceCompany;

	// Token: 0x0400C852 RID: 51282
	public SocialNetworkClass SocialNetwork;

	// Token: 0x0400C853 RID: 51283
	public Action<Offer, Action> OnRenew;

	// Token: 0x0400C854 RID: 51284
	public Action<bool, Dictionary<GInterface234, int>> OnPurchase;

	// Token: 0x0400C855 RID: 51285
	public Action<Offer> OnExpired;

	// Token: 0x0400C856 RID: 51286
	public Action<Offer, Action> OnRemove;
}
