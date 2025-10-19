using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001B0A RID: 6922
public class GClass3531 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D262 RID: 53858 RVA: 0x00202CEC File Offset: 0x00200EEC
	public GClass3531(GClass2067 manager, MongoID templateId, EWishlistGroup groupType, EWishlistGroup oldGroup)
	{
		this.Gclass2067_0 = manager;
		this.TemplateId = templateId;
		this.GroupType = groupType;
		this.GroupType = groupType;
		this.EwishlistGroup_0 = oldGroup;
	}

	// Token: 0x0600D263 RID: 53859 RVA: 0x00202D18 File Offset: 0x00200F18
	public GStruct153 Execute()
	{
		this.Gclass2067_0.ChangeItemGroup(this.TemplateId, this.GroupType, false);
		return new GStruct153(this);
	}

	// Token: 0x0600D264 RID: 53860 RVA: 0x00202D39 File Offset: 0x00200F39
	public void RollBack()
	{
		this.Gclass2067_0.ChangeItemGroup(this.TemplateId, this.EwishlistGroup_0, false);
	}

	// Token: 0x0600D265 RID: 53861 RVA: 0x00202D54 File Offset: 0x00200F54
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D266 RID: 53862 RVA: 0x00202D56 File Offset: 0x00200F56
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A2D2 RID: 41682
	public readonly MongoID TemplateId;

	// Token: 0x0400A2D3 RID: 41683
	public readonly EWishlistGroup GroupType;

	// Token: 0x0400A2D4 RID: 41684
	[NonSerialized]
	public GClass2067 Gclass2067_0;

	// Token: 0x0400A2D5 RID: 41685
	[NonSerialized]
	public EWishlistGroup EwishlistGroup_0;
}
