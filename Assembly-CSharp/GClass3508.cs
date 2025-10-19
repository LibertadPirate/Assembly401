using System;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x02001B11 RID: 6929
public class GClass3508 : BaseInventoryOperationClass
{
	// Token: 0x0600D281 RID: 53889 RVA: 0x00202FC9 File Offset: 0x002011C9
	public GClass3508(ushort id, TraderControllerClass controller, string profileId, Item item) : base(id, controller)
	{
		this.String_0 = profileId;
		this.Item_0 = item;
	}

	// Token: 0x0600D282 RID: 53890 RVA: 0x00202FE2 File Offset: 0x002011E2
	public override void ExecuteInternal(Callback callback)
	{
		((Weapon)this.Item_0).MalfState.AddPlayerWhoKnowMalfType(this.String_0);
		callback.Succeed();
	}

	// Token: 0x0600D283 RID: 53891 RVA: 0x00203005 File Offset: 0x00201205
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1966
		{
			Operation = this,
			ItemId = this.Item_0.Id
		};
	}

	// Token: 0x0600D284 RID: 53892 RVA: 0x00203029 File Offset: 0x00201229
	public override void Dispose()
	{
	}

	// Token: 0x0600D285 RID: 53893 RVA: 0x0020302B File Offset: 0x0020122B
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0400A2E6 RID: 41702
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A2E7 RID: 41703
	[NonSerialized]
	public string String_0;
}
