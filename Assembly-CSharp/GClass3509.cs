using System;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x02001B12 RID: 6930
public class GClass3509 : BaseInventoryOperationClass
{
	// Token: 0x0600D286 RID: 53894 RVA: 0x00203033 File Offset: 0x00201233
	public GClass3509(ushort id, TraderControllerClass controller, string profileId, Item item) : base(id, controller)
	{
		this.String_0 = profileId;
		this.Item_0 = item;
	}

	// Token: 0x0600D287 RID: 53895 RVA: 0x0020304C File Offset: 0x0020124C
	public override void ExecuteInternal(Callback callback)
	{
		((Weapon)this.Item_0).MalfState.AddPlayerWhoKnowMalfunction(this.String_0, false);
		callback.Succeed();
	}

	// Token: 0x0600D288 RID: 53896 RVA: 0x00203070 File Offset: 0x00201270
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1967
		{
			Operation = this,
			ItemId = this.Item_0.Id
		};
	}

	// Token: 0x0600D289 RID: 53897 RVA: 0x00203094 File Offset: 0x00201294
	public override void Dispose()
	{
	}

	// Token: 0x0600D28A RID: 53898 RVA: 0x00203096 File Offset: 0x00201296
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0400A2E8 RID: 41704
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A2E9 RID: 41705
	[NonSerialized]
	public string String_0;
}
