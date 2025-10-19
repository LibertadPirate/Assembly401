using System;

// Token: 0x020000E6 RID: 230
public struct AICoreActionEndStruct
{
	// Token: 0x0600060A RID: 1546 RVA: 0x00179821 File Offset: 0x00177A21
	public AICoreActionEndStruct(bool val = false)
	{
		this.Value = val;
		this.Reason = null;
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x00179831 File Offset: 0x00177A31
	public AICoreActionEndStruct(string reason, bool val = true)
	{
		this.Value = val;
		this.Reason = reason;
	}

	// Token: 0x040005CE RID: 1486
	public bool Value;

	// Token: 0x040005CF RID: 1487
	public string Reason;
}
