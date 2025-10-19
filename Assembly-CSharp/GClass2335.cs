using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001274 RID: 4724
public class GClass2335
{
	// Token: 0x170016A6 RID: 5798
	// (get) Token: 0x0600967F RID: 38527 RVA: 0x001DBFE2 File Offset: 0x001DA1E2
	[JsonIgnore]
	public int IntCount
	{
		get
		{
			return (int)Math.Ceiling(this.count);
		}
	}

	// Token: 0x04007C07 RID: 31751
	public string _tpl;

	// Token: 0x04007C08 RID: 31752
	public double count;

	// Token: 0x04007C09 RID: 31753
	public int level;

	// Token: 0x04007C0A RID: 31754
	public EDogtagExchangeSide side;

	// Token: 0x04007C0B RID: 31755
	public bool onlyFunctional;
}
