using System;
using EFT.Weather;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x0200100D RID: 4109
	[Serializable]
	public struct TimeAndWeatherSettings
	{
		// Token: 0x06007F58 RID: 32600 RVA: 0x001CCD73 File Offset: 0x001CAF73
		public TimeAndWeatherSettings(bool randomTime, bool randomWeather, int cloudinessType, int rainType, int windSpeed, int fogType, int timeFlowType, int hourOfDay = -1)
		{
			this.IsRandomTime = randomTime;
			this.IsRandomWeather = randomWeather;
			this.CloudinessType = (ECloudinessType)cloudinessType;
			this.RainType = (ERainType)rainType;
			this.WindType = (EWindSpeed)windSpeed;
			this.FogType = (EFogType)fogType;
			this.TimeFlowType = (ETimeFlowType)timeFlowType;
			this.HourOfDay = hourOfDay;
		}

		// Token: 0x04006BB0 RID: 27568
		[JsonProperty("isRandomTime")]
		public bool IsRandomTime;

		// Token: 0x04006BB1 RID: 27569
		[JsonProperty("isRandomWeather")]
		public bool IsRandomWeather;

		// Token: 0x04006BB2 RID: 27570
		[JsonProperty("cloudinessType")]
		public ECloudinessType CloudinessType;

		// Token: 0x04006BB3 RID: 27571
		[JsonProperty("rainType")]
		public ERainType RainType;

		// Token: 0x04006BB4 RID: 27572
		[JsonProperty("windType")]
		public EWindSpeed WindType;

		// Token: 0x04006BB5 RID: 27573
		[JsonProperty("fogType")]
		public EFogType FogType;

		// Token: 0x04006BB6 RID: 27574
		[JsonProperty("timeFlowType")]
		public ETimeFlowType TimeFlowType;

		// Token: 0x04006BB7 RID: 27575
		[JsonProperty("hourOfDay")]
		public int HourOfDay;
	}
}
