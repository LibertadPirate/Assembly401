using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200108A RID: 4234
public class ThrowDescriptorClass : BaseDescriptorClass
{
	// Token: 0x06008470 RID: 33904 RVA: 0x00488984 File Offset: 0x00486B84
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct156<IEnumerable<DestroyedItemsStruct>> gstruct2 = player.InventoryController.FindDestroyedItems(this.DestroyedItems);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		GStruct154<GClass3406> gstruct3 = InteractionsHandlerClass.Throw(gstruct.Value, player.InventoryController, true);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		return new ThrowOperationClass(base.OperationId, player.InventoryController, gstruct3.Value, gstruct2.Value, player, this.DownDirection);
	}

	// Token: 0x06008471 RID: 33905 RVA: 0x001D03AC File Offset: 0x001CE5AC
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}, DownDirection: {2}", base.ToString(), this.ItemId, this.DownDirection);
	}

	// Token: 0x04006EAC RID: 28332
	public string ItemId;

	// Token: 0x04006EAD RID: 28333
	public bool DownDirection;

	// Token: 0x04006EAE RID: 28334
	[GAttribute30]
	public List<GClass1955> DestroyedItems;
}
