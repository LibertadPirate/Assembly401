using System;

// Token: 0x02002077 RID: 8311
public readonly struct GStruct451
{
	// Token: 0x060102B7 RID: 66231 RVA: 0x00227D9E File Offset: 0x00225F9E
	public GStruct451(RagFairClass.EUpdatePagesStatus updatePagesStatus)
	{
		this.UpdatePagesStatus = updatePagesStatus;
		this.Count = 0;
		this.SelectedCategory = string.Empty;
	}

	// Token: 0x060102B8 RID: 66232 RVA: 0x00227DB9 File Offset: 0x00225FB9
	public GStruct451(RagFairClass.EUpdatePagesStatus updatePagesStatus, string category)
	{
		this.UpdatePagesStatus = updatePagesStatus;
		this.Count = 0;
		this.SelectedCategory = category;
	}

	// Token: 0x060102B9 RID: 66233 RVA: 0x00227DD0 File Offset: 0x00225FD0
	public GStruct451(int count, string category)
	{
		this.Count = count;
		this.SelectedCategory = category;
		this.UpdatePagesStatus = RagFairClass.EUpdatePagesStatus.Default;
	}

	// Token: 0x0400C6BB RID: 50875
	public readonly int Count;

	// Token: 0x0400C6BC RID: 50876
	public readonly string SelectedCategory;

	// Token: 0x0400C6BD RID: 50877
	public readonly RagFairClass.EUpdatePagesStatus UpdatePagesStatus;
}
