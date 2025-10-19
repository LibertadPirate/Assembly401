using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Rendering;
using WaterSSR;

namespace EFT.Weather
{
	// Token: 0x02001572 RID: 5490
	[ExecuteAlways]
	public class TODSkySimple : MonoBehaviourSingleton<TODSkySimple>, GInterface0
	{
		// Token: 0x17001A82 RID: 6786
		// (get) Token: 0x0600ADEA RID: 44522 RVA: 0x001EB8EC File Offset: 0x001E9AEC
		// (set) Token: 0x0600ADEB RID: 44523 RVA: 0x001EB8F4 File Offset: 0x001E9AF4
		public Vector3 SunDirection { get; set; }

		// Token: 0x17001A83 RID: 6787
		// (get) Token: 0x0600ADEC RID: 44524 RVA: 0x001EB8FD File Offset: 0x001E9AFD
		// (set) Token: 0x0600ADED RID: 44525 RVA: 0x001EB905 File Offset: 0x001E9B05
		public float UpdateInterval { get; set; }

		// Token: 0x17001A84 RID: 6788
		// (get) Token: 0x0600ADEE RID: 44526 RVA: 0x001EB90E File Offset: 0x001E9B0E
		public float ForceIndoor
		{
			get
			{
				return this._forceIndoor;
			}
		}

		// Token: 0x17001A85 RID: 6789
		// (get) Token: 0x0600ADEF RID: 44527 RVA: 0x001EB916 File Offset: 0x001E9B16
		// (set) Token: 0x0600ADF0 RID: 44528 RVA: 0x001EB91E File Offset: 0x001E9B1E
		public float ClearSky { get; set; } = 1f;

		// Token: 0x17001A86 RID: 6790
		// (get) Token: 0x0600ADF1 RID: 44529 RVA: 0x001EB927 File Offset: 0x001E9B27
		// (set) Token: 0x0600ADF2 RID: 44530 RVA: 0x001EB92F File Offset: 0x001E9B2F
		public float SunVisibility { get; set; }

		// Token: 0x17001A87 RID: 6791
		// (get) Token: 0x0600ADF3 RID: 44531 RVA: 0x001EB938 File Offset: 0x001E9B38
		// (set) Token: 0x0600ADF4 RID: 44532 RVA: 0x001EB940 File Offset: 0x001E9B40
		public bool IsDay { get; set; }

		// Token: 0x17001A88 RID: 6792
		// (get) Token: 0x0600ADF5 RID: 44533 RVA: 0x001EB949 File Offset: 0x001E9B49
		// (set) Token: 0x0600ADF6 RID: 44534 RVA: 0x001EB951 File Offset: 0x001E9B51
		public bool IsNight { get; set; }

		// Token: 0x17001A89 RID: 6793
		// (get) Token: 0x0600ADF7 RID: 44535 RVA: 0x001EB95A File Offset: 0x001E9B5A
		// (set) Token: 0x0600ADF8 RID: 44536 RVA: 0x001EB962 File Offset: 0x001E9B62
		public TOD_CycleParameters Cycle { get; set; }

		// Token: 0x17001A8A RID: 6794
		// (get) Token: 0x0600ADF9 RID: 44537 RVA: 0x001EB96B File Offset: 0x001E9B6B
		// (set) Token: 0x0600ADFA RID: 44538 RVA: 0x001EB973 File Offset: 0x001E9B73
		public TOD_Time CurrentTime { get; set; }

		// Token: 0x17001A8B RID: 6795
		// (get) Token: 0x0600ADFB RID: 44539 RVA: 0x001EB97C File Offset: 0x001E9B7C
		// (set) Token: 0x0600ADFC RID: 44540 RVA: 0x001EB984 File Offset: 0x001E9B84
		public TOD_AtmosphereParameters Atmosphere { get; set; }

		// Token: 0x17001A8C RID: 6796
		// (get) Token: 0x0600ADFD RID: 44541 RVA: 0x001EB98D File Offset: 0x001E9B8D
		// (set) Token: 0x0600ADFE RID: 44542 RVA: 0x001EB995 File Offset: 0x001E9B95
		public SphericalHarmonicsL2 SH { get; set; }

