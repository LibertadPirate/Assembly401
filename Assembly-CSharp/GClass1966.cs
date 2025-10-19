using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001075 RID: 4213
public class GClass1966 : BaseDescriptorClass
{
	// Token: 0x06008437 RID: 33847 RVA: 0x00487C8C File Offset: 0x00485E8C
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Error != null)
		{
			return gstruct.Error;
		}
		return new GClass3508(base.OperationId, player.InventoryController, player.Profile.Id, gstruct.Value);
	}

	// Token: 0x06008438 RID: 33848 RVA: 0x001D00AD File Offset: 0x001CE2AD
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}", base.ToString(), this.ItemId);
	}

	// Token: 0x04006E82 RID: 28290
	public MongoID ItemId;
}
