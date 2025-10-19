using System;
using EFT;
using UnityEngine;

// Token: 0x020004A9 RID: 1193
public class BossLocationSpawnSubData : MonoBehaviour
{
	// Token: 0x06002882 RID: 10370 RVA: 0x00191A63 File Offset: 0x0018FC63
	public BossLocationSpawnSubData(int v, WildSpawnType escortType, BotDifficulty difficulty)
	{
		this.BossEscortAmount = v;
		this.BossEscortType = escortType;
		this.EscortDifficulty = difficulty;
	}

	// Token: 0x06002883 RID: 10371 RVA: 0x00191A80 File Offset: 0x0018FC80
	public WaveInfoClass GetTypesBotWave()
	{
		return new WaveInfoClass(this.BossEscortAmount, this.BossEscortType, this.EscortDifficulty);
	}

	// Token: 0x04001C20 RID: 7200
	public int BossEscortAmount;

	// Token: 0x04001C21 RID: 7201
	public WildSpawnType BossEscortType;

	// Token: 0x04001C22 RID: 7202
	public BotDifficulty EscortDifficulty;
}