		// Token: 0x17001A8D RID: 6797
		// (get) Token: 0x0600ADFF RID: 44543 RVA: 0x001EB99E File Offset: 0x001E9B9E
		public Transform LightTransform
		{
			get
			{
				return this.LightSource.transform;
			}
		}

		// Token: 0x17001A8E RID: 6798
		// (get) Token: 0x0600AE00 RID: 44544 RVA: 0x001EB9AB File Offset: 0x001E9BAB
		public VolumetricLight VolumetricLight
		{
			get
			{
				return this.LightSource.GetComponent<VolumetricLight>();
			}
		}

		// Token: 0x17001A8F RID: 6799
		// (get) Token: 0x0600AE01 RID: 44545 RVA: 0x001EB9B8 File Offset: 0x001E9BB8
		public Light LightObject
		{
			get
			{
				return this.LightSource;
			}
		}

		// Token: 0x0600AE02 RID: 44546 RVA: 0x001EB9C0 File Offset: 0x001E9BC0
		public Vector3 LightDirectionExtrapolated(float addTime)
		{
			return Vector3.zero;
		}

		// Token: 0x0600AE03 RID: 44547 RVA: 0x001EB9C7 File Offset: 0x001E9BC7
		public override void Awake()
		{
			base.Awake();
			this.Initialize();
		}

		// Token: 0x0600AE04 RID: 44548 RVA: 0x0050B540 File Offset: 0x00509740
		public void Initialize()
		{
			GClass4.RegisterInstance(this);
			this.method_2();
			if (CameraClass.Exist)
			{
				CameraClass.Instance.OnCameraChanged += this.method_1;
			}
			WaterRendererv3.DisableSnowMask(true);
			if (this.CurrentTime == null)
			{
				this.CurrentTime = base.GetComponent<TOD_Time>();
			}
			this.CurrentTime.OnGameTimeUpdated += this.method_0;
		}

		// Token: 0x0600AE05 RID: 44549 RVA: 0x001EB9D5 File Offset: 0x001E9BD5
		public void method_0()
		{
			this.CurrentTime.LockCurrentTime = true;
		}

		// Token: 0x0600AE06 RID: 44550 RVA: 0x001EB9E3 File Offset: 0x001E9BE3
		public override void OnDestroy()
		{
			base.OnDestroy();
			this.Dispose();
		}

		// Token: 0x0600AE07 RID: 44551 RVA: 0x001EB9F1 File Offset: 0x001E9BF1
		public void Dispose()
		{
			if (CameraClass.Exist)
			{
				CameraClass.Instance.OnCameraChanged -= this.method_1;
			}
			this.CurrentTime.OnGameTimeUpdated -= this.method_0;
		}

		// Token: 0x0600AE08 RID: 44552 RVA: 0x0050B5B0 File Offset: 0x005097B0
		public void SetDebugCamera(Camera camera)
		{
			if (CameraClass.Instance.Camera != camera)
			{
				CameraClass.Instance.SetCamera(camera);
			}
			if (this.VolumetricLight != null)
			{
				VolumetricLightRenderer.RemoveLight(this.VolumetricLight);
				VolumetricLightRenderer.AddLight(this.VolumetricLight);
			}
		}

		// Token: 0x0600AE09 RID: 44553 RVA: 0x001EBA27 File Offset: 0x001E9C27
		public void method_1()
		{
			if (this.VolumetricLight != null)
			{
				VolumetricLightRenderer.AddLight(this.VolumetricLight);
			}
		}

		// Token: 0x0600AE0A RID: 44554 RVA: 0x0050B600 File Offset: 0x00509800
		public void Update()
		{
			if (!GClass4.IsAvailable)
			{
				return;
			}
			if (this.AmbientLight == null)
			{
				return;
			}
			this.SunDirection = -this.LightTransform.forward;
			Shader.SetGlobalVector(TODSkySimple.int_1, this.SunDirection);
			float y = this.SunDirection.y;
			float num = y * 0.5f + 0.5f;
			this.color_1 = this.LightColorGradient.Evaluate(num);
			TODSkySimple.Struct798 @struct = this.method_3(y, num);
			this.SH = @struct.FullSH;
			SphericalHarmonicsL2 sh = this.SH;
			this.AmbientLight.SetSH(this.SH);
			if (Singleton<SharedGameSettingsClass>.Instantiated && !WeatherEventController.ChangeTimeInProgress)
			{
				GraphicsSettingsClass settings = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings;
				this.UpdateInterval = this.float_2[settings.ShadowsQuality];
			}
			this.method_8();
		}

