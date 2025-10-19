using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;

// Token: 0x020012D3 RID: 4819
public class GClass2357 : ISerializer<Offer>
{
	// Token: 0x06009BCA RID: 39882 RVA: 0x004D346C File Offset: 0x004D166C
	public Offer Deserialize()
	{
		Item item = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(this.items, false, null).Items[this.root];
		StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
		new TraderControllerClass(stashItemClass, this._id, "offer temp stash", false, EOwnerType.RagFair);
		LocationInGrid location = stashItemClass.Grid.FindFreeSpace(item);
		GStruct154<GClass3415> gstruct = stashItemClass.Grid.AddItemWithoutRestrictions(item, location);
		if (gstruct.Failed)
		{
			throw new Exception(gstruct.Error.ToString());
		}
		if (this.unlimitedCount)
		{
			item.UnlimitedCount = true;
		}
		Offer offer = new Offer();
		offer.Id = this._id;
		offer.IntId = this.intId;
		offer.User = this.user;
		offer.Item = item;
		offer.ItemsCost = this.itemsCost;
		offer.Quantity = this.quantity;
		offer.RequirementsCost = this.requirementsCost;
		IExchangeRequirement[] array = this.requirements;
		offer.Requirements = array;
		offer.StartTime = EFTDateTimeClass.UniversalDateTimeFromUnixTime(this.startTime);
		offer.EndTime = EFTDateTimeClass.UniversalDateTimeFromUnixTime(this.endTime);
		offer.Name = item.TemplateId + " Name";
		offer.ShortName = item.TemplateId + " ShortName";
		offer.LoyaltyLevel = this.loyaltyLevel;
		offer.Locked = this.locked;
		offer.UnlimitedCount = this.unlimitedCount;
		offer.BuyRestrictionMax = this.buyRestrictionMax;
		offer.BuyRestrictionCurrent = this.buyRestrictionCurrent;
		offer.SellInOnePiece = this.sellInOnePiece;
		offer.SummaryCost = this.summaryCost;
		Offer offer2 = offer;
		HandoverRequirement[] array2 = this.requirements;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Offer = offer2;
		}
		return offer2;
	}

	// Token: 0x06009BCB RID: 39883 RVA: 0x001DF5D6 File Offset: 0x001DD7D6
	public object Serialize(Offer t)
	{
		return null;
	}

	// Token: 0x04007E29 RID: 32297
	public string _id;

	// Token: 0x04007E2A RID: 32298
	public long intId;

	// Token: 0x04007E2B RID: 32299
	public Offer.GClass3939 user;

	// Token: 0x04007E2C RID: 32300
	public FlatItemsDataClass[] items;

	// Token: 0x04007E2D RID: 32301
	public string root;

	// Token: 0x04007E2E RID: 32302
	public int itemsCost;

	// Token: 0x04007E2F RID: 32303
	public int requirementsCost;

	// Token: 0x04007E30 RID: 32304
	public HandoverRequirement[] requirements;

	// Token: 0x04007E31 RID: 32305
	public double startTime;

	// Token: 0x04007E32 RID: 32306
	public double endTime;

	// Token: 0x04007E33 RID: 32307
	public bool wasEdit;

	// Token: 0x04007E34 RID: 32308
	public bool exchange;

	// Token: 0x04007E35 RID: 32309
	public int loyaltyLevel;

	// Token: 0x04007E36 RID: 32310
	public bool locked;

	// Token: 0x04007E37 RID: 32311
	public bool unlimitedCount;

	// Token: 0x04007E38 RID: 32312
	public int buyRestrictionMax;

	// Token: 0x04007E39 RID: 32313
	public int buyRestrictionCurrent;

	// Token: 0x04007E3A RID: 32314
	public bool sellInOnePiece;

	// Token: 0x04007E3B RID: 32315
	public int summaryCost;

	// Token: 0x04007E3C RID: 32316
	public int quantity;
}
