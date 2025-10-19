using System;

// Token: 0x02000EBD RID: 3773
public interface IBundleLock
{
	// Token: 0x1700103D RID: 4157
	// (get) Token: 0x06007448 RID: 29768
	bool IsLocked { get; }

	// Token: 0x06007449 RID: 29769
	void Lock();

	// Token: 0x0600744A RID: 29770
	void Unlock();
}
