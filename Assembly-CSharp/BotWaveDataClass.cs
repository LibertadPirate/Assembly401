using System;
using EFT;

// Token: 0x02000FEF RID: 4079
public class BotWaveDataClass
{
	// Token: 0x04006B19 RID: 27417
	public int BotsCount;

	// Token: 0x04006B1A RID: 27418
	public EPlayerSide Side;

	// Token: 0x04006B1B RID: 27419
	public string SpawnAreaName;

	// Token: 0x04006B1C RID: 27420
	public float Time;

	// Token: 0x04006B1D RID: 27421
	public WildSpawnType WildSpawnType;

	// Token: 0x04006B1E RID: 27422
	public bool IsPlayers;

	// Token: 0x04006B1F RID: 27423
	public BotDifficulty Difficulty;

	// Token: 0x04006B20 RID: 27424
	public float ChanceGroup;

	// Token: 0x04006B21 RID: 27425
	public bool WithCheckMinMax = true;

	// Token: 0x04006B22 RID: 27426
	public bool KeepZoneOnSpawn;
}
