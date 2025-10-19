using System;
using System.Linq;
using Comfort.Common;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x0200155A RID: 5466
	[Serializable]
	public class WeatherCurve : IWeatherCurve
	{
		// Token: 0x17001A69 RID: 6761
		// (get) Token: 0x0600AD76 RID: 44406 RVA: 0x001EB3CF File Offset: 0x001E95CF
		public long StartTime { get; }

		// Token: 0x17001A6A RID: 6762
		// (get) Token: 0x0600AD77 RID: 44407 RVA: 0x001EB3D7 File Offset: 0x001E95D7
		public long FinishTime { get; }

		// Token: 0x17001A6B RID: 6763
		// (get) Token: 0x0600AD78 RID: 44408 RVA: 0x001EB3DF File Offset: 0x001E95DF
		public Vector2 Wind
		{
			get
			{
				return new Vector2(this.WindXCurve.Evaluate(this.Single_0), this.WindYCurve.Evaluate(this.Single_0));
			}
		}

		// Token: 0x17001A6C RID: 6764
		// (get) Token: 0x0600AD79 RID: 44409 RVA: 0x001EB408 File Offset: 0x001E9608
		public Vector2 TopWind
		{
			get
			{
				return new Vector2(this.TopWindXCurve.Evaluate(this.Single_0), this.TopWindYCurve.Evaluate(this.Single_0));
			}
		}

		// Token: 0x17001A6D RID: 6765
		// (get) Token: 0x0600AD7A RID: 44410 RVA: 0x001EB431 File Offset: 0x001E9631
		public float Rain
		{
			get
			{
				return Mathf.Clamp01(this.RainCurve.Evaluate(this.Single_0));
			}
		}

		// Token: 0x17001A6E RID: 6766
		// (get) Token: 0x0600AD7B RID: 44411 RVA: 0x001EB449 File Offset: 0x001E9649
		public float Cloudiness
		{
			get
			{
				return this.CloudinessCurve.Evaluate(this.Single_0);
			}
		}

		// Token: 0x17001A6F RID: 6767
		// (get) Token: 0x0600AD7C RID: 44412 RVA: 0x001EB45C File Offset: 0x001E965C
		public float Fog
		{
			get
			{
				return this.method_0();
			}
		}

		// Token: 0x17001A70 RID: 6768
		// (get) Token: 0x0600AD7D RID: 44413 RVA: 0x001EB464 File Offset: 0x001E9664
		public float Temperature
		{
			get
			{
				return this.TemperatureCurve.Evaluate(this.Single_0);
			}
		}

		// Token: 0x17001A71 RID: 6769
		// (get) Token: 0x0600AD7E RID: 44414 RVA: 0x001EB477 File Offset: 0x001E9677
		public float LightningThunderProbability
		{
			get
			{
				return Mathf.InverseLerp(0.5f, 1f, this.Cloudiness);
			}
		}

		// Token: 0x17001A72 RID: 6770
		// (get) Token: 0x0600AD7F RID: 44415 RVA: 0x001EB48E File Offset: 0x001E968E
		public float CurrentNormalizedTimeValue
		{
			get
			{
				return this.Single_0;
			}
		}

		// Token: 0x17001A73 RID: 6771
		// (get) Token: 0x0600AD80 RID: 44416 RVA: 0x001EB496 File Offset: 0x001E9696
		public float Single_0
		{
			get
			{
				return (float)((double)(this.Int64_0 - this.StartTime) / this.Double_0);
			}
		}

		// Token: 0x17001A74 RID: 6772
		// (get) Token: 0x0600AD81 RID: 44417 RVA: 0x001EB4AE File Offset: 0x001E96AE
		public long Int64_0
		{
			get
			{
				return this.method_1();
			}
		}

		// Token: 0x17001A75 RID: 6773
		// (get) Token: 0x0600AD82 RID: 44418 RVA: 0x001EB4B6 File Offset: 0x001E96B6
		public double Double_0
		{
			get
			{
				return (double)Mathf.Max((float)(this.FinishTime - this.StartTime), 1f);
			}
		}

		// Token: 0x0600AD83 RID: 44419 RVA: 0x005072E8 File Offset: 0x005054E8
		public WeatherCurve()
		{
		}

		// Token: 0x0600AD84 RID: 44420 RVA: 0x00507354 File Offset: 0x00505554
		public WeatherCurve(WeatherClass[] _nodes)
		{
			this.StartTime = _nodes.First<WeatherClass>().Time;
			this.FinishTime = _nodes.Last<WeatherClass>().Time;
			this.method_3(WrapMode.PingPong);
			this.method_4(_nodes);
		}

		// Token: 0x0600AD85 RID: 44421 RVA: 0x001EB4D1 File Offset: 0x001E96D1
		public float method_0()
		{
			return Mathf.Clamp01(this.FogCurve.Evaluate(this.Single_0));
		}

		// Token: 0x0600AD86 RID: 44422 RVA: 0x005073F0 File Offset: 0x005055F0
		public long method_1()
		{
			if (!(Singleton<GameWorld>.Instance == null) && Singleton<GameWorld>.Instance.GameDateTime != null)
			{
				return Singleton<GameWorld>.Instance.GameDateTime.Calculate().Ticks;
			}
			return EFTDateTimeClass.MoscowNow.Ticks;
		}

		// Token: 0x0600AD87 RID: 44423 RVA: 0x0050743C File Offset: 0x0050563C
		public WeatherCurve(IWeatherCurve start, WeatherClass end)
		{
			this.StartTime = this.Int64_0;
			this.FinishTime = end.Time;
			Vector2 vector = 0.2f * WeatherClass.WindDirections[end.WindDirection];
			this.WindXCurve.AddKey(0f, vector.x);
			this.WindYCurve.AddKey(0f, vector.y);
			this.TopWindXCurve.AddKey(0f, start.TopWind.x);
			this.TopWindYCurve.AddKey(0f, start.TopWind.y);
			this.RainCurve.AddKey(0f, start.Rain);
			this.FogCurve.AddKey(0f, start.Fog);
			this.CloudinessCurve.AddKey(0f, start.Cloudiness);
			this.TemperatureCurve.AddKey(0f, start.Temperature);
			this.method_4(new WeatherClass[]
			{
				end
			});
			this.SetHalloweenWind(45, end.WindDirection);
			WeatherCurve.SetCurveConstant(this.WindXCurve);
			WeatherCurve.SetCurveConstant(this.WindYCurve);
			this.method_3(WrapMode.ClampForever);
		}

		// Token: 0x0600AD88 RID: 44424 RVA: 0x005075D8 File Offset: 0x005057D8
		public static void SetCurveConstant(AnimationCurve curve)
		{
			for (int i = 0; i < curve.keys.Length; i++)
			{
				float inTangent = 0f;
				float outTangent = 0f;
				bool flag = false;
				bool flag2 = false;
				Keyframe key = curve[i];
				if (i == 0)
				{
					inTangent = 0f;
					flag = true;
				}
				if (i == curve.keys.Length - 1)
				{
					outTangent = 0f;
					flag2 = true;
				}
				Vector2 b;
				Vector2 a;
				if (!flag)
				{
					b.x = curve.keys[i - 1].time;
					b.y = curve.keys[i - 1].value;
					a.x = curve.keys[i].time;
					a.y = curve.keys[i].value;
					a - b;
					inTangent = float.PositiveInfinity;
				}
				if (!flag2)
				{
					b.x = curve.keys[i].time;
					b.y = curve.keys[i].value;
					a.x = curve.keys[i + 1].time;
					a.y = curve.keys[i + 1].value;
					a - b;
					outTangent = float.PositiveInfinity;
				}
				key.inTangent = inTangent;
				key.outTangent = outTangent;
				curve.MoveKey(i, key);
			}
		}

		// Token: 0x0600AD89 RID: 44425 RVA: 0x00507744 File Offset: 0x00505944
		public static void SetCurveLinear(AnimationCurve curve)
		{
			for (int i = 0; i < curve.keys.Length; i++)
			{
				float inTangent = 0f;
				float outTangent = 0f;
				bool flag = false;
				bool flag2 = false;
				Keyframe key = curve[i];
				if (i == 0)
				{
					inTangent = 0f;
					flag = true;
				}
				if (i == curve.keys.Length - 1)
				{
					outTangent = 0f;
					flag2 = true;
				}
				Vector2 b;
				Vector2 a;
				if (!flag)
				{
					b.x = curve.keys[i - 1].time;
					b.y = curve.keys[i - 1].value;
					a.x = curve.keys[i].time;
					a.y = curve.keys[i].value;
					Vector2 vector = a - b;
					inTangent = vector.y / vector.x;
				}
				if (!flag2)
				{
					b.x = curve.keys[i].time;
					b.y = curve.keys[i].value;
					a.x = curve.keys[i + 1].time;
					a.y = curve.keys[i + 1].value;
					Vector2 vector = a - b;
					outTangent = vector.y / vector.x;
				}
				key.inTangent = inTangent;
				key.outTangent = outTangent;
				curve.MoveKey(i, key);
			}
		}

		// Token: 0x0600AD8A RID: 44426 RVA: 0x005078C4 File Offset: 0x00505AC4
		public void SetHalloweenWind(int secDuration, int windDirection)
		{
			long ticks = EFTDateTimeClass.MoscowNow.AddSeconds(3.0).Ticks;
			long ticks2 = EFTDateTimeClass.MoscowNow.AddSeconds((double)(secDuration - 5)).Ticks;
			double ticks3 = (double)EFTDateTimeClass.MoscowNow.AddSeconds((double)(secDuration - 3)).Ticks;
			this.method_2(ticks, 1f, windDirection);
			this.method_2(ticks2, 1f, windDirection);
			double num = (ticks3 - (double)this.StartTime) / this.Double_0;
			Vector2 vector = new Vector2(this.WindXCurve.Evaluate(1f), this.WindYCurve.Evaluate(1f));
			this.WindXCurve.AddKey((float)num, vector.x);
			this.WindYCurve.AddKey((float)num, vector.y);
		}

		// Token: 0x0600AD8B RID: 44427 RVA: 0x005079A4 File Offset: 0x00505BA4
		public void method_2(long time, float windVal, int windDirection)
		{
			double num = (double)(time - this.StartTime) / this.Double_0;
			Vector2 vector = windVal * WeatherClass.WindDirections[windDirection];
			this.WindXCurve.AddKey((float)num, vector.x);
			this.WindYCurve.AddKey((float)num, vector.y);
		}

		// Token: 0x0600AD8C RID: 44428 RVA: 0x005079FC File Offset: 0x00505BFC
		public void method_3(WrapMode mode)
		{
			this.WindXCurve.postWrapMode = mode;
			this.WindYCurve.postWrapMode = mode;
			this.TopWindXCurve.postWrapMode = mode;
			this.TopWindYCurve.postWrapMode = mode;
			this.RainCurve.postWrapMode = mode;
			this.CloudinessCurve.postWrapMode = mode;
			this.FogCurve.postWrapMode = mode;
			this.TemperatureCurve.postWrapMode = mode;
		}

		// Token: 0x0600AD8D RID: 44429 RVA: 0x00507A6C File Offset: 0x00505C6C
		public void method_4(WeatherClass[] _nodes)
		{
			long num = this.StartTime;
			float lyingWater = 0f;
			float rainA = 0f;
			float temperatureA = 0f;
			float num2 = 0.2f;
			foreach (WeatherClass weatherClass in _nodes)
			{
				long time = weatherClass.Time;
				float num3 = Mathf.Max((float)(time - num), 1f);
				float time2 = (float)((double)(time - this.StartTime) / this.Double_0);
				float num4 = Mathf.InverseLerp(1f, 5f, weatherClass.Rain);
				float num5 = Mathf.InverseLerp(1f, 5f, weatherClass.Wind);
				float num6 = Mathf.Sign(num5 - num2);
				float num7 = Mathf.Min(Mathf.Abs(num5 - num2) / num3, 1.0416667E-10f);
				float num8 = num6 * num7 * num3 + num2;
				Vector2 vector = num8 * WeatherClass.WindDirections[weatherClass.WindDirection];
				num2 = num8;
				num = time;
				lyingWater = this.method_6(lyingWater, rainA, num4, temperatureA, weatherClass.Temperature, num3 / 8.64E+11f, 1f);
				temperatureA = weatherClass.Temperature;
				rainA = num4;
				this.WindXCurve.AddKey(time2, vector.x);
				this.WindYCurve.AddKey(time2, vector.y);
				this.TopWindXCurve.AddKey(time2, weatherClass.TopWindDirection.x);
				this.TopWindYCurve.AddKey(time2, weatherClass.TopWindDirection.y);
				this.RainCurve.AddKey(time2, num4);
				this.FogCurve.AddKey(time2, weatherClass.ScaterringFogDensity);
				this.CloudinessCurve.AddKey(time2, weatherClass.Cloudness);
				this.TemperatureCurve.AddKey(time2, weatherClass.Temperature);
			}
			this.method_5(this.WindXCurve);
			this.method_5(this.WindYCurve);
			this.method_5(this.TopWindXCurve);
			this.method_5(this.TopWindYCurve);
			this.method_5(this.RainCurve);
			this.method_5(this.FogCurve);
			this.method_5(this.CloudinessCurve);
			this.method_5(this.TemperatureCurve);
		}

		// Token: 0x0600AD8E RID: 44430 RVA: 0x00507C98 File Offset: 0x00505E98
		public void method_5(AnimationCurve curve)
		{
			Keyframe[] keys = curve.keys;
			for (int i = 0; i < curve.length; i++)
			{
				Keyframe keyframe = keys[i];
				if (i > 0)
				{
					Keyframe keyframe2 = curve[i - 1];
					keyframe.inTangent = (keyframe.value - keyframe2.value) / (keyframe.time - keyframe2.time);
				}
				if (i < curve.length - 1)
				{
					Keyframe keyframe3 = curve[i + 1];
					keyframe.outTangent = (keyframe3.value - keyframe.value) / (keyframe3.time - keyframe.time);
				}
				if (i == 0)
				{
					keyframe.inTangent = keyframe.outTangent;
				}
				if (i == curve.length - 1)
				{
					keyframe.outTangent = keyframe.inTangent;
				}
				keys[i] = keyframe;
			}
			curve.keys = keys;
		}

		// Token: 0x0600AD8F RID: 44431 RVA: 0x00507D74 File Offset: 0x00505F74
		public float method_6(float lyingWater, float rainA, float rainB, float temperatureA, float temperatureB, float transitionLength, float t = 1f)
		{
			float a = (0.5f + Math.Max(temperatureA * 0.8f, 0f)) * Mathf.Lerp(rainA * 10f, 1f, 0.01f);
			float b = (0.5f + Math.Max(temperatureB * 0.8f, 0f)) * Mathf.Lerp(rainB * 10f, 1f, 0.01f);
			t *= transitionLength;
			lyingWater += this.method_7(rainA, rainB, transitionLength, t) * 96f;
			lyingWater -= this.method_7(a, b, transitionLength, t);
			lyingWater = Mathf.Clamp01(lyingWater);
			return lyingWater;
		}

		// Token: 0x0600AD90 RID: 44432 RVA: 0x001EB4E9 File Offset: 0x001E96E9
		public float method_7(float a, float b, float tl, float t)
		{
			return t * t * (-2f * a * t + 3f * a * tl + 2f * b * t) / (6f * tl);
		}

		// Token: 0x04008BBA RID: 35770
		[NonSerialized]
		public AnimationCurve WindXCurve = new AnimationCurve();

		// Token: 0x04008BBB RID: 35771
		[NonSerialized]
		public AnimationCurve WindYCurve = new AnimationCurve();

		// Token: 0x04008BBC RID: 35772
		[NonSerialized]
		public AnimationCurve TopWindXCurve = new AnimationCurve();

		// Token: 0x04008BBD RID: 35773
		[NonSerialized]
		public AnimationCurve TopWindYCurve = new AnimationCurve();

		// Token: 0x04008BBE RID: 35774
		[NonSerialized]
		public AnimationCurve RainCurve = new AnimationCurve();

		// Token: 0x04008BBF RID: 35775
		[NonSerialized]
		public AnimationCurve CloudinessCurve = new AnimationCurve();

		// Token: 0x04008BC0 RID: 35776
		[NonSerialized]
		public AnimationCurve FogCurve = new AnimationCurve();

		// Token: 0x04008BC1 RID: 35777
		[NonSerialized]
		public AnimationCurve TemperatureCurve = new AnimationCurve();

		// Token: 0x04008BC2 RID: 35778
		[NonSerialized]
		public const float MAX_WIND_DERIVATIVE = 1.0416667E-10f;
	}
}
