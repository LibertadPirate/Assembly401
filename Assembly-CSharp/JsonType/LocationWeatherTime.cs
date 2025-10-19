using System;
using Newtonsoft.Json;

namespace JsonType
{
	// Token: 0x02000D4C RID: 3404
	public class LocationWeatherTime
	{
		// Token: 0x060068F5 RID: 26869 RVA: 0x001BDE31 File Offset: 0x001BC031
		public static LocationWeatherTime CreateDefault()
		{
			return new LocationWeatherTime(WeatherClass.CreateDefault(), 0f, "", "");
		}

		// Token: 0x060068F6 RID: 26870 RVA: 0x001BDE4C File Offset: 0x001BC04C
		public LocationWeatherTime(WeatherClass node, float acceleration, string date, string time)
		{
			this.Weather = node;
			this.Acceleration = acceleration;
			this.Date = date;
			this.Time = time;
		}

		// Token: 0x04005C52 RID: 23634
		[JsonProperty("season")]
		public ESeason Season;

		// Token: 0x04005C53 RID: 23635
		public SeasonsSettingsClass SeasonsSettings;

		// Token: 0x04005C54 RID: 23636
		[JsonProperty("weather")]
		public WeatherClass Weather;

		// Token: 0x04005C55 RID: 23637
		[JsonProperty("acceleration")]
		public float Acceleration;

		// Token: 0x04005C56 RID: 23638
		[JsonProperty("date")]
		public string Date;

		// Token: 0x04005C57 RID: 23639
		[JsonProperty("time")]
		public string Time;
	}
}
