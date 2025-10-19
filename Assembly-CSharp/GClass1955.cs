using System;
using EFT;

// Token: 0x02001062 RID: 4194
[GAttribute29]
public class GClass1955
{
	// Token: 0x060080AD RID: 32941 RVA: 0x001CD981 File Offset: 0x001CBB81
	public void Deconstruct(out string itemId, out int numberToDestroy, out int numberToPreserve)
	{
		itemId = this.ItemId;
		numberToDestroy = this.NumberToDestroy;
		numberToPreserve = this.NumberToPreserve;
	}

	// Token: 0x04006CC9 RID: 27849
	public MongoID ItemId;

	// Token: 0x04006CCA RID: 27850
	public int NumberToDestroy;

	// Token: 0x04006CCB RID: 27851
	public int NumberToPreserve;
}
