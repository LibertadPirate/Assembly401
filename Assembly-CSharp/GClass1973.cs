using System;
using EFT;

// Token: 0x0200107C RID: 4220
public class GClass1973 : GClass1971
{
	// Token: 0x06008449 RID: 33865 RVA: 0x00487F2C File Offset: 0x0048612C
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct152<BaseInventoryOperationClass> gstruct = this.InternalOperationDescriptor.ToInventoryOperation(player);
		if (gstruct.Failed)
		{
			return gstruct;
		}
		return new GClass3514(base.OperationId, player.InventoryController, gstruct.Value);
	}
}
