using System;
using System.Runtime.CompilerServices;
using EFT.Game.Spawning;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001BE0 RID: 7136
public abstract class SpawnSystemCreatorClass
{
	// Token: 0x0600D868 RID: 55400 RVA: 0x002074EE File Offset: 0x002056EE
	[NotNull]
	public static ISpawnSystem CreateSpawnSystem(SpawnSettingsStruct settings, [NotNull] Func<float> time, [NotNull] IPlayersCollection players, [NotNull] IZones zones, [NotNull] ISpawnPoints spawnPoints)
	{
		return new SpawnSystemClass(settings, time, players, zones, spawnPoints);
	}

	// Token: 0x0600D869 RID: 55401 RVA: 0x002074FB File Offset: 0x002056FB
	[NotNull]
	public static ISpawnSystem CreateSpawnSystem([NotNull] Func<float> time, [NotNull] IPlayersCollection players, [NotNull] IZones zones, [NotNull] ISpawnPoints spawnPoints)
	{
		return SpawnSystemCreatorClass.CreateSpawnSystem(SpawnSettingsStruct.CreateDefault(), time, players, zones, spawnPoints);
	}

	// Token: 0x0600D86A RID: 55402 RVA: 0x0057B350 File Offset: 0x00579550
	[NotNull]
	public static ISpawnSystem CreateSpawnSystem([NotNull] IPlayersCollection players, [NotNull] IZones zones, [NotNull] ISpawnPoints spawnPoints)
	{
		SpawnSettingsStruct settings = SpawnSettingsStruct.CreateDefault();
		Func<float> time = new Func<float>(SpawnSystemCreatorClass.Class2560.class2560_0.method_0);
		return SpawnSystemCreatorClass.CreateSpawnSystem(settings, time, players, zones, spawnPoints);
	}

	// Token: 0x0200328E RID: 12942
	[CompilerGenerated]
	[Serializable]
	public class Class2560
	{
		// Token: 0x060144E1 RID: 83169 RVA: 0x00254DD0 File Offset: 0x00252FD0
		public float method_0()
		{
			return Time.time;
		}

		// Token: 0x04010F7E RID: 69502
		public static readonly SpawnSystemCreatorClass.Class2560 class2560_0 = new SpawnSystemCreatorClass.Class2560();

		// Token: 0x04010F7F RID: 69503
		public static Func<float> func_0;
	}
}
