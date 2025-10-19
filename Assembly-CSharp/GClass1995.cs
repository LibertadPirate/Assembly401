using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001B05 RID: 6917
public class GClass1995 : BaseDescriptorClass
{
	// Token: 0x0600D253 RID: 53843 RVA: 0x0056C6D4 File Offset: 0x0056A8D4
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, false, false);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3525(base.OperationId, gstruct.Value, this.Count, player.InventoryController);
	}

	// Token: 0x0400A2C4 RID: 41668
	public MongoID ItemId;

	// Token: 0x0400A2C5 RID: 41669
	public uint Count;
}
