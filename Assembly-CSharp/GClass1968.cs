using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001077 RID: 4215
public class GClass1968 : BaseDescriptorClass
{
	// Token: 0x0600843D RID: 33853 RVA: 0x00487D44 File Offset: 0x00485F44
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		return new ExamineOperationClass(base.OperationId, player.InventoryController, player.Profile, gstruct.Value);
	}

	// Token: 0x0600843E RID: 33854 RVA: 0x001D00F7 File Offset: 0x001CE2F7
	public override string ToString()
	{
		return base.ToString() + ", ItemId: " + this.ItemId;
	}

	// Token: 0x04006E84 RID: 28292
	public string ItemId;
}
