using System;

// Token: 0x02002074 RID: 8308
public abstract class GClass2329<T> : GClass2325<T>
{
	// Token: 0x060102B2 RID: 66226 RVA: 0x00227D5E File Offset: 0x00225F5E
	public GClass2329(RagFairClass ragFair) : base(ragFair.TradingSession)
	{
		this.RagFairClass = ragFair;
	}

	// Token: 0x0400C6B7 RID: 50871
	[NonSerialized]
	public RagFairClass RagFairClass;
}
