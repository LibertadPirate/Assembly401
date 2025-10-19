using System;

// Token: 0x0200103B RID: 4155
[GAttribute29]
public class GClass1915
{
	// Token: 0x0600806E RID: 32878 RVA: 0x001CD6EF File Offset: 0x001CB8EF
	public GClass1915()
	{
	}

	// Token: 0x0600806F RID: 32879 RVA: 0x001CD6F7 File Offset: 0x001CB8F7
	public GClass1915(byte slotNumber, InventoryDescriptorClass containedItem)
	{
		this.SlotNumber = slotNumber;
		this.ContainedItem = containedItem;
	}

	// Token: 0x04006C64 RID: 27748
	public byte SlotNumber;

	// Token: 0x04006C65 RID: 27749
	public InventoryDescriptorClass ContainedItem;
}
