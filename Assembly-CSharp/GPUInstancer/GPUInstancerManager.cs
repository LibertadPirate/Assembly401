using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Settings.Graphics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR;

namespace GPUInstancer
{
	// Token: 0x02000C41 RID: 3137
	public abstract class GPUInstancerManager : MonoBehaviour
	{
		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x0600612E RID: 24878 RVA: 0x001B8E1F File Offset: 0x001B701F
		public virtual bool isCulled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x0600612F RID: 24879 RVA: 0x001B8E22 File Offset: 0x001B7022
		public Camera Camera
		{
			get
			{
				GPUInstancerCameraData gpuinstancerCameraData = this.cameraData;
				if (gpuinstancerCameraData == null)
				{
					return null;
				}
				return gpuinstancerCameraData.mainCamera;
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06006130 RID: 24880 RVA: 0x001B8E35 File Offset: 0x001B7035
		public SSAA CameraSSAA
		{
			get
			{
				GPUInstancerCameraData gpuinstancerCameraData = this.cameraData;
				if (gpuinstancerCameraData == null)
				{
					return null;
				}
				return gpuinstancerCameraData.mainCameraSSAA;
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06006131 RID: 24881 RVA: 0x001B8E48 File Offset: 0x001B7048
		public CommandBuffer MotionVectorsCommandBuffer
		{
			get
			{
				if (!this.IsOptic)
				{
					return GPUInstancerManager.motionVectorsCb;
				}
				return GPUInstancerManager.motionVectorsCbOptic;
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06006132 RID: 24882 RVA: 0x001B8E5D File Offset: 0x001B705D
		public CommandBuffer MotionVectorsAfterCommandBuffer
		{
			get
			{
				if (!this.IsOptic)
				{
					return GPUInstancerManager.motionVectorsAfterCb;
				}
				return GPUInstancerManager.motionVectorsAfterCbOptic;
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06006133 RID: 24883 RVA: 0x001B8E72 File Offset: 0x001B7072
		public RenderTexture MotionVectorsTexture
		{
			get
			{
				if (!this.IsOptic)
				{
					return GPUInstancerManager.motionVectorsRt;
				}
				return GPUInstancerManager.motionVectorsRtOptic;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06006134 RID: 24884 RVA: 0x001B8E87 File Offset: 0x001B7087
		public RenderTexture MotionVectorsDepth
		{
			get
			{
				if (!this.IsOptic)
				{
					return GPUInstancerManager.motionVectorsRtDepth;
				}
				return GPUInstancerManager.motionVectorsRtDepthOptic;
			}
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06006135 RID: 24885 RVA: 0x001B8E9C File Offset: 0x001B709C
		// (set) Token: 0x06006136 RID: 24886 RVA: 0x001B8EB1 File Offset: 0x001B70B1
		public bool IsMotionVectorDataClear
		{
			get
			{
				if (!this.IsOptic)
				{
					return GPUInstancerManager.isMotionVectorDataClear;
				}
				return GPUInstancerManager.isMotionVectorDataClearOptic;
			}
			set
			{
				if (this.IsOptic)
				{
					GPUInstancerManager.isMotionVectorDataClearOptic = value;
					return;
				}
				GPUInstancerManager.isMotionVectorDataClear = value;
			}
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06006137 RID: 24887 RVA: 0x001B8EC8 File Offset: 0x001B70C8
		public RenderTargetIdentifier[] MRT
		{
			get
			{
				if (!this.IsOptic)
				{
					return GPUInstancerManager.mrt;
				}
				return GPUInstancerManager.mrtOptic;
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06006138 RID: 24888 RVA: 0x00404DD8 File Offset: 0x00402FD8
		public static bool bGenerateMotionVectors
		{
			get
			{
				if (CameraClass.Exist && CameraClass.Instance.GetSSREnabled())
				{
					return true;
				}
				if (Singleton<SharedGameSettingsClass>.Instantiated)
				{
					GraphicsSettingsClass settings = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings;
					return settings.IsTaaEnabled() || settings.IsDLSSEnabled() || settings.IsFSR2Enabled() || settings.IsFSR3Enabled() || settings.SSR.Value > ESSRMode.Off;
				}
				return false;
			}
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06006139 RID: 24889 RVA: 0x00404E44 File Offset: 0x00403044
		public static bool isTaaEnabled
		{
			get
			{
				if (!Singleton<SharedGameSettingsClass>.Instantiated)
				{
					return false;
				}
				GraphicsSettingsClass settings = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings;
				return settings.IsTaaEnabled() || settings.IsDLSSEnabled();
			}
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x0600613A RID: 24890 RVA: 0x001B8EDD File Offset: 0x001B70DD
		public static int OpticResolution
		{
			get
			{
				return CameraClass.Instance.OpticCameraManager.OpticRenderResolution;
			}
		}

		// Token: 0x0600613B RID: 24891 RVA: 0x00404E7C File Offset: 0x0040307C
		public virtual void Awake()
		{
			if (!GPUInstancerManager.isMotionVectorsInit)
			{
				GPUInstancerManager.isMotionVectorsInit = true;
				if (Singleton<SharedGameSettingsClass>.Instantiated)
				{
					this.CompositeDisposable.BindState<GStruct293>(Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.DisplaySettings, new Action<GStruct293>(GPUInstancerManager.OnResolutionChangeStatic));
				}
				this.CreateMotionVectorsData();
			}
			if (GClass1262.gpuiSettings == null)
			{
				GClass1262.gpuiSettings = GPUInstancerSettings.GetDefaultGPUInstancerSettings();
			}
			GClass1262.gpuiSettings.SetDefultBindings();
			GClass1274.SetPlatformDependentVariables();
			if (Application.isPlaying && GPUInstancerManager.activeManagerList == null)
			{
				GPUInstancerManager.activeManagerList = new List<GPUInstancerManager>();
			}
			if (GPUInstancerManager._visibilityComputeShader == null)
			{
				GPUInstancerManager._visibilityComputeShader = (ComputeShader)Resources.Load(GClass1262.VISIBILITY_COMPUTE_RESOURCE_PATH);
				GPUIMatrixHandlingType matrixHandlingType = GClass1274.matrixHandlingType;
				if (matrixHandlingType != GPUIMatrixHandlingType.MatrixAppend)
				{
					if (matrixHandlingType != GPUIMatrixHandlingType.CopyToTexture)
					{
						GPUInstancerManager._visibilityComputeShader = (ComputeShader)Resources.Load(GClass1262.VISIBILITY_COMPUTE_RESOURCE_PATH);
					}
					else
					{
						GPUInstancerManager._visibilityComputeShader = (ComputeShader)Resources.Load(GClass1262.VISIBILITY_COMPUTE_RESOURCE_PATH);
						GPUInstancerManager._bufferToTextureComputeShader = (ComputeShader)Resources.Load(GClass1262.BUFFER_TO_TEXTURE_COMPUTE_RESOURCE_PATH);
						GPUInstancerManager._bufferToTextureComputeKernelID = GPUInstancerManager._bufferToTextureComputeShader.FindKernel(GClass1262.BUFFER_TO_TEXTURE_KERNEL);
					}
				}
				else
				{
					GPUInstancerManager._visibilityComputeShader = (ComputeShader)Resources.Load(GClass1262.VISIBILITY_COMPUTE_RESOURCE_PATH_VULKAN);
					GClass1262.DETAIL_STORE_INSTANCE_DATA = true;
					GClass1262.COMPUTE_MAX_LOD_BUFFER = 3;
				}
				GPUInstancerManager._instanceVisibilityComputeKernelIDs = new int[GClass1262.VISIBILITY_COMPUTE_KERNELS.Length];
				for (int i = 0; i < GPUInstancerManager._instanceVisibilityComputeKernelIDs.Length; i++)
				{
					GPUInstancerManager._instanceVisibilityComputeKernelIDs[i] = GPUInstancerManager._visibilityComputeShader.FindKernel(GClass1262.VISIBILITY_COMPUTE_KERNELS[i]);
				}
				GClass1262.TEXTURE_MAX_SIZE = SystemInfo.maxTextureSize;
			}
			if (GPUInstancerManager._cameraComputeShader == null)
			{
				GPUInstancerManager._cameraComputeShader = (ComputeShader)Resources.Load(GClass1262.CAMERA_COMPUTE_RESOURCE_PATH);
				if (this.isOcclusionCulling && XRSettings.enabled && GClass1262.gpuiSettings.testBothEyesForVROcclusion)
				{
					GPUInstancerManager._cameraComputeShader = (ComputeShader)Resources.Load(GClass1262.CAMERA_VR_COMPUTE_RESOURCE_PATH);
				}
				GPUInstancerManager._cameraComputeKernelIDs = new int[GClass1262.CAMERA_COMPUTE_KERNELS.Length];
				for (int j = 0; j < GPUInstancerManager._cameraComputeKernelIDs.Length; j++)
				{
					GPUInstancerManager._cameraComputeKernelIDs[j] = GPUInstancerManager._cameraComputeShader.FindKernel(GClass1262.CAMERA_COMPUTE_KERNELS[j]);
				}
			}
			GClass1262.SetupComputeRuntimeModification();
			GClass1262.SetupComputeSetDataPartial();
			GPUInstancerManager.showRenderedAmount = false;
			this.InitializeCameraData();
			this.SetupOcclusionCulling();
		}

		// Token: 0x0600613C RID: 24892 RVA: 0x001B8EEE File Offset: 0x001B70EE
		public static void OnResolutionChangeStatic(GStruct293 displaySettings)
		{
			GPUInstancerManager.smethod_0(displaySettings.Resolution);
			GPUInstancerManager.smethod_1();
		}

		// Token: 0x0600613D RID: 24893 RVA: 0x004050A0 File Offset: 0x004032A0
		public static void smethod_0(EftResolution resolution)
		{
			if (GPUInstancerManager.motionVectorsRt != null)
			{
				GPUInstancerManager.motionVectorsRt.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRt);
			}
			GPUInstancerManager.motionVectorsRt = new RenderTexture(resolution.Width, resolution.Height, 0, RenderTextureFormat.RGHalf, RenderTextureReadWrite.Linear)
			{
				name = "GrassMotionVectorsRT",
				useMipMap = false,
				antiAliasing = 1,
				wrapMode = TextureWrapMode.Clamp
			};
			if (GPUInstancerManager.motionVectorsRtDepth)
			{
				GPUInstancerManager.motionVectorsRtDepth.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRtDepth);
			}
			GPUInstancerManager.motionVectorsRtDepth = new RenderTexture(resolution.Width, resolution.Height, 0, RenderTextureFormat.RFloat)
			{
				name = "GrassMotionVectorsDepthRT",
				useMipMap = false,
				antiAliasing = 1,
				wrapMode = TextureWrapMode.Clamp
			};
			GPUInstancerManager.mrt = new RenderTargetIdentifier[]
			{
				GPUInstancerManager.motionVectorsRt,
				GPUInstancerManager.motionVectorsRtDepth
			};
		}

		// Token: 0x0600613E RID: 24894 RVA: 0x00405190 File Offset: 0x00403390
		public static void smethod_1()
		{
			if (GPUInstancerManager.motionVectorsRtOptic != null)
			{
				GPUInstancerManager.motionVectorsRtOptic.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRtOptic);
			}
			GPUInstancerManager.motionVectorsRtOptic = new RenderTexture(GPUInstancerManager.OpticResolution, GPUInstancerManager.OpticResolution, 0, RenderTextureFormat.RGHalf, RenderTextureReadWrite.Linear)
			{
				name = "GrassMotionVectorsOpticRT",
				useMipMap = false,
				antiAliasing = 1,
				wrapMode = TextureWrapMode.Clamp
			};
			if (GPUInstancerManager.motionVectorsRtDepthOptic != null)
			{
				GPUInstancerManager.motionVectorsRtDepthOptic.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRtDepthOptic);
			}
			GPUInstancerManager.motionVectorsRtDepthOptic = new RenderTexture(GPUInstancerManager.OpticResolution, GPUInstancerManager.OpticResolution, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear)
			{
				name = "GrassMotionVectorsDepthOpticRT",
				useMipMap = false,
				antiAliasing = 1,
				wrapMode = TextureWrapMode.Clamp
			};
			GPUInstancerManager.mrtOptic = new RenderTargetIdentifier[]
			{
				GPUInstancerManager.motionVectorsRtOptic,
				GPUInstancerManager.motionVectorsRtDepthOptic
			};
		}

		// Token: 0x0600613F RID: 24895 RVA: 0x0040527C File Offset: 0x0040347C
		public void CreateMotionVectorsData()
		{
			this.DisposeMotionVectorsData();
			GPUInstancerManager.motionVectorsCb = new CommandBuffer
			{
				name = "MotionVectorsPASS"
			};
			GPUInstancerManager.motionVectorsAfterCb = new CommandBuffer
			{
				name = "MotionVectorsAfterPASS"
			};
			if (GPUInstancerManager.motionVectorsRt != null)
			{
				GPUInstancerManager.motionVectorsRt.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRt);
			}
			GPUInstancerManager.motionVectorsRt = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.RGHalf, RenderTextureReadWrite.Linear)
			{
				name = "GrassMotionVectorsRT",
				useMipMap = false,
				antiAliasing = 1,
				wrapMode = TextureWrapMode.Clamp
			};
			if (GPUInstancerManager.motionVectorsRtDepth != null)
			{
				GPUInstancerManager.motionVectorsRtDepth.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRtDepth);
			}
			GPUInstancerManager.motionVectorsRtDepth = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.RFloat)
			{
				name = "GrassMotionVectorsDepthRT",
				useMipMap = false,
				antiAliasing = 1,
				wrapMode = TextureWrapMode.Clamp
			};
			GPUInstancerManager.mrt = new RenderTargetIdentifier[]
			{
				GPUInstancerManager.motionVectorsRt,
				GPUInstancerManager.motionVectorsRtDepth
			};
			GPUInstancerManager.motionVectorsCbOptic = new CommandBuffer
			{
				name = "MotionVectorsOpticPASS"
			};
			GPUInstancerManager.motionVectorsAfterCbOptic = new CommandBuffer
			{
				name = "MotionVectorsAfterOpticPASS"
			};
			if (GPUInstancerManager.motionVectorsRtOptic != null)
			{
				GPUInstancerManager.motionVectorsRtOptic.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRtOptic);
			}
			GPUInstancerManager.motionVectorsRtOptic = new RenderTexture(GPUInstancerManager.OpticResolution, GPUInstancerManager.OpticResolution, 0, RenderTextureFormat.RGHalf, RenderTextureReadWrite.Linear)
			{
				name = "GrassMotionVectorsOpticRT",
				useMipMap = false,
				antiAliasing = 1,
				wrapMode = TextureWrapMode.Clamp
			};
			if (GPUInstancerManager.motionVectorsRtDepthOptic != null)
			{
				GPUInstancerManager.motionVectorsRtDepthOptic.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRtDepthOptic);
			}
			GPUInstancerManager.motionVectorsRtDepthOptic = new RenderTexture(GPUInstancerManager.OpticResolution, GPUInstancerManager.OpticResolution, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear)
			{
				name = "GrassMotionVectorsDepthOpticRT",
				useMipMap = false,
				antiAliasing = 1,
				wrapMode = TextureWrapMode.Clamp
			};
			GPUInstancerManager.mrtOptic = new RenderTargetIdentifier[]
			{
				GPUInstancerManager.motionVectorsRtOptic,
				GPUInstancerManager.motionVectorsRtDepthOptic
			};
			Shader.SetGlobalFloat(GPUInstancerManager.int_1, 1f);
		}

		// Token: 0x06006140 RID: 24896 RVA: 0x004054B0 File Offset: 0x004036B0
		public virtual void OnEnable()
		{
			if (GPUInstancerManager.activeManagerList != null && !GPUInstancerManager.activeManagerList.Contains(this))
			{
				GPUInstancerManager.activeManagerList.Add(this);
			}
			if (GClass1262.gpuiSettings == null || GClass1262.gpuiSettings.shaderBindings == null)
			{
				Debug.LogWarning("No shader bindings file was supplied. Instancing will terminate!");
			}
			if (this.runtimeDataList == null || this.runtimeDataList.Count == 0)
			{
				this.InitializeRuntimeDataAndBuffers(true);
			}
			this.isInitial = true;
			if (this.useFloatingOriginHandler && this.floatingOriginTransform != null)
			{
				if (this.floatingOriginHandler == null)
				{
					this.floatingOriginHandler = this.floatingOriginTransform.gameObject.GetComponent<GPUInstancerFloatingOriginHandler>();
					if (this.floatingOriginHandler == null)
					{
						this.floatingOriginHandler = this.floatingOriginTransform.gameObject.AddComponent<GPUInstancerFloatingOriginHandler>();
					}
				}
				if (this.floatingOriginHandler.gPUIManagers == null)
				{
					this.floatingOriginHandler.gPUIManagers = new List<GPUInstancerManager>();
				}
				if (!this.floatingOriginHandler.gPUIManagers.Contains(this))
				{
					this.floatingOriginHandler.gPUIManagers.Add(this);
				}
			}
		}

		// Token: 0x06006141 RID: 24897 RVA: 0x004055D0 File Offset: 0x004037D0
		public void ClearMotionVectorData()
		{
			if (!this.IsMotionVectorDataClear && !(this.Camera == null) && this.MotionVectorsCommandBuffer != null)
			{
				this.MotionVectorsCommandBuffer.Clear();
				this.MotionVectorsAfterCommandBuffer.Clear();
				if (GPUInstancerManager.bGenerateMotionVectors)
				{
					Matrix4x4 value = GL.GetGPUProjectionMatrix(this.Camera.projectionMatrix, true) * this.Camera.worldToCameraMatrix;
					Matrix4x4 previousViewProjectionMatrix = this.Camera.previousViewProjectionMatrix;
					this.MotionVectorsCommandBuffer.SetGlobalMatrix("_PreviousVP", previousViewProjectionMatrix);
					this.MotionVectorsCommandBuffer.SetGlobalMatrix("_NonJitteredVP", value);
					this.MotionVectorsCommandBuffer.SetRenderTarget(this.MRT, BuiltinRenderTextureType.CameraTarget);
					this.MotionVectorsCommandBuffer.ClearRenderTarget(false, true, Color.black);
					this.MotionVectorsAfterCommandBuffer.SetGlobalTexture("_CameraMotionVectorsAddition", this.MotionVectorsTexture);
					this.MotionVectorsAfterCommandBuffer.SetGlobalTexture("_CameraMotionVectorsDepth", this.MotionVectorsDepth);
				}
				else
				{
					this.MotionVectorsCommandBuffer.SetRenderTarget(this.MotionVectorsDepth, BuiltinRenderTextureType.CameraTarget);
					this.MotionVectorsCommandBuffer.ClearRenderTarget(false, true, Color.black);
					this.MotionVectorsCommandBuffer.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
				}
				this.IsMotionVectorDataClear = true;
				return;
			}
		}

		// Token: 0x06006142 RID: 24898 RVA: 0x00405724 File Offset: 0x00403924
		public virtual void Update()
		{
			if (this.Camera != null && !this.IsOptic && GPUInstancerManager.motionVectorsRt != null && this.CameraSSAA != null)
			{
				int inputWidth = this.CameraSSAA.GetInputWidth();
				int inputHeight = this.CameraSSAA.GetInputHeight();
				if (inputWidth != this.MotionVectorsTexture.width || inputHeight != this.MotionVectorsTexture.height)
				{
					GPUInstancerManager.smethod_0(new EftResolution(inputWidth, inputHeight));
				}
			}
			int opticRenderResolution;
			if (this.IsOptic && GPUInstancerManager.motionVectorsRtOptic != null && GPUInstancerManager.motionVectorsRtDepthOptic != null && ((opticRenderResolution = CameraClass.Instance.OpticCameraManager.OpticRenderResolution) != GPUInstancerManager.motionVectorsRtOptic.width || opticRenderResolution != GPUInstancerManager.motionVectorsRtOptic.height))
			{
				GPUInstancerManager.smethod_1();
			}
			this.ClearCompletedThreads();
			this.ClearMotionVectorData();
			while (this.threadStartQueue.Count > 0 && this.activeThreads.Count < this.maxThreads)
			{
				GPUInstancerManager.GClass1261 gclass = this.threadStartQueue.Dequeue();
				gclass.thread.Start(gclass.parameter);
				this.activeThreads.Add(gclass.thread);
			}
			if (this.threadQueue.Count > 0)
			{
				Action action = this.threadQueue.Dequeue();
				if (action != null)
				{
					action();
				}
			}
			if (Application.isPlaying && GPUInstancerManager.treeProxyParent && GPUInstancerManager.lastTreePositionUpdate != Time.frameCount && this.cameraData.mainCamera != null)
			{
				GPUInstancerManager.treeProxyParent.transform.position = this.cameraData.mainCamera.transform.position;
				GPUInstancerManager.treeProxyParent.transform.rotation = this.cameraData.mainCamera.transform.rotation;
				GPUInstancerManager.lastTreePositionUpdate = Time.frameCount;
			}
			if (this.Camera == null)
			{
				this.InitializeCameraData();
			}
			if (!(this.Camera == null) && !this.isCulled && this.Camera.isActiveAndEnabled)
			{
				this.UpdateTreeMPB();
				this.UpdateBuffers();
				GClass1274.DrawPrePass<GClass1270>(this.MotionVectorsCommandBuffer, this.runtimeDataList, this.instancingBounds, this.cameraData, GPUInstancerManager.bGenerateMotionVectors, -1);
				GClass1274.GPUIDrawMeshInstancedIndirect<GClass1270>(this.runtimeDataList, this.instancingBounds, this.cameraData, -1);
				return;
			}
		}

		// Token: 0x06006143 RID: 24899 RVA: 0x001B8F00 File Offset: 0x001B7100
		public void LateUpdate()
		{
			this.IsMotionVectorDataClear = false;
		}

		// Token: 0x06006144 RID: 24900 RVA: 0x001B8F09 File Offset: 0x001B7109
		public virtual void OnDestroy()
		{
			this.CompositeDisposable.Dispose();
			this.DisposeMotionVectorsData();
		}

		// Token: 0x06006145 RID: 24901 RVA: 0x00405978 File Offset: 0x00403B78
		public void DisposeMotionVectorsData()
		{
			Shader.SetGlobalFloat(GPUInstancerManager.int_1, 0f);
			GPUInstancerManager.isMotionVectorsInit = false;
			if (GPUInstancerManager.motionVectorsCb != null)
			{
				GPUInstancerManager.motionVectorsCb.Release();
			}
			if (GPUInstancerManager.motionVectorsCbOptic != null)
			{
				GPUInstancerManager.motionVectorsCbOptic.Release();
			}
			if (GPUInstancerManager.motionVectorsRt != null)
			{
				GPUInstancerManager.motionVectorsRt.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRt);
			}
			if (GPUInstancerManager.motionVectorsRtOptic != null)
			{
				GPUInstancerManager.motionVectorsRtOptic.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRtOptic);
			}
			if (GPUInstancerManager.motionVectorsAfterCb != null)
			{
				GPUInstancerManager.motionVectorsAfterCb.Release();
			}
			if (GPUInstancerManager.motionVectorsAfterCbOptic != null)
			{
				GPUInstancerManager.motionVectorsAfterCbOptic.Release();
			}
			if (GPUInstancerManager.motionVectorsRtDepth != null)
			{
				GPUInstancerManager.motionVectorsRtDepth.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRtDepth);
			}
			if (GPUInstancerManager.motionVectorsRtDepthOptic != null)
			{
				GPUInstancerManager.motionVectorsRtDepthOptic.Release();
				UnityEngine.Object.DestroyImmediate(GPUInstancerManager.motionVectorsRtDepthOptic);
			}
			GPUInstancerManager.motionVectorsCb = null;
			GPUInstancerManager.motionVectorsCbOptic = null;
			GPUInstancerManager.motionVectorsRt = null;
			GPUInstancerManager.motionVectorsRtOptic = null;
			GPUInstancerManager.motionVectorsRtDepth = null;
			GPUInstancerManager.motionVectorsRtDepthOptic = null;
			GPUInstancerManager.motionVectorsAfterCb = null;
			GPUInstancerManager.motionVectorsAfterCbOptic = null;
		}

		// Token: 0x06006146 RID: 24902 RVA: 0x001B8F1C File Offset: 0x001B711C
		public virtual void Reset()
		{
			GClass1262.gpuiSettings.SetDefultBindings();
		}

		// Token: 0x06006147 RID: 24903 RVA: 0x00405A94 File Offset: 0x00403C94
		public virtual void OnDisable()
		{
			List<GPUInstancerManager> list = GPUInstancerManager.activeManagerList;
			if (list != null)
			{
				list.Remove(this);
			}
			this.ClearInstancingData();
			GPUInstancerFloatingOriginHandler gpuinstancerFloatingOriginHandler = this.floatingOriginHandler;
			if (((gpuinstancerFloatingOriginHandler != null) ? gpuinstancerFloatingOriginHandler.gPUIManagers : null) != null && this.floatingOriginHandler.gPUIManagers.Contains(this))
			{
				this.floatingOriginHandler.gPUIManagers.Remove(this);
			}
		}

		// Token: 0x06006148 RID: 24904 RVA: 0x00405AF4 File Offset: 0x00403CF4
		public virtual void ClearInstancingData()
		{
			GClass1274.ReleaseInstanceBuffers<GClass1270>(this.runtimeDataList);
			GClass1274.ReleaseSPBuffers(this.spData);
			List<GClass1270> list = this.runtimeDataList;
			if (list != null)
			{
				list.Clear();
			}
			Dictionary<GPUInstancerPrototype, GClass1270> dictionary = this.runtimeDataDictionary;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			this.spData = null;
			this.threadStartQueue.Clear();
			this.threadQueue.Clear();
			this.isInitialized = false;
		}

		// Token: 0x06006149 RID: 24905 RVA: 0x00405B60 File Offset: 0x00403D60
		public virtual void GeneratePrototypes(bool forceNew = false)
		{
			this.ClearInstancingData();
			if (!forceNew && this.prototypeList != null)
			{
				this.prototypeList.RemoveAll(new Predicate<GPUInstancerPrototype>(GPUInstancerManager.Class875.class875_0.method_0));
			}
			else
			{
				this.prototypeList = new List<GPUInstancerPrototype>();
			}
			if (GClass1262.gpuiSettings == null)
			{
				GClass1262.gpuiSettings = GPUInstancerSettings.GetDefaultGPUInstancerSettings();
			}
			GClass1262.gpuiSettings.SetDefultBindings();
		}

		// Token: 0x0600614A RID: 24906 RVA: 0x00405BD8 File Offset: 0x00403DD8
		public virtual void InitializeRuntimeDataAndBuffers(bool forceNew = true)
		{
			GClass1274.SetPlatformDependentVariables();
			if (forceNew || !this.isInitialized)
			{
				this.instancingBounds = new Bounds(Vector3.zero, Vector3.one * (float)GClass1262.gpuiSettings.instancingBoundsSize);
				GClass1274.ReleaseInstanceBuffers<GClass1270>(this.runtimeDataList);
				GClass1274.ReleaseSPBuffers(this.spData);
				if (this.runtimeDataList != null)
				{
					this.runtimeDataList.Clear();
				}
				else
				{
					this.runtimeDataList = new List<GClass1270>();
				}
				if (this.runtimeDataDictionary != null)
				{
					this.runtimeDataDictionary.Clear();
				}
				else
				{
					this.runtimeDataDictionary = new Dictionary<GPUInstancerPrototype, GClass1270>();
				}
				if (this.prototypeList == null)
				{
					this.prototypeList = new List<GPUInstancerPrototype>();
				}
			}
		}

		// Token: 0x0600614B RID: 24907 RVA: 0x001B8F28 File Offset: 0x001B7128
		public virtual void InitializeSpatialPartitioning()
		{
		}

		// Token: 0x0600614C RID: 24908 RVA: 0x001B8F2A File Offset: 0x001B712A
		public virtual void UpdateSpatialPartitioningCells(GPUInstancerCameraData renderingCameraData)
		{
		}

		// Token: 0x0600614D RID: 24909 RVA: 0x001B8F2C File Offset: 0x001B712C
		public virtual void DeletePrototype(GPUInstancerPrototype prototype, bool removeSO = true)
		{
			this.prototypeList.Remove(prototype);
			if (removeSO && prototype.useGeneratedBillboard && prototype.billboard != null && GClass1262.gpuiSettings.billboardAtlasBindings.DeleteBillboardTextures(prototype))
			{
				prototype.billboard = null;
			}
		}

		// Token: 0x0600614E RID: 24910 RVA: 0x00405C88 File Offset: 0x00403E88
		public virtual void RemoveInstancesInsideBounds(Bounds bounds, float offset, List<GPUInstancerPrototype> prototypeFilter = null)
		{
			if (this.runtimeDataList != null)
			{
				foreach (GClass1270 gclass in this.runtimeDataList)
				{
					if (prototypeFilter == null || prototypeFilter.Contains(gclass.prototype))
					{
						GClass1274.RemoveInstancesInsideBounds(gclass.transformationMatrixVisibilityBuffer, bounds.center, bounds.extents, offset);
					}
				}
			}
		}

		// Token: 0x0600614F RID: 24911 RVA: 0x00405D08 File Offset: 0x00403F08
		public virtual void RemoveInstancesInsideCollider(Collider collider, float offset, List<GPUInstancerPrototype> prototypeFilter = null)
		{
			if (this.runtimeDataList != null)
			{
				foreach (GClass1270 gclass in this.runtimeDataList)
				{
					if (prototypeFilter == null || prototypeFilter.Contains(gclass.prototype))
					{
						if (collider is BoxCollider)
						{
							GClass1274.RemoveInstancesInsideBoxCollider(gclass.transformationMatrixVisibilityBuffer, (BoxCollider)collider, offset);
						}
						else if (collider is SphereCollider)
						{
							GClass1274.RemoveInstancesInsideSphereCollider(gclass.transformationMatrixVisibilityBuffer, (SphereCollider)collider, offset);
						}
						else if (collider is CapsuleCollider)
						{
							GClass1274.RemoveInstancesInsideCapsuleCollider(gclass.transformationMatrixVisibilityBuffer, (CapsuleCollider)collider, offset);
						}
						else
						{
							GClass1274.RemoveInstancesInsideBounds(gclass.transformationMatrixVisibilityBuffer, collider.bounds.center, collider.bounds.extents, offset);
						}
					}
				}
			}
		}

		// Token: 0x06006150 RID: 24912 RVA: 0x001B8F67 File Offset: 0x001B7167
		public virtual void SetGlobalPositionOffset(Vector3 offsetPosition)
		{
		}

		// Token: 0x06006151 RID: 24913 RVA: 0x00405DF4 File Offset: 0x00403FF4
		public void ClearCompletedThreads()
		{
			if (this.activeThreads.Count <= 0)
			{
				return;
			}
			for (int i = this.activeThreads.Count - 1; i >= 0; i--)
			{
				if (!this.activeThreads[i].IsAlive)
				{
					this.activeThreads.RemoveAt(i);
				}
			}
		}

		// Token: 0x06006152 RID: 24914 RVA: 0x00405E48 File Offset: 0x00404048
		public void InitializeCameraData()
		{
			Camera camera = this.IsOptic ? CameraClass.Instance.OpticCameraManager.Camera : CameraClass.Instance.Camera;
			this.cameraData.SetCamera(camera);
			if (!(this.Camera == null) && this.MotionVectorsCommandBuffer != null)
			{
				this.Camera.RemoveCommandBuffer(CameraEvent.BeforeGBuffer, this.MotionVectorsCommandBuffer);
				this.Camera.RemoveCommandBuffer(CameraEvent.AfterGBuffer, this.MotionVectorsAfterCommandBuffer);
				this.Camera.AddCommandBuffer(CameraEvent.BeforeGBuffer, this.MotionVectorsCommandBuffer);
				this.Camera.AddCommandBuffer(CameraEvent.AfterGBuffer, this.MotionVectorsAfterCommandBuffer);
				return;
			}
		}

		// Token: 0x06006153 RID: 24915 RVA: 0x00405EE4 File Offset: 0x004040E4
		public void SetupOcclusionCulling()
		{
			if (this.Camera == null)
			{
				return;
			}
			if (this.isOcclusionCulling && !(this.cameraData.hiZOcclusionGenerator != null))
			{
				GPUInstancerHiZOcclusionGenerator orAddComponent = this.cameraData.mainCamera.gameObject.GetOrAddComponent<GPUInstancerHiZOcclusionGenerator>();
				this.cameraData.hiZOcclusionGenerator = orAddComponent;
				this.cameraData.hiZOcclusionGenerator.Initialize(this.cameraData.mainCamera);
				return;
			}
		}

		// Token: 0x06006154 RID: 24916 RVA: 0x00405F5C File Offset: 0x0040415C
		public void UpdateBuffers()
		{
			if (this.Camera == null)
			{
				return;
			}
			if (this.isOcclusionCulling && this.cameraData.hiZOcclusionGenerator == null)
			{
				this.SetupOcclusionCulling();
			}
			this.cameraData.CalculateCameraData();
			this.instancingBounds.center = this.cameraData.mainCamera.transform.position;
			if (GPUInstancerManager.lastDrawCallFrame != Time.frameCount)
			{
				GPUInstancerManager.lastDrawCallFrame = Time.frameCount;
				GPUInstancerManager.timeSinceLastDrawCall = Time.realtimeSinceStartup - GPUInstancerManager.lastDrawCallTime;
				GPUInstancerManager.lastDrawCallTime = Time.realtimeSinceStartup;
			}
			this.UpdateSpatialPartitioningCells(this.cameraData);
			GClass1274.UpdateGPUBuffers<GClass1270>(GPUInstancerManager._cameraComputeShader, GPUInstancerManager._cameraComputeKernelIDs, GPUInstancerManager._visibilityComputeShader, GPUInstancerManager._instanceVisibilityComputeKernelIDs, this.runtimeDataList, this.terrainSettings, this.cameraData, this.isFrustumCulling, this.isOcclusionCulling, GPUInstancerManager.showRenderedAmount, this.isInitial);
			if (GClass1274.matrixHandlingType == GPUIMatrixHandlingType.CopyToTexture)
			{
				GClass1274.DispatchBufferToTexture<GClass1270>(this.runtimeDataList, GPUInstancerManager._bufferToTextureComputeShader, GPUInstancerManager._bufferToTextureComputeKernelID);
			}
			this.isInitial = false;
		}

		// Token: 0x06006155 RID: 24917 RVA: 0x00406068 File Offset: 0x00404268
		public void SetCamera(Camera camera)
		{
			if (this.cameraData == null)
			{
				this.cameraData = new GPUInstancerCameraData(camera, false);
			}
			else
			{
				this.cameraData.SetCamera(camera);
			}
			if (this.cameraData.hiZOcclusionGenerator != null)
			{
				UnityEngine.Object.DestroyImmediate(this.cameraData.hiZOcclusionGenerator);
			}
			this.SetupOcclusionCulling();
		}

		// Token: 0x06006156 RID: 24918 RVA: 0x001B8F69 File Offset: 0x001B7169
		public ComputeBuffer GetTransformDataBuffer(GPUInstancerPrototype prototype)
		{
			GClass1270 runtimeData = this.GetRuntimeData(prototype, false);
			if (runtimeData == null)
			{
				return null;
			}
			return runtimeData.transformationMatrixVisibilityBuffer;
		}

		// Token: 0x06006157 RID: 24919 RVA: 0x004060C4 File Offset: 0x004042C4
		public void SetLODBias(float newLODBias, List<GPUInstancerPrototype> prototypeFilter)
		{
			if (this.runtimeDataList != null && newLODBias > 0f)
			{
				foreach (GClass1270 gclass in this.runtimeDataList)
				{
					if (gclass != null && gclass.lodBiasApplied > 0f && gclass.lodBiasApplied != newLODBias && gclass.instanceLODs != null && gclass.instanceLODs.Count != 0 && (prototypeFilter == null || prototypeFilter.Contains(gclass.prototype)))
					{
						for (int i = 0; i < gclass.instanceLODs.Count; i++)
						{
							if (i < 4)
							{
								gclass.lodSizes[i * 4] *= gclass.lodBiasApplied / newLODBias;
							}
							else
							{
								gclass.lodSizes[(i - 4) * 4 + 1] *= gclass.lodBiasApplied / newLODBias;
							}
						}
						gclass.lodBiasApplied = newLODBias;
					}
				}
				return;
			}
		}

		// Token: 0x06006158 RID: 24920 RVA: 0x004061D4 File Offset: 0x004043D4
		public void UpdateTreeMPB()
		{
			if (GPUInstancerManager.treeProxyList != null && GPUInstancerManager.treeProxyList.Count > 0)
			{
				foreach (GClass1270 gclass in this.runtimeDataList)
				{
					if (gclass.bufferSize != 0 && (gclass.prototype.treeType == GPUInstancerTreeType.SpeedTree || gclass.prototype.treeType == GPUInstancerTreeType.SpeedTree8))
					{
						Transform transform = GPUInstancerManager.treeProxyList[gclass.prototype.prefabObject];
						if (transform)
						{
							for (int i = 0; i < gclass.instanceLODs.Count; i++)
							{
								if (transform.childCount > i)
								{
									GClass1271 gclass2 = gclass.instanceLODs[i];
									MeshRenderer component = transform.GetChild(i).GetComponent<MeshRenderer>();
									for (int j = 0; j < gclass2.renderers.Count; j++)
									{
										GClass1272 gclass3 = gclass2.renderers[j];
										component.GetPropertyBlock(gclass3.mpb);
										if (gclass3.shadowMPB != null)
										{
											component.GetPropertyBlock(gclass3.shadowMPB);
										}
									}
								}
							}
							GClass1274.SetAppendBuffers<GClass1270>(gclass);
						}
					}
				}
				return;
			}
		}

		// Token: 0x06006159 RID: 24921 RVA: 0x00406334 File Offset: 0x00404534
		public static void AddTreeProxy(GPUInstancerPrototype treePrototype, GClass1270 runtimeData)
		{
			GPUInstancerTreeType treeType = treePrototype.treeType;
			if (treeType != GPUInstancerTreeType.TreeCreatorTree)
			{
				if (treeType - GPUInstancerTreeType.SpeedTree <= 1)
				{
					if (GPUInstancerManager.treeProxyParent == null)
					{
						GPUInstancerManager.treeProxyParent = new GameObject("GPUI Tree Manager Proxy");
						if (GPUInstancerManager.treeProxyList != null)
						{
							GPUInstancerManager.treeProxyList.Clear();
						}
					}
					if (GPUInstancerManager.treeProxyList == null)
					{
						GPUInstancerManager.treeProxyList = new Dictionary<GameObject, Transform>();
					}
					else if (GPUInstancerManager.treeProxyList.ContainsKey(treePrototype.prefabObject))
					{
						if (!(GPUInstancerManager.treeProxyList[treePrototype.prefabObject] == null))
						{
							return;
						}
						GPUInstancerManager.treeProxyList.Remove(treePrototype.prefabObject);
					}
					Mesh mesh = new Mesh();
					mesh.name = "TreeProxyMesh";
					GameObject gameObject = new GameObject(GPUInstancerManager.treeProxyList.Count.ToString() + "_" + treePrototype.name);
					gameObject.transform.SetParent(GPUInstancerManager.treeProxyParent.transform);
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.transform.localRotation = Quaternion.identity;
					GPUInstancerManager.treeProxyList.Add(treePrototype.prefabObject, gameObject.transform);
					if (treePrototype.prefabObject.GetComponent<LODGroup>() != null)
					{
						LOD[] lods = treePrototype.prefabObject.GetComponent<LODGroup>().GetLODs();
						for (int i = 0; i < lods.Length; i++)
						{
							if (!lods[i].renderers[0].GetComponent<BillboardRenderer>())
							{
								Material[] proxyMaterials = new Material[]
								{
									new Material(Shader.Find(GClass1262.SHADER_GPUI_TREE_PROXY))
								};
								GPUInstancerManager.InstantiateTreeProxyObject(lods[i].renderers[0].gameObject, gameObject, proxyMaterials, mesh, i == 0);
							}
						}
						return;
					}
					Material[] proxyMaterials2 = new Material[]
					{
						new Material(Shader.Find(GClass1262.SHADER_GPUI_TREE_PROXY))
					};
					GPUInstancerManager.InstantiateTreeProxyObject(treePrototype.prefabObject, gameObject, proxyMaterials2, mesh, true);
					return;
				}
			}
			else
			{
				Shader.SetGlobalVector(GPUInstancerManager.int_0, GPUInstancerManager.GetWindVector());
			}
		}

		// Token: 0x0600615A RID: 24922 RVA: 0x00406528 File Offset: 0x00404728
		public static void InstantiateTreeProxyObject(GameObject treePrefab, GameObject proxyObjectParent, Material[] proxyMaterials, Mesh proxyMesh, bool setBounds)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(treePrefab, proxyObjectParent.transform);
			gameObject.name = treePrefab.name;
			if (setBounds)
			{
				proxyMesh.bounds = gameObject.GetComponent<MeshFilter>().sharedMesh.bounds;
			}
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			component.shadowCastingMode = ShadowCastingMode.Off;
			component.receiveShadows = false;
			component.lightProbeUsage = LightProbeUsage.Off;
			for (int i = 0; i < proxyMaterials.Length; i++)
			{
				proxyMaterials[i].CopyPropertiesFromMaterial(component.materials[i]);
				proxyMaterials[i].enableInstancing = true;
			}
			component.sharedMaterials = proxyMaterials;
			component.GetComponent<MeshFilter>().sharedMesh = proxyMesh;
			Component[] components = gameObject.GetComponents(typeof(Component));
			for (int j = 0; j < components.Length; j++)
			{
				if (!(components[j] is Transform) && !(components[j] is MeshFilter) && !(components[j] is MeshRenderer) && !(components[j] is Tree))
				{
					UnityEngine.Object.Destroy(components[j]);
				}
			}
		}

		// Token: 0x0600615B RID: 24923 RVA: 0x001B8F7E File Offset: 0x001B717E
		public static Vector4 GetWindVector()
		{
			if (GPUInstancerManager._windVector != Vector4.zero)
			{
				return GPUInstancerManager._windVector;
			}
			GPUInstancerManager.UpdateSceneWind();
			return GPUInstancerManager._windVector;
		}

		// Token: 0x0600615C RID: 24924 RVA: 0x00406618 File Offset: 0x00404818
		public static void UpdateSceneWind()
		{
			WindZone[] array = UnityEngine.Object.FindObjectsOfType<WindZone>();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].mode == WindZoneMode.Directional)
				{
					GPUInstancerManager._windVector = new Vector4(array[i].windTurbulence, array[i].windPulseMagnitude, array[i].windPulseFrequency, array[i].windMain);
					return;
				}
			}
		}

