using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000428 RID: 1064
public interface IBossLogic
{
	// Token: 0x14000043 RID: 67
	// (add) Token: 0x060022B4 RID: 8884
	// (remove) Token: 0x060022B5 RID: 8885
	event Action OnPositionsRecalculated;

	// Token: 0x170005B2 RID: 1458
	// (get) Token: 0x060022B6 RID: 8886
	Vector3? PointForBoss { get; }

	// Token: 0x060022B7 RID: 8887
	Dictionary<BotOwner, Vector3> FollowersPositions();

	// Token: 0x060022B8 RID: 8888
	void SetFollowersPositions();

	// Token: 0x060022B9 RID: 8889
	Vector3 GetTargetToLook();
}
