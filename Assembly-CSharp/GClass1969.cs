using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001078 RID: 4216
public class GClass1969 : BaseDescriptorClass
{
	// Token: 0x06008440 RID: 33856 RVA: 0x00487DA0 File Offset: 0x00485FA0
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, false, false);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		FaceShieldComponent itemComponent = gstruct.Value.GetItemComponent<FaceShieldComponent>();
		if (itemComponent == null)
		{
			return new Player.GClass1537(gstruct.Value, typeof(FaceShieldComponent));
		}
		return new GClass3511(base.OperationId, player.InventoryController, itemComponent);
	}

	// Token: 0x06008441 RID: 33857 RVA: 0x001D0117 File Offset: 0x001CE317
	public override string ToString()
	{
		return string.Format("{0}, ItemId: {1}", base.ToString(), this.ItemId);
	}

	// Token: 0x04006E85 RID: 28293
	public MongoID ItemId;
}
