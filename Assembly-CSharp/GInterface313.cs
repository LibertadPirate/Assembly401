using System;
using UnityEngine;

// Token: 0x020016C1 RID: 5825
public interface GInterface313
{
	// Token: 0x17001D34 RID: 7476
	// (get) Token: 0x0600B746 RID: 46918
	Vector3 Velocity { get; }

	// Token: 0x17001D35 RID: 7477
	// (get) Token: 0x0600B747 RID: 46919
	Vector3 Acceleration { get; }

	// Token: 0x17001D36 RID: 7478
	// (get) Token: 0x0600B748 RID: 46920
	Vector3 NormalizedDirection { get; }

	// Token: 0x0600B749 RID: 46921
	void Tick();
}
