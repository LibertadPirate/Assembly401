using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200107E RID: 4222
public class MoveDescriptorClass : BaseDescriptorClass
{
	// Token: 0x0600844E RID: 33870 RVA: 0x0048801C File Offset: 0x0048621C
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<ItemAddress> gstruct = Player.ToItemAddress(this.From);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct156<ItemAddress> gstruct2 = Player.ToItemAddress(this.To);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		GStruct156<Item> gstruct3 = player.FindItemById(this.ItemId, true, true);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		if (!gstruct.Value.Equals(gstruct3.Value.Parent))
		{
			return new Player.GClass1538(gstruct3.Value, gstruct.Value);
		}
		GStruct156<IEnumerable<DestroyedItemsStruct>> gstruct4 = player.InventoryController.FindDestroyedItems(this.DestroyedItems);
		if (gstruct4.Failed)
		{
			return gstruct4.Error;
		}
		GStruct154<GClass3411> gstruct5 = InteractionsHandlerClass.Move(gstruct3.Value, gstruct2.Value, player.InventoryController, true);
		if (gstruct5.Failed)
		{
			return gstruct5.Error;
		}
		return new MoveOperationClass(base.OperationId, player.InventoryController, gstruct5.Value, gstruct4.Value);
	}

	// Token: 0x0600844F RID: 33871 RVA: 0x001D01B4 File Offset: 0x001CE3B4
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}, From: {2}, To: {3}", new object[]
		{
			base.ToString(),
			this.ItemId,
			this.From,
			this.To
		});
	}

	// Token: 0x04006E8B RID: 28299
	public string ItemId;

	// Token: 0x04006E8C RID: 28300
	public GClass1950 From;

	// Token: 0x04006E8D RID: 28301
	public GClass1950 To;

	// Token: 0x04006E8E RID: 28302
	[GAttribute30]
	public List<GClass1955> DestroyedItems;
}