		// Token: 0x0600615D RID: 24925 RVA: 0x001B8FA1 File Offset: 0x001B71A1
		public void LogThreadException()
		{
			Debug.LogException(this.threadException);
		}

		// Token: 0x0600615E RID: 24926 RVA: 0x00406670 File Offset: 0x00404870
		public GClass1270 GetRuntimeData(GPUInstancerPrototype prototype, bool logError = false)
		{
			GClass1270 result = null;
			if (!this.runtimeDataDictionary.TryGetValue(prototype, out result) && logError)
			{
				Debug.LogError("Can not find runtime data for prototype: " + ((prototype != null) ? prototype.ToString() : null) + ". Please check if the prototype was added to the Manager and the initialize method was called.");
			}
			return result;
		}

		// Token: 0x0600615F RID: 24927 RVA: 0x004066B8 File Offset: 0x004048B8
		public GPUInstancerManager()
		{
		}

		// Token: 0x040055B7 RID: 21943
		public bool IsOptic;

		// Token: 0x040055B8 RID: 21944
		public List<GPUInstancerPrototype> prototypeList;

		// Token: 0x040055B9 RID: 21945
		public GPUInstancerCameraData cameraData = new GPUInstancerCameraData(null, false);

		// Token: 0x040055BA RID: 21946
		public bool useFloatingOriginHandler;

