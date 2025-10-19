using System;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x02001574 RID: 5492
	[Serializable]
	public class WeatherDebug : IWeatherCurve
	{
		// Token: 0x17001A92 RID: 6802
		// (get) Token: 0x0600AE34 RID: 44596 RVA: 0x001EBE02 File Offset: 0x001EA002
		public float CurrentNormalizedTimeValue
		{
			get
			{
				return 0f;
			}
		}

		// Token: 0x17001A93 RID: 6803
		// (get) Token: 0x0600AE35 RID: 44597 RVA: 0x001EBE09 File Offset: 0x001EA009
		public Vector2 Wind
		{
			get
			{
				return WeatherClass.WindDirections[(int)this.WindDirection] * this.WindMagnitude;
			}
		}

		// Token: 0x17001A94 RID: 6804
		// (get) Token: 0x0600AE36 RID: 44598 RVA: 0x001EBE26 File Offset: 0x001EA026
		public Vector2 TopWind
		{
			get
			{
				return this.TopWindDirection;
			}
		}

		// Token: 0x17001A95 RID: 6805
		// (get) Token: 0x0600AE37 RID: 44599 RVA: 0x001EBE2E File Offset: 0x001EA02E
		public float Rain
		{
			get
			{
				return this.Rain;
			}
		}

		// Token: 0x17001A96 RID: 6806
		// (get) Token: 0x0600AE38 RID: 44600 RVA: 0x001EBE36 File Offset: 0x001EA036
		public float Cloudiness
		{
			get
			{
				return this.CloudDensity;
			}
		}

		// Token: 0x17001A97 RID: 6807
		// (get) Token: 0x0600AE39 RID: 44601 RVA: 0x001EBE3E File Offset: 0x001EA03E
		public float Fog
		{
			get
			{
				return this.Fog;
			}
		}

		// Token: 0x17001A98 RID: 6808
		// (get) Token: 0x0600AE3A RID: 44602 RVA: 0x001EBE46 File Offset: 0x001EA046
		public float Temperature
		{
			get
			{
				return this.Temperature;
			}
		}

		// Token: 0x17001A99 RID: 6809
		// (get) Token: 0x0600AE3B RID: 44603 RVA: 0x001EBE4E File Offset: 0x001EA04E
		public float LightningThunderProbability
		{
			get
			{
				return this.LightningThunderProbability;
			}
		}

		// Token: 0x17001A9A RID: 6810
		// (get) Token: 0x0600AE3C RID: 44604 RVA: 0x001EBE56 File Offset: 0x001EA056
		// (set) Token: 0x0600AE3D RID: 44605 RVA: 0x001EBE5E File Offset: 0x001EA05E
		public bool Enabled
		{
			get
			{
				return this.isEnabled;
			}
			set
			{
				this.isEnabled = value;
			}
		}

		// Token: 0x0600AE3E RID: 44606 RVA: 0x001EBE67 File Offset: 0x001EA067
		public void SetHour(float hour)
		{
			this.Date.Hour = hour;
		}

		// Token: 0x0600AE3F RID: 44607 RVA: 0x001EBE75 File Offset: 0x001EA075
		public float GetHour()
		{
			return this.Date.Hour;
		}

		// Token: 0x0600AE40 RID: 44608 RVA: 0x0050C328 File Offset: 0x0050A528
		public void CopyParams(IWeatherCurve curve)
		{
			this.WindMagnitude = curve.Wind.magnitude;
			this.WindDirection = WeatherDebug.Direction.North;
			this.TopWindDirection = curve.TopWind;
			this.CloudDensity = curve.Cloudiness;
			this.Fog = curve.Fog;
			this.Rain = curve.Rain;
			this.Temperature = curve.Temperature;
		}

		// Token: 0x0600AE41 RID: 44609 RVA: 0x0050C38C File Offset: 0x0050A58C
		public void CopyParams(WeatherDebug from)
		{
			this.IsDynamicSunWeatherDebug = from.IsDynamicSunWeatherDebug;
			this.WindMagnitude = from.WindMagnitude;
			this.WindDirection = from.WindDirection;
			this.TopWindDirection = from.TopWindDirection;
			this.CloudDensity = from.CloudDensity;
			this.Fog = from.Fog;
			this.Rain = from.Rain;
			this.LightningThunderProbability = from.LightningThunderProbability;
			this.Temperature = from.Temperature;
			this.Date.DateTime = from.Date.DateTime;
		}

		// Token: 0x0600AE42 RID: 44610 RVA: 0x001EBE82 File Offset: 0x001EA082
		public void SavePreset()
		{
			WeatherDebug.CachedWeather = this.method_0(this);
		}

		// Token: 0x0600AE43 RID: 44611 RVA: 0x001EBE90 File Offset: 0x001EA090
		public void LoadPreset()
		{
			this.CopyParams(WeatherDebug.CachedWeather);
		}

		// Token: 0x0600AE44 RID: 44612 RVA: 0x0050C41C File Offset: 0x0050A61C
		public WeatherDebug method_0(WeatherDebug from)
		{
			return new WeatherDebug
			{
				IsDynamicSunWeatherDebug = from.IsDynamicSunWeatherDebug,
				WindMagnitude = from.WindMagnitude,
				WindDirection = from.WindDirection,
				TopWindDirection = from.TopWindDirection,
				CloudDensity = from.CloudDensity,
				Fog = from.Fog,
				Rain = from.Rain,
				LightningThunderProbability = from.LightningThunderProbability,
				Temperature = from.Temperature,
				Date = new TOD_CycleParameters(from.Date),
				MieMultiplier = from.MieMultiplier
			};
		}

		// Token: 0x04008CF1 RID: 36081
		[SerializeField]
		public bool isEnabled;

		// Token: 0x04008CF2 RID: 36082
		public bool IsDynamicSunWeatherDebug;

		// Token: 0x04008CF3 RID: 36083
		[Range(0f, 1f)]
		public float WindMagnitude;

		// Token: 0x04008CF4 RID: 36084
		public WeatherDebug.Direction WindDirection = WeatherDebug.Direction.North;

		// Token: 0x04008CF5 RID: 36085
		public Vector2 TopWindDirection;

		// Token: 0x04008CF6 RID: 36086
		[Range(-1f, 1f)]
		public float CloudDensity;

		// Token: 0x04008CF7 RID: 36087
		[Range(0.001f, 0.255f)]
		public float Fog;

		// Token: 0x04008CF8 RID: 36088
		[Range(0f, 1f)]
		public float Rain;

		// Token: 0x04008CF9 RID: 36089
		[Range(0f, 1f)]
		public float LightningThunderProbability;

		// Token: 0x04008CFA RID: 36090
		[Range(-50f, 50f)]
		public float Temperature;

		// Token: 0x04008CFB RID: 36091
		public bool DebugMieMultiplier;

		// Token: 0x04008CFC RID: 36092
		[Range(0f, 10f)]
		public float MieMultiplier = -1f;

		// Token: 0x04008CFD RID: 36093
		public bool MBOITFog;

		// Token: 0x04008CFE RID: 36094
		public bool DebugMBOITFog;

		// Token: 0x04008CFF RID: 36095
		public Color MBOITScatterColorMultiplier = Color.white;

		// Token: 0x04008D00 RID: 36096
		public float MBOITScatterDensityMultiplier = 2.15f;

		// Token: 0x04008D01 RID: 36097
		public float MBOITScatterDensityPower = 3.19f;

		// Token: 0x04008D02 RID: 36098
		public float ScatterDensityBias = 0.56f;

		// Token: 0x04008D03 RID: 36099
		[Range(0f, 1f)]
		public float ScatterGreyscale = 1f;

		// Token: 0x04008D04 RID: 36100
		[Range(0.0001f, 0.5f)]
		public float MBOITScatterSlicesFar = 0.006f;

		// Token: 0x04008D05 RID: 36101
		public float MBOITScatterSlicesDistributionExp = 1.27f;

		// Token: 0x04008D06 RID: 36102
		public float MBOITFogSoftScale = 1627f;

		// Token: 0x04008D07 RID: 36103
		public float MBOITFogSoftPower = 1f;

		// Token: 0x04008D08 RID: 36104
		[SerializeField]
		public TOD_CycleParameters Date;

		// Token: 0x04008D09 RID: 36105
		[NonSerialized]
		public static WeatherDebug CachedWeather;

		// Token: 0x02002EF6 RID: 12022
		public enum Direction
		{
			// Token: 0x040103C3 RID: 66499
			East = 1,
			// Token: 0x040103C4 RID: 66500
			North,
			// Token: 0x040103C5 RID: 66501
			West,
			// Token: 0x040103C6 RID: 66502
			South,
			// Token: 0x040103C7 RID: 66503
			SE,
			// Token: 0x040103C8 RID: 66504
			SW,
			// Token: 0x040103C9 RID: 66505
			NW,
			// Token: 0x040103CA RID: 66506
			NE
		}
	}
}
