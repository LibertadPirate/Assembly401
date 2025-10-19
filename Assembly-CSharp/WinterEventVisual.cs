using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.Weather;
using UnityEngine;

// Token: 0x02000853 RID: 2131
public class WinterEventVisual : MonoBehaviour, GInterface49
{
	// Token: 0x17000A79 RID: 2681
	// (get) Token: 0x060044BC RID: 17596 RVA: 0x001A56C8 File Offset: 0x001A38C8
	public static LoggerClass LoggerClass
	{
		get
		{
			return Class443.Logger;
		}
	}

	// Token: 0x17000A7A RID: 2682
	// (get) Token: 0x060044BD RID: 17597 RVA: 0x001A56CF File Offset: 0x001A38CF
	public WeatherObstacle WinterWeatherObstacle
	{
		get
		{
			return this.WinterWeatherObstacle;
		}
	}

	// Token: 0x17000A7B RID: 2683
	// (get) Token: 0x060044BE RID: 17598 RVA: 0x001A56D7 File Offset: 0x001A38D7
	public float Single_0
	{
		get
		{
			return this.Common.x;
		}
	}

	// Token: 0x17000A7C RID: 2684
	// (get) Token: 0x060044BF RID: 17599 RVA: 0x001A56E4 File Offset: 0x001A38E4
	public float Single_1
	{
		get
		{
			return this.Common.y;
		}
	}

	// Token: 0x060044C0 RID: 17600 RVA: 0x0037E5D0 File Offset: 0x0037C7D0
	public void Start()
	{
		GInterface29 controller = Class443.Controller;
		if (controller != null)
		{
			controller.Register(this);
			return;
		}
		Class443.OnInitialized += this.method_0;
	}

	// Token: 0x060044C1 RID: 17601 RVA: 0x0037E600 File Offset: 0x0037C800
	public void OnDestroy()
	{
		CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
		if (cancellationTokenSource != null)
		{
			cancellationTokenSource.Cancel();
		}
		Class443.OnInitialized -= this.method_0;
		GInterface29 controller = Class443.Controller;
		if (controller != null)
		{
			controller.Unregister(this);
		}
	}

	// Token: 0x060044C2 RID: 17602 RVA: 0x001A56F1 File Offset: 0x001A38F1
	public void method_0(GInterface29 controller)
	{
		Class443.OnInitialized -= this.method_0;
		controller.Register(this);
	}

	// Token: 0x060044C3 RID: 17603 RVA: 0x0037E640 File Offset: 0x0037C840
	public void StormSetup()
	{
		WinterEventVisual.LoggerClass.LogTrace("StormSetup()", Array.Empty<object>());
		if (this.cancellationTokenSource_0 != null)
		{
			WinterEventVisual.LoggerClass.LogError("Storm already started", Array.Empty<object>());
			return;
		}
		WeatherDebug weather = WinterEventVisual.smethod_0();
		this.cancellationTokenSource_0 = new CancellationTokenSource();
		this.task_0 = this.method_2(weather, this.cancellationTokenSource_0.Token);
		this.task_0.HandleExceptions();
	}

	// Token: 0x060044C4 RID: 17604 RVA: 0x0037E6B4 File Offset: 0x0037C8B4
	public void StormSetupOnReconnect()
	{
		WinterEventVisual.LoggerClass.LogTrace("StormSetupOnReconnect()", Array.Empty<object>());
		if (this.cancellationTokenSource_0 != null)
		{
			WinterEventVisual.LoggerClass.LogError("Storm already started", Array.Empty<object>());
			return;
		}
		WeatherDebug weather = WinterEventVisual.smethod_0();
		this.method_1(weather);
	}

	// Token: 0x060044C5 RID: 17605 RVA: 0x0037E700 File Offset: 0x0037C900
	public static WeatherDebug smethod_0()
	{
		WeatherController instance = WeatherController.Instance;
		WeatherDebug weatherDebug = instance.WeatherDebug;
		weatherDebug.CopyParams(instance.WeatherCurve);
		weatherDebug.Rain = 0f;
		weatherDebug.Enabled = true;
		return weatherDebug;
	}

	// Token: 0x060044C6 RID: 17606 RVA: 0x0037E738 File Offset: 0x0037C938
	public void method_1(WeatherDebug weather)
	{
		WinterEventVisual.LoggerClass.LogTrace("StormSetupOnReconnect begin", Array.Empty<object>());
		weather.WindMagnitude = this.WIND_MAX;
		weather.CloudDensity = this.CLOUDS_MAX;
		weather.Fog = this.FOG_MAX;
		weather.Rain = this.SNOWY_MAX;
		weather.Enabled = true;
		WinterEventVisual.LoggerClass.LogTrace("StormSetupOnReconnect complete", Array.Empty<object>());
	}

