using System;
using EFT;
using EFT.Weather;

// Token: 0x02000583 RID: 1411
public interface IBotGame
{
	// Token: 0x170007CE RID: 1998
	// (get) Token: 0x06002DDD RID: 11741
	GameStatus Status { get; }

	// Token: 0x170007CF RID: 1999
	// (get) Token: 0x06002DDE RID: 11742
	GameDateTime GameDateTime { get; }

	// Token: 0x170007D0 RID: 2000
	// (get) Token: 0x06002DDF RID: 11743
	BotsController BotsController { get; }

	// Token: 0x170007D1 RID: 2001
	// (get) Token: 0x06002DE0 RID: 11744
	IWeatherCurve WeatherCurve { get; }

	// Token: 0x170007D2 RID: 2002
	// (get) Token: 0x06002DE1 RID: 11745
	BossSpawnScenario BossSpawnScenario { get; }

	// Token: 0x14000073 RID: 115
	// (add) Token: 0x06002DE2 RID: 11746
	// (remove) Token: 0x06002DE3 RID: 11747
	event Action UpdateByUnity;

	// Token: 0x06002DE4 RID: 11748
	void BotDespawn(BotOwner bot);
}
