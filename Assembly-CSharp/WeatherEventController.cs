using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Weather;
using UnityEngine;

// Token: 0x020005B8 RID: 1464
public class WeatherEventController : MonoBehaviour
{
	// Token: 0x17000801 RID: 2049
	// (get) Token: 0x06002FEE RID: 12270 RVA: 0x0019660A File Offset: 0x0019480A
	// (set) Token: 0x06002FEF RID: 12271 RVA: 0x00196612 File Offset: 0x00194812
	public bool EventActive { get; set; }

	// Token: 0x17000802 RID: 2050
	// (get) Token: 0x06002FF0 RID: 12272 RVA: 0x0019661B File Offset: 0x0019481B
	// (set) Token: 0x06002FF1 RID: 12273 RVA: 0x00196622 File Offset: 0x00194822
	public static bool ChangeTimeInProgress { get; set; }

	// Token: 0x17000803 RID: 2051
	// (get) Token: 0x06002FF2 RID: 12274 RVA: 0x0019662A File Offset: 0x0019482A
	// (set) Token: 0x06002FF3 RID: 12275 RVA: 0x00196632 File Offset: 0x00194832
	public int DesiredHour { get; set; } = 21;

	// Token: 0x17000804 RID: 2052
	// (get) Token: 0x06002FF4 RID: 12276 RVA: 0x0019663B File Offset: 0x0019483B
	// (set) Token: 0x06002FF5 RID: 12277 RVA: 0x00196643 File Offset: 0x00194843
	public int DesiredMinute { get; set; } = 40;

	// Token: 0x17000805 RID: 2053
	// (get) Token: 0x06002FF6 RID: 12278 RVA: 0x0019664C File Offset: 0x0019484C
	public WeatherClass DestWeatherNode { get; } = new WeatherClass();

	// Token: 0x17000806 RID: 2054
	// (get) Token: 0x06002FF7 RID: 12279 RVA: 0x00196654 File Offset: 0x00194854
	public GameDateTime GameDateTime
	{
		get
		{
			return GClass4.Instance.CurrentTime.GameDateTime;
		}
	}

	// Token: 0x06002FF8 RID: 12280 RVA: 0x00196665 File Offset: 0x00194865
	public void Awake()
	{
		WeatherEventController.Instance = this;
	}

	// Token: 0x06002FF9 RID: 12281 RVA: 0x0019666D File Offset: 0x0019486D
	public void OnDestroy()
	{
		WeatherEventController.Instance = null;
	}

	// Token: 0x06002FFA RID: 12282 RVA: 0x00332588 File Offset: 0x00330788
	public void Update()
	{
		if (!this.EventActive && !WeatherEventController.ChangeTimeInProgress)
		{
			return;
		}
		DateTime gameDateTime = this.GameDateTime.Calculate();
		this.currentPercantage = Mathf.Clamp01((float)(gameDateTime.Ticks - this.long_0) / (float)(this.dateTime_0.Ticks - this.long_0));
		if (this.currentPercantage >= 1f && WeatherEventController.ChangeTimeInProgress)
		{
			WeatherEventController.ChangeTimeInProgress = false;
			this.GameDateTime.ResetForce(gameDateTime);
			this.GameDateTime.TimeFactorMod = 1f;
			GClass4.Instance.UpdateInterval = this.float_1;
			GClass4.Instance.CurrentTime.LockCurrentTime = true;
		}
	}

	// Token: 0x06002FFB RID: 12283 RVA: 0x00332638 File Offset: 0x00330838
	public void SetWeather(GClass1908 weatherSettings)
	{
		this.SetWeather(weatherSettings.Hour, weatherSettings.Minute, weatherSettings.Cloudness, weatherSettings.WindDirection, weatherSettings.Wind, weatherSettings.Rain, weatherSettings.RainRandomness, weatherSettings.ScaterringFogDensity, weatherSettings.TopWindDirection);
	}

	// Token: 0x06002FFC RID: 12284 RVA: 0x00332684 File Offset: 0x00330884
	public void SetWeather(int hours, int minutes, float cloudness, int windDirection, float wind, float rain, float rainRandomness, float scaterringFogDensity, Vector2 topWindDirection)
	{
		this.DesiredHour = hours;
		this.DesiredMinute = minutes;
		this.DestWeatherNode.Cloudness = cloudness;
		this.DestWeatherNode.WindDirection = windDirection;
		this.DestWeatherNode.Wind = wind;
		this.DestWeatherNode.Rain = rain;
		this.DestWeatherNode.RainRandomness = rainRandomness;
		this.DestWeatherNode.Temperature = 20f;
		this.DestWeatherNode.AtmospherePressure = 760f;
		this.DestWeatherNode.ScaterringFogDensity = scaterringFogDensity;
		this.DestWeatherNode.TopWindDirection = topWindDirection;
	}

