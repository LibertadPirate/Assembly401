using System;

// Token: 0x02001290 RID: 4752
public interface GInterface228 : GInterface166
{
	// Token: 0x170016C2 RID: 5826
	// (get) Token: 0x0600975C RID: 38748
	bool ObserveOnly { get; }

	// Token: 0x0600975D RID: 38749
	void Spawn();

	// Token: 0x0600975E RID: 38750
	void Respawn();

	// Token: 0x0600975F RID: 38751
	void StartGame();

	// Token: 0x06009760 RID: 38752
	void StartGameAfterTeleport();

	// Token: 0x06009761 RID: 38753
	void RestartGameInitiate();

	// Token: 0x06009762 RID: 38754
	void RestartGame();

	// Token: 0x06009763 RID: 38755
	void GameStarted();

	// Token: 0x06009764 RID: 38756
	void StopGame();

	// Token: 0x06009765 RID: 38757
	void ReportVoipAbuse();

	// Token: 0x06009766 RID: 38758
	void PlayerEffectsPause(string playerProfileID, bool isPaused);

	// Token: 0x06009767 RID: 38759
	void CmdGetRadiotransmitterData(string playerProfileID);

	// Token: 0x06009768 RID: 38760
	void CmdGetTraderServicesData(string playerProfileID, string traderId);

	// Token: 0x06009769 RID: 38761
	void OnPlayerNpcStatisticsChanged(string playerProfileID, string statisticsType, int valueToSet);
}
