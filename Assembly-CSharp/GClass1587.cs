using System;
using EFT.InventoryLogic;

// Token: 0x02001935 RID: 6453
public class GClass1587 : InventoryError
{
	// Token: 0x0600C852 RID: 51282 RVA: 0x001FC1FE File Offset: 0x001FA3FE
	public GClass1587(Item item, StackSlot stackSlot)
	{
		this.Item_0 = item;
		this.String_0 = this.Item_0.Id;
		this.StackSlot_0 = stackSlot;
	}

	// Token: 0x0600C853 RID: 51283 RVA: 0x001FC225 File Offset: 0x001FA425
	public GClass1587(string itemId, StackSlot stackSlot)
	{
		this.String_0 = itemId;
		this.StackSlot_0 = stackSlot;
	}

	// Token: 0x0600C854 RID: 51284 RVA: 0x001FC23B File Offset: 0x001FA43B
	public override string ToString()
	{
		string format = "Cannot remove {0} from {1} because it's not there. Actually it's at {2}";
		Item item_ = this.Item_0;
		string arg;
		if (item_ != null)
		{
			if ((arg = item_.ToString()) != null)
			{
				goto IL_21;
			}
		}
		arg = this.String_0;
		IL_21:
		object stackSlot_ = this.StackSlot_0;
		Item item_2 = this.Item_0;
		return string.Format(format, arg, stackSlot_, (item_2 != null) ? item_2.Parent : null);
	}

	// Token: 0x04009CE4 RID: 40164
	[NonSerialized]
	public string String_0;

	// Token: 0x04009CE5 RID: 40165
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009CE6 RID: 40166
	[NonSerialized]
	public StackSlot StackSlot_0;
}
