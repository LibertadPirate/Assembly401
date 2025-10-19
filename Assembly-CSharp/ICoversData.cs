using System;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200027B RID: 635
public interface ICoversData
{
	// Token: 0x060010E8 RID: 4328
	CustomNavigationPoint FindClosestPoint(Vector3 dataCenterPos, bool noRestrictions = false, [CanBeNull] Func<GroupPoint, bool> goodFunc = null);

	// Token: 0x060010E9 RID: 4329
	CustomNavigationPoint GetFreeClosePoint(Vector3 pos, float minSDistToEnemy);

	// Token: 0x170003F1 RID: 1009
	// (get) Token: 0x060010EA RID: 4330
	int ConnectionGroupId { get; }

	// Token: 0x170003F2 RID: 1010
	// (get) Token: 0x060010EB RID: 4331
	CustomNavigationPoint LastCustomNavigationPoint { get; }

	// Token: 0x060010EC RID: 4332
	GroupPoint GetClosest(Vector3 center, int connectionGroupId);

	// Token: 0x060010ED RID: 4333
	GroupPoint GetClosestByClosestsVoxeles(Vector3 center);
}
