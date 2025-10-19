using System;
using EFT.InventoryLogic;

// Token: 0x02001930 RID: 6448
public class GClass1582 : InventoryError
{
	// Token: 0x0600C846 RID: 51270 RVA: 0x001FC14D File Offset: 0x001FA34D
	public GClass1582(Item unexpectedItem, int expectedCount, int foundCount)
	{
		this.Item_0 = unexpectedItem;
		this.Int_0 = expectedCount;
		this.Int_1 = foundCount;
	}

	// Token: 0x0600C847 RID: 51271 RVA: 0x001FC16A File Offset: 0x001FA36A
	public override string ToString()
	{
		return string.Format("Destroyed items count desync. Expected: {0}, Destroyed: {1}\r\n{2}", this.Int_0, this.Int_1, this.Item_0);
	}

	// Token: 0x04009CD3 RID: 40147
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009CD4 RID: 40148
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009CD5 RID: 40149
	[NonSerialized]
	public int Int_1;
}
