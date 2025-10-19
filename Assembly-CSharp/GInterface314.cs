using System;

// Token: 0x020016C5 RID: 5829
public interface GInterface314
{
	// Token: 0x17001D38 RID: 7480
	// (get) Token: 0x0600B75D RID: 46941
	bool CanMove { get; }

	// Token: 0x0600B75E RID: 46942
	void Recalculate(float velocityThreshold);

	// Token: 0x0600B75F RID: 46943
	void TryUnlock();

	// Token: 0x0600B760 RID: 46944
	void Reset();
}