		// Token: 0x040055BB RID: 21947
		public Transform floatingOriginTransform;

		// Token: 0x040055BC RID: 21948
		public GPUInstancerFloatingOriginHandler floatingOriginHandler;

		// Token: 0x040055BD RID: 21949
		public GPUInstancerTerrainSettings terrainSettings;

		// Token: 0x040055BE RID: 21950
		public List<GClass1270> runtimeDataList;

		// Token: 0x040055BF RID: 21951
		public Bounds instancingBounds;

		// Token: 0x040055C0 RID: 21952
		public bool isFrustumCulling = true;

		// Token: 0x040055C1 RID: 21953
		public bool isOcclusionCulling = true;

		// Token: 0x040055C2 RID: 21954
		public float minCullingDistance;

		// Token: 0x040055C3 RID: 21955
		protected GClass1273<GClass1258> spData;

		// Token: 0x040055C4 RID: 21956
		public static List<GPUInstancerManager> activeManagerList;

		// Token: 0x040055C5 RID: 21957
		public static bool showRenderedAmount;

		// Token: 0x040055C6 RID: 21958
		protected static ComputeShader _cameraComputeShader;

		// Token: 0x040055C7 RID: 21959
		protected static int[] _cameraComputeKernelIDs;

		// Token: 0x040055C8 RID: 21960
		protected static ComputeShader _visibilityComputeShader;

