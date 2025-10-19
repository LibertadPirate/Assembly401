using System;
using System.Collections.Generic;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000590 RID: 1424
public interface IGetProfileData
{
	// Token: 0x06002E5E RID: 11870
	bool TryGetRole(out WildSpawnType role, out BotDifficulty difficulty);

	// Token: 0x06002E5F RID: 11871
	[CanBeNull]
	Profile ChooseProfile(List<Profile> profiles2Select, bool withDelete);

	// Token: 0x06002E60 RID: 11872
	WaveInfoClass[] PrepareToLoadBackend(int count);

	// Token: 0x06002E61 RID: 11873
	bool IsValidSpawnType(WildSpawnType wildSpawnType);

	// Token: 0x170007EC RID: 2028
	// (get) Token: 0x06002E62 RID: 11874
	EPlayerSide? Side { get; }

	// Token: 0x06002E63 RID: 11875
	string GetDebugLocalName();

	// Token: 0x170007ED RID: 2029
	// (get) Token: 0x06002E64 RID: 11876
	// (set) Token: 0x06002E65 RID: 11877
	BotSpawnParams SpawnParams { get; set; }

	// Token: 0x06002E66 RID: 11878
	string GetDebugData();

	// Token: 0x06002E67 RID: 11879
	bool ShallChooseByData();

	// Token: 0x06002E68 RID: 11880
	bool IsBossOrFollowerByTime();

	// Token: 0x06002E69 RID: 11881
	bool IsZeroWave();

	// Token: 0x06002E6A RID: 11882
	bool IsBossOrFollower();

	// Token: 0x06002E6B RID: 11883
	bool IsSpawnOnStart();

	// Token: 0x06002E6C RID: 11884
	bool CanAtZoneByType(BotZone botZone, ZoneLeaveControllerClass botsControllerZonesLeaveController);

	// Token: 0x170007EE RID: 2030
	// (get) Token: 0x06002E6D RID: 11885
	bool KeepZoneOnSpawn { get; }
}
