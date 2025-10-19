using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000269 RID: 617
public interface IBossToFollow
{
	// Token: 0x170003D0 RID: 976
	// (get) Token: 0x06001050 RID: 4176
	bool NeedProtection { get; }

	// Token: 0x170003D1 RID: 977
	// (get) Token: 0x06001051 RID: 4177
	PatrollingData PatrollingData { get; }

	// Token: 0x170003D2 RID: 978
	// (get) Token: 0x06001052 RID: 4178
	Vector3 PositionOrTargetCover { get; }

	// Token: 0x170003D3 RID: 979
	// (get) Token: 0x06001053 RID: 4179
	Vector3 PositionIfInCover { get; }

	// Token: 0x170003D4 RID: 980
	// (get) Token: 0x06001054 RID: 4180
	Vector3 Position { get; }

	// Token: 0x170003D5 RID: 981
	// (get) Token: 0x06001055 RID: 4181
	float MoveSpeed { get; }

	// Token: 0x170003D6 RID: 982
	// (get) Token: 0x06001056 RID: 4182
	bool IsAI { get; }

	// Token: 0x170003D7 RID: 983
	// (get) Token: 0x06001057 RID: 4183
	List<BotOwner> Followers { get; }

	// Token: 0x170003D8 RID: 984
	// (get) Token: 0x06001058 RID: 4184
	int FollowersTargetCount { get; }

	// Token: 0x170003D9 RID: 985
	// (get) Token: 0x06001059 RID: 4185
	bool IsAlive { get; }

	// Token: 0x0600105A RID: 4186
	void RemoveFollower(BotOwner owner);

	// Token: 0x0600105B RID: 4187
	bool IsMe(IPlayer player);

	// Token: 0x0600105C RID: 4188
	IPlayer Player();

	// Token: 0x0600105D RID: 4189
	EnemyInfo CurEnemy();

	// Token: 0x0600105E RID: 4190
	BotOwner GetFirstFollower(bool withGrenade);

	// Token: 0x0600105F RID: 4191
	PatrolPoint GetPatrolPosByIndex(int botFollowerIndex);

	// Token: 0x06001060 RID: 4192
	ABossLogic GetBossLogic();
}