		// Token: 0x040055C9 RID: 21961
		protected static int[] _instanceVisibilityComputeKernelIDs;

		// Token: 0x040055CA RID: 21962
		protected static ComputeShader _bufferToTextureComputeShader;

		// Token: 0x040055CB RID: 21963
		protected static int _bufferToTextureComputeKernelID;

		// Token: 0x040055CC RID: 21964
		public int maxThreads = 3;

		// Token: 0x040055CD RID: 21965
		public readonly List<Thread> activeThreads = new List<Thread>();

		// Token: 0x040055CE RID: 21966
		public readonly Queue<GPUInstancerManager.GClass1261> threadStartQueue = new Queue<GPUInstancerManager.GClass1261>();

		// Token: 0x040055CF RID: 21967
		public readonly Queue<Action> threadQueue = new Queue<Action>();

		// Token: 0x040055D0 RID: 21968
		public static int lastTreePositionUpdate;

		// Token: 0x040055D1 RID: 21969
		public static GameObject treeProxyParent;

		// Token: 0x040055D2 RID: 21970
		public static Dictionary<GameObject, Transform> treeProxyList;

		// Token: 0x040055D3 RID: 21971
		public static int lastDrawCallFrame;

		// Token: 0x040055D4 RID: 21972
		public static float lastDrawCallTime;

