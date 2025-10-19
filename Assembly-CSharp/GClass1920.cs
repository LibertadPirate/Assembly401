using System;
using System.Collections.Generic;

// Token: 0x02001040 RID: 4160
[GAttribute29]
public class GClass1920
{
	// Token: 0x06008077 RID: 32887 RVA: 0x001CD782 File Offset: 0x001CB982
	public GClass1920()
	{
	}

	// Token: 0x06008078 RID: 32888 RVA: 0x001CD78A File Offset: 0x001CB98A
	public GClass1920(byte slotNumber, List<InventoryDescriptorClass> containedItems)
	{
		this.SlotNumber = slotNumber;
		this.ContainedItems = containedItems;
	}

	// Token: 0x04006C78 RID: 27768
	public byte SlotNumber;

	// Token: 0x04006C79 RID: 27769
	public List<InventoryDescriptorClass> ContainedItems;
}
