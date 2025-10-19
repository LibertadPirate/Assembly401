using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200106D RID: 4205
public class ApplyKeyDescriptorClass : BaseDescriptorClass
{
	// Token: 0x0600841F RID: 33823 RVA: 0x00487808 File Offset: 0x00485A08
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		KeyComponent itemComponent = gstruct.Value.GetItemComponent<KeyComponent>();
		if (itemComponent == null)
		{
			return new Player.GClass1537(gstruct.Value, typeof(KeyComponent));
		}
		GStruct156<Item> gstruct2 = player.FindItemById(this.TargetItemId, true, true);
		if (gstruct2.Failed)
		{
			return gstruct2.Error;
		}
		LockableComponent itemComponent2 = gstruct2.Value.GetItemComponent<LockableComponent>();
		if (itemComponent2 == null)
		{
			return new Player.GClass1537(gstruct2.Value, typeof(LockableComponent));
		}
		GStruct154<GClass3427> gstruct3 = itemComponent2.ApplyKey(itemComponent, player.InventoryController, true);
		if (gstruct3.Failed)
		{
			return gstruct3.Error;
		}
		return new ApplyKeyOperationClass(base.OperationId, player.InventoryController, gstruct3.Value);
	}

	// Token: 0x06008420 RID: 33824 RVA: 0x001CFF57 File Offset: 0x001CE157
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			base.ToString(),
			", ItemId: ",
			this.ItemId,
			", TargetItemId: ",
			this.TargetItemId
		});
	}

	// Token: 0x04006E6F RID: 28271
	public string ItemId;

	// Token: 0x04006E70 RID: 28272
	public string TargetItemId;
}
