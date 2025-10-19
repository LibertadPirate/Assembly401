using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F76 RID: 8054
	[ExecuteInEditMode]
	[RequireComponent(typeof(RawImage))]
	public class CameraImage : MonoBehaviour
	{
		// Token: 0x0600F86C RID: 63596 RVA: 0x0021FA11 File Offset: 0x0021DC11
		public void Awake()
		{
			this.rawImage_0 = base.GetComponent<RawImage>();
		}

		// Token: 0x0600F86D RID: 63597 RVA: 0x0021FA1F File Offset: 0x0021DC1F
		public void OnEnable()
		{
			this.method_0();
		}

		// Token: 0x0600F86E RID: 63598 RVA: 0x0021FA27 File Offset: 0x0021DC27
		public void InitCamera([CanBeNull] Camera cam)
		{
			this.CleanUp();
			this.targetCamera = cam;
			this.method_0();
		}

		// Token: 0x0600F86F RID: 63599 RVA: 0x005F011C File Offset: 0x005EE31C
		public void method_0()
		{
			if (!base.gameObject.activeInHierarchy || this.targetCamera == null)
			{
				return;
			}
			this.CleanUp();
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(this.method_1));
			Camera.onPostRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPostRender, new Camera.CameraCallback(this.method_4));
			Rect rect = base.GetComponent<RectTransform>().rect;
			this.int_0 = (int)rect.width;
			this.int_1 = (int)rect.height;
			if (this.int_0 != 0 && this.int_1 != 0)
			{
				this.targetCamera.enabled = true;
				this.targetCamera.renderingPath = RenderingPath.DeferredShading;
				if (this.renderTexture_0 != null)
				{
					this.renderTexture_0.Release();
					GClass972.SafeDestroy(this.renderTexture_0);
					this.renderTexture_0 = null;
				}
				this.renderTexture_0 = new RenderTexture(this.int_0 * 2, this.int_1 * 2, this.TextureDepth, this.TextureFormat, this.RenderTextureReadWrite)
				{
					name = "CameraImage _renderTexture",
					antiAliasing = this.Antialiasing,
					anisoLevel = 4
				};
				this.targetCamera.targetTexture = this.renderTexture_0;
				this.rawImage_0.texture = this.renderTexture_0;
				this.rawImage_0.enabled = true;
				return;
			}
		}

		// Token: 0x0600F870 RID: 63600 RVA: 0x0021FA3C File Offset: 0x0021DC3C
		public void SetRawImageColor(Color32 color)
		{
			base.GetComponent<RawImage>().color = color;
		}

		// Token: 0x0600F871 RID: 63601 RVA: 0x005F02AC File Offset: 0x005EE4AC
		public void CleanUp()
		{
			if (this.targetCamera != null)
			{
				this.targetCamera.enabled = false;
				this.targetCamera.targetTexture = null;
			}
			if (this.rawImage_0 != null)
			{
				this.rawImage_0.enabled = false;
				this.rawImage_0.texture = null;
			}
			if (this.renderTexture_0 != null)
			{
				this.renderTexture_0.Release();
				GClass972.SafeDestroy(this.renderTexture_0);
				this.renderTexture_0 = null;
			}
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(this.method_1));
			Camera.onPostRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPostRender, new Camera.CameraCallback(this.method_4));
		}

		// Token: 0x0600F872 RID: 63602 RVA: 0x005F0390 File Offset: 0x005EE590
		public void Update()
		{
			Rect rect = base.GetComponent<RectTransform>().rect;
			int num = (int)rect.width;
			int num2 = (int)rect.height;
			if (num != this.int_0 || num2 != this.int_1)
			{
				this.method_0();
			}
		}

		// Token: 0x0600F873 RID: 63603 RVA: 0x0021FA4F File Offset: 0x0021DC4F
		public void OnDisable()
		{
			this.CleanUp();
		}

		// Token: 0x0600F874 RID: 63604 RVA: 0x0021FA57 File Offset: 0x0021DC57
		public void OnDestroy()
		{
			this.CleanUp();
		}

		// Token: 0x0600F875 RID: 63605 RVA: 0x0021FA5F File Offset: 0x0021DC5F
		public void method_1(Camera cam)
		{
			if (cam != this.targetCamera)
			{
				return;
			}
			this.struct1174_0 = CameraImage.Struct1174.Store();
			this.method_3();
		}

		// Token: 0x0600F876 RID: 63606 RVA: 0x0021FA81 File Offset: 0x0021DC81
		public void method_2(Camera cam)
		{
			if (cam != this.targetCamera)
			{
				return;
			}
			Shader.EnableKeyword("WeaponPreview");
		}

		// Token: 0x0600F877 RID: 63607 RVA: 0x0021FA9C File Offset: 0x0021DC9C
		public void method_3()
		{
			RenderSettings.ambientIntensity = 1f;
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientLight = Color.black;
			RenderSettings.ambientSkyColor = Color.black;
		}

		// Token: 0x0600F878 RID: 63608 RVA: 0x0021FAC2 File Offset: 0x0021DCC2
		public void method_4(Camera cam)
		{
			if (cam != this.targetCamera)
			{
				return;
			}
			Shader.DisableKeyword("WeaponPreview");
			this.struct1174_0.Restore();
		}

		// Token: 0x0400BE57 RID: 48727
		public Camera targetCamera;

		// Token: 0x0400BE58 RID: 48728
		private RenderTexture renderTexture_0;

		// Token: 0x0400BE59 RID: 48729
		public int TextureDepth = 24;

		// Token: 0x0400BE5A RID: 48730
		public RenderTextureFormat TextureFormat;

		// Token: 0x0400BE5B RID: 48731
		public RenderTextureReadWrite RenderTextureReadWrite;

		// Token: 0x0400BE5C RID: 48732
		public int Antialiasing = 1;

		// Token: 0x0400BE5D RID: 48733
		private int int_0;

		// Token: 0x0400BE5E RID: 48734
		private int int_1;

		// Token: 0x0400BE5F RID: 48735
		private RawImage rawImage_0;

		// Token: 0x0400BE60 RID: 48736
		private CameraImage.Struct1174 struct1174_0;

		// Token: 0x0200367E RID: 13950
		public struct Struct1174
		{
			// Token: 0x0601517B RID: 86395 RVA: 0x0070B1CC File Offset: 0x007093CC
			public static CameraImage.Struct1174 Store()
			{
				return new CameraImage.Struct1174
				{
					AmbientEquatorColor = RenderSettings.ambientEquatorColor,
					AmbientGroundColor = RenderSettings.ambientGroundColor,
					AmbientIntensity = RenderSettings.ambientIntensity,
					AmbientLight = RenderSettings.ambientLight,
					AmbientMode = RenderSettings.ambientMode,
					AmbientSkyColor = RenderSettings.ambientSkyColor,
					Fog = RenderSettings.fog
				};
			}

			// Token: 0x0601517C RID: 86396 RVA: 0x0025D2D9 File Offset: 0x0025B4D9
			public static void Reset()
			{
				RenderSettings.ambientEquatorColor = Color.black;
				RenderSettings.ambientGroundColor = Color.black;
				RenderSettings.ambientIntensity = 0f;
				RenderSettings.ambientLight = Color.black;
				RenderSettings.ambientMode = AmbientMode.Flat;
				RenderSettings.ambientSkyColor = Color.black;
				RenderSettings.fog = false;
			}

			// Token: 0x0601517D RID: 86397 RVA: 0x0070B238 File Offset: 0x00709438
			public void Restore()
			{
				RenderSettings.ambientEquatorColor = this.AmbientEquatorColor;
				RenderSettings.ambientGroundColor = this.AmbientGroundColor;
				RenderSettings.ambientIntensity = this.AmbientIntensity;
				RenderSettings.ambientLight = this.AmbientLight;
				RenderSettings.ambientMode = this.AmbientMode;
				RenderSettings.ambientSkyColor = this.AmbientSkyColor;
				RenderSettings.fog = this.Fog;
			}

			// Token: 0x04011D8D RID: 73101
			public Color AmbientEquatorColor;

			// Token: 0x04011D8E RID: 73102
			public Color AmbientGroundColor;

			// Token: 0x04011D8F RID: 73103
			public float AmbientIntensity;

			// Token: 0x04011D90 RID: 73104
			public Color AmbientLight;

			// Token: 0x04011D91 RID: 73105
			public AmbientMode AmbientMode;

			// Token: 0x04011D92 RID: 73106
			public Color AmbientSkyColor;

			// Token: 0x04011D93 RID: 73107
			public bool Fog;
		}
	}
}