		// Token: 0x0600AE0B RID: 44555 RVA: 0x001EBA42 File Offset: 0x001E9C42
		public void method_2()
		{
			if (this.AtmosphereCubemap != null)
			{
				Shader.EnableKeyword("USE_SIMPLE_REFLECTION_PROBE");
			}
			else
			{
				Shader.DisableKeyword("USE_SIMPLE_REFLECTION_PROBE");
			}
			Shader.SetGlobalTexture(TODSkySimple.int_0, this.AtmosphereCubemap);
		}

		// Token: 0x0600AE0C RID: 44556 RVA: 0x0050B6E4 File Offset: 0x005098E4
		public TODSkySimple.Struct798 method_3(float t, float t01)
		{
			TODSkySimple.Struct798 @struct = new TODSkySimple.Struct798
			{
				FullSH = default(SphericalHarmonicsL2),
				SHWithoutTop = default(SphericalHarmonicsL2)
			};
			Vector3 sunDirection = this.SunDirection;
			sunDirection.y = 0f;
			sunDirection.Normalize();
			float t2 = this.AmbientContrast.Evaluate(t);
			float t3 = this.AmbientSaturation.Evaluate(t);
			float b = this.AmbientBrightness.Evaluate(t);
			float light = Mathf.Lerp(0.003f, 0.25f, Mathf.InverseLerp(0.07f, 1f, t));
			Color color = this.color_1;
			color = this.method_6(color, t2);
			color = this.method_7(light, color, 1f);
			color = this.method_5(color, t3);
			color *= b;
			color = this.method_4(color);
			Vector3 vector = -this.SunDirection;
			vector = (vector + Vector3.down).normalized;
			float intensity = this.BounceHarmonicIntensity.Evaluate(t);
			@struct.SHWithoutTop.AddDirectionalLight(vector, color, intensity);
			Color color2 = this.AddAmbient.Evaluate(t01);
			color2 += this.CloudnessLightColor * Mathf.Clamp01(t) * 0.333f;
			color2 = this.method_6(color2, t2);
			color2 = this.method_7(light, color2, 1f);
			color2 = this.method_5(color2, t3);
			color2 *= b;
			color2 = this.method_4(color2);
			@struct.SHWithoutTop.AddAmbientLight(color2);
			@struct.FullSH += @struct.SHWithoutTop;
			Color color3 = this.AddTopAmbient.Evaluate(t01);
			color3 = this.method_6(color3, t2);
			color3 = this.method_7(light, color3, 1f);
			color3 = this.method_5(color3, t3);
			color3 *= b;
			color3 = this.method_4(color3);
			@struct.FullSH.AddDirectionalLight(Vector3.up, color3, 1f);
			SphericalHarmonicsL2 sphericalHarmonicsL = default(SphericalHarmonicsL2);
			sphericalHarmonicsL.AddAmbientLight(this.color_0);
			float rhs = 1f - this.HarmonicsDaylight;
			sphericalHarmonicsL *= this.HarmonicsDaylight;
			@struct.FullSH = @struct.FullSH * rhs + sphericalHarmonicsL;
			@struct.SHWithoutTop = @struct.SHWithoutTop * rhs + sphericalHarmonicsL;
			return @struct;
		}

		// Token: 0x0600AE0D RID: 44557 RVA: 0x001EBA78 File Offset: 0x001E9C78
		public Color method_4(Color color)
		{
			return new Color(Mathf.Max(0f, color.r), Mathf.Max(0f, color.g), Mathf.Max(0f, color.b));
		}

