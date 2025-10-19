using System;

// Token: 0x02001758 RID: 5976
public class GClass2895 : GClass2894, IDisposable
{
	// Token: 0x0600BBF3 RID: 48115 RVA: 0x001F4742 File Offset: 0x001F2942
	public GClass2895(int capacity) : base(capacity)
	{
	}

	// Token: 0x0600BBF4 RID: 48116 RVA: 0x001F474B File Offset: 0x001F294B
	public void Dispose()
	{
		GClass2898.Return(this);
	}
}
