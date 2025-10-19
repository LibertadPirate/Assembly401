using System;
using System.Globalization;
using EFT;
using UnityEngine;

// Token: 0x02001566 RID: 5478
public class GClass2606 : ISerializer<WeatherClass>
{
	// Token: 0x0600ADA8 RID: 44456 RVA: 0x005087E0 File Offset: 0x005069E0
	public WeatherClass Deserialize()
	{
		return new WeatherClass
		{
			Time = DateTime.ParseExact(this.time, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture).Ticks,
			Cloudness = this.cloud,
			Wind = this.wind_speed,
			WindDirection = this.wind_direction,
			Turbulence = this.wind_gustiness,
			Rain = this.rain,
			RainRandomness = this.rain_intensity,
			ScaterringFogDensity = this.fog,
			Temperature = this.temp,
			AtmospherePressure = this.pressure,
			MainWindPosition = new Vector2(this.MainWindPositionX, this.MainWindPositionY),
			MainWindDirection = new Vector2(this.MainWindDirectionX, this.MainWindDirectionY),
			TopWindPosition = new Vector2(this.TopWindPositionX, this.TopWindPositionY),
			TopWindDirection = new Vector2(this.TopWindDirectionX, this.TopWindDirectionY),
			LyingWater = this.LyingWater
		};
	}

	// Token: 0x0600ADA9 RID: 44457 RVA: 0x005088EC File Offset: 0x00506AEC
	public object Serialize(WeatherClass t)
	{
		this.time = new DateTime(t.Time).ToString("yyyy-MM-dd HH':'mm':'ss");
		this.cloud = t.Cloudness;
		this.wind_speed = t.Wind;
		this.wind_direction = t.WindDirection;
		this.wind_gustiness = t.Turbulence;
		this.rain = t.Rain;
		this.rain_intensity = t.RainRandomness;
		this.fog = t.ScaterringFogDensity;
		this.temp = t.Temperature;
		this.pressure = t.AtmospherePressure;
		this.MainWindPositionX = t.MainWindPosition.x;
		this.MainWindPositionY = t.MainWindPosition.y;
		this.MainWindDirectionX = t.MainWindDirection.x;
		this.MainWindDirectionY = t.MainWindDirection.y;
		this.TopWindPositionX = t.TopWindPosition.x;
		this.TopWindPositionY = t.TopWindPosition.y;
		this.TopWindDirectionX = t.TopWindDirection.x;
		this.TopWindDirectionY = t.TopWindDirection.y;
		this.LyingWater = t.LyingWater;
		return this;
	}

	// Token: 0x0600ADAA RID: 44458 RVA: 0x00508A18 File Offset: 0x00506C18
	public override string ToString()
	{
		return string.Format(string.Concat(new string[]
		{
			"time: ",
			this.time,
			"\ncloud: ",
			this.cloud.ToString(),
			"\nwind_speed: ",
			this.wind_speed.ToString(),
			"\nwind_direction: ",
			this.wind_direction.ToString(),
			"\nwind_gustiness: ",
			this.wind_gustiness.ToString(),
			"\nrain: ",
			this.rain.ToString(),
			"\nrain_intensity: ",
			this.rain_intensity.ToString(),
			"\nfog: ",
			this.fog.ToString(),
			"\ntemp: ",
			this.temp.ToString(),
			"\npressure: ",
			this.pressure.ToString(),
			"\n"
		}), Array.Empty<object>());
	}

	// Token: 0x04008C14 RID: 35860
	public string time;

	// Token: 0x04008C15 RID: 35861
	public float cloud;

	// Token: 0x04008C16 RID: 35862
	public float wind_speed;

	// Token: 0x04008C17 RID: 35863
	public int wind_direction;

	// Token: 0x04008C18 RID: 35864
	public float wind_gustiness;

	// Token: 0x04008C19 RID: 35865
	public float rain;

	// Token: 0x04008C1A RID: 35866
	public float rain_intensity;

	// Token: 0x04008C1B RID: 35867
	public float fog;

	// Token: 0x04008C1C RID: 35868
	public float temp;

	// Token: 0x04008C1D RID: 35869
	public float pressure;

	// Token: 0x04008C1E RID: 35870
	public float MainWindPositionX;

	// Token: 0x04008C1F RID: 35871
	public float MainWindPositionY;

	// Token: 0x04008C20 RID: 35872
	public float MainWindDirectionX;

	// Token: 0x04008C21 RID: 35873
	public float MainWindDirectionY;

	// Token: 0x04008C22 RID: 35874
	public float TopWindPositionX;

	// Token: 0x04008C23 RID: 35875
	public float TopWindPositionY;

	// Token: 0x04008C24 RID: 35876
	public float TopWindDirectionX;

	// Token: 0x04008C25 RID: 35877
	public float TopWindDirectionY;

	// Token: 0x04008C26 RID: 35878
	public float LyingWater;
}