		// Token: 0x040055D5 RID: 21973
		public static float timeSinceLastDrawCall;

		// Token: 0x040055D6 RID: 21974
		protected static Vector4 _windVector = Vector4.zero;

		// Token: 0x040055D7 RID: 21975
		protected bool isInitial = true;

		// Token: 0x040055D8 RID: 21976
		public bool isInitialized;

		// Token: 0x040055D9 RID: 21977
		public Dictionary<GPUInstancerPrototype, GClass1270> runtimeDataDictionary;

		// Token: 0x040055DA RID: 21978
		public LayerMask layerMask = -1;

		// Token: 0x040055DB RID: 21979
		protected static CommandBuffer motionVectorsCb;

		// Token: 0x040055DC RID: 21980
		protected static CommandBuffer motionVectorsAfterCb;

		// Token: 0x040055DD RID: 21981
		protected static RenderTexture motionVectorsRt;

		// Token: 0x040055DE RID: 21982
		protected static RenderTexture motionVectorsRtDepth;

		// Token: 0x040055DF RID: 21983
		protected static CommandBuffer motionVectorsCbOptic;

		// Token: 0x040055E0 RID: 21984
		protected static CommandBuffer motionVectorsAfterCbOptic;

		// Token: 0x040055E1 RID: 21985
		protected static RenderTexture motionVectorsRtOptic;

