using System;

// Token: 0x020017FB RID: 6139
public struct GStruct381
{
	// Token: 0x0600C1B6 RID: 49590 RVA: 0x001F8782 File Offset: 0x001F6982
	public override string ToString()
	{
		return string.Format("Reload: {0}, AmmoIds: {1}", this.Reload, this.AmmoIds);
	}

	// Token: 0x04009996 RID: 39318
	public bool Reload;

	// Token: 0x04009997 RID: 39319
	public string[] AmmoIds;
}
