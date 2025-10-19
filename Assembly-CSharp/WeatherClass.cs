using System;
using System.Collections.Generic;
using EFT.Weather;
using UnityEngine;

// Token: 0x02001565 RID: 5477
public class WeatherClass
{
	// Token: 0x0600AD9D RID: 44445 RVA: 0x00507E98 File Offset: 0x00506098
	public static WeatherClass CreateDefault()
	{
		return new WeatherClass
		{
			Time = EFTDateTimeClass.UtcNow.Ticks,
			Cloudness = -0.3f,
			Wind = 4f,
			WindDirection = 7,
			Rain = 1f,
			RainRandomness = 0.5f,
			ScaterringFogDensity = 0.004f,
			Temperature = 20f,
			AtmospherePressure = 760f,
			LyingWater = 0f
		};
	}

	// Token: 0x0600AD9E RID: 44446 RVA: 0x00507F1C File Offset: 0x0050611C
	public EWeatherType GetWeatherTypeByNode()
	{
		if (this.Cloudness >= -0.7f && this.Wind <= 1f && this.Rain >= 1f && this.Rain <= 3f)
		{
			return EWeatherType.LightRain;
		}
		if (this.Wind <= 1f && this.Rain > 3f)
		{
			return EWeatherType.Rain;
		}
		if ((double)this.Cloudness < -0.4 && this.Wind <= 1f && this.Rain < 2f && this.ScaterringFogDensity <= 0.004f)
		{
			return EWeatherType.ClearDay;
		}
		if ((double)this.Cloudness < -0.4 && this.Wind > 1f && this.Rain < 2f && this.ScaterringFogDensity <= 0.004f)
		{
			return EWeatherType.ClearWind;
		}
		if (this.Cloudness >= -0.7f && this.Cloudness <= -0.4f && this.Wind <= 1f && this.Rain < 2f && this.ScaterringFogDensity <= 0.004f)
		{
			return EWeatherType.PartlyCloudDay;
		}
		if (this.Cloudness < -0.4f && this.ScaterringFogDensity > 0.004f && this.ScaterringFogDensity < 0.1f)
		{
			return EWeatherType.ClearFogDay;
		}
		if (this.ScaterringFogDensity >= 0.1f)
		{
			return EWeatherType.Fog;
		}
		if (this.Cloudness >= -0.4f && this.Cloudness <= 0.7f && this.ScaterringFogDensity > 0.004f)
		{
			return EWeatherType.CloudFog;
		}
		if (this.Cloudness >= -0.4f && this.Cloudness <= 0.7f && this.Rain <= 1f)
		{
			return EWeatherType.MostlyCloud;
		}
		if (this.Cloudness >= 0.7f && this.Cloudness <= 1f && this.Rain <= 1f)
		{
			return EWeatherType.FullCloud;
		}
		if (this.Cloudness >= 1f && this.Rain <= 1f)
		{
			return EWeatherType.ThunderCloud;
		}
		if (this.Cloudness >= 0f && this.Wind >= 2f && this.Rain <= 1f)
		{
			return EWeatherType.CloudWind;
		}
		if (this.Wind >= 2f && this.Rain >= 2f)
		{
			return EWeatherType.CloudWindRain;
		}
		Debug.LogWarning("Weather with node " + ((this != null) ? this.ToString() : null) + " has not been found!");
		return EWeatherType.None;
	}

	// Token: 0x0600AD9F RID: 44447 RVA: 0x00508174 File Offset: 0x00506374
	public static WeatherClass[] GetFineTestWeatherNodes()
	{
		DateTime dateTime = EFTDateTimeClass.Now;
		TimeSpan t = TimeSpan.FromSeconds((double)600f);
		List<WeatherClass> list = new List<WeatherClass>();
		for (int i = 0; i < 2; i++)
		{
			list.Add(WeatherClass.smethod_1(dateTime));
			dateTime += t;
		}
		return list.ToArray();
	}

