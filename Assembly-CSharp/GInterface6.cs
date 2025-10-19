using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000256 RID: 598
public interface GInterface6
{
	// Token: 0x06000F1C RID: 3868
	void SupressRequestTaken();

	// Token: 0x06000F1D RID: 3869
	bool CanStartSuppress();

	// Token: 0x06000F1E RID: 3870
	Dictionary<BotOwner, Vector3> FollowersPositions();

	// Token: 0x06000F1F RID: 3871
	bool ISeeEnemy();

	// Token: 0x06000F20 RID: 3872
	void SetHaveGoodCover(BotOwner owner, bool haveGoodCover);

	// Token: 0x06000F21 RID: 3873
	bool TooManyEnemies();

	// Token: 0x14000019 RID: 25
	// (add) Token: 0x06000F22 RID: 3874
	// (remove) Token: 0x06000F23 RID: 3875
	event Action OnThrowRequest;

	// Token: 0x170003A6 RID: 934
	// (get) Token: 0x06000F24 RID: 3876
	bool EnoughtHaveGoodCovers { get; }

	// Token: 0x170003A7 RID: 935
	// (get) Token: 0x06000F25 RID: 3877
	Vector3 LootPosition { get; }

	// Token: 0x170003A8 RID: 936
	// (get) Token: 0x06000F26 RID: 3878
	bool ShallAttack { get; }

	// Token: 0x06000F27 RID: 3879
	Vector3 GetTargetToLook();

	// Token: 0x06000F28 RID: 3880
	bool IsRunning();

	// Token: 0x06000F29 RID: 3881
	void SetWannaFight();

	// Token: 0x06000F2A RID: 3882
	bool IsNearLoot(EnemyInfo enemy);
}
