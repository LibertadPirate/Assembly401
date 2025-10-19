using System;
using UnityEngine;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BCC RID: 7116
	public interface ISpawnPoint : IPositionPoint
	{
		// Token: 0x170024E4 RID: 9444
		// (get) Token: 0x0600D7CB RID: 55243
		string Id { get; }

		// Token: 0x170024E5 RID: 9445
		// (get) Token: 0x0600D7CC RID: 55244
		string Name { get; }

		// Token: 0x170024E6 RID: 9446
		// (get) Token: 0x0600D7CD RID: 55245
		// (set) Token: 0x0600D7CE RID: 55246
		bool SpawnBlocked { get; set; }

		// Token: 0x170024E7 RID: 9447
		// (get) Token: 0x0600D7CF RID: 55247
		Vector3 Position { get; }

		// Token: 0x170024E8 RID: 9448
		// (get) Token: 0x0600D7D0 RID: 55248
		Quaternion Rotation { get; }

		// Token: 0x170024E9 RID: 9449
		// (get) Token: 0x0600D7D1 RID: 55249
		EPlayerSideMask Sides { get; }

		// Token: 0x170024EA RID: 9450
		// (get) Token: 0x0600D7D2 RID: 55250
		ESpawnCategoryMask Categories { get; }

		// Token: 0x170024EB RID: 9451
		// (get) Token: 0x0600D7D3 RID: 55251
		string Infiltration { get; }

		// Token: 0x170024EC RID: 9452
		// (get) Token: 0x0600D7D4 RID: 55252
		string BotZoneName { get; }

		// Token: 0x170024ED RID: 9453
		// (get) Token: 0x0600D7D5 RID: 55253
		bool IsSnipeZone { get; }

		// Token: 0x170024EE RID: 9454
		// (get) Token: 0x0600D7D6 RID: 55254
		float DelayToCanSpawnSec { get; }

		// Token: 0x170024EF RID: 9455
		// (get) Token: 0x0600D7D7 RID: 55255
		// (set) Token: 0x0600D7D8 RID: 55256
		float NextBornTime { get; set; }

		// Token: 0x170024F0 RID: 9456
		// (get) Token: 0x0600D7D9 RID: 55257
		// (set) Token: 0x0600D7DA RID: 55258
		int CorePointId { get; set; }

		// Token: 0x170024F1 RID: 9457
		// (get) Token: 0x0600D7DB RID: 55259
		ISpawnPointCollider Collider { get; }

		// Token: 0x0600D7DC RID: 55260
		float CalcMultiSpawnDelay(float additionalDelay, BotCreationDataClass creationData);

		// Token: 0x0600D7DD RID: 55261
		void Dispose();

		// Token: 0x0600D7DE RID: 55262
		bool IsNotCollidedArtillery(ServerShellingControllerClass artilleryShelling);

		// Token: 0x0600D7DF RID: 55263
		bool IsInPlayersIndividualLimits(BotCreationDataClass creationData);

		// Token: 0x0600D7E0 RID: 55264
		void IncreaseUsedPlayerSpawnsForNearestPlayer(BotCreationDataClass creationData);
	}
}