	// Token: 0x0600ADA0 RID: 44448 RVA: 0x005081C0 File Offset: 0x005063C0
	public static WeatherClass[] GetRandomTestWeatherNodes(int nodeDurationSeconds = 600, int nodeCount = 12)
	{
		DateTime dateTime = EFTDateTimeClass.Now;
		TimeSpan t = TimeSpan.FromSeconds((double)nodeDurationSeconds);
		List<WeatherClass> list = new List<WeatherClass>();
		for (int i = 0; i < nodeCount; i++)
		{
			list.Add(WeatherClass.smethod_0(dateTime));
			dateTime += t;
		}
		return list.ToArray();
	}

	// Token: 0x0600ADA1 RID: 44449 RVA: 0x00508208 File Offset: 0x00506408
	public static WeatherClass smethod_0(DateTime dateTime)
	{
		float num = UnityEngine.Random.Range(-1f, 1f);
		int windDirection = UnityEngine.Random.Range(1, 8);
		float num2 = UnityEngine.Random.Range(0f, 4f);
		float rainRandomness = UnityEngine.Random.Range(0f, 1f);
		int num3;
		float scaterringFogDensity;
		if (num > 0.5f)
		{
			num3 = UnityEngine.Random.Range(0, 5);
			rainRandomness = 1f;
			scaterringFogDensity = 0.004f;
			switch (num3)
			{
			case 0:
				break;
			case 1:
				scaterringFogDensity = 0.008f;
				goto IL_C5;
			case 2:
				scaterringFogDensity = 0.012f;
				goto IL_C5;
			case 3:
				scaterringFogDensity = 0.02f;
				goto IL_C5;
			case 4:
				scaterringFogDensity = 0.03f;
				goto IL_C5;
			default:
				goto IL_C5;
			}
		}
		else
		{
			num3 = 0;
		}
		scaterringFogDensity = UnityEngine.Random.Range(0.003f, 0.006f);
		IL_C5:
		return new WeatherClass
		{
			Time = dateTime.Ticks,
			Cloudness = num,
			WindDirection = windDirection,
			TopWindDirection = UnityEngine.Random.insideUnitCircle * num2,
			Wind = num2,
			Rain = (float)num3,
			RainRandomness = rainRandomness,
			Temperature = 22f,
			AtmospherePressure = 780f,
			ScaterringFogDensity = scaterringFogDensity
		};
	}

	// Token: 0x0600ADA2 RID: 44450 RVA: 0x00508340 File Offset: 0x00506540
	public static WeatherClass smethod_1(DateTime dateTime)
	{
		return new WeatherClass
		{
			Time = dateTime.Ticks,
			Cloudness = -0.371f,
			WindDirection = 8,
			Wind = 1f,
			Rain = 1f,
			RainRandomness = 0f,
			Temperature = 10f,
			AtmospherePressure = 780f,
			ScaterringFogDensity = 0f,
			TopWindDirection = new Vector2(-1f, 0f)
		};
	}

	// Token: 0x0600ADA3 RID: 44451 RVA: 0x005083C8 File Offset: 0x005065C8
	public static WeatherClass smethod_2(DateTime dateTime)
	{
		return new WeatherClass
		{
			Time = dateTime.Ticks,
			Cloudness = -0.371f,
			WindDirection = 8,
			Wind = 1.5f,
			Rain = 0f,
			RainRandomness = 1f,
			Temperature = 0f,
			AtmospherePressure = 780f,
			ScaterringFogDensity = 0.009f,
			TopWindDirection = new Vector2(-1f, 0f)
		};
	}

	// Token: 0x0600ADA4 RID: 44452 RVA: 0x00508450 File Offset: 0x00506650
	public static WeatherClass GetHalloweenWeatherNode(int secDuration)
	{
		return new WeatherClass
		{
			Time = EFTDateTimeClass.MoscowNow.AddSeconds((double)secDuration).Ticks,
			Cloudness = 1.3f,
			WindDirection = 8,
			Wind = 0f,
			Rain = 0f,
			RainRandomness = 0f,
			Temperature = 20f,
			AtmospherePressure = 760f,
			ScaterringFogDensity = 0.018f,
			TopWindDirection = new Vector2(-1f, 0f)
		};
	}

