using System;
using Audio.AmbientSubsystem;
using UnityEngine;

namespace Audio.AudioWeatherSystem
{
	// Token: 0x02000B1D RID: 2845
	[Serializable]
	public class WeatherAmbientContainer
	{
		// Token: 0x06005A3A RID: 23098 RVA: 0x001B45F2 File Offset: 0x001B27F2
		public bool TryGetDayTimeSoundContainer(ESeasonStatus status, out DayTimeAmbientSoundContainer soundContainer)
		{
			return this._soundsByWeather.TryGetValue(status, out soundContainer);
		}

		// Token: 0x04004FF0 RID: 20464
		[SerializeField]
		public DayTimeAmbientSeasonClips _soundsByWeather = new DayTimeAmbientSeasonClips();
	}
}
