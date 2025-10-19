using System;

// Token: 0x0200126A RID: 4714
public abstract class GClass2326<T> : GClass2325<T>
{
	// Token: 0x0600960A RID: 38410 RVA: 0x001DB9F9 File Offset: 0x001D9BF9
	public GClass2326(ITraderInteractions trading, string traderId) : base(trading)
	{
		this.String_0 = traderId;
	}

	// Token: 0x04007BD3 RID: 31699
	[NonSerialized]
	public string String_0;
}