	// Token: 0x06002FFD RID: 12285 RVA: 0x0033271C File Offset: 0x0033091C
	public void Activate(bool val, int fromPercent = 0, bool force = false)
	{
		this.EventActive = val;
		if (this.EventActive)
		{
			float num = (float)fromPercent / 100f;
			this.float_0 = this.GameDateTime.TimeFactor;
			DateTime dateTime = this.GameDateTime.Calculate();
			this.dateTime_0 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, this.DesiredHour, this.DesiredMinute, dateTime.Second, DateTimeKind.Utc);
			if (this.dateTime_0 < dateTime)
			{
				this.dateTime_0 = this.dateTime_0.AddDays(1.0);
			}
			int num2 = Mathf.CeilToInt(this.SecToChange * (1f - num));
			TimeSpan timeSpan = this.dateTime_0.Subtract(dateTime);
			TimeSpan timeSpan2 = EFTDateTimeClass.Now.AddSeconds((double)num2).Subtract(DateTime.Now);
			if (num2 > 0 && !force)
			{
				float timeFactorMod = (float)timeSpan.Ticks / (float)timeSpan2.Ticks / this.float_0;
				this.GameDateTime.TimeFactorMod = timeFactorMod;
			}
			long value = (long)((float)timeSpan.Ticks * num);
			this.DestWeatherNode.Time = EFTDateTimeClass.MoscowNow.AddSeconds((double)Mathf.Max(num2, 1)).Ticks;
			WeatherController.Instance.SetWeatherForce(this.DestWeatherNode);
			this.float_1 = GClass4.Instance.UpdateInterval;
			GClass4.Instance.UpdateInterval = 0f;
			this.GameDateTime.Lock();
			if (force)
			{
				GClass4.Instance.CurrentTime.LockCurrentTime = false;
				this.GameDateTime.ResetForce(this.dateTime_0);
				GClass4.Instance.CurrentTime.AddSeconds(0f);
				this.GameDateTime.TimeFactorMod = 1f;
				GClass4.Instance.UpdateInterval = this.float_1;
				GClass4.Instance.CurrentTime.LockCurrentTime = true;
				WeatherEventController.ChangeTimeInProgress = false;
			}
			else
			{
				this.GameDateTime.ResetForce(dateTime.AddTicks(value));
				WeatherEventController.ChangeTimeInProgress = true;
			}
			this.long_0 = dateTime.Ticks;
			return;
		}
		float num3 = (float)fromPercent / 100f;
		int a = Mathf.CeilToInt(this.SecToChange * (1f - num3));
		this.DestWeatherNode.Time = EFTDateTimeClass.MoscowNow.AddSeconds((double)Mathf.Max(a, 1)).Ticks;
	}

	// Token: 0x06002FFE RID: 12286 RVA: 0x00196675 File Offset: 0x00194875
	public void method_0()
	{
		this.SetWeather(new GClass1908());
		this.Activate(true, 0, false);
	}

	// Token: 0x040025E5 RID: 9701
	public static WeatherEventController Instance;

	// Token: 0x040025E6 RID: 9702
	public const string WEATHER_EVENT = "weatherEvent";

	// Token: 0x040025E7 RID: 9703
	public const int PRAY_ANIMATION_LAYER = 17;

	// Token: 0x040025E8 RID: 9704
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x040025E9 RID: 9705
	[CompilerGenerated]
	private static bool bool_1;

	// Token: 0x040025EA RID: 9706
	private float float_0;

	// Token: 0x040025EB RID: 9707
	[CompilerGenerated]
	private int int_0;

	// Token: 0x040025EC RID: 9708
	[CompilerGenerated]
	private int int_1;

	// Token: 0x040025ED RID: 9709
	public float SecToChange = 45f;

	// Token: 0x040025EE RID: 9710
	private DateTime dateTime_0;

	// Token: 0x040025EF RID: 9711
	[CompilerGenerated]
	private readonly WeatherClass weatherClass;

	// Token: 0x040025F0 RID: 9712
	public float currentPercantage;

	// Token: 0x040025F1 RID: 9713
	private long long_0;

	// Token: 0x040025F2 RID: 9714
	private float float_1;
}
