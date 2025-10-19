using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001B06 RID: 6918
public class GClass1996 : BaseDescriptorClass
{
	// Token: 0x0600D255 RID: 53845 RVA: 0x0056C728 File Offset: 0x0056A928
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, false, false);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new GClass3526(base.OperationId, gstruct.Value, this.Count, this.SpawnedInSession, player.InventoryController);
	}

	// Token: 0x0400A2C6 RID: 41670
	public MongoID ItemId;

	// Token: 0x0400A2C7 RID: 41671
	public uint Count;

	// Token: 0x0400A2C8 RID: 41672
	public bool SpawnedInSession;
}
