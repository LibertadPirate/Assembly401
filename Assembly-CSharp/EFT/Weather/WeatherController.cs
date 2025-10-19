using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Rendering.Clouds;
using EFT.Settings.Graphics;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x02001573 RID: 5491
	public class WeatherController : MonoBehaviour
	{
		// Token: 0x17001A90 RID: 6800
		// (get) Token: 0x0600AE14 RID: 44564 RVA: 0x001EBB37 File Offset: 0x001E9D37
		// (set) Token: 0x0600AE15 RID: 44565 RVA: 0x001EBB3F File Offset: 0x001E9D3F
		public float SunHeight { get; set; }

		// Token: 0x17001A91 RID: 6801
		// (get) Token: 0x0600AE16 RID: 44566 RVA: 0x0050BCBC File Offset: 0x00509EBC
		public IWeatherCurve WeatherCurve
		{
			get
			{
				if (!this.WeatherDebug.Enabled)
				{
					return this.iweatherCurve_0;
				}
				return this.WeatherDebug;
			}
		}

		// Token: 0x0600AE17 RID: 44567 RVA: 0x0050BCE8 File Offset: 0x00509EE8
		public void SetDebugDate()
		{
			TOD_CycleParameters date = this.WeatherDebug.Date;
			if (!GClass4.IsAvailable)
			{
				return;
			}
			GClass4.Instance.Cycle.DateTime = new DateTime(date.DateTime.Ticks);
			if (GClass4.Instance.CurrentTime.GameDateTime == null)
			{
				GClass4.Instance.CurrentTime.GameDateTime = new GameDateTime(date.DateTime, date.DateTime, 1f, false);
			}
			GClass4.Instance.CurrentTime.GameDateTime.Reset(date.DateTime);
		}

		// Token: 0x0600AE18 RID: 44568 RVA: 0x001EBB48 File Offset: 0x001E9D48
		public void method_0(WeatherClass[] nodes)
		{
			this.iweatherCurve_0 = new WeatherCurve(nodes);
			this.WeatherDebug.Enabled = false;
			this.WeatherDebug.CopyParams(this.iweatherCurve_0);
			Debug.Log(nodes.ToPrettyJson(Array.Empty<JsonConverter>()));
		}

		// Token: 0x0600AE19 RID: 44569 RVA: 0x001EBB83 File Offset: 0x001E9D83
		public void SetWeatherForce(WeatherClass end)
		{
			this.iweatherCurve_0 = new WeatherCurve(this.iweatherCurve_0, end);
			this.WeatherDebug.Enabled = false;
			this.WeatherDebug.CopyParams(this.iweatherCurve_0);
		}

		// Token: 0x0600AE1A RID: 44570 RVA: 0x001EBBB4 File Offset: 0x001E9DB4
		public void Awake()
		{
			WeatherController.Instance = this;
			this.WeatherDebug.SavePreset();
			CameraClass.Instance.OnCameraChanged += this.method_1;
			base.gameObject.AddComponent<WeatherEventController>();
			this.method_2();
		}

		// Token: 0x0600AE1B RID: 44571 RVA: 0x0050BD7C File Offset: 0x00509F7C
		public void method_1()
		{
			Camera camera = CameraClass.Instance.Camera;
			this.tod_Scattering_0 = camera.GetComponent<TOD_Scattering>();
			this.mboit_Scattering_0 = camera.GetComponent<MBOIT_Scattering>();
			this.cc_Sharpen_0 = camera.GetComponent<CC_Sharpen>();
			if (this.mboit_Scattering_0 != null)
			{
				this.mboit_Scattering_0.Sky = MonoBehaviourSingleton<TOD_Sky>.Instance;
			}
			if (this.tod_Scattering_0 == null)
			{
				return;
			}
			this.tod_Scattering_0.Sky = MonoBehaviourSingleton<TOD_Sky>.Instance;
			if (!Application.isPlaying)
			{
				return;
			}
			if (this.MBOITFogRemapDataV2 != null)
			{
				this.tod_Scattering_0.MBOIT = true;
			}
		}

		// Token: 0x0600AE1C RID: 44572 RVA: 0x001EBBEF File Offset: 0x001E9DEF
		public void OnDestroy()
		{
			WeatherController.Instance = null;
			if (this.RainController != null)
			{
				this.RainController.method_1();
			}
			this.Dispose();
		}

		// Token: 0x0600AE1D RID: 44573 RVA: 0x001EBC16 File Offset: 0x001E9E16
		public void Dispose()
		{
			this.CloudController.OnDisable();
			this.method_3();
			CameraClass.Instance.OnCameraChanged -= this.method_1;
		}

		// Token: 0x0600AE1E RID: 44574 RVA: 0x001EBC3F File Offset: 0x001E9E3F
		public void LateUpdate()
		{
			this.TimeOfDayController.Update();
			this.method_4();
		}

		// Token: 0x0600AE1F RID: 44575 RVA: 0x001EBC52 File Offset: 0x001E9E52
		public void Debug_SetCloudWindMultiplier(int cloudsWindMultiplier)
		{
			this.WindController.CloudWindMultiplier = (float)cloudsWindMultiplier;
		}

		// Token: 0x0600AE20 RID: 44576 RVA: 0x0050BE18 File Offset: 0x0050A018
		public void Debug_SetTestWeather(int rate)
		{
			WeatherClass[] randomTestWeatherNodes = WeatherClass.GetRandomTestWeatherNodes(rate, 12);
			this.method_0(randomTestWeatherNodes);
		}

		// Token: 0x0600AE21 RID: 44577 RVA: 0x001EBC61 File Offset: 0x001E9E61
		public void Debug_SetWeatherLog(bool subscribe)
		{
			this.isDrawDebugGui = subscribe;
		}

		// Token: 0x0600AE22 RID: 44578 RVA: 0x001EBC6A File Offset: 0x001E9E6A
		public void Debug_LoadDebugWeatherPreset(bool subscribe)
		{
			this.WeatherDebug.LoadPreset();
			this.WeatherDebug.Enabled = subscribe;
			if (subscribe)
			{
				this.SetDebugDate();
			}
		}

		// Token: 0x0600AE23 RID: 44579 RVA: 0x001EBC8C File Offset: 0x001E9E8C
		public void method_2()
		{
			Shader.EnableKeyword("_WEATHER_DEFINED");
			Shader.SetGlobalFloat(WeatherController.int_0, this.CubemapNightMult);
			Shader.SetGlobalFloat(WeatherController.int_1, this.CubemapDayMult);
		}

		// Token: 0x0600AE24 RID: 44580 RVA: 0x001EBCB8 File Offset: 0x001E9EB8
		public void method_3()
		{
			Shader.DisableKeyword("_WEATHER_DEFINED");
		}

		// Token: 0x0600AE25 RID: 44581 RVA: 0x0050BE38 File Offset: 0x0050A038
		public void method_4()
		{
			if (!GClass4.IsAvailable)
			{
				return;
			}
			float num = this.SunHeight = GClass4.Instance.SunDirection.y;
			float t = num * 0.5f + 0.5f;
			float num2 = this.FogMultyplyer.Evaluate(num);
			float num3 = this.WeatherCurve.Fog;
			num3 *= num2;
			num3 = Mathf.Clamp01(num3 - 0.001f);
			float normalizedCloudiness = (this.WeatherCurve.Cloudiness + 1f) / 2f;
			GStruct290 gstruct = (this.CloudsRemap != null) ? this.CloudsRemap.RemapCloudValue(normalizedCloudiness) : default(GStruct290);
			this.method_5(gstruct);
			GStruct304 interpolatedParams = default(GStruct304);
			if (this.tod_Scattering_0 != null && this.tod_Scattering_0.MBOIT)
			{
				DateTime dateTime = GClass4.Instance.CurrentTime.GameDateTime.Calculate();
				num3 = this.MBOITFogRemapDataV2.RemapFogValue(num3, (float)dateTime.Hour + (float)dateTime.Minute / 60f, out interpolatedParams);
			}
			float fogginess = Mathf.InverseLerp(0f, 0.4f, this.WeatherCurve.Cloudiness) * 0.5f + Mathf.InverseLerp(0.1f, 0.4f, this.WeatherCurve.Cloudiness) * 0.5f;
			this.TimeOfDayController.ContrastMinMax.y = 1.5f - Mathf.Clamp(this.WeatherCurve.Cloudiness, -1f, 0.4f) * 0.5f;
			num3 = Mathf.Max(num3, 0.001f);
			this.method_8();
			this.method_9(num3, interpolatedParams);
			this.method_10();
			this.method_11(t, fogginess);
			this.method_12(fogginess);
			this.method_13(fogginess);
			this.method_14();
		}

		// Token: 0x0600AE26 RID: 44582 RVA: 0x0050C004 File Offset: 0x0050A204
		public void method_5(in GStruct290 remapRecord)
		{
			if (Singleton<SharedGameSettingsClass>.Instantiated && !WeatherEventController.ChangeTimeInProgress)
			{
				this.method_6(Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.CloudsQuality);
			}
			if (remapRecord.IsValid)
			{
				remapRecord.Apply(this.CloudController.Settings);
			}
			this.CloudController.UpdateAmbient(this.TimeOfDayController.SH);
			Vector2 wind = this.WeatherCurve.Wind;
			Vector2 layerAOrientation;
			float num;
			WeatherController.smethod_0(wind, out layerAOrientation, out num);
			float cloudWindMultiplier = this.WindController.CloudWindMultiplier;
			this.method_7(layerAOrientation, num * cloudWindMultiplier);
		}

		// Token: 0x0600AE27 RID: 44583 RVA: 0x0050C0A0 File Offset: 0x0050A2A0
		public void method_6(CloudsMode mode)
		{
			switch (mode)
			{
			case CloudsMode.Low:
				GStruct289.Low.Apply(this.CloudController.Settings);
				return;
			case CloudsMode.Medium:
				GStruct289.Medium.Apply(this.CloudController.Settings);
				return;
			case CloudsMode.High:
				GStruct289.High.Apply(this.CloudController.Settings);
				return;
			default:
				throw new ArgumentOutOfRangeException("mode", mode, null);
			}
		}

		// Token: 0x0600AE28 RID: 44584 RVA: 0x0050C114 File Offset: 0x0050A314
		public void method_7(Vector2 layerAOrientation, float layerASpeed)
		{
			this.CloudController.Settings.LayerA.ScrollSpeed = Mathf.Lerp(this.CloudController.Settings.LayerA.MinScrollSpeed, this.CloudController.Settings.LayerA.MaxScrollSpeed, layerASpeed / 2f);
		}

		// Token: 0x0600AE29 RID: 44585 RVA: 0x001EBCC4 File Offset: 0x001E9EC4
		public void method_8()
		{
			this.WindController.SetWind(this.WeatherCurve.Wind);
		}

		// Token: 0x0600AE2A RID: 44586 RVA: 0x0050C16C File Offset: 0x0050A36C
		public void method_9(float fog, GStruct304 interpolatedParams)
		{
			if (this.tod_Scattering_0 == null)
			{
				return;
			}
			if (this.WeatherDebug.Enabled)
			{
				this.tod_Scattering_0.GlobalDensity = fog;
			}
			if (this.mboit_Scattering_0 != null && this.tod_Scattering_0.MBOIT)
			{
				this.mboit_Scattering_0.GlobalDensity = fog;
				this.mboit_Scattering_0.ScatterColorMultiplier = interpolatedParams.ColorMultiplier;
				this.mboit_Scattering_0.ScatterDensityMultiplier = interpolatedParams.DensityMultiplier;
				this.mboit_Scattering_0.ScatterDensityPower = interpolatedParams.DensityPower;
				this.mboit_Scattering_0.ScatterDensityBias = interpolatedParams.DensityBias;
				this.mboit_Scattering_0.ScatterGreyscale = interpolatedParams.GreyscaleLerpFactor;
				this.mboit_Scattering_0.SlicesDistributionExponent = interpolatedParams.SlicesDistribution;
				this.mboit_Scattering_0.SOFT_SCALE = interpolatedParams.FogSoftParticleScale;
				this.mboit_Scattering_0.HeightFalloffFactor = interpolatedParams.MBOITFogHeighFalloffFactor;
			}
		}

		// Token: 0x0600AE2B RID: 44587 RVA: 0x0050C258 File Offset: 0x0050A458
		public void method_10()
		{
			Vector2 vector = this.WeatherCurve.Wind * this.WindController.RainWindMultiplier;
			Vector3 vector2 = new Vector3(vector.x, -25f, vector.y);
			float laingWater = Mathf.Max(this.MinLyingWater, RainController.Wetting);
			this.RainController.method_14(vector2, this.WeatherCurve.Rain, laingWater, this.WeatherCurve.Cloudiness, GClass4.Instance.Cycle.Hour);
		}

		// Token: 0x0600AE2C RID: 44588 RVA: 0x001EBCDC File Offset: 0x001E9EDC
		public void method_11(float t01, float fogginess)
		{
			this.RainController.method_11(this.WeatherCurve.Rain, fogginess, this.WeatherCurve.Wind, t01);
		}

		// Token: 0x0600AE2D RID: 44589 RVA: 0x001EBD01 File Offset: 0x001E9F01
		public void method_12(float fogginess)
		{
			GClass4.Instance.Atmosphere.Fogginess = Mathf.Clamp01(fogginess);
		}

		// Token: 0x0600AE2E RID: 44590 RVA: 0x001EBD18 File Offset: 0x001E9F18
		public void method_13(float fogginess)
		{
			if (this.cc_Sharpen_0 == null)
			{
				return;
			}
			this.cc_Sharpen_0.WeatherDesaturate = Mathf.Lerp(this.MinMaxAmmount.x, this.MinMaxAmmount.y, fogginess);
		}

		// Token: 0x0600AE2F RID: 44591 RVA: 0x001EBD50 File Offset: 0x001E9F50
		public void method_14()
		{
			Shader.SetGlobalColor(WeatherController.int_2, this.TimeOfDayController.TopHorizontSkyColor);
			Shader.SetGlobalColor(WeatherController.int_3, Color.clear);
		}

		// Token: 0x0600AE32 RID: 44594 RVA: 0x0050C2E0 File Offset: 0x0050A4E0
		[CompilerGenerated]
		public static void smethod_0(in Vector2 input, out Vector2 direction, out float magnitude)
		{
			Vector2 vector = input;
			magnitude = vector.magnitude;
			direction = (((double)magnitude > 0.0001) ? (input / magnitude) : Vector2.zero);
		}

		// Token: 0x0600AE33 RID: 44595 RVA: 0x001EBDDD File Offset: 0x001E9FDD
		[CompilerGenerated]
		public static float smethod_1(Vector2 direction)
		{
			return Mathf.Repeat(Mathf.Atan2(-direction.y, -direction.x) * 57.29578f, 360f);
		}

		// Token: 0x04008CD5 RID: 36053
		public static WeatherController Instance;

		// Token: 0x04008CD6 RID: 36054
		public WindController WindController;

		// Token: 0x04008CD7 RID: 36055
		public RainController RainController;

		// Token: 0x04008CD8 RID: 36056
		public Camera PlayerCamera;

		// Token: 0x04008CD9 RID: 36057
		[Header("Clouds")]
		public CloudController CloudController;

		// Token: 0x04008CDA RID: 36058
		public CloudRemapData CloudsRemap;

		// Token: 0x04008CDB RID: 36059
		[Header("Desaturate")]
		[GAttribute6(-0.5f, 1f, -1f)]
		public Vector2 MinMaxAmmount;

		// Token: 0x04008CDC RID: 36060
		public float MinLyingWater;

		// Token: 0x04008CDD RID: 36061
		public AnimationCurve FogMultyplyer;

		// Token: 0x04008CDE RID: 36062
		public ToDController TimeOfDayController;

		// Token: 0x04008CDF RID: 36063
		public bool isDrawDebugGui;

		// Token: 0x04008CE0 RID: 36064
		public float CubemapDayMult = 0.55f;

		// Token: 0x04008CE1 RID: 36065
		public float CubemapNightMult = -0.78f;

		// Token: 0x04008CE2 RID: 36066
		[CompilerGenerated]
		private float float_0;

		// Token: 0x04008CE3 RID: 36067
		public FogRemapData MBOITFogRemapData;

		// Token: 0x04008CE4 RID: 36068
		public FogRemapDataV2 MBOITFogRemapDataV2;

		// Token: 0x04008CE5 RID: 36069
		public WeatherDebug WeatherDebug;

		// Token: 0x04008CE6 RID: 36070
		private bool bool_0;

		// Token: 0x04008CE7 RID: 36071
		private float float_1;

		// Token: 0x04008CE8 RID: 36072
		private bool bool_1;

		// Token: 0x04008CE9 RID: 36073
		private IWeatherCurve iweatherCurve_0 = new WeatherCurve();

		// Token: 0x04008CEA RID: 36074
		private TOD_Scattering tod_Scattering_0;

		// Token: 0x04008CEB RID: 36075
		private MBOIT_Scattering mboit_Scattering_0;

		// Token: 0x04008CEC RID: 36076
		private CC_Sharpen cc_Sharpen_0;

		// Token: 0x04008CED RID: 36077
		private static readonly int int_0 = Shader.PropertyToID("_CubemapNightMultiplier");

		// Token: 0x04008CEE RID: 36078
		private static readonly int int_1 = Shader.PropertyToID("_CubemapDayMultiplier");

		// Token: 0x04008CEF RID: 36079
		private static readonly int int_2 = Shader.PropertyToID("_TopHorizontSkyColor");

		// Token: 0x04008CF0 RID: 36080
		private static readonly int int_3 = Shader.PropertyToID("_MinAmbientColor");
	}
}
