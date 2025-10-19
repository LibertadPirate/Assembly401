using System;
using System.Collections;
using System.Collections.Generic;
using EFT.Weather;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B36 RID: 2870
	[Serializable]
	public class WeatherSoundDataContainer<T> : IEnumerable where T : UnityEngine.Object
	{
		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06005B0E RID: 23310 RVA: 0x001B4F7C File Offset: 0x001B317C
		public int Count
		{
			get
			{
				return this._commonWeatherSoundData.Count;
			}
		}

		// Token: 0x17000D2D RID: 3373
		public WeatherSoundData<T> this[int i]
		{
			get
			{
				return this._commonWeatherSoundData[i];
			}
		}

		// Token: 0x06005B10 RID: 23312 RVA: 0x003EFB1C File Offset: 0x003EDD1C
		public bool TryGetCurrentWeatherData(EWindSpeed windSpeed, RainController.ERainIntensity rainIntensity, out WeatherSoundData<T> weatherData)
		{
			weatherData = null;
			if (this._commonWeatherSoundData == null)
			{
				return false;
			}
			foreach (WeatherSoundData<T> weatherSoundData in this._commonWeatherSoundData)
			{
				if ((weatherSoundData.includeWindSpeed || weatherSoundData.includeRainIntensity) && ((!weatherSoundData.includeWindSpeed || weatherSoundData.windSpeed == windSpeed) & (!weatherSoundData.includeRainIntensity || weatherSoundData.rainIntensity == rainIntensity)))
				{
					weatherData = weatherSoundData;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005B11 RID: 23313 RVA: 0x001B4F97 File Offset: 0x001B3197
		public void Add(WeatherSoundData<T> weatherData)
		{
			this._commonWeatherSoundData.Add(weatherData);
		}

		// Token: 0x06005B12 RID: 23314 RVA: 0x001B4FA5 File Offset: 0x001B31A5
		public void Remove(WeatherSoundData<T> weatherData)
		{
			this._commonWeatherSoundData.Remove(weatherData);
		}

		// Token: 0x06005B13 RID: 23315 RVA: 0x001B4FB4 File Offset: 0x001B31B4
		public void RemoveAt(int index)
		{
			if (this.Count > index && index >= 0)
			{
				this._commonWeatherSoundData.RemoveAt(index);
			}
		}

		// Token: 0x06005B14 RID: 23316 RVA: 0x003EFBBC File Offset: 0x003EDDBC
		public bool CheckDuplicates()
		{
			for (int i = this._commonWeatherSoundData.Count - 1; i >= 0; i--)
			{
				WeatherSoundData<T> weatherSoundData = this._commonWeatherSoundData[i];
				for (int j = this._commonWeatherSoundData.Count - 1; j >= 0; j--)
				{
					if (i != j)
					{
						WeatherSoundData<T> weatherSoundData2 = this._commonWeatherSoundData[j];
						if (weatherSoundData.Equals(weatherSoundData2))
						{
							Debug.LogError(string.Format("Duplicate weather sound data: {0}, {1}", weatherSoundData2.windSpeed, weatherSoundData2.rainIntensity));
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06005B15 RID: 23317 RVA: 0x001B4FCF File Offset: 0x001B31CF
		public IEnumerator GetEnumerator()
		{
			return this._commonWeatherSoundData.GetEnumerator();
		}

		// Token: 0x06005B16 RID: 23318 RVA: 0x001B4FE1 File Offset: 0x001B31E1
		public IEnumerator GetEnumerator_1()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04005065 RID: 20581
		[SerializeField]
		[HideInInspector]
		public List<WeatherSoundData<T>> _commonWeatherSoundData = new List<WeatherSoundData<T>>();
	}
}
