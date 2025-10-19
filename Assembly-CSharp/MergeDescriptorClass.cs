using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200107D RID: 4221
public class MergeDescriptorClass : BaseDescriptorClass
{
	// Token: 0x0600844B RID: 33867 RVA: 0x00487F70 File Offset: 0x00486170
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
		GStruct154<GClass3417> gstruct3 = InteractionsHandlerClass.Merge(gstruct.Value, gstruct2.Value, player.InventoryController, true);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		return new MergeOperationClass(base.OperationId, player.InventoryController, gstruct3.Value);
	}

	// Token: 0x0600844C RID: 33868 RVA: 0x001D0174 File Offset: 0x001CE374
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			base.ToString(),
			", ItemId: ",
			this.ItemId,
			", Item1Id: ",
			this.Item1Id
		});
	}

	// Token: 0x04006E89 RID: 28297
	public string ItemId;

	// Token: 0x04006E8A RID: 28298
	public string Item1Id;
}