	// Token: 0x060044C7 RID: 17607 RVA: 0x0037E7A4 File Offset: 0x0037C9A4
	public Task method_2(WeatherDebug weather, CancellationToken token)
	{
		WinterEventVisual.Struct152 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.winterEventVisual_0 = this;
		@struct.weather = weather;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WinterEventVisual.Struct152>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060044C8 RID: 17608 RVA: 0x0037E7F8 File Offset: 0x0037C9F8
	public Task method_3(WeatherDebug weather, CancellationToken token)
	{
		WinterEventVisual.Struct153 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.winterEventVisual_0 = this;
		@struct.weather = weather;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WinterEventVisual.Struct153>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060044C9 RID: 17609 RVA: 0x0037E84C File Offset: 0x0037CA4C
	public Task method_4(WeatherDebug weather, CancellationToken token)
	{
		WinterEventVisual.Struct146 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.winterEventVisual_0 = this;
		@struct.weather = weather;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WinterEventVisual.Struct146>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060044CA RID: 17610 RVA: 0x0037E8A0 File Offset: 0x0037CAA0
	public Task method_5(WeatherDebug weather, CancellationToken token)
	{
		WinterEventVisual.Struct147 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.winterEventVisual_0 = this;
		@struct.weather = weather;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WinterEventVisual.Struct147>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060044CB RID: 17611 RVA: 0x0037E8F4 File Offset: 0x0037CAF4
	public Task method_6(WeatherDebug weather, CancellationToken token)
	{
		WinterEventVisual.Struct149 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.winterEventVisual_0 = this;
		@struct.weather = weather;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WinterEventVisual.Struct149>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060044CC RID: 17612 RVA: 0x0037E948 File Offset: 0x0037CB48
	public static Task smethod_1(RainController rainController, float delaySeconds, float incrementSeconds, float maximum, CancellationToken token)
	{
		WinterEventVisual.Struct150 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.rainController = rainController;
		@struct.delaySeconds = delaySeconds;
		@struct.incrementSeconds = incrementSeconds;
		@struct.maximum = maximum;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WinterEventVisual.Struct150>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060044CD RID: 17613 RVA: 0x0037E9AC File Offset: 0x0037CBAC
	public Task method_7(RainController rainController, CancellationToken token)
	{
		WinterEventVisual.Struct151 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.winterEventVisual_0 = this;
		@struct.rainController = rainController;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WinterEventVisual.Struct151>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060044CE RID: 17614 RVA: 0x0037EA00 File Offset: 0x0037CC00
	public Task method_8(RainController rainController, CancellationToken token)
	{
		WinterEventVisual.Struct148 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.winterEventVisual_0 = this;
		@struct.rainController = rainController;
		@struct.token = token;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<WinterEventVisual.Struct148>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04003859 RID: 14425
	public WeatherObstacle WinterWeatherObstacle;

	// Token: 0x0400385A RID: 14426
	[Range(0f, 1f)]
	public float WIND_MAX = 1f;

	// Token: 0x0400385B RID: 14427
	[Range(0f, 1f)]
	public float CLOUDS_MAX = 0.3f;

	// Token: 0x0400385C RID: 14428
	[Range(0f, 0.255f)]
	public float FOG_MAX = 0.025f;

	// Token: 0x0400385D RID: 14429
	[Range(0f, 1f)]
	public float SNOW_FLAKES_MAX = 1f;

	// Token: 0x0400385E RID: 14430
	[Range(0f, 1f)]
	public float SNOWY_MAX = 1f;

	// Token: 0x0400385F RID: 14431
	public Vector2 Common = new Vector2(0f, 120f);

	// Token: 0x04003860 RID: 14432
	public Vector2 Wind = new Vector2(0f, 30f);

	// Token: 0x04003861 RID: 14433
	public Vector2 Clouds = new Vector2(10f, 30f);

	// Token: 0x04003862 RID: 14434
	public Vector2 Fog = new Vector2(20f, 40f);

	// Token: 0x04003863 RID: 14435
	public Vector2 SnowFlakes = new Vector2(30f, 50f);

	// Token: 0x04003864 RID: 14436
	public Vector2 Snowy = new Vector2(30f, 60f);

	// Token: 0x04003865 RID: 14437
	public Vector2 Opaqueness = new Vector2(90f, 120f);

	// Token: 0x04003866 RID: 14438
	public float SnowFlakesSideSpeedIncrementSeconds = 5f;

	// Token: 0x04003867 RID: 14439
	public float SnowFlakesSideSpeedMaximum = 0.25f;

	// Token: 0x04003868 RID: 14440
	private Task task_0;

	// Token: 0x04003869 RID: 14441
	private CancellationTokenSource cancellationTokenSource_0;
}
