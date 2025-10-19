using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001B21 RID: 6945
public class GClass3533 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D2E4 RID: 53988 RVA: 0x002035E6 File Offset: 0x002017E6
	public GClass3533(GClass2067 manager, MongoID templateId, EWishlistGroup groupType)
	{
		this.Gclass2067_0 = manager;
		this.TemplateId = templateId;
		this.GroupType = groupType;
	}

	// Token: 0x0600D2E5 RID: 53989 RVA: 0x00203603 File Offset: 0x00201803
	public GStruct153 Execute()
	{
		return this.Gclass2067_0.RemoveFromWishlist(this.TemplateId, false);
	}

	// Token: 0x0600D2E6 RID: 53990 RVA: 0x0020361C File Offset: 0x0020181C
	public void RollBack()
	{
		this.Gclass2067_0.AddToWishlist(this.TemplateId, this.GroupType, false);
	}

	// Token: 0x0600D2E7 RID: 53991 RVA: 0x00203637 File Offset: 0x00201837
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D2E8 RID: 53992 RVA: 0x00203639 File Offset: 0x00201839
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A312 RID: 41746
	public readonly MongoID TemplateId;

	// Token: 0x0400A313 RID: 41747
	public readonly EWishlistGroup GroupType;

	// Token: 0x0400A314 RID: 41748
	[NonSerialized]
	public GClass2067 Gclass2067_0;
}
