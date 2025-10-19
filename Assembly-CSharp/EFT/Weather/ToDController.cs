using System;
using Comfort.Common;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Weather
{
	// Token: 0x02001570 RID: 5488
	[Serializable]
	public class ToDController
	{
		// Token: 0x17001A7E RID: 6782
		// (get) Token: 0x0600ADD9 RID: 44505 RVA: 0x001EB799 File Offset: 0x001E9999
		// (set) Token: 0x0600ADDA RID: 44506 RVA: 0x001EB7A1 File Offset: 0x001E99A1
		public SphericalHarmonicsL2 SH { get; set; }

		// Token: 0x17001A7F RID: 6783
		// (get) Token: 0x0600ADDB RID: 44507 RVA: 0x001EB7AA File Offset: 0x001E99AA
		// (set) Token: 0x0600ADDC RID: 44508 RVA: 0x001EB7B2 File Offset: 0x001E99B2
		public Color TopHorizontSkyColor { get; set; }

		// Token: 0x17001A80 RID: 6784
		// (get) Token: 0x0600ADDD RID: 44509 RVA: 0x001EB7BB File Offset: 0x001E99BB
		// (set) Token: 0x0600ADDE RID: 44510 RVA: 0x001EB7C3 File Offset: 0x001E99C3
		public Color EnvironmentColor { get; set; } = new Color(0.013f, 0.013f, 0.013f, 0f);

		// Token: 0x17001A81 RID: 6785
		// (get) Token: 0x0600ADDF RID: 44511 RVA: 0x001EB7CC File Offset: 0x001E99CC
		// (set) Token: 0x0600ADE0 RID: 44512 RVA: 0x001EB7D4 File Offset: 0x001E99D4
		public float HarmonicsDaylight { get; set; }

		// Token: 0x0600ADE1 RID: 44513 RVA: 0x0050B030 File Offset: 0x00509230
		public void Update()
		{
			TOD_Sky instance = MonoBehaviourSingleton<TOD_Sky>.Instance;
			if (instance == null)
			{
				Debug.LogWarning("TodSky is null");
				return;
			}
			float y = instance.SunDirection.y;
			instance.Atmosphere.RayleighMultiplier = Mathf.LerpUnclamped(this.RayleighMultiplierMinMax.x, this.RayleighMultiplierMinMax.y, this.RayleighMultiplier.Evaluate(y));
			instance.Atmosphere.MieMultiplier = Mathf.LerpUnclamped(this.MieMultiplierMinMax.x, this.MieMultiplierMinMax.y, this.MieMultiplier.Evaluate(y));
			instance.Atmosphere.Directionality = 1f - this.Directionality.Evaluate(y) * this.DirectionalityMult;
			instance.Atmosphere.Brightness = Mathf.LerpUnclamped(this.BrightnessMinMax.x, this.BrightnessMinMax.y, this.Brightness.Evaluate(y));
			instance.Atmosphere.Brightness *= 1f - instance.Atmosphere.Fogginess * this.BrightnessOvercast;
			instance.Atmosphere.ScatteringBrightness = this.ScatteringBrightness.Evaluate(y) * this.ScatteringBrightnessMultiplier * instance.Atmosphere.Brightness;
			instance.Atmosphere.Contrast = Mathf.LerpUnclamped(this.ContrastMinMax.x, this.ContrastMinMax.y, this.Contrast.Evaluate(y));
			float num = y * 0.5f + 0.5f;
			instance.Components.LightSource.color = ToDController.SaturateColor(this.LightColor.Evaluate(num), 1f - instance.Atmosphere.Fogginess);
			float t = 0.5f - 0.5f * Vector3.Dot(instance.MoonDirection, instance.SunDirection);
			instance.Night.ColorMultiplier = Mathf.LerpUnclamped(this.MoonLightMinMax.x, this.MoonLightMinMax.y, t);
			this.ComputeSphericalHarmonicsContainerJobHandle.Complete();
			ToDController.GStruct306 sphericalHarmonicsContainer = ToDController.SphericalHarmonicsContainer;
			this.SH = sphericalHarmonicsContainer.FullSH;
			this.AmbientLightScript.SetSH(this.SH);
			if (this.AmbientHighlightScript != null)
			{
				this.AmbientHighlightScript.SetSH(this.HighlightWithoutTopHarmonics ? sphericalHarmonicsContainer.SHWithoutTop : this.SH);
			}
			if (Singleton<SharedGameSettingsClass>.Instantiated && !WeatherEventController.ChangeTimeInProgress)
			{
				GraphicsSettingsClass settings = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings;
				instance.Light.UpdateInterval = this.QualityUpdateIntervals[settings.ShadowsQuality];
			}
			ToDController.Struct797 jobData = new ToDController.Struct797
			{
				t = y,
				t01 = num,
				LightColor = instance.Components.LightSource.color,
				DomeRotation = instance.Components.DomeTransform.rotation,
				Cloudiness = (WeatherController.Instance ? (-WeatherController.Instance.WeatherCurve.Cloudiness) : 1f)
			};
			this.ComputeSphericalHarmonicsContainerJobHandle = jobData.Schedule(default(JobHandle));
			JobHandle.ScheduleBatchedJobs();
		}

		// Token: 0x0600ADE2 RID: 44514 RVA: 0x001EB7DD File Offset: 0x001E99DD
		public static Color smethod_0(Color color)
		{
			return new Color(Mathf.Max(0f, color.r), Mathf.Max(0f, color.g), Mathf.Max(0f, color.b));
		}

		// Token: 0x0600ADE3 RID: 44515 RVA: 0x0050B358 File Offset: 0x00509558
		public static Color SaturateColor(Color color, float t)
		{
			float a = (color.r + color.g + color.b) * 0.33333334f;
			return new Color(Mathf.LerpUnclamped(a, color.r, t), Mathf.LerpUnclamped(a, color.g, t), Mathf.LerpUnclamped(a, color.b, t));
		}

		// Token: 0x0600ADE4 RID: 44516 RVA: 0x001EB814 File Offset: 0x001E9A14
		public static Color ContrastColor(Color color, float t)
		{
			return new Color(Mathf.LerpUnclamped(0.5f, color.r, t), Mathf.LerpUnclamped(0.5f, color.g, t), Mathf.LerpUnclamped(0.5f, color.b, t));
		}

		// Token: 0x0600ADE5 RID: 44517 RVA: 0x001EB84E File Offset: 0x001E9A4E
		public static Color smethod_1(float light, Color color, float t)
		{
			return new Color(Mathf.LerpUnclamped(light, color.r, t), Mathf.LerpUnclamped(light, color.g, t), Mathf.LerpUnclamped(light, color.b, t));
		}

		// Token: 0x04008C87 RID: 35975
		[Header("midnight(-1) sunrize/sunset(0) midday(1)")]
		public Vector2 RayleighMultiplierMinMax;

		// Token: 0x04008C88 RID: 35976
		public AnimationCurve RayleighMultiplier;

		// Token: 0x04008C89 RID: 35977
		public Vector2 MieMultiplierMinMax;

		// Token: 0x04008C8A RID: 35978
		public AnimationCurve MieMultiplier;

		// Token: 0x04008C8B RID: 35979
		[Header("1 - DirectionalityMult * Directionality")]
		public float DirectionalityMult;

		// Token: 0x04008C8C RID: 35980
		public AnimationCurve Directionality;

		// Token: 0x04008C8D RID: 35981
		public Vector2 BrightnessMinMax;

		// Token: 0x04008C8E RID: 35982
		public AnimationCurve Brightness;

		// Token: 0x04008C8F RID: 35983
		public float ScatteringBrightnessMultiplier = 1f;

		// Token: 0x04008C90 RID: 35984
		public AnimationCurve ScatteringBrightness;

		// Token: 0x04008C91 RID: 35985
		public float BrightnessOvercast;

		// Token: 0x04008C92 RID: 35986
		public Vector2 ContrastMinMax;

		// Token: 0x04008C93 RID: 35987
		public AnimationCurve Contrast;

		// Token: 0x04008C94 RID: 35988
		[Space(16f)]
		[GAttribute6(0f, 1f, -1f)]
		public Vector2 MoonLightMinMax;

		// Token: 0x04008C95 RID: 35989
		[Space(16f)]
		public Gradient LightColor;

		// Token: 0x04008C96 RID: 35990
		[Header("SHAmbient")]
		public AmbientLight AmbientLightScript;

		// Token: 0x04008C97 RID: 35991
		public AmbientHighlight AmbientHighlightScript;

		// Token: 0x04008C98 RID: 35992
		public bool HighlightWithoutTopHarmonics = true;

		// Token: 0x04008C99 RID: 35993
		[Space(16f)]
		public AnimationCurve TopHarmonicIntensity;

		// Token: 0x04008C9A RID: 35994
		public AnimationCurve HorizontHarmonicIntensity;

		// Token: 0x04008C9B RID: 35995
		public AnimationCurve BounceHarmonicIntensity;

		// Token: 0x04008C9C RID: 35996
		public AnimationCurve ForwarHarmonicIntensity;

		// Token: 0x04008C9D RID: 35997
		[Space(16f)]
		public Gradient ForwarHarmonicMultiplyer = new Gradient
		{
			colorKeys = new GradientColorKey[]
			{
				new GradientColorKey(new Color(0.5f, 0.5f, 0.5f), 0f)
			}
		};

		// Token: 0x04008C9E RID: 35998
		public Gradient BackwardHarmonicMultiplyer = new Gradient
		{
			colorKeys = new GradientColorKey[]
			{
				new GradientColorKey(new Color(0.5f, 0.5f, 0.5f), 0f)
			}
		};

		// Token: 0x04008C9F RID: 35999
		[Space(16f)]
		public Gradient AddTopAmbient;

		// Token: 0x04008CA0 RID: 36000
		public Gradient AddAmbient;

		// Token: 0x04008CA1 RID: 36001
		[Space(16f)]
		public AnimationCurve AmbientBrightness;

		// Token: 0x04008CA2 RID: 36002
		public AnimationCurve AmbientSaturation;

		// Token: 0x04008CA3 RID: 36003
		public AnimationCurve AmbientContrast;

		// Token: 0x04008CA4 RID: 36004
		public Color CloudnessLightColor;

		// Token: 0x04008CA9 RID: 36009
		[NonSerialized]
		public Vector3[] Dirs = new Vector3[]
		{
			Vector3.up,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero,
			Vector3.zero
		};

		// Token: 0x04008CAA RID: 36010
		[NonSerialized]
		public float[] QualityUpdateIntervals = new float[]
		{
			1f,
			0.5f,
			0.1f,
			0f
		};

		// Token: 0x04008CAB RID: 36011
		[NonSerialized]
		public JobHandle ComputeSphericalHarmonicsContainerJobHandle;

		// Token: 0x04008CAC RID: 36012
		[NonSerialized]
		public static ToDController.GStruct306 SphericalHarmonicsContainer;

		// Token: 0x02002EF3 RID: 12019
		public struct GStruct306
		{
			// Token: 0x040103B9 RID: 66489
			public SphericalHarmonicsL2 FullSH;

			// Token: 0x040103BA RID: 66490
			public SphericalHarmonicsL2 SHWithoutTop;
		}

		// Token: 0x02002EF4 RID: 12020
		public struct Struct797 : IJob
		{
			// Token: 0x060137CA RID: 79818 RVA: 0x0024B9DC File Offset: 0x00249BDC
			public void Execute()
			{
				ToDController.SphericalHarmonicsContainer = this.CalculateSphericalHarmonics(this.t, this.t01);
			}

			// Token: 0x060137CB RID: 79819 RVA: 0x006CC0E0 File Offset: 0x006CA2E0
			public ToDController.GStruct306 CalculateSphericalHarmonics(float t, float t01)
			{
				TOD_Sky instance = MonoBehaviourSingleton<TOD_Sky>.Instance;
				ToDController timeOfDayController = WeatherController.Instance.TimeOfDayController;
				ToDController.GStruct306 gstruct = new ToDController.GStruct306
				{
					FullSH = default(SphericalHarmonicsL2),
					SHWithoutTop = default(SphericalHarmonicsL2)
				};
				Color b = timeOfDayController.ForwarHarmonicMultiplyer.Evaluate(t01) * 2f * timeOfDayController.ForwarHarmonicIntensity.Evaluate(t01);
				Color b2 = timeOfDayController.BackwardHarmonicMultiplyer.Evaluate(t01) * 2f;
				float num = timeOfDayController.TopHarmonicIntensity.Evaluate(t);
				float num2 = timeOfDayController.HorizontHarmonicIntensity.Evaluate(t01);
				float fogginess = instance.Atmosphere.Fogginess;
				float cloudiness = this.Cloudiness;
				Vector3 sunDirection = instance.SunDirection;
				sunDirection.y = 0f;
				sunDirection.Normalize();
				timeOfDayController.Dirs[1] = sunDirection;
				timeOfDayController.Dirs[2] = -sunDirection;
				timeOfDayController.Dirs[3] = new Vector3(sunDirection.z, 0f, -sunDirection.x);
				timeOfDayController.Dirs[4] = new Vector3(-sunDirection.z, 0f, sunDirection.x);
				float num3 = timeOfDayController.AmbientContrast.Evaluate(t);
				float num4 = timeOfDayController.AmbientSaturation.Evaluate(t);
				float b3 = timeOfDayController.AmbientBrightness.Evaluate(t);
				float light = Mathf.Lerp(0.003f, 0.25f, Mathf.InverseLerp(0.07f, 1f, t));
				float num5 = Mathf.Lerp(1f, 0.3f, fogginess);
				num4 *= 1f - fogginess;
				float num6 = Mathf.InverseLerp(-0.4f, 0.2f, cloudiness);
				float num7 = 1f + num6;
				num *= num7;
				float num8 = Mathf.Max(1f - (cloudiness + fogginess) * 1.3f, 0f);
				Color color = Color.clear;
				Color color2 = this.LightColor;
				color2 = ToDController.ContrastColor(color2, num3);
				color2 = ToDController.smethod_1(light, color2, num5);
				color2 = ToDController.SaturateColor(color2, num4);
				color2 *= b3;
				color2 = ToDController.smethod_0(color2);
				Vector3 vector = -instance.SunDirection;
				vector = (vector + Vector3.down).normalized;
				float intensity = timeOfDayController.BounceHarmonicIntensity.Evaluate(t) * num8;
				GClass2607.AddDirLightMT(ref gstruct.SHWithoutTop, vector, color2, intensity);
				Color color3 = timeOfDayController.AddAmbient.Evaluate(t01);
				color3 += timeOfDayController.CloudnessLightColor * Mathf.Clamp01(t) * num7;
				color3 = ToDController.ContrastColor(color3, num3);
				color3 = ToDController.smethod_1(light, color3, num5);
				color3 = ToDController.SaturateColor(color3, num4);
				color3 *= b3;
				color3 = ToDController.smethod_0(color3);
				GClass2607.AddAmbientLightMT(ref gstruct.SHWithoutTop, color3);
				gstruct.FullSH += gstruct.SHWithoutTop;
				for (int i = 0; i < timeOfDayController.Dirs.Length; i++)
				{
					Vector3 direction = timeOfDayController.Dirs[i];
					Color color4 = instance.SampleAtmosphereRawMT(this.DomeRotation, direction, false);
					if (i == 1)
					{
						color4 *= b;
					}
					if (i == 2)
					{
						color4 *= b2;
					}
					color4 = ToDController.ContrastColor(color4, num3);
					color4 = ToDController.smethod_1(light, color4, num5);
					color4 = ToDController.SaturateColor(color4, num4);
					color4 *= b3;
					color4 = ToDController.smethod_0(color4);
					float intensity2 = (i == 0) ? num : num2;
					GClass2607.AddDirLightMT(ref gstruct.FullSH, direction, color4, intensity2);
					color += color4;
				}
				Color color5 = timeOfDayController.AddTopAmbient.Evaluate(t01);
				color5 = ToDController.ContrastColor(color5, num3);
				color5 = ToDController.smethod_1(light, color5, num5);
				color5 = ToDController.SaturateColor(color5, num4);
				color5 *= b3;
				color5 = ToDController.smethod_0(color5);
				GClass2607.AddDirLightMT(ref gstruct.FullSH, Vector3.up, color5, 1f);
				SphericalHarmonicsL2 sphericalHarmonicsL = default(SphericalHarmonicsL2);
				GClass2607.AddAmbientLightMT(ref sphericalHarmonicsL, timeOfDayController.EnvironmentColor);
				float rhs = 1f - timeOfDayController.HarmonicsDaylight;
				sphericalHarmonicsL *= timeOfDayController.HarmonicsDaylight;
				gstruct.FullSH = gstruct.FullSH * rhs + sphericalHarmonicsL;
				gstruct.SHWithoutTop = gstruct.SHWithoutTop * rhs + sphericalHarmonicsL;
				timeOfDayController.TopHorizontSkyColor = color;
				return gstruct;
			}

			// Token: 0x040103BB RID: 66491
			public float t;

			// Token: 0x040103BC RID: 66492
			public float t01;

			// Token: 0x040103BD RID: 66493
			public Color LightColor;

			// Token: 0x040103BE RID: 66494
			public Quaternion DomeRotation;

			// Token: 0x040103BF RID: 66495
			public float Cloudiness;
		}
	}
}
