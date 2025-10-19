using System;
using EFT.BlitDebug;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.XR;

namespace GPUInstancer
{
	// Token: 0x02000C66 RID: 3174
	public class GPUInstancerHiZOcclusionGenerator : MonoBehaviour
	{
		// Token: 0x0600625E RID: 25182 RVA: 0x001B9850 File Offset: 0x001B7A50
		public void Awake()
		{
			this.hiZTextureSize = Vector2.zero;
			GClass1262.SetupComputeTextureUtils();
			this.gpuiocclusionCullingType_0 = GClass1262.gpuiSettings.occlusionCullingType;
		}

		// Token: 0x0600625F RID: 25183 RVA: 0x0041206C File Offset: 0x0041026C
		public void OnEnable()
		{
			if (GClass1262.gpuiSettings.isLWRP || GClass1262.gpuiSettings.isHDRP)
			{
				RenderPipelineManager.endCameraRendering += this.method_2;
				return;
			}
			if (this.gpuiocclusionCullingType_0 == GPUIOcclusionCullingType.Default)
			{
				this.material_0 = new Material(Shader.Find(GClass1262.SHADER_GPUI_HIZ_OCCLUSION_GENERATOR));
				Camera.onPostRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPostRender, new Camera.CameraCallback(this.method_5));
				return;
			}
			Camera.onPostRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPostRender, new Camera.CameraCallback(this.method_3));
		}

		// Token: 0x06006260 RID: 25184 RVA: 0x00412104 File Offset: 0x00410304
		public void OnDisable()
		{
			if (GClass1262.gpuiSettings.isLWRP || GClass1262.gpuiSettings.isHDRP)
			{
				RenderPipelineManager.endCameraRendering -= this.method_2;
				return;
			}
			if (this.gpuiocclusionCullingType_0 == GPUIOcclusionCullingType.Default)
			{
				Camera.onPostRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPostRender, new Camera.CameraCallback(this.method_5));
				return;
			}
			Camera.onPostRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPostRender, new Camera.CameraCallback(this.method_3));
		}

		// Token: 0x06006261 RID: 25185 RVA: 0x00412184 File Offset: 0x00410384
		public void OnDestroy()
		{
			if (this.hiZDepthTexture != null)
			{
				this.hiZDepthTexture.Release();
				UnityEngine.Object.DestroyImmediate(this.hiZDepthTexture);
				this.hiZDepthTexture = null;
			}
			if (this.renderTexture_0 != null)
			{
				for (int i = 0; i < this.renderTexture_0.Length; i++)
				{
					if (this.renderTexture_0[i] != null)
					{
						UnityEngine.Object.DestroyImmediate(this.renderTexture_0[i]);
					}
				}
				this.renderTexture_0 = null;
			}
		}

		// Token: 0x06006262 RID: 25186 RVA: 0x004121FC File Offset: 0x004103FC
		public void Initialize(Camera occlusionCamera = null)
		{
			this.bool_0 = false;
			this.camera_0 = ((occlusionCamera != null) ? occlusionCamera : base.gameObject.GetComponent<Camera>());
			Camera camera = this.camera_0;
			this.ssaa_0 = ((camera != null) ? camera.gameObject.GetComponent<SSAA>() : null);
			if (this.camera_0 == null)
			{
				Debug.LogError("GPUI Hi-Z Occlision Culling Generator failed to initialize: camera not found.");
				this.bool_0 = true;
				return;
			}
			if (XRSettings.enabled)
			{
				this.isVREnabled = true;
				GClass1262.gpuiSettings.vrRenderingMode = ((XRSettings.stereoRenderingMode == XRSettings.StereoRenderingMode.SinglePass) ? 0 : 1);
				if (this.isVREnabled && this.material_0 != null)
				{
					if (GClass1262.gpuiSettings.vrRenderingMode == 1)
					{
						this.material_0.EnableKeyword("MULTIPASS_VR_ENABLED");
					}
					else
					{
						this.material_0.EnableKeyword("SINGLEPASS_VR_ENABLED");
					}
					if (GClass1262.gpuiSettings.testBothEyesForVROcclusion)
					{
						this.material_0.EnableKeyword("HIZ_TEXTURE_FOR_BOTH_EYES");
					}
				}
				this.int_0 = XRSettings.eyeTextureWidth;
				this.int_1 = XRSettings.eyeTextureHeight;
				if (this.camera_0.stereoTargetEye != StereoTargetEyeMask.Both)
				{
					Debug.LogError("GPUI Hi-Z Occlision works only for cameras that render to Both eyes. Disabling Occlusion Culling.");
					this.bool_0 = true;
					return;
				}
			}
			else
			{
				this.isVREnabled = false;
				this.int_0 = this.method_0();
				this.int_1 = this.method_1();
			}
			this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
			this.method_6();
		}

		// Token: 0x06006263 RID: 25187 RVA: 0x00412360 File Offset: 0x00410560
		public int method_0()
		{
			int num = this.camera_0 ? this.camera_0.pixelWidth : Screen.width;
			if (this.ssaa_0 != null)
			{
				num = ((this.ssaa_0.GetInputWidth() > 0) ? this.ssaa_0.GetInputWidth() : num);
			}
			return num;
		}

		// Token: 0x06006264 RID: 25188 RVA: 0x004123BC File Offset: 0x004105BC
		public int method_1()
		{
			int num = this.camera_0 ? this.camera_0.pixelHeight : Screen.height;
			if (this.ssaa_0 != null)
			{
				num = ((this.ssaa_0.GetInputHeight() > 0) ? this.ssaa_0.GetInputHeight() : num);
			}
			return num;
		}

		// Token: 0x06006265 RID: 25189 RVA: 0x001B9872 File Offset: 0x001B7A72
		public void method_2(ScriptableRenderContext context, Camera camera)
		{
			this.method_3(camera);
		}

		// Token: 0x06006266 RID: 25190 RVA: 0x00412418 File Offset: 0x00410618
		public void method_3(Camera camera)
		{
			if (!this.bool_0 && !(this.camera_0 == null) && !(camera != this.camera_0))
			{
				if (this.hiZDepthTexture == null)
				{
					Debug.LogWarning("GPUI HiZ Depth texture is null where it should not be. Recreating it.");
					this.method_6();
				}
				this.method_7();
				if (this.unityDepthTexture == null)
				{
					this.unityDepthTexture = Shader.GetGlobalTexture("_CameraDepthTexture");
				}
				if (this.unityDepthTexture != null)
				{
					if (this.isVREnabled && GClass1262.gpuiSettings.vrRenderingMode == 1)
					{
						if (this.camera_0.stereoActiveEye == Camera.MonoOrStereoscopicEye.Left)
						{
							this.method_4(0);
							return;
						}
						if (GClass1262.gpuiSettings.testBothEyesForVROcclusion)
						{
							this.method_4((int)this.hiZTextureSize.x / 2);
							return;
						}
					}
					else
					{
						this.method_4(0);
					}
				}
				return;
			}
		}

		// Token: 0x06006267 RID: 25191 RVA: 0x004124F8 File Offset: 0x004106F8
		public void method_4(int offset)
		{
			GClass1274.CopyTextureWithComputeShader(this.unityDepthTexture, this.hiZDepthTexture, offset, 0, 0, true);
			for (int i = 0; i < this.int_2 - 1; i++)
			{
				RenderTexture renderTexture = this.renderTexture_0[i];
				if (i == 0)
				{
					GClass1274.ReduceTextureWithComputeShader(this.hiZDepthTexture, renderTexture, offset);
				}
				else
				{
					GClass1274.ReduceTextureWithComputeShader(this.renderTexture_0[i - 1], renderTexture, offset);
				}
				GClass1274.CopyTextureWithComputeShader(renderTexture, this.hiZDepthTexture, offset, 0, i + 1, false);
			}
		}

		// Token: 0x06006268 RID: 25192 RVA: 0x0041256C File Offset: 0x0041076C
		public void method_5(Camera camera)
		{
			if (!this.bool_0 && !(this.camera_0 == null) && !(camera != this.camera_0))
			{
				if (this.hiZDepthTexture == null)
				{
					Debug.LogWarning("GPUI HiZ Depth texture is null where it should not be. Recreating it.");
					this.method_6();
				}
				this.method_7();
				DebugGraphics.Blit(null, this.hiZDepthTexture, this.material_0, 0);
				for (int i = 0; i < this.int_2; i++)
				{
					RenderTexture renderTexture = this.renderTexture_0[i];
					if (i == 0)
					{
						DebugGraphics.Blit(this.hiZDepthTexture, renderTexture, this.material_0, 1);
					}
					else
					{
						DebugGraphics.Blit(this.renderTexture_0[i - 1], renderTexture, this.material_0, 1);
					}
					Graphics.CopyTexture(renderTexture, 0, 0, this.hiZDepthTexture, 0, i + 1);
				}
				this.method_8();
				return;
			}
		}

		// Token: 0x06006269 RID: 25193 RVA: 0x00412640 File Offset: 0x00410840
		public void method_6()
		{
			if (this.isVREnabled)
			{
				this.hiZTextureSize.x = (float)XRSettings.eyeTextureWidth;
				this.hiZTextureSize.y = (float)XRSettings.eyeTextureHeight;
				if (GClass1262.gpuiSettings.testBothEyesForVROcclusion)
				{
					this.hiZTextureSize.x = this.hiZTextureSize.x * 2f;
				}
			}
			else
			{
				this.hiZTextureSize.x = (float)this.method_0();
				this.hiZTextureSize.y = (float)this.method_1();
			}
			this.int_2 = (int)Mathf.Floor(Mathf.Log(this.hiZTextureSize.x, 2f));
			if (this.hiZTextureSize.x > 0f && this.hiZTextureSize.y > 0f && this.int_2 != 0)
			{
				if (this.hiZDepthTexture != null)
				{
					this.hiZDepthTexture.Release();
					UnityEngine.Object.DestroyImmediate(this.hiZDepthTexture);
				}
				int num = (int)this.hiZTextureSize.x;
				int num2 = (int)this.hiZTextureSize.y;
				this.hiZDepthTexture = new RenderTexture(num, num2, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
				this.hiZDepthTexture.name = "GPUIHiZDepthTexture";
				this.hiZDepthTexture.filterMode = FilterMode.Point;
				this.hiZDepthTexture.useMipMap = true;
				this.hiZDepthTexture.autoGenerateMips = false;
				this.hiZDepthTexture.enableRandomWrite = true;
				this.hiZDepthTexture.Create();
				this.hiZDepthTexture.hideFlags = HideFlags.HideAndDontSave;
				this.hiZDepthTexture.GenerateMips();
				if (this.renderTexture_0 != null)
				{
					for (int i = 0; i < this.renderTexture_0.Length; i++)
					{
						if (this.renderTexture_0[i] != null)
						{
							this.renderTexture_0[i].Release();
							UnityEngine.Object.DestroyImmediate(this.renderTexture_0[i]);
						}
					}
				}
				this.renderTexture_0 = new RenderTexture[this.int_2];
				for (int j = 0; j < this.int_2; j++)
				{
					num >>= 1;
					num2 >>= 1;
					if (num == 0)
					{
						num = 1;
					}
					if (num2 == 0)
					{
						num2 = 1;
					}
					this.renderTexture_0[j] = new RenderTexture(num, num2, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
					this.renderTexture_0[j].name = "GPUIHiZDepthTexture_Mip_" + j.ToString();
					this.renderTexture_0[j].filterMode = FilterMode.Point;
					this.renderTexture_0[j].useMipMap = false;
					this.renderTexture_0[j].autoGenerateMips = false;
					this.renderTexture_0[j].enableRandomWrite = true;
					this.renderTexture_0[j].Create();
					this.renderTexture_0[j].hideFlags = HideFlags.HideAndDontSave;
				}
				return;
			}
			if (this.hiZDepthTexture != null)
			{
				this.hiZDepthTexture.Release();
				UnityEngine.Object.DestroyImmediate(this.hiZDepthTexture);
			}
			Debug.LogError("Cannot create GPUI HiZ Depth Texture for occlusion culling: Screen size is too small.");
		}

		// Token: 0x0600626A RID: 25194 RVA: 0x004128FC File Offset: 0x00410AFC
		public void method_7()
		{
			if (this.isVREnabled)
			{
				if (this.int_0 != XRSettings.eyeTextureWidth || this.int_1 != XRSettings.eyeTextureHeight)
				{
					this.int_0 = XRSettings.eyeTextureWidth;
					this.int_1 = XRSettings.eyeTextureHeight;
					this.method_6();
					return;
				}
			}
			else if (this.int_0 != this.method_0() || this.int_1 != this.method_1())
			{
				this.int_0 = this.method_0();
				this.int_1 = this.method_1();
				this.unityDepthTexture = null;
				this.method_6();
			}
		}

		// Token: 0x0600626B RID: 25195 RVA: 0x001B987B File Offset: 0x001B7A7B
		public void method_8()
		{
		}

		// Token: 0x0600626C RID: 25196 RVA: 0x0041298C File Offset: 0x00410B8C
		public void method_9()
		{
			this.gameObject_0 = new GameObject("GPUI HiZ Occlusion Culling Debugger");
			this.bool_1 = this.debuggerGUIOnTop;
			this.float_0 = this.debuggerOverlay;
			Canvas canvas = this.gameObject_0.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.pixelPerfect = true;
			canvas.sortingOrder = (this.debuggerGUIOnTop ? 10000 : -10000);
			canvas.targetDisplay = 0;
			this.rawImage_0 = new GameObject("HiZ Depth Texture")
			{
				transform = 
				{
					parent = this.gameObject_0.transform
				}
			}.AddComponent<RawImage>();
			this.rawImage_0.color = new Color(1f, 1f, 1f, 1f - this.debuggerOverlay);
			Vector2 vector = new Vector2(0f, 0f);
			this.rawImage_0.rectTransform.anchorMin = vector;
			this.rawImage_0.rectTransform.anchorMax = vector;
			this.rawImage_0.rectTransform.pivot = vector;
			this.rawImage_0.rectTransform.position = Vector2.zero;
		}

		// Token: 0x040057B4 RID: 22452
		public bool debuggerEnabled;

		// Token: 0x040057B5 RID: 22453
		public bool debuggerGUIOnTop;

		// Token: 0x040057B6 RID: 22454
		[Range(0f, 0.1f)]
		public float debuggerOverlay;

		// Token: 0x040057B7 RID: 22455
		[Range(0f, 16f)]
		public int debuggerMipLevel;

		// Token: 0x040057B8 RID: 22456
		[Header("For info only, don't change:")]
		public RenderTexture hiZDepthTexture;

		// Token: 0x040057B9 RID: 22457
		public Texture unityDepthTexture;

		// Token: 0x040057BA RID: 22458
		public Vector2 hiZTextureSize;

		// Token: 0x040057BB RID: 22459
		[HideInInspector]
		public bool isVREnabled;

		// Token: 0x040057BC RID: 22460
		private Camera camera_0;

		// Token: 0x040057BD RID: 22461
		private SSAA ssaa_0;

		// Token: 0x040057BE RID: 22462
		private int int_0;

		// Token: 0x040057BF RID: 22463
		private int int_1;

		// Token: 0x040057C0 RID: 22464
		private bool bool_0;

		// Token: 0x040057C1 RID: 22465
		private GPUIOcclusionCullingType gpuiocclusionCullingType_0;

		// Token: 0x040057C2 RID: 22466
		private Material material_0;

		// Token: 0x040057C3 RID: 22467
		private int int_2;

		// Token: 0x040057C4 RID: 22468
		private RenderTexture[] renderTexture_0;

		// Token: 0x040057C5 RID: 22469
		private RawImage rawImage_0;

		// Token: 0x040057C6 RID: 22470
		private GameObject gameObject_0;

		// Token: 0x040057C7 RID: 22471
		private bool bool_1;

		// Token: 0x040057C8 RID: 22472
		private float float_0;
	}
}
