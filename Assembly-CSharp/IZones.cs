using System;
using System.Collections.Generic;
using EFT.Game.Spawning;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001BCA RID: 7114
public interface IZones
{
	// Token: 0x0600D7C5 RID: 55237
	[NotNull]
	IEnumerable<string> ZoneNames(bool canBeSnipe = false);

	// Token: 0x0600D7C6 RID: 55238
	[NotNull]
	ISpawnPoint[] ZoneSpawnPoints(string zoneName);

	// Token: 0x0600D7C7 RID: 55239
	[NotNull]
	ISpawnPoint[] AllZonesSpawnPoints(bool canBeSnipe = false);

	// Token: 0x0600D7C8 RID: 55240
	[CanBeNull]
	Vector3? GetBossPosition(BotZone zone, Vector3? closestBossPos = null);
}
