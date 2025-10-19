using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200108D RID: 4237
public class GClass1988 : BaseDescriptorClass
{
	// Token: 0x06008479 RID: 33913 RVA: 0x00488BB0 File Offset: 0x00486DB0
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct154<GClass3432> gstruct2 = GClass3432.Run(player.InventoryController, gstruct.Value, this.Index, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new GClass3504(base.OperationId, player.InventoryController, gstruct2.Value, true);
	}

	// Token: 0x0600847A RID: 33914 RVA: 0x001D043A File Offset: 0x001CE63A
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}, Index: {2}", base.ToString(), this.ItemId, this.Index);
	}

	// Token: 0x04006EB4 RID: 28340
	public string ItemId;

	// Token: 0x04006EB5 RID: 28341
	public EBoundItem Index;
}