		// Token: 0x0600AE0E RID: 44558 RVA: 0x0050B968 File Offset: 0x00509B68
		public Color method_5(Color color, float t)
		{
			float a = (color.r + color.g + color.b) * 0.33333334f;
			return new Color(Mathf.LerpUnclamped(a, color.r, t), Mathf.LerpUnclamped(a, color.g, t), Mathf.LerpUnclamped(a, color.b, t));
		}

		// Token: 0x0600AE0F RID: 44559 RVA: 0x001EBAAF File Offset: 0x001E9CAF
		public Color method_6(Color color, float t)
		{
			return new Color(Mathf.LerpUnclamped(0.5f, color.r, t), Mathf.LerpUnclamped(0.5f, color.g, t), Mathf.LerpUnclamped(0.5f, color.b, t));
		}

		// Token: 0x0600AE10 RID: 44560 RVA: 0x001EBAE9 File Offset: 0x001E9CE9
		public Color method_7(float light, Color color, float t)
		{
			return new Color(Mathf.LerpUnclamped(light, color.r, t), Mathf.LerpUnclamped(light, color.g, t), Mathf.LerpUnclamped(light, color.b, t));
		}

		// Token: 0x0600AE11 RID: 44561 RVA: 0x0050B9BC File Offset: 0x00509BBC
		public void method_8()
		{
			int year = this.Cycle.Year;
			int month = this.Cycle.Month;
			int day = this.Cycle.Day;
			float num = this.Cycle.Hour - this.UTC;
			float num2 = (float)(367 * year) - 7f * ((float)year + (float)(month + 9) / 12f) / 4f + (float)(275 * month) / 9f + (float)day - 730530f + num / 24f;
			float f = 0.017453292f * this.Latitude;
			float num3 = Mathf.Sin(f);
			float num4 = Mathf.Cos(f);
			float num5 = 23.4393f - 3.563E-07f * num2;
			float f2 = 0.017453292f * num5;
			float num6 = Mathf.Sin(f2);
			float num7 = Mathf.Cos(f2);
			float longitude = this.Longitude;
			float num8 = 1.5707964f;
			float num9 = 282.9404f + 4.70935E-05f * num2;
			float num10 = 0.016709f - 1.151E-09f * num2;
			float num11 = 356.047f + 0.98560023f * num2;
			float num12 = 0.017453292f * num11;
			float num13 = Mathf.Sin(num12);
			float num14 = Mathf.Cos(num12);
			float f3 = num12 + num10 * num13 * (1f + num10 * num14);
			float num15 = Mathf.Sin(f3);
			float num16 = Mathf.Cos(f3) - num10;
			float num17 = Mathf.Sqrt(1f - num10 * num10) * num15;
			float num18 = 57.29578f * Mathf.Atan2(num17, num16);
			float num19 = Mathf.Sqrt(num16 * num16 + num17 * num17);
			float num20 = num18 + num9;
			float f4 = 0.017453292f * num20;
			float num21 = Mathf.Sin(f4);
			float num22 = Mathf.Cos(f4);
			float num23 = num19 * num22;
			float num24 = num19 * num21;
			float num25 = num23;
			float num26 = num24 * num7;
			float y = num24 * num6;
			float num27 = Mathf.Atan2(num26, num25);
			float f5 = Mathf.Atan2(y, Mathf.Sqrt(num25 * num25 + num26 * num26));
			float num28 = Mathf.Sin(f5);
			float num29 = Mathf.Cos(f5);
			float num30 = num18 + num9 + 180f + 15f * num;
			float f6 = 0.017453292f * (num30 + longitude) - num27;
			float num31 = Mathf.Sin(f6);
			float num32 = Mathf.Cos(f6) * num29;
			float num33 = num31 * num29;
			float num34 = num28;
			float num35 = num32 * num3 - num34 * num4;
			float num36 = num33;
			float num37 = Mathf.Atan2(num32 * num4 + num34 * num3, Mathf.Sqrt(num35 * num35 + num36 * num36));
			float num38 = num8 - num37;
			float value = 57.29578f * num38;
			float num39 = Mathf.InverseLerp(110f, 80f, value);
			this.SunVisibility = Mathf.Clamp01((num39 - 0.1f) / 0.9f);
			if (num39 > 0.1f)
			{
				this.IsDay = true;
				this.IsNight = false;
				return;
			}
			this.IsDay = false;
			this.IsNight = true;
		}

