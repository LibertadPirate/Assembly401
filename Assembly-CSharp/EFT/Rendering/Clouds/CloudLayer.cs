using System;
using UnityEngine;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001306 RID: 4870
	[CreateAssetMenu(menuName = "Settings/Clouds/Create CloudLayer Settings", fileName = "CloudLayerSettings", order = 0)]
	public class CloudLayer : CloudSettings
	{
		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x06009C94 RID: 40084 RVA: 0x001DFCF5 File Offset: 0x001DDEF5
		public bool Boolean_0
		{
			get
			{
				return this.LayerA.CastShadows;
			}
		}

		// Token: 0x06009C95 RID: 40085 RVA: 0x004D7018 File Offset: 0x004D5218
		public static Vector3Int smethod_0(Vector3 vec, int tolerance)
		{
			int x = CloudLayer.smethod_1((int)vec.x, tolerance);
			int y = CloudLayer.smethod_1((int)vec.y, tolerance);
			int z = CloudLayer.smethod_1((int)vec.z, tolerance);
			return new Vector3Int(x, y, z);
		}

		// Token: 0x06009C96 RID: 40086 RVA: 0x001DFD02 File Offset: 0x001DDF02
		public static int smethod_1(int value, int tolerance)
		{
			return value / tolerance * tolerance;
		}

		// Token: 0x06009C97 RID: 40087 RVA: 0x004D7058 File Offset: 0x004D5258
		public int method_0(Light sunLight)
		{
			int num = 17;
			bool lighting = this.LayerA.Lighting;
			bool flag = sunLight != null && this.LayerA.CastShadows;
			num = num * 23 + this.Resolution.GetHashCode();
			num = num * 23 + this.LayerA.method_2();
			if (lighting && sunLight != null)
			{
				num = num * 23 + CloudLayer.smethod_0(sunLight.transform.rotation.eulerAngles, 3).GetHashCode();
			}
			if (flag)
			{
				num = num * 23 + this.ShadowResolution.GetHashCode();
			}
			return num;
		}

		// Token: 0x06009C98 RID: 40088 RVA: 0x001DFD09 File Offset: 0x001DDF09
		public override int GetHashCode()
		{
			return ((391 + this.Opacity.GetHashCode()) * 23 + this.Resolution.GetHashCode()) * 23 + this.LayerA.GetHashCode();
		}

		// Token: 0x06009C99 RID: 40089 RVA: 0x001DFD40 File Offset: 0x001DDF40
		[RuntimeInitializeOnLoadMethod]
		public static void smethod_2()
		{
			CloudLayer.CloudMap.DefaultTexture = CloudDataDefaultResources.Instance.DefaultCloudMap;
		}

		// Token: 0x04007F0D RID: 32525
		private const int int_0 = 3;

		// Token: 0x04007F0E RID: 32526
		public const float DefaultPlanetRadius = 6378100f;

		// Token: 0x04007F0F RID: 32527
		[Tooltip("Controls the global opacity of the cloud layer.")]
		[Range(0f, 1f)]
		public float Opacity = 1f;

		// Token: 0x04007F10 RID: 32528
		[Tooltip("Specifies the resolution of the texture HDRP  uses to represent the clouds.")]
		[NonSerialized]
		public CloudResolution Resolution = CloudResolution.CloudResolution2048;

		// Token: 0x04007F11 RID: 32529
		[Header("Cloud Shadows")]
		[Tooltip("Controls the opacity of the cloud shadows.")]
		public float ShadowMultiplier = 1f;

		// Token: 0x04007F12 RID: 32530
		[Tooltip("Controls the tint of the cloud shadows.")]
		public Color ShadowTint = Color.black;

		// Token: 0x04007F13 RID: 32531
		[Tooltip("Specifies the resolution of the texture HDRP uses to represent the cloud shadows.")]
		[NonSerialized]
		public CloudShadowsResolution ShadowResolution = CloudShadowsResolution.Medium;

		// Token: 0x04007F14 RID: 32532
		[Tooltip("Specifies the size of the projected shadows.")]
		public float ShadowSize = 500f;

		// Token: 0x04007F15 RID: 32533
		[Tooltip("Specifies the position of the planet and its radius")]
		public Vector4 PlanetCenterRadius = new Vector4(0f, -6378100f, 0f, 6378100f);

		// Token: 0x04007F16 RID: 32534
		public CloudLayer.CloudMap LayerA = new CloudLayer.CloudMap();

		// Token: 0x02002CB8 RID: 11448
		[Serializable]
		public class CloudMap
		{
			// Token: 0x17003084 RID: 12420
			// (get) Token: 0x060131A5 RID: 78245 RVA: 0x002478F0 File Offset: 0x00245AF0
			public int Int32_0
			{
				get
				{
					if (!this.Lighting)
					{
						return 0;
					}
					return this.Steps;
				}
			}

			// Token: 0x17003085 RID: 12421
			// (get) Token: 0x060131A6 RID: 78246 RVA: 0x00247902 File Offset: 0x00245B02
			public Vector4 Vector4_0
			{
				get
				{
					return new Vector4(this.OpacityR, this.OpacityG, this.OpacityB, this.OpacityA);
				}
			}

			// Token: 0x17003086 RID: 12422
			// (get) Token: 0x060131A7 RID: 78247 RVA: 0x00247921 File Offset: 0x00245B21
			public Color Color_0
			{
				get
				{
					return this.Tint * GClass2385.ConvertEv100ToExposure(-this.Exposure);
				}
			}

			// Token: 0x060131A8 RID: 78248 RVA: 0x006B2948 File Offset: 0x006B0B48
			public Vector4 method_0()
			{
				float f = 0.017453292f * this.ScrollOrientation;
				return new Vector3(-Mathf.Cos(f), -Mathf.Sin(f), this.ScrollFactor);
			}

			// Token: 0x060131A9 RID: 78249 RVA: 0x006B2980 File Offset: 0x006B0B80
			public ValueTuple<Vector4, Vector4> method_1()
			{
				Vector4 item = new Vector4(this.Rotation / 360f, (float)this.Int32_0, this.Thickness * 0.095f + 0.005f, this.Altitude);
				return new ValueTuple<Vector4, Vector4>(this.Vector4_0, item);
			}

			// Token: 0x060131AA RID: 78250 RVA: 0x006B29CC File Offset: 0x006B0BCC
			public int method_2()
			{
				int num = 391 + this.CloudTexture.GetHashCode();
				num = num * 23 + this.OpacityR.GetHashCode();
				num = num * 23 + this.OpacityG.GetHashCode();
				num = num * 23 + this.OpacityB.GetHashCode();
				num = num * 23 + this.OpacityA.GetHashCode();
				num = num * 23 + this.Rotation.GetHashCode();
				num = num * 23 + this.CastShadows.GetHashCode();
				if (this.Lighting)
				{
					num = num * 23 + this.Lighting.GetHashCode();
					num = num * 23 + this.Steps.GetHashCode();
					num = num * 23 + this.Altitude.GetHashCode();
					num = num * 23 + this.Thickness.GetHashCode();
				}
				return num;
			}

			// Token: 0x060131AB RID: 78251 RVA: 0x006B2AA4 File Offset: 0x006B0CA4
			public override int GetHashCode()
			{
				return (((((((((((((((391 + this.CloudTexture.GetHashCode()) * 23 + this.OpacityR.GetHashCode()) * 23 + this.OpacityG.GetHashCode()) * 23 + this.OpacityB.GetHashCode()) * 23 + this.OpacityA.GetHashCode()) * 23 + this.Altitude.GetHashCode()) * 23 + this.Rotation.GetHashCode()) * 23 + this.Tint.GetHashCode()) * 23 + this.Exposure.GetHashCode()) * 23 + this.ScrollOrientation.GetHashCode()) * 23 + this.ScrollSpeed.GetHashCode()) * 23 + this.Lighting.GetHashCode()) * 23 + this.Steps.GetHashCode()) * 23 + this.Thickness.GetHashCode()) * 23 + this.AmbientProbeDimmer.GetHashCode()) * 23 + this.CastShadows.GetHashCode();
			}

			// Token: 0x0400FB54 RID: 64340
			[NonSerialized]
			public static Texture2D DefaultTexture;

			// Token: 0x0400FB55 RID: 64341
			[Tooltip("Specify the texture HDRP uses to render the clouds ( in LatLong layout).")]
			public Texture2D CloudTexture = CloudLayer.CloudMap.DefaultTexture;

			// Token: 0x0400FB56 RID: 64342
			[Tooltip("Opacity multiplier for the red channel.")]
			[Range(0f, 1f)]
			[NonSerialized]
			public float OpacityR = 1f;

			// Token: 0x0400FB57 RID: 64343
			[Tooltip("Opacity multiplier for the green channel .")]
			[Range(0f, 1f)]
			[NonSerialized]
			public float OpacityG;

			// Token: 0x0400FB58 RID: 64344
			[Tooltip("Opacity multiplier for the  blue channel.")]
			[Range(0f, 1f)]
			[NonSerialized]
			public float OpacityB;

			// Token: 0x0400FB59 RID: 64345
			[Tooltip("Opacity multiplier for the alpha channel.")]
			[Range(0f, 1f)]
			[NonSerialized]
			public float OpacityA;

			// Token: 0x0400FB5A RID: 64346
			[Tooltip("Altitude of the bottom of the cloud layer in meters.")]
			[Min(0f)]
			public float Altitude = 2000f;

			// Token: 0x0400FB5B RID: 64347
			[Tooltip("Sets the rotation of the clouds (in degrees).")]
			[Range(0f, 360f)]
			public float Rotation;

			// Token: 0x0400FB5C RID: 64348
			[Tooltip("Specifies the color HDRP uses to tint the clouds.")]
			public Color Tint = Color.white;

			// Token: 0x0400FB5D RID: 64349
			[InspectorName("Exposure Compensation")]
			[Tooltip("Sets the exposure compensation of the clouds in EV.")]
			public float Exposure;

			// Token: 0x0400FB5E RID: 64350
			[InspectorName("Orientation")]
			[Tooltip("Controls the orientation of the wind relative  to the X world vector.\nThis value can be relative to the Global Wind Orientation defined in the Visual Environment.")]
			[Range(0f, 360f)]
			public float ScrollOrientation = 180f;

			// Token: 0x0400FB5F RID: 64351
			[InspectorName("Min Speed")]
			[Tooltip("Sets the minimal wind speed in kilometers per hour.")]
			public float MinScrollSpeed = 40f;

			// Token: 0x0400FB60 RID: 64352
			[InspectorName("Max Speed")]
			[Tooltip("Sets the maximal wind speed in kilometers per hour.")]
			public float MaxScrollSpeed = 200f;

			// Token: 0x0400FB61 RID: 64353
			[HideInInspector]
			[NonSerialized]
			public float ScrollSpeed;

			// Token: 0x0400FB62 RID: 64354
			[InspectorName("Raymarching")]
			[Tooltip("Simulates cloud self-shadowing using raymarching.")]
			public bool Lighting = true;

			// Token: 0x0400FB63 RID: 64355
			[Tooltip("Number of raymarching steps.")]
			[Range(2f, 32f)]
			[NonSerialized]
			public int Steps = 6;

			// Token: 0x0400FB64 RID: 64356
			[InspectorName("Density")]
			[Tooltip("Density of the cloud layer.")]
			[Range(0f, 1f)]
			public float Thickness = 0.5f;

			// Token: 0x0400FB65 RID: 64357
			[Tooltip("Controls the influence of the ambient probe on the cloud layer volume. A lower value will suppress the ambient light  and produce darker clouds overall.")]
			[Range(0f, 1f)]
			public float AmbientProbeDimmer = 1f;

			// Token: 0x0400FB66 RID: 64358
			[Tooltip("Projects a portion of the clouds around the sun  light to simulate cloud shadows. This will override the cookie of your directional light.")]
			[NonSerialized]
			public bool CastShadows = true;

			// Token: 0x0400FB67 RID: 64359
			[NonSerialized]
			public float ScrollFactor;
		}
	}
}
