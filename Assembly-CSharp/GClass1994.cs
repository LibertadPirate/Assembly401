using System;
using EFT;

// Token: 0x02001B00 RID: 6912
public class GClass1994 : BaseDescriptorClass
{
	// Token: 0x0600D243 RID: 53827 RVA: 0x0056C568 File Offset: 0x0056A768
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct154<GClass3530> gstruct = player.Profile.WishlistManager.AddToWishlist(this.TemplateId, this.GroupType, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3481(base.OperationId, player.InventoryController, gstruct.Value);
	}

	// Token: 0x0600D244 RID: 53828 RVA: 0x00202AD4 File Offset: 0x00200CD4
	public override string ToString()
	{
		return string.Format("{0}, add to WL item {1} (Group: {2})", base.ToString(), this.TemplateId, this.GroupType);
	}

	// Token: 0x0400A2B9 RID: 41657
	public MongoID TemplateId;

	// Token: 0x0400A2BA RID: 41658
	public EWishlistGroup GroupType;
}
