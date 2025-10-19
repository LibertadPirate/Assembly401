using System;
using EFT;

// Token: 0x0200107B RID: 4219
public class GClass1972 : GClass1971
{
	// Token: 0x06008447 RID: 33863 RVA: 0x00487EE8 File Offset: 0x004860E8
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct152<BaseInventoryOperationClass> gstruct = this.InternalOperationDescriptor.ToInventoryOperation(player);
		if (gstruct.Failed)
		{
			return gstruct;
		}
		return new GClass3513(base.OperationId, player.InventoryController, gstruct.Value);
	}
}
