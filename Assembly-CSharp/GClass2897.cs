using System;

// Token: 0x0200175B RID: 5979
public class GClass2897 : GClass2896, IDisposable
{
	// Token: 0x0600BBFD RID: 48125 RVA: 0x001F47D2 File Offset: 0x001F29D2
	public GClass2897(int capacity) : base(capacity)
	{
	}

	// Token: 0x0600BBFE RID: 48126 RVA: 0x001F47DB File Offset: 0x001F29DB
	public void Dispose()
	{
		GClass2899.Return(this);
	}
}
