using System;

// Token: 0x020017EA RID: 6122
public struct GStruct367
{
	// Token: 0x0600C1A5 RID: 49573 RVA: 0x001F86AD File Offset: 0x001F68AD
	public GStruct367(bool newStatus)
	{
		this.Toggle = true;
		this.Status = newStatus;
	}

	// Token: 0x0600C1A6 RID: 49574 RVA: 0x001F86BD File Offset: 0x001F68BD
	public override string ToString()
	{
		return string.Format("Toggle: {0}, Status: {1}", this.Toggle, this.Status);
	}

	// Token: 0x04009927 RID: 39207
	public bool Toggle;

	// Token: 0x04009928 RID: 39208
	public bool Status;
}
