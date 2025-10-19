using System;
using System.Collections.Generic;
using EFT.Game.Spawning;
using UnityEngine;

// Token: 0x02001BC5 RID: 7109
public abstract class GClass3581
{
	// Token: 0x0600D7B8 RID: 55224 RVA: 0x00577A34 File Offset: 0x00575C34
	public static void FixSpawnComponents(LoggerClass logger = null)
	{
		BotZone[] array = UnityEngine.Object.FindObjectsOfType<BotZone>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].FixSpawnCode();
		}
		SpawnPointMarker[] array2 = UnityEngine.Object.FindObjectsOfType<SpawnPointMarker>();
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].gameObject.TryAddNavMeshModifier();
		}
	}

	// Token: 0x0600D7B9 RID: 55225 RVA: 0x00577A80 File Offset: 0x00575C80
	public static void FixSpawnCode(this BotZone botZone)
	{
		if (botZone == null)
		{
			return;
		}
		foreach (SpawnPointMarker spawnPointMarker in UnityEngine.Object.FindObjectsOfType<SpawnPointMarker>())
		{
			if (spawnPointMarker.BotZone == botZone)
			{
				botZone.smethod_0(spawnPointMarker);
			}
		}
	}

	// Token: 0x0600D7BA RID: 55226 RVA: 0x00207033 File Offset: 0x00205233
	public static void smethod_0(this BotZone botZone, SpawnPointMarker marker)
	{
		if (botZone.SpawnPointMarkers == null)
		{
			botZone.SpawnPointMarkers = new List<SpawnPointMarker>
			{
				marker
			};
			return;
		}
		if (!botZone.SpawnPointMarkers.Contains(marker))
		{
			botZone.SpawnPointMarkers.Add(marker);
		}
	}
}
