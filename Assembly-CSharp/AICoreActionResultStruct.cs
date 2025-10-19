using System;

// Token: 0x020000E7 RID: 231
public struct AICoreActionResultStruct<T, U> where U : GClass26
{
	// Token: 0x0600060C RID: 1548 RVA: 0x00179841 File Offset: 0x00177A41
	public AICoreActionResultStruct(T action, string reason, U paramsData = default(U))
	{
		this.Action = action;
		this.Reason = reason;
		this.Data = paramsData;
	}

	// Token: 0x040005D0 RID: 1488
	public T Action;

	// Token: 0x040005D1 RID: 1489
	public string Reason;

	// Token: 0x040005D2 RID: 1490
	public U Data;
}
