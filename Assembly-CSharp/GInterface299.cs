using System;
using UnityEngine;

// Token: 0x02001651 RID: 5713
public interface GInterface299
{
	// Token: 0x17001CA9 RID: 7337
	// (get) Token: 0x0600B578 RID: 46456
	Collider TargetCollider { get; }

	// Token: 0x17001CAA RID: 7338
	// (get) Token: 0x0600B579 RID: 46457
	float MainObstacleLength { get; }

	// Token: 0x17001CAB RID: 7339
	// (get) Token: 0x0600B57A RID: 46458
	float MainObstacleHeight { get; }

	// Token: 0x17001CAC RID: 7340
	// (get) Token: 0x0600B57B RID: 46459
	float DistanceToMainObstacle { get; }

	// Token: 0x17001CAD RID: 7341
	// (get) Token: 0x0600B57C RID: 46460
	float BehindObstacleRatio { get; }

	// Token: 0x17001CAE RID: 7342
	// (get) Token: 0x0600B57D RID: 46461
	float? MinRoofHeight { get; }

	// Token: 0x17001CAF RID: 7343
	// (get) Token: 0x0600B57E RID: 46462
	bool IsTerrain { get; }

	// Token: 0x0600B57F RID: 46463
	void CalculateSurface(GStruct321 data);
}
