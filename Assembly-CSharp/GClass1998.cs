using System;
using EFT;

// Token: 0x02001B09 RID: 6921
public class GClass1998 : BaseDescriptorClass
{
	// Token: 0x0600D25F RID: 53855 RVA: 0x0056CAA4 File Offset: 0x0056ACA4
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct154<GClass3531> gstruct = player.Profile.WishlistManager.ChangeItemGroup(this.TemplateId, this.GroupType, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3484(base.OperationId, player.InventoryController, gstruct.Value);
	}

	// Token: 0x0600D260 RID: 53856 RVA: 0x00202CBC File Offset: 0x00200EBC
	public override string ToString()
	{
		return string.Format("{0}, swat WL group for item {1} (New group: {2})", base.ToString(), this.TemplateId, this.GroupType);
	}

	// Token: 0x0400A2D0 RID: 41680
	public MongoID TemplateId;

	// Token: 0x0400A2D1 RID: 41681
	public EWishlistGroup GroupType;
}
