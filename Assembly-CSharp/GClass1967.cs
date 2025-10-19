using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001076 RID: 4214
public class GClass1967 : BaseDescriptorClass
{
	// Token: 0x0600843A RID: 33850 RVA: 0x00487CE8 File Offset: 0x00485EE8
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3509(base.OperationId, player.InventoryController, player.Profile.Id, gstruct.Value);
	}

	// Token: 0x0600843B RID: 33851 RVA: 0x001D00D2 File Offset: 0x001CE2D2
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}", base.ToString(), this.ItemId);
	}

	// Token: 0x04006E83 RID: 28291
	public MongoID ItemId;
}
