using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200106E RID: 4206
public class GClass1959 : BaseDescriptorClass
{
	// Token: 0x06008422 RID: 33826 RVA: 0x00487900 File Offset: 0x00485B00
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		GStruct154<GClass3431> gstruct2 = GClass3431.Run(player.InventoryController, gstruct.Value, this.Index, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new GClass3483(base.OperationId, player.InventoryController, gstruct2.Value);
	}

	// Token: 0x06008423 RID: 33827 RVA: 0x001CFF97 File Offset: 0x001CE197
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}, Index: {2}", base.ToString(), this.ItemId, this.Index);
	}

	// Token: 0x04006E71 RID: 28273
	public string ItemId;

	// Token: 0x04006E72 RID: 28274
	public EBoundItem Index;
}
