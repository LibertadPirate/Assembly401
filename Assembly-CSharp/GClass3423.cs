using System;

// Token: 0x02001AA7 RID: 6823
public class GClass3423 : GClass3422, GInterface425, GInterface424, IRaiseEvents, IRollback, IExecute
{
	// Token: 0x17002387 RID: 9095
	// (get) Token: 0x0600D06D RID: 53357 RVA: 0x00200FE5 File Offset: 0x001FF1E5
	public DestroyedItemsStruct DestroyedItemsStruct
	{
		get
		{
			return this.DestroyedItemsStruct_1;
		}
	}

	// Token: 0x0600D06E RID: 53358 RVA: 0x00200FED File Offset: 0x001FF1ED
	public GClass3423(GClass3422 result, int itemsToPreserve) : base(result)
	{
		this.DestroyedItemsStruct_1 = new DestroyedItemsStruct(this.Item_0, base.Count, itemsToPreserve);
	}

	// Token: 0x0400A1B9 RID: 41401
	[NonSerialized]
	public DestroyedItemsStruct DestroyedItemsStruct_1;
}