		// Token: 0x040055E2 RID: 21986
		protected static RenderTexture motionVectorsRtDepthOptic;

		// Token: 0x040055E3 RID: 21987
		protected static RenderTargetIdentifier[] mrt;

		// Token: 0x040055E4 RID: 21988
		protected static RenderTargetIdentifier[] mrtOptic;

		// Token: 0x040055E5 RID: 21989
		protected static bool isMotionVectorDataClear;

		// Token: 0x040055E6 RID: 21990
		protected static bool isMotionVectorDataClearOptic;

		// Token: 0x040055E7 RID: 21991
		protected static bool isMotionVectorsInit;

		// Token: 0x040055E8 RID: 21992
		protected readonly CompositeDisposableClass CompositeDisposable = new CompositeDisposableClass();

		// Token: 0x040055E9 RID: 21993
		public Exception threadException;

		// Token: 0x040055EA RID: 21994
		private static readonly int int_0 = Shader.PropertyToID("_Wind");

		// Token: 0x040055EB RID: 21995
		private static readonly int int_1 = Shader.PropertyToID("_BlendGrassMv");

		// Token: 0x0200272C RID: 10028
		public class GClass1261
		{
			// Token: 0x0400E37F RID: 58239
			public Thread thread;

			// Token: 0x0400E380 RID: 58240
			public object parameter;
		}

		// Token: 0x0200272D RID: 10029
		[CompilerGenerated]
		[Serializable]
		public class Class875
		{
			// Token: 0x06011BAD RID: 72621 RVA: 0x002387E1 File Offset: 0x002369E1
			public bool method_0(GPUInstancerPrototype p)
			{
				return p == null;
			}

			// Token: 0x0400E381 RID: 58241
			public static readonly GPUInstancerManager.Class875 class875_0 = new GPUInstancerManager.Class875();

			// Token: 0x0400E382 RID: 58242
			public static Predicate<GPUInstancerPrototype> predicate_0;
		}
	}
}
