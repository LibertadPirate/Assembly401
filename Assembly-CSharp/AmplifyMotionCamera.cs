using System;
using System.Collections.Generic;
using AmplifyMotion;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000061 RID: 97
[AddComponentMenu("")]
[RequireComponent(typeof(Camera))]
public class AmplifyMotionCamera : MonoBehaviour
{
	// Token: 0x17000110 RID: 272
	// (get) Token: 0x060002B8 RID: 696 RVA: 0x00176F34 File Offset: 0x00175134
	public bool Initialized
	{
		get
		{
			return this.m_initialized;
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x060002B9 RID: 697 RVA: 0x00176F3C File Offset: 0x0017513C
	public bool AutoStep
	{
		get
		{
			return this.m_autoStep;
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x060002BA RID: 698 RVA: 0x00176F44 File Offset: 0x00175144
	public bool Overlay
	{
		get
		{
			return this.m_overlay;
		}
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x060002BB RID: 699 RVA: 0x00176F4C File Offset: 0x0017514C
	public Camera Camera
	{
		get
		{
			return this.m_camera;
		}
	}

	// Token: 0x060002BC RID: 700 RVA: 0x00176F54 File Offset: 0x00175154
	public void RegisterObject(AmplifyMotionObjectBase obj)
	{
		this.m_affectedObjectsTable.Add(obj);
		this.m_affectedObjectsChanged = true;
	}

	// Token: 0x060002BD RID: 701 RVA: 0x00176F6A File Offset: 0x0017516A
	public void UnregisterObject(AmplifyMotionObjectBase obj)
	{
		this.m_affectedObjectsTable.Remove(obj);
		this.m_affectedObjectsChanged = true;
	}

	// Token: 0x060002BE RID: 702 RVA: 0x00272CF8 File Offset: 0x00270EF8
	public void method_0()
	{
		if (this.m_affectedObjects == null || this.m_affectedObjectsTable.Count != this.m_affectedObjects.Length)
		{
			this.m_affectedObjects = new AmplifyMotionObjectBase[this.m_affectedObjectsTable.Count];
		}
		this.m_affectedObjectsTable.CopyTo(this.m_affectedObjects);
		this.m_affectedObjectsChanged = false;
	}

	// Token: 0x060002BF RID: 703 RVA: 0x00176F80 File Offset: 0x00175180
	public void LinkTo(AmplifyMotionEffectBase instance, bool overlay)
	{
		this.Instance = instance;
		this.m_camera = base.GetComponent<Camera>();
		this.m_camera.depthTextureMode |= DepthTextureMode.Depth;
		this.method_1();
		this.m_overlay = overlay;
		this.m_linked = true;
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00176FBC File Offset: 0x001751BC
	public void Initialize()
	{
		this.m_step = false;
		this.method_3();
		this.m_initialized = true;
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x00176FD2 File Offset: 0x001751D2
	public void method_1()
	{
		this.method_2();
		this.m_renderCB = new CommandBuffer();
		this.m_renderCB.name = "AmplifyMotion.Render";
		this.m_camera.AddCommandBuffer(CameraEvent.BeforeImageEffects, this.m_renderCB);
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x00177008 File Offset: 0x00175208
	public void method_2()
	{
		if (this.m_renderCB != null)
		{
			this.m_camera.RemoveCommandBuffer(CameraEvent.BeforeImageEffects, this.m_renderCB);
			this.m_renderCB.Release();
			this.m_renderCB = null;
		}
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00177037 File Offset: 0x00175237
	public void Awake()
	{
		this.Transform = base.transform;
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x00177045 File Offset: 0x00175245
	public void OnEnable()
	{
		AmplifyMotionEffectBase.smethod_0(this);
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x0017704D File Offset: 0x0017524D
	public void OnDisable()
	{
		this.m_initialized = false;
		this.method_2();
		AmplifyMotionEffectBase.smethod_1(this);
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x00177062 File Offset: 0x00175262
	public void OnDestroy()
	{
		if (this.Instance != null)
		{
			this.Instance.method_15(this.m_camera);
		}
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00177083 File Offset: 0x00175283
	public void StopAutoStep()
	{
		if (this.m_autoStep)
		{
			this.m_autoStep = false;
			this.m_step = true;
		}
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0017709B File Offset: 0x0017529B
	public void StartAutoStep()
	{
		this.m_autoStep = true;
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x001770A4 File Offset: 0x001752A4
	public void Step()
	{
		this.m_step = true;
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00272D50 File Offset: 0x00270F50
	public void Update()
	{
		if (this.m_linked && this.Instance.isActiveAndEnabled)
		{
			if (!this.m_initialized)
			{
				this.Initialize();
			}
			if ((this.m_camera.depthTextureMode & DepthTextureMode.Depth) == DepthTextureMode.None)
			{
				this.m_camera.depthTextureMode |= DepthTextureMode.Depth;
			}
			return;
		}
	}

	// Token: 0x060002CB RID: 715 RVA: 0x00272DA4 File Offset: 0x00270FA4
	public void method_3()
	{
		if (!this.m_starting)
		{
			this.PrevViewProjMatrix = this.ViewProjMatrix;
			this.PrevViewProjMatrixRT = this.ViewProjMatrixRT;
		}
		Matrix4x4 worldToCameraMatrix = this.m_camera.worldToCameraMatrix;
		Matrix4x4 gpuprojectionMatrix = GL.GetGPUProjectionMatrix(this.m_camera.projectionMatrix, false);
		this.ViewProjMatrix = gpuprojectionMatrix * worldToCameraMatrix;
		this.InvViewProjMatrix = Matrix4x4.Inverse(this.ViewProjMatrix);
		Matrix4x4 gpuprojectionMatrix2 = GL.GetGPUProjectionMatrix(this.m_camera.projectionMatrix, true);
		this.ViewProjMatrixRT = gpuprojectionMatrix2 * worldToCameraMatrix;
		if (this.m_starting)
		{
			this.PrevViewProjMatrix = this.ViewProjMatrix;
			this.PrevViewProjMatrixRT = this.ViewProjMatrixRT;
		}
	}

	// Token: 0x060002CC RID: 716 RVA: 0x00272E4C File Offset: 0x0027104C
	public void FixedUpdateTransform(AmplifyMotionEffectBase inst, CommandBuffer updateCB)
	{
		if (!this.m_initialized)
		{
			this.Initialize();
		}
		if (this.m_affectedObjectsChanged)
		{
			this.method_0();
		}
		for (int i = 0; i < this.m_affectedObjects.Length; i++)
		{
			if (this.m_affectedObjects[i].Boolean_0)
			{
				this.m_affectedObjects[i].method_5(inst, this.m_camera, updateCB, this.m_starting);
			}
		}
	}

	// Token: 0x060002CD RID: 717 RVA: 0x00272EB4 File Offset: 0x002710B4
	public void UpdateTransform(AmplifyMotionEffectBase inst, CommandBuffer updateCB)
	{
		if (!this.m_initialized)
		{
			this.Initialize();
		}
		if (Time.frameCount > this.m_prevFrameCount && (this.m_autoStep || this.m_step))
		{
			this.method_3();
			if (this.m_affectedObjectsChanged)
			{
				this.method_0();
			}
			for (int i = 0; i < this.m_affectedObjects.Length; i++)
			{
				if (!this.m_affectedObjects[i].Boolean_0)
				{
					this.m_affectedObjects[i].method_5(inst, this.m_camera, updateCB, this.m_starting);
				}
			}
			this.m_starting = false;
			this.m_step = false;
			this.m_prevFrameCount = Time.frameCount;
		}
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00272F58 File Offset: 0x00271158
	public void RenderReprojectionVectors(RenderTexture destination, float scale)
	{
		this.m_renderCB.SetGlobalMatrix("_AM_MATRIX_CURR_REPROJ", this.PrevViewProjMatrix * this.InvViewProjMatrix);
		this.m_renderCB.SetGlobalFloat("_AM_MOTION_SCALE", scale);
		RenderTexture tex = null;
		this.m_renderCB.Blit(new RenderTargetIdentifier(tex), destination, this.Instance.Material_0);
	}

	// Token: 0x060002CF RID: 719 RVA: 0x00272FBC File Offset: 0x002711BC
	public void PreRenderVectors(RenderTexture motionRT, bool clearColor, float rcpDepthThreshold)
	{
		this.m_renderCB.Clear();
		this.m_renderCB.SetGlobalFloat("_AM_MIN_VELOCITY", this.Instance.MinVelocity);
		this.m_renderCB.SetGlobalFloat("_AM_MAX_VELOCITY", this.Instance.MaxVelocity);
		this.m_renderCB.SetGlobalFloat("_AM_RCP_TOTAL_VELOCITY", 1f / (this.Instance.MaxVelocity - this.Instance.MinVelocity));
		this.m_renderCB.SetGlobalVector("_AM_DEPTH_THRESHOLD", new Vector2(this.Instance.DepthThreshold, rcpDepthThreshold));
		this.m_renderCB.SetRenderTarget(motionRT);
		this.m_renderCB.ClearRenderTarget(true, clearColor, Color.black);
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x00273080 File Offset: 0x00271280
	public void RenderVectors(float scale, float fixedScale, Quality quality)
	{
		if (!this.m_initialized)
		{
			this.Initialize();
		}
		float nearClipPlane = this.m_camera.nearClipPlane;
		float farClipPlane = this.m_camera.farClipPlane;
		Vector4 vector;
		if (AmplifyMotionEffectBase.IsD3D)
		{
			vector.x = 1f - farClipPlane / nearClipPlane;
			vector.y = farClipPlane / nearClipPlane;
		}
		else
		{
			vector.x = (1f - farClipPlane / nearClipPlane) / 2f;
			vector.y = (1f + farClipPlane / nearClipPlane) / 2f;
		}
		vector.z = vector.x / farClipPlane;
		vector.w = vector.y / farClipPlane;
		this.m_renderCB.SetGlobalVector("_AM_ZBUFFER_PARAMS", vector);
		if (this.m_affectedObjectsChanged)
		{
			this.method_0();
		}
		for (int i = 0; i < this.m_affectedObjects.Length; i++)
		{
			if ((this.m_camera.cullingMask & 1 << this.m_affectedObjects[i].gameObject.layer) != 0)
			{
				this.m_affectedObjects[i].method_6(this.m_camera, this.m_renderCB, this.m_affectedObjects[i].Boolean_0 ? fixedScale : scale, quality);
			}
		}
	}

	// Token: 0x04000142 RID: 322
	internal AmplifyMotionEffectBase Instance;

	// Token: 0x04000143 RID: 323
	internal Matrix4x4 PrevViewProjMatrix;

	// Token: 0x04000144 RID: 324
	internal Matrix4x4 ViewProjMatrix;

	// Token: 0x04000145 RID: 325
	internal Matrix4x4 InvViewProjMatrix;

	// Token: 0x04000146 RID: 326
	internal Matrix4x4 PrevViewProjMatrixRT;

	// Token: 0x04000147 RID: 327
	internal Matrix4x4 ViewProjMatrixRT;

	// Token: 0x04000148 RID: 328
	internal Transform Transform;

	// Token: 0x04000149 RID: 329
	private bool m_linked;

	// Token: 0x0400014A RID: 330
	private bool m_initialized;

	// Token: 0x0400014B RID: 331
	private bool m_starting = true;

	// Token: 0x0400014C RID: 332
	private bool m_autoStep = true;

	// Token: 0x0400014D RID: 333
	private bool m_step;

	// Token: 0x0400014E RID: 334
	private bool m_overlay;

	// Token: 0x0400014F RID: 335
	private Camera m_camera;

	// Token: 0x04000150 RID: 336
	private int m_prevFrameCount;

	// Token: 0x04000151 RID: 337
	private HashSet<AmplifyMotionObjectBase> m_affectedObjectsTable = new HashSet<AmplifyMotionObjectBase>();

	// Token: 0x04000152 RID: 338
	private AmplifyMotionObjectBase[] m_affectedObjects;

	// Token: 0x04000153 RID: 339
	private bool m_affectedObjectsChanged = true;

	// Token: 0x04000154 RID: 340
	private const CameraEvent m_renderCBEvent = CameraEvent.BeforeImageEffects;

	// Token: 0x04000155 RID: 341
	private CommandBuffer m_renderCB;
}
