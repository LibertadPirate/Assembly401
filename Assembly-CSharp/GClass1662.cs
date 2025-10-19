using System;

// Token: 0x02000EC6 RID: 3782
public class GClass1662<T> where T : GInterface161
{
	// Token: 0x06007481 RID: 29825 RVA: 0x001C6159 File Offset: 0x001C4359
	public GClass1662(T data)
	{
		this.Data = data;
	}

	// Token: 0x04006455 RID: 25685
	public GClass1662<T>[] Dependencies;

	// Token: 0x04006456 RID: 25686
	public int RefCount;

	// Token: 0x04006457 RID: 25687
	public readonly T Data;
}
