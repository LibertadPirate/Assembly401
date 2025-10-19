using System;
using UnityEngine;

// Token: 0x02001548 RID: 5448
public interface Interface14 : IDisposable
{
	// Token: 0x17001A45 RID: 6725
	// (get) Token: 0x0600ACFA RID: 44282
	Camera Camera { get; }

	// Token: 0x0600ACFB RID: 44283
	void OnPreCull();
}
