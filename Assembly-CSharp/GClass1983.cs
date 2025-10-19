using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001086 RID: 4230
public class GClass1983 : BaseDescriptorClass
{
	// Token: 0x06008468 RID: 33896 RVA: 0x004887AC File Offset: 0x004869AC
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<ItemAddress> gstruct = Player.ToItemAddress(this.To);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct156<Item> gstruct2 = player.FindItemById(this.ItemId, true, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		GStruct156<ItemAddress> gstruct3 = Player.ToItemAddress(this.To1);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		GStruct156<Item> gstruct4 = player.FindItemById(this.Item1Id, true, true);
		if (gstruct4.Failed)
		{
			return gstruct4.Error;
		}
		GStruct156<IEnumerable<DestroyedItemsStruct>> gstruct5 = player.InventoryController.FindDestroyedItems(this.DestroyedItems);
		if (gstruct5.Failed)
		{
			return gstruct5.Error;
		}
		GStruct154<GClass3426> gstruct6 = InteractionsHandlerClass.Swap(gstruct2.Value, gstruct.Value, gstruct4.Value, gstruct3.Value, player.InventoryController, true);
		if (gstruct6.Failed)
		{
			return gstruct6.Error;
		}
		return new SwapOperationClass(base.OperationId, player.InventoryController, gstruct6.Value, gstruct5.Value);
	}

	// Token: 0x06008469 RID: 33897 RVA: 0x001D0322 File Offset: 0x001CE522
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}, To: {2}, Item1Id: {3}, To1: {4}", new object[]
		{
			base.ToString(),
			this.ItemId,
			this.To,
			this.Item1Id,
			this.To1
		});
	}

	// Token: 0x04006EA4 RID: 28324
	public string ItemId;

	// Token: 0x04006EA5 RID: 28325
	public GClass1950 To;

	// Token: 0x04006EA6 RID: 28326
	public string Item1Id;

	// Token: 0x04006EA7 RID: 28327
	public GClass1950 To1;

	// Token: 0x04006EA8 RID: 28328
	[GAttribute30]
	public List<GClass1955> DestroyedItems;
}
