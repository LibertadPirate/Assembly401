using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001080 RID: 4224
public class GClass1977 : BaseDescriptorClass
{
	// Token: 0x06008454 RID: 33876 RVA: 0x001D01FA File Offset: 0x001CE3FA
	public GClass1977()
	{
	}

	// Token: 0x06008455 RID: 33877 RVA: 0x001D0202 File Offset: 0x001CE402
	public GClass1977(GInterface442 operation)
	{
		base.Operation = operation;
		this.ItemId = operation.Item.Id;
	}

	// Token: 0x06008456 RID: 33878 RVA: 0x001D0227 File Offset: 0x001CE427
	public GClass1977(RemoveOperationClass removeOperation)
	{
		base.Operation = removeOperation;
		this.ItemId = removeOperation.Item.Id;
	}

	// Token: 0x06008457 RID: 33879 RVA: 0x00488374 File Offset: 0x00486574
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct154<GClass3408> gstruct2 = InteractionsHandlerClass.Discard(gstruct.Value, player.InventoryController, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new RemoveOperationClass(base.OperationId, player.InventoryController, gstruct2.Value);
	}

	// Token: 0x06008458 RID: 33880 RVA: 0x001D024C File Offset: 0x001CE44C
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}", base.ToString(), this.ItemId);
	}

	// Token: 0x04006E93 RID: 28307
	public MongoID ItemId;
}
