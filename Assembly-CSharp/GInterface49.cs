using System;

// Token: 0x02000852 RID: 2130
public interface GInterface49
{
	// Token: 0x17000A78 RID: 2680
	// (get) Token: 0x060044B9 RID: 17593
	WeatherObstacle WinterWeatherObstacle { get; }

	// Token: 0x060044BA RID: 17594
	void StormSetup();

	// Token: 0x060044BB RID: 17595
	void StormSetupOnReconnect();
}
