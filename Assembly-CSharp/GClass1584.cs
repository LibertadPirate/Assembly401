using System;
using EFT.InventoryLogic;

// Token: 0x02001932 RID: 6450
public class GClass1584 : InventoryError
{
	// Token: 0x0600C84B RID: 51275 RVA: 0x001FC1A8 File Offset: 0x001FA3A8
	public GClass1584(Item item, StackSlot stackSlot)
	{
		this.Item_0 = item;
		this.StackSlot_0 = stackSlot;
	}

	// Token: 0x0600C84C RID: 51276 RVA: 0x00553224 File Offset: 0x00551424
	public override string ToString()
	{
		string[] array = new string[5];
		array[0] = "Cannot add ";
		int num = 1;
		Item item_ = this.Item_0;
		array[num] = ((item_ != null) ? item_.ToString() : null);
		array[2] = " to ";
		int num2 = 3;
		StackSlot stackSlot_ = this.StackSlot_0;
		array[num2] = ((stackSlot_ != null) ? stackSlot_.ToString() : null);
		array[4] = ". It's already there";
		return string.Concat(array);
	}

	// Token: 0x04009CDD RID: 40157
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009CDE RID: 40158
	[NonSerialized]
	public StackSlot StackSlot_0;
}
