using System;
using EFT;

// Token: 0x02001B20 RID: 6944
public class GClass2000 : BaseDescriptorClass
{
	// Token: 0x0600D2E1 RID: 53985 RVA: 0x0056D75C File Offset: 0x0056B95C
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct154<GClass3533> gstruct = player.Profile.WishlistManager.RemoveFromWishlist(this.TemplateId, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3494(base.OperationId, player.InventoryController, gstruct.Value);
	}

	// Token: 0x0600D2E2 RID: 53986 RVA: 0x002035B6 File Offset: 0x002017B6
	public override string ToString()
	{
		return string.Format("{0}, remove from WL item {1} (Group: {2})", base.ToString(), this.TemplateId, this.GroupType);
	}

	// Token: 0x0400A310 RID: 41744
	public MongoID TemplateId;

	// Token: 0x0400A311 RID: 41745
	public EWishlistGroup GroupType;
}
