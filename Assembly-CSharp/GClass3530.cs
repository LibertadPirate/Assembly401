using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001B01 RID: 6913
public class GClass3530 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D246 RID: 53830 RVA: 0x00202B04 File Offset: 0x00200D04
	public GClass3530(GClass2067 manager, MongoID templateId, EWishlistGroup groupType)
	{
		this.Gclass2067_0 = manager;
		this.TemplateId = templateId;
		this.GroupType = groupType;
	}

	// Token: 0x0600D247 RID: 53831 RVA: 0x00202B21 File Offset: 0x00200D21
	public GStruct153 Execute()
	{
		return this.Gclass2067_0.AddToWishlist(this.TemplateId, this.GroupType, false);
	}

	// Token: 0x0600D248 RID: 53832 RVA: 0x00202B40 File Offset: 0x00200D40
	public void RollBack()
	{
		this.Gclass2067_0.RemoveFromWishlist(this.TemplateId, false);
	}

	// Token: 0x0600D249 RID: 53833 RVA: 0x00202B55 File Offset: 0x00200D55
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D24A RID: 53834 RVA: 0x00202B57 File Offset: 0x00200D57
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A2BB RID: 41659
	public readonly MongoID TemplateId;

	// Token: 0x0400A2BC RID: 41660
	public readonly EWishlistGroup GroupType;

	// Token: 0x0400A2BD RID: 41661
	[NonSerialized]
	public GClass2067 Gclass2067_0;
}
