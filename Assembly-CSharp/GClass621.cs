using System;
using EFT;
using UnityEngine;

// Token: 0x020004BB RID: 1211
public class GClass621
{
	// Token: 0x060028FB RID: 10491 RVA: 0x00191EC5 File Offset: 0x001900C5
	public static void TestMerge()
	{
		LocalBotSettingsProviderClass.LoadByDifficulty(BotDifficulty.normal, WildSpawnType.bossKnight, false, true);
	}

	// Token: 0x060028FC RID: 10492 RVA: 0x00191ED2 File Offset: 0x001900D2
	public static void TestClear()
	{
		GClass619.Clear(WildSpawnType.assault, BotDifficulty.normal);
	}

	// Token: 0x060028FD RID: 10493 RVA: 0x00318FF8 File Offset: 0x003171F8
	public static void AllClear()
	{
		WildSpawnType[] array = (WildSpawnType[])Enum.GetValues(typeof(WildSpawnType));
		BotDifficulty[] array2 = (BotDifficulty[])Enum.GetValues(typeof(BotDifficulty));
		foreach (WildSpawnType role in array)
		{
			foreach (BotDifficulty dif in array2)
			{
				GClass619.Clear(role, dif);
			}
		}
		Debug.LogError("Clear all settins finished");
	}
}
