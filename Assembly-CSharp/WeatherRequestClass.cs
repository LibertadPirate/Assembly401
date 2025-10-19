using System;
using Newtonsoft.Json;

// Token: 0x02000D40 RID: 3392
public class WeatherRequestClass
{
	// Token: 0x04005C0F RID: 23567
	[JsonProperty("season")]
	public ESeason Season;

	// Token: 0x04005C10 RID: 23568
	public SeasonsSettingsClass SeasonsSettings;

	// Token: 0x04005C11 RID: 23569
	[JsonProperty("weather")]
	public WeatherClass[] Weathers;
}
