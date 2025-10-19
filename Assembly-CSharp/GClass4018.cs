using System;
using EFT.Quests;

// Token: 0x02002138 RID: 8504
public class GClass4018
{
	// Token: 0x06010996 RID: 67990 RVA: 0x0022CB19 File Offset: 0x0022AD19
	public bool Compare(float comparer)
	{
		return this.compareMethod.Compare((double)comparer, (double)this.value);
	}

	// Token: 0x0400CBFF RID: 52223
	public ECompareMethod compareMethod;

	// Token: 0x0400CC00 RID: 52224
	public int value;
}
