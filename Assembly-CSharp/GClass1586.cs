using System;
using EFT.InventoryLogic;

// Token: 0x02001934 RID: 6452
public class GClass1586 : InventoryError
{
	// Token: 0x0600C850 RID: 51280 RVA: 0x001FC1E1 File Offset: 0x001FA3E1
	public GClass1586(Item item, StackSlot stackSlot, int maxAllowedCount)
	{
		this.Item_0 = item;
		this.StackSlot_0 = stackSlot;
		this.Int_0 = maxAllowedCount;
	}

	// Token: 0x0600C851 RID: 51281 RVA: 0x00553340 File Offset: 0x00551540
	public override string ToString()
	{
		string[] array = new string[7];
		int num = 0;
		Item item_ = this.Item_0;
		array[num] = ((item_ != null) ? item_.ToString() : null);
		array[1] = " has too large stack count ";
		array[2] = this.Item_0.StackObjectsCount.ToString();
		array[3] = " when ";
		int num2 = 4;
		StackSlot stackSlot_ = this.StackSlot_0;
		array[num2] = ((stackSlot_ != null) ? stackSlot_.ToString() : null);
		array[5] = " only allows ";
		int num3 = 6;
		int int_ = this.Int_0;
		array[num3] = int_.ToString();
		return string.Concat(array);
	}

	// Token: 0x04009CE1 RID: 40161
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009CE2 RID: 40162
	[NonSerialized]
	public StackSlot StackSlot_0;

	// Token: 0x04009CE3 RID: 40163
	[NonSerialized]
	public int Int_0;
}
