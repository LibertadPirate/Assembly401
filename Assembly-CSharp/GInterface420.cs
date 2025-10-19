using System;

// Token: 0x02001A6B RID: 6763
public interface GInterface420
{
	// Token: 0x17002312 RID: 8978
	// (get) Token: 0x0600CE2B RID: 52779
	int Health { get; }

	// Token: 0x0600CE2C RID: 52780
	void RemoveBleeding();

	// Token: 0x0600CE2D RID: 52781
	void RestoreHealth(int restoreHealthAmount);
}
