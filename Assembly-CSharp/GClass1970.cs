using System;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001079 RID: 4217
public class GClass1970 : BaseDescriptorClass
{
	// Token: 0x06008443 RID: 33859 RVA: 0x00487E14 File Offset: 0x00486014
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		GStruct156<Item> gstruct = player.FindItemById(this.ItemId, true, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		FoldableComponent foldableComponent;
		if (!InteractionsHandlerClass.CanFold(gstruct.Value, out foldableComponent))
		{
			if (foldableComponent == null)
			{
				return new Player.GClass1537(gstruct.Value, typeof(FoldableComponent));
			}
			return new GClass1522("Cannot fold item with BlockFolding property");
		}
		else
		{
			if (foldableComponent.Folded == this.Value)
			{
				return new Player.GClass1539(foldableComponent, this.Value);
			}
			GStruct154<GClass3428> gstruct2 = InteractionsHandlerClass.Fold(foldableComponent, this.Value, true);
			if (gstruct2.Failed)
			{
				return gstruct2.Error;
			}
			return new FoldOperationClass(base.OperationId, player.InventoryController, gstruct2.Value);
		}
	}

	// Token: 0x06008444 RID: 33860 RVA: 0x001D013C File Offset: 0x001CE33C
	public override string ToString()
	{
		return base.ToString() + ", ItemId: " + this.ItemId;
	}

	// Token: 0x04006E86 RID: 28294
	public string ItemId;

	// Token: 0x04006E87 RID: 28295
	public bool Value;
}