		// Token: 0x04008CB3 RID: 36019
		private const float float_0 = 0.1f;

		// Token: 0x04008CB4 RID: 36020
		private const float float_1 = 0.333f;

		// Token: 0x04008CB5 RID: 36021
		private const string string_0 = "USE_SIMPLE_REFLECTION_PROBE";

		// Token: 0x04008CB6 RID: 36022
		private static readonly int int_0 = Shader.PropertyToID("_MySimpleGlobalReflectionProbe");

		// Token: 0x04008CB7 RID: 36023
		private static readonly int int_1 = Shader.PropertyToID("TOD_LightDirection");

		// Token: 0x04008CB8 RID: 36024
		private readonly Color color_0 = new Color(0.013f, 0.013f, 0.013f, 0f);

		// Token: 0x04008CB9 RID: 36025
		private readonly float[] float_2 = new float[]
		{
			1f,
			0.5f,
			0.1f,
			0f
		};

		// Token: 0x04008CBA RID: 36026
		private Color color_1;

		// Token: 0x04008CBB RID: 36027
		[Space]
		public Cubemap AtmosphereCubemap;

		// Token: 0x04008CBC RID: 36028
		public Light LightSource;

		// Token: 0x04008CBD RID: 36029
		public AmbientLight AmbientLight;

		// Token: 0x04008CBE RID: 36030
		[Space]
		public Gradient LightColorGradient;

		// Token: 0x04008CBF RID: 36031
		public Gradient AddTopAmbient;

		// Token: 0x04008CC0 RID: 36032
		public Gradient AddAmbient;

		// Token: 0x04008CC1 RID: 36033
		public Color CloudnessLightColor;

		// Token: 0x04008CC2 RID: 36034
		public AnimationCurve BounceHarmonicIntensity;

		// Token: 0x04008CC3 RID: 36035
		public AnimationCurve AmbientBrightness;

		// Token: 0x04008CC4 RID: 36036
		public AnimationCurve AmbientSaturation;

		// Token: 0x04008CC5 RID: 36037
		public AnimationCurve AmbientContrast;

		// Token: 0x04008CC6 RID: 36038
		public float HarmonicsDaylight;

		// Token: 0x04008CC7 RID: 36039
		[Space]
		[Range(-90f, 90f)]
		public float Latitude;

		// Token: 0x04008CC8 RID: 36040
		[Range(-180f, 180f)]
		public float Longitude;

		// Token: 0x04008CC9 RID: 36041
		[Range(-14f, 14f)]
		public float UTC;

		// Token: 0x04008CCA RID: 36042
		[Space]
		[SerializeField]
		private float _forceIndoor;

		// Token: 0x04008CCB RID: 36043
		[CompilerGenerated]
		private Vector3 vector3_0;

		// Token: 0x04008CCC RID: 36044
		[CompilerGenerated]
		private float float_3;

		// Token: 0x04008CCD RID: 36045
		[CompilerGenerated]
		private float float_4;

		// Token: 0x04008CCE RID: 36046
		[CompilerGenerated]
		private float float_5;

		// Token: 0x04008CCF RID: 36047
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04008CD0 RID: 36048
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x04008CD2 RID: 36050
		[CompilerGenerated]
		private TOD_Time tod_Time_0;

		// Token: 0x04008CD3 RID: 36051
		[CompilerGenerated]
		private TOD_AtmosphereParameters tod_AtmosphereParameters_0;

		// Token: 0x04008CD4 RID: 36052
		[CompilerGenerated]
		private SphericalHarmonicsL2 sphericalHarmonicsL2_0;

		// Token: 0x02002EF5 RID: 12021
		public struct Struct798
		{
			// Token: 0x040103C0 RID: 66496
			public SphericalHarmonicsL2 FullSH;

			// Token: 0x040103C1 RID: 66497
			public SphericalHarmonicsL2 SHWithoutTop;
		}
	}
}
