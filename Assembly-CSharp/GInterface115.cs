using System;
using Koenigz.PerfectCulling;
using UnityEngine;

// Token: 0x02000BD0 RID: 3024
public interface GInterface115
{
	// Token: 0x17000D80 RID: 3456
	// (get) Token: 0x06005E43 RID: 24131
	string Name { get; }

	// Token: 0x06005E44 RID: 24132
	void InitializeSamplingProvider();

	// Token: 0x06005E45 RID: 24133
	bool IsSamplingPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos);
}
