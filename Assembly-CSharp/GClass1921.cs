using System;

// Token: 0x02001041 RID: 4161
[GAttribute29]
public class GClass1921
{
	// Token: 0x06008079 RID: 32889 RVA: 0x001CD7A0 File Offset: 0x001CB9A0
	public void Deconstruct(out InventoryDescriptorClass item, out GClass1950 address)
	{
		item = this.Item;
		address = this.Address;
	}

	// Token: 0x04006C7A RID: 27770
	public GClass1950 Address;

	// Token: 0x04006C7B RID: 27771
	public InventoryDescriptorClass Item;
}
