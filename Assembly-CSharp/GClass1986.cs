using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200108B RID: 4235
public class GClass1986 : BaseDescriptorClass
{
	// Token: 0x06008473 RID: 33907 RVA: 0x00488A38 File Offset: 0x00486C38
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		TogglableComponent itemComponent = gstruct.Value.GetItemComponent<TogglableComponent>();
		if (itemComponent == null)
		{
			return new Player.GClass1537(gstruct.Value, typeof(TogglableComponent));
		}
		if (itemComponent.On == this.Value)
		{
			return new Player.GClass1539(itemComponent, this.Value);
		}
		GStruct154<GClass3430> gstruct2 = itemComponent.Set(this.Value, true, false);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		return new Class2500(base.OperationId, player.InventoryController, gstruct2.Value, player);
	}

	// Token: 0x06008474 RID: 33908 RVA: 0x001D03D7 File Offset: 0x001CE5D7
	public override string ToString()
	{
		return base.ToString() + ", ItemId: " + this.ItemId;
	}

	// Token: 0x04006EAF RID: 28335
	public string ItemId;

	// Token: 0x04006EB0 RID: 28336
	public bool Value;
}
