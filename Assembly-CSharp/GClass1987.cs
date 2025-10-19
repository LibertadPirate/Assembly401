using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200108C RID: 4236
public class GClass1987 : BaseDescriptorClass
{
	// Token: 0x06008476 RID: 33910 RVA: 0x00488AFC File Offset: 0x00486CFC
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct156<Item> gstruct2 = player.FindItemById(this.Item1Id, true, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		GStruct154<GClass3425> gstruct3 = InteractionsHandlerClass.TransferExact(gstruct.Value, this.Count, gstruct2.Value, player.InventoryController, true);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		return new TransferOperationClass(base.OperationId, player.InventoryController, gstruct3.Value);
	}

	// Token: 0x06008477 RID: 33911 RVA: 0x001D03F7 File Offset: 0x001CE5F7
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}, Item1Id: {2}, Count: {3}", new object[]
		{
			base.ToString(),
			this.ItemId,
			this.Item1Id,
			this.Count
		});
	}

	// Token: 0x04006EB1 RID: 28337
	public string ItemId;

	// Token: 0x04006EB2 RID: 28338
	public string Item1Id;

	// Token: 0x04006EB3 RID: 28339
	public int Count;
}
