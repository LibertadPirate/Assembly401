using System;
using System.Collections;
using System.Collections.Generic;
using EFT.Game.Spawning;

// Token: 0x02001BCF RID: 7119
public interface ISpawnPoints : IReadOnlyCollection<ISpawnPoint>, IEnumerable<ISpawnPoint>, IEnumerable
{
	// Token: 0x0600D7E4 RID: 55268
	ISpawnPoint CreateSpawnPoint(SpawnPointParams @params);

	// Token: 0x0600D7E5 RID: 55269
	void DestroySpawnPoint(ISpawnPoint spawnPoint);

	// Token: 0x0600D7E6 RID: 55270
	void Validate();
}
