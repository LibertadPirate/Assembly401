using System;

// Token: 0x020011E8 RID: 4584
public struct GStruct280
{
	// Token: 0x06008FF4 RID: 36852 RVA: 0x001D85B2 File Offset: 0x001D67B2
	public GStruct280(int itemsToPay)
	{
		this.Int_0 = itemsToPay;
		this.Int_1 = 0;
	}

	// Token: 0x06008FF5 RID: 36853 RVA: 0x001D85C2 File Offset: 0x001D67C2
	public bool HasEnough()
	{
		return this.Int_1 >= this.Int_0;
	}

	// Token: 0x06008FF6 RID: 36854 RVA: 0x001D85D5 File Offset: 0x001D67D5
	public void Add(int count)
	{
		this.Int_1 += count;
	}

	// Token: 0x040078E2 RID: 30946
	[NonSerialized]
	public int Int_0;

	// Token: 0x040078E3 RID: 30947
	[NonSerialized]
	public int Int_1;
}
