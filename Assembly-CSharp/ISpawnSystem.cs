using System;
using System.Collections.Generic;
using EFT;
using EFT.Game.Spawning;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001BD1 RID: 7121
public interface ISpawnSystem
{
	// Token: 0x170024F2 RID: 9458
	// (get) Token: 0x0600D7E7 RID: 55271
	LoggerClass Logger { get; }

	// Token: 0x0600D7E8 RID: 55272
	[NotNull]
	ISpawnPoint SelectSpawnPoint(ESpawnCategory category, EPlayerSide side, [CanBeNull] string groupId = null, [CanBeNull] string teamId = null, [CanBeNull] IPlayer person = null, [CanBeNull] string infiltration = null, [CanBeNull] string profileId = null);

	// Token: 0x0600D7E9 RID: 55273
	[NotNull]
	ISpawnPoint SelectPlayerSavageSpawn(ESpawnCategory category, [CanBeNull] string groupId = null, [CanBeNull] string teamId = null, [CanBeNull] IPlayer person = null, [CanBeNull] string zoneName = null, [CanBeNull] string profileId = null);

	// Token: 0x0600D7EA RID: 55274
	[NotNull]
	List<ISpawnPoint> SelectAISpawnPoints([NotNull] BotCreationDataClass profileData, [NotNull] BotZone zone, int maxCount, [CanBeNull] Vector3? closestBossPos = null, ActionIfNotEnoughPoints mode = ActionIfNotEnoughPoints.ReturnNothing, List<BossSpawnerClass.GClass669> spawnProcess = null);

	// Token: 0x0600D7EB RID: 55275
	bool ValidateSpawnPosition(ref Vector3 position, [NotNull] BotZone zone, [NotNull] IPlayer person, [NotNull] BotCreationDataClass data);

	// Token: 0x0600D7EC RID: 55276
	bool CheckFarthestFromOtherPlayers([NotNull] IPlayer player);

	// Token: 0x0600D7ED RID: 55277
	void Dispose();

	// Token: 0x0600D7EE RID: 55278
	void Validate();

	// Token: 0x0600D7EF RID: 55279
	bool IsValidSpawn(ISpawnPoint spawnPoint, [NotNull] BotCreationDataClass profileData, float time);
}
