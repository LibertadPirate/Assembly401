using System;
using EFT;

// Token: 0x020017F8 RID: 6136
public struct GStruct378
{
	// Token: 0x0600C1B3 RID: 49587 RVA: 0x0053FC70 File Offset: 0x0053DE70
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}, {8}: {9}", new object[]
		{
			"Id",
			this.Id,
			"Status",
			this.Status,
			"Error",
			this.Error,
			"InventoryHashSum",
			this.InventoryHashSum,
			"BadBeforeExecuting",
			this.BadBeforeExecuting
		});
	}

	// Token: 0x0400997F RID: 39295
	public ushort Id;

	// Token: 0x04009980 RID: 39296
	public EOperationStatus Status;

	// Token: 0x04009981 RID: 39297
	public string Error;

	// Token: 0x04009982 RID: 39298
	public int InventoryHashSum;

	// Token: 0x04009983 RID: 39299
	public bool BadBeforeExecuting;
}