	// Token: 0x0600ADA5 RID: 44453 RVA: 0x005084E8 File Offset: 0x005066E8
	public override string ToString()
	{
		string[] array = new string[37];
		array[0] = "Time: ";
		array[1] = this.Time.ToString();
		array[2] = "\nCloudness: ";
		array[3] = this.Cloudness.ToString();
		array[4] = "\nWind: ";
		array[5] = this.Wind.ToString();
		array[6] = "\nWindDirection: ";
		array[7] = this.WindDirection.ToString();
		array[8] = "\nTurbulence: ";
		array[9] = this.Turbulence.ToString();
		array[10] = "\nRain: ";
		array[11] = this.Rain.ToString();
		array[12] = "\nRainRandomness: ";
		array[13] = this.RainRandomness.ToString();
		array[14] = "\nScaterringFogDensity: ";
		array[15] = this.ScaterringFogDensity.ToString();
		array[16] = "\nScaterringFogHeight: ";
		array[17] = this.ScaterringFogHeight.ToString();
		array[18] = "\nGlobalFogDensity: ";
		array[19] = this.GlobalFogDensity.ToString();
		array[20] = "\nGlobalFogHeight: ";
		array[21] = this.GlobalFogHeight.ToString();
		array[22] = "\nTemperature: ";
		array[23] = this.Temperature.ToString();
		array[24] = "\nAtmospherePressure: ";
		array[25] = this.AtmospherePressure.ToString();
		array[26] = "\nMainWindPosition: ";
		int num = 27;
		Vector2 vector = this.MainWindPosition;
		array[num] = vector.ToString();
		array[28] = "\nMainWindDirection: ";
		int num2 = 29;
		vector = this.MainWindDirection;
		array[num2] = vector.ToString();
		array[30] = "\nTopWindPosition: ";
		int num3 = 31;
		vector = this.TopWindPosition;
		array[num3] = vector.ToString();
		array[32] = "\nTopWindDirection: ";
		int num4 = 33;
		vector = this.TopWindDirection;
		array[num4] = vector.ToString();
		array[34] = "\nLyingWater: ";
		array[35] = this.LyingWater.ToString();
		array[36] = "\n";
		return string.Format(string.Concat(array), Array.Empty<object>());
	}

	// Token: 0x04008C01 RID: 35841
	public static readonly Vector2[] WindDirections = new Vector2[]
	{
		new Vector2(0.1f, 0.1f),
		new Vector2(-1f, 0f),
		new Vector2(0f, -1f),
		new Vector2(1f, 0f),
		new Vector2(0f, 1f),
		new Vector2(-1f, 1f).normalized,
		new Vector2(1f, 1f).normalized,
		new Vector2(1f, -1f).normalized,
		new Vector2(-1f, -1f).normalized
	};

	// Token: 0x04008C02 RID: 35842
	public long Time;

	// Token: 0x04008C03 RID: 35843
	public float Cloudness;

	// Token: 0x04008C04 RID: 35844
	public float Wind;

	// Token: 0x04008C05 RID: 35845
	public int WindDirection;

	// Token: 0x04008C06 RID: 35846
	public float Turbulence;

	// Token: 0x04008C07 RID: 35847
	public float Rain;

	// Token: 0x04008C08 RID: 35848
	public float RainRandomness;

	// Token: 0x04008C09 RID: 35849
	public float ScaterringFogDensity;

	// Token: 0x04008C0A RID: 35850
	public float ScaterringFogHeight;

	// Token: 0x04008C0B RID: 35851
	public float GlobalFogDensity;

	// Token: 0x04008C0C RID: 35852
	public float GlobalFogHeight;

	// Token: 0x04008C0D RID: 35853
	public float Temperature;

	// Token: 0x04008C0E RID: 35854
	public float AtmospherePressure;

	// Token: 0x04008C0F RID: 35855
	public Vector2 MainWindPosition;

	// Token: 0x04008C10 RID: 35856
	public Vector2 MainWindDirection;

	// Token: 0x04008C11 RID: 35857
	public Vector2 TopWindPosition;

	// Token: 0x04008C12 RID: 35858
	public Vector2 TopWindDirection;

	// Token: 0x04008C13 RID: 35859
	public float LyingWater;
}
