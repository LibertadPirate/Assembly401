using System;
using System.Collections.Generic;
using EFT;

// Token: 0x020001E2 RID: 482
public class GClass405
{
	// Token: 0x06000B24 RID: 2852 RVA: 0x0017D079 File Offset: 0x0017B279
	public GClass405()
	{
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x002935EC File Offset: 0x002917EC
	public GClass405(DebugBotData debugBotData)
	{
		this.autoRespawn = debugBotData.autoRespawn;
		this.useStartWaves = debugBotData.UseDebugWawes;
		this.badVision = debugBotData.BadVision;
		this.badHearing = debugBotData.BadHearing;
		this.respawnCount = debugBotData.respawnCount;
		this.StartWaves = debugBotData.StartWaves;
		this.BossStartWaves = debugBotData.BossStartWaves;
		this.useThisData = debugBotData.useThisData;
		this.evenlyDistribute = debugBotData.evenlyDistribute;
		this.spawnInstantly = debugBotData.spawnInstantly;
		this.NoMinMax = debugBotData.NoMinMax;
		this.NoSleepMode = debugBotData.NoSleepMode;
		this.TrueAim = debugBotData.TrueAim;
		this.DebugBotDesition = debugBotData.DebugBotDesition;
		this.UseDebugBrain = debugBotData.DebugBrain;
		this.SummonSavages = debugBotData.SummonSavages;
		this.PhraseRequestAlwaysGood = debugBotData.PhraseRequestAlwaysGood;
	}

	// Token: 0x04000974 RID: 2420
	public bool autoRespawn;

	// Token: 0x04000975 RID: 2421
	public int respawnCount;

	// Token: 0x04000976 RID: 2422
	public int SummonSavages;

	// Token: 0x04000977 RID: 2423
	public bool evenlyDistribute;

	// Token: 0x04000978 RID: 2424
	public bool useStartWaves;

	// Token: 0x04000979 RID: 2425
	public bool badVision;

	// Token: 0x0400097A RID: 2426
	public bool badHearing;

	// Token: 0x0400097B RID: 2427
	public bool spawnInstantly;

	// Token: 0x0400097C RID: 2428
	public List<WildSpawnWave> StartWaves = new List<WildSpawnWave>();

	// Token: 0x0400097D RID: 2429
	public List<BossLocationSpawn> BossStartWaves = new List<BossLocationSpawn>();

	// Token: 0x0400097E RID: 2430
	public bool useThisData;

	// Token: 0x0400097F RID: 2431
	public bool NoMinMax;

	// Token: 0x04000980 RID: 2432
	public bool NoSleepMode;

	// Token: 0x04000981 RID: 2433
	public bool TrueAim;

	// Token: 0x04000982 RID: 2434
	public bool FreeForAll;

	// Token: 0x04000983 RID: 2435
	public bool FreeForAllOverride;

	// Token: 0x04000984 RID: 2436
	public bool PhraseRequestAlwaysGood;

	// Token: 0x04000985 RID: 2437
	public bool UseDebugBrain;

	// Token: 0x04000986 RID: 2438
	public DebugBotDesition DebugBotDesition;
}
