using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001301 RID: 4865
	public class CloudController : MonoBehaviour
	{
		// Token: 0x1700173B RID: 5947
		// (get) Token: 0x06009C82 RID: 40066 RVA: 0x001DFC6B File Offset: 0x001DDE6B
		// (set) Token: 0x06009C83 RID: 40067 RVA: 0x001DFC73 File Offset: 0x001DDE73
		public CloudLayer Settings
		{
			get
			{
				return this._settings;
			}
			set
			{
				this._settings = value;
			}
		}

		// Token: 0x1700173C RID: 5948
		// (get) Token: 0x06009C84 RID: 40068 RVA: 0x001DFC7C File Offset: 0x001DDE7C
		// (set) Token: 0x06009C85 RID: 40069 RVA: 0x001DFC84 File Offset: 0x001DDE84
		public bool IsInitialized { get; set; }

		// Token: 0x06009C86 RID: 40070 RVA: 0x004D6ADC File Offset: 0x004D4CDC
		public void OnEnable()
		{
			if (this.IsInitialized)
			{
				this.OnDisable();
			}
			this.class1821_0 = new Class1821();
			this.gclass2383_0 = new GClass2383();
			this.gclass2381_0 = new GClass2381();
			this.gclass1001_1 = new GClass1001("Cloud Main Buffer", CameraEvent.AfterForwardOpaque);
			this.gclass1001_0 = new GClass1001("Cloud Shadow Buffer", CameraEvent.BeforeGBuffer);
			this.class1821_0.Build();
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(this.OnPreRenderCamera));
			this.IsInitialized = true;
		}

		// Token: 0x06009C87 RID: 40071 RVA: 0x004D6B70 File Offset: 0x004D4D70
		public void OnDisable()
		{
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(this.OnPreRenderCamera));
			Class1821 @class = this.class1821_0;
			if (@class != null)
			{
				@class.Cleanup();
			}
			this.class1821_0 = null;
			GClass2381 gclass = this.gclass2381_0;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			this.gclass2381_0 = null;
			GClass1001 gclass2 = this.gclass1001_1;
			if (gclass2 != null)
			{
				gclass2.DestroyBuffers();
			}
			this.gclass1001_1 = null;
			GClass1001 gclass3 = this.gclass1001_0;
			if (gclass3 != null)
			{
				gclass3.DestroyBuffers();
			}
			this.gclass1001_0 = null;
			this.IsInitialized = false;
		}

		// Token: 0x06009C88 RID: 40072 RVA: 0x004D6C04 File Offset: 0x004D4E04
		public void OnPreRenderCamera(Camera cam)
		{
			if (!Application.isPlaying && !base.gameObject.activeInHierarchy)
			{
				this.OnDisable();
				return;
			}
			if (!this.IsInitialized || this._settings == null)
			{
				return;
			}
			AmbientLight ambientLight;
			if (!cam.CompareTag("MainCamera") && !cam.CompareTag("OpticCamera") && !cam.TryGetComponent<AmbientLight>(out ambientLight))
			{
				return;
			}
			CommandBuffer commandBuffer;
			this.gclass1001_0.UpdateOnRenderObject(out commandBuffer);
			CommandBuffer commandBuffer2;
			this.gclass1001_1.UpdateOnRenderObject(out commandBuffer2);
			commandBuffer.Clear();
			commandBuffer2.Clear();
			this.method_1(this.gclass2383_0, cam, commandBuffer2);
			if (!this.gclass2383_0.IsAnimate)
			{
				this._settings.LayerA.ScrollFactor = 0f;
			}
			if (this.class1821_0.vmethod_0(this.gclass2383_0))
			{
				this.class1821_0.UpdateTexture(this.gclass2383_0);
			}
			this.method_0(commandBuffer);
			this.class1821_0.RenderClouds(this.gclass2383_0, false);
		}

		// Token: 0x06009C89 RID: 40073 RVA: 0x004D6D04 File Offset: 0x004D4F04
		public void UpdateAmbient(SphericalHarmonicsL2 sh)
		{
			float time = MonoBehaviourSingleton<TOD_Sky>.Instance.SunDirection.y * 0.5f + 0.5f;
			Color color = this._ambientColor.Evaluate(time);
			sh.AddAmbientLight(color);
			this.gclass2381_0.SetData(sh);
		}

		// Token: 0x06009C8A RID: 40074 RVA: 0x004D6D50 File Offset: 0x004D4F50
		public void method_0(CommandBuffer shadowBuffer)
		{
			if (this.gclass2383_0.SunLight == null)
			{
				return;
			}
			GStruct292 gstruct;
			if (this.class1821_0.GetSunLightCookieParameters(this._settings, this.gclass2383_0, out gstruct))
			{
				GStruct291 builtinParams = new GStruct291
				{
					SunLight = this._sun,
					CommandBuffer = shadowBuffer,
					CloudSettings = this._settings,
					FrameIndex = this.gclass2383_0.FrameIndex
				};
				this.class1821_0.RenderSunLightCookie(builtinParams);
			}
			this._sun.cookie = gstruct.Texture;
			float num = Mathf.Max(gstruct.Size.x, gstruct.Size.y);
			if (!Mathf.Approximately(this._sun.cookieSize, num))
			{
				this._sun.cookieSize = num;
			}
		}

		// Token: 0x06009C8B RID: 40075 RVA: 0x004D6E24 File Offset: 0x004D5024
		public void method_1(GClass2383 parameters, Camera cam, CommandBuffer buffer)
		{
			int pixelWidth = cam.pixelWidth;
			int pixelHeight = cam.pixelHeight;
			Matrix4x4 projectionMatrix = cam.projectionMatrix;
			Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
			Matrix4x4 gpuprojectionMatrix = GL.GetGPUProjectionMatrix(projectionMatrix, true);
			Matrix4x4 view = worldToCameraMatrix;
			float aspect = GClass2385.ProjectionMatrixAspect(gpuprojectionMatrix);
			Vector4 vector = new Vector4((float)pixelWidth, (float)pixelHeight, 1f / (float)pixelWidth, 1f / (float)pixelHeight);
			Matrix4x4 pixelCoordToViewDirMatrix = GClass2385.ComputePixelCoordToWorldSpaceViewDirectionMatrix(gpuprojectionMatrix, view, cam, vector, aspect);
			parameters.Time = Time.time;
			parameters.IsAnimate = true;
			parameters.PixelCoordToViewDirMatrix = pixelCoordToViewDirMatrix;
			parameters.WorldSpaceCameraPos = cam.transform.position;
			parameters.ViewMatrix = worldToCameraMatrix;
			parameters.ScreenSize = vector;
			parameters.SunLight = this._sun;
			parameters.FrameIndex = Time.frameCount;
			parameters.CloudSettings = this._settings;
			parameters.CubemapFace = CubemapFace.Unknown;
			parameters.CloudOpacity = default(RenderTargetIdentifier);
			parameters.ExposureMultiplier = 1f;
			parameters.CloudAmbientProbe = this.gclass2381_0;
			parameters.CommandBuffer = buffer;
			parameters.ColorBuffer = new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget);
		}

		// Token: 0x04007EEF RID: 32495
		private GClass2383 gclass2383_0;

		// Token: 0x04007EF0 RID: 32496
		private Class1821 class1821_0;

		// Token: 0x04007EF1 RID: 32497
		private GClass1001 gclass1001_0;

		// Token: 0x04007EF2 RID: 32498
		private GClass1001 gclass1001_1;

		// Token: 0x04007EF3 RID: 32499
		private GClass2381 gclass2381_0;

		// Token: 0x04007EF4 RID: 32500
		[SerializeField]
		private Gradient _ambientColor = new Gradient
		{
			colorKeys = new GradientColorKey[]
			{
				new GradientColorKey(Color.black, 0f),
				new GradientColorKey(Color.black, 1f)
			}
		};

		// Token: 0x04007EF5 RID: 32501
		[SerializeField]
		private Light _sun;

		// Token: 0x04007EF6 RID: 32502
		[SerializeField]
		private CloudLayer _settings;

		// Token: 0x04007EF7 RID: 32503
		[CompilerGenerated]
		private bool bool_0;
	}
}
