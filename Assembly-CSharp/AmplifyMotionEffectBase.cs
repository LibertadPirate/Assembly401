using System;
using System.Collections.Generic;
using System.Linq;
using AmplifyMotion;
using EFT.BlitDebug;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

// Token: 0x02000060 RID: 96
[RequireComponent(typeof(Camera))]
[AddComponentMenu("")]
public class AmplifyMotionEffectBase : MonoBehaviour
{
	// Token: 0x17000100 RID: 256
	// (get) Token: 0x0600026F RID: 623 RVA: 0x00176C50 File Offset: 0x00174E50
	// (set) Token: 0x06000270 RID: 624 RVA: 0x00176C58 File Offset: 0x00174E58
	[Obsolete("workerThreads is deprecated, please use WorkerThreads instead.")]
	public int workerThreads
	{
		get
		{
			return this.WorkerThreads;
		}
		set
		{
			this.WorkerThreads = value;
		}
	}

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x06000271 RID: 625 RVA: 0x00176C61 File Offset: 0x00174E61
	public Material Material_0
	{
		get
		{
			return this.material_4;
		}
	}

	// Token: 0x17000102 RID: 258
	// (get) Token: 0x06000272 RID: 626 RVA: 0x00176C69 File Offset: 0x00174E69
	public Material Material_1
	{
		get
		{
			return this.material_1;
		}
	}

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x06000273 RID: 627 RVA: 0x00176C71 File Offset: 0x00174E71
	public Material Material_2
	{
		get
		{
			return this.material_2;
		}
	}

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x06000274 RID: 628 RVA: 0x00176C79 File Offset: 0x00174E79
	public Material Material_3
	{
		get
		{
			return this.material_3;
		}
	}

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x06000275 RID: 629 RVA: 0x00176C81 File Offset: 0x00174E81
	public RenderTexture RenderTexture_0
	{
		get
		{
			return this.renderTexture_0;
		}
	}

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x06000276 RID: 630 RVA: 0x00176C89 File Offset: 0x00174E89
	public Dictionary<Camera, AmplifyMotionCamera> LinkedCameras
	{
		get
		{
			return this.dictionary_0;
		}
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x06000277 RID: 631 RVA: 0x00176C91 File Offset: 0x00174E91
	public float Single_0
	{
		get
		{
			return this.float_2;
		}
	}

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x06000278 RID: 632 RVA: 0x00176C99 File Offset: 0x00174E99
	public float Single_1
	{
		get
		{
			return this.float_3;
		}
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x06000279 RID: 633 RVA: 0x00176CA1 File Offset: 0x00174EA1
	public AmplifyMotionCamera BaseCamera
	{
		get
		{
			return this.amplifyMotionCamera_1;
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x0600027A RID: 634 RVA: 0x00176CA9 File Offset: 0x00174EA9
	public Class3642 Class3642_0
	{
		get
		{
			return this.class3642_0;
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x0600027B RID: 635 RVA: 0x00176CB1 File Offset: 0x00174EB1
	public static bool IsD3D
	{
		get
		{
			return AmplifyMotionEffectBase.bool_2;
		}
	}

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x0600027C RID: 636 RVA: 0x00176CB8 File Offset: 0x00174EB8
	public bool CanUseGPU
	{
		get
		{
			return this.bool_3;
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x0600027D RID: 637 RVA: 0x00176CC0 File Offset: 0x00174EC0
	public static bool IgnoreMotionScaleWarning
	{
		get
		{
			return AmplifyMotionEffectBase.bool_4;
		}
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x0600027E RID: 638 RVA: 0x00176CC7 File Offset: 0x00174EC7
	public static AmplifyMotionEffectBase FirstInstance
	{
		get
		{
			return AmplifyMotionEffectBase.amplifyMotionEffectBase_0;
		}
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x0600027F RID: 639 RVA: 0x00176CCE File Offset: 0x00174ECE
	public static AmplifyMotionEffectBase Instance
	{
		get
		{
			return AmplifyMotionEffectBase.amplifyMotionEffectBase_0;
		}
	}

	// Token: 0x06000280 RID: 640 RVA: 0x00271498 File Offset: 0x0026F698
	public void Awake()
	{
		if (AmplifyMotionEffectBase.amplifyMotionEffectBase_0 == null)
		{
			AmplifyMotionEffectBase.amplifyMotionEffectBase_0 = this;
		}
		AmplifyMotionEffectBase.bool_2 = SystemInfo.graphicsDeviceVersion.StartsWith("Direct3D");
		this.int_2 = 1;
		this.int_1 = 0;
		this.int_0 = 0;
		if (this.ForceCPUOnly)
		{
			this.bool_3 = false;
			return;
		}
		bool flag = SystemInfo.graphicsShaderLevel >= 30;
		bool flag2 = SystemInfo.SupportsTextureFormat(TextureFormat.RHalf);
		bool flag3 = SystemInfo.SupportsTextureFormat(TextureFormat.RGHalf);
		bool flag4 = SystemInfo.SupportsTextureFormat(TextureFormat.RGBAHalf);
		bool flag5 = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat);
		this.bool_3 = (flag && flag2 && flag3 && flag4 && flag5);
	}

	// Token: 0x06000281 RID: 641 RVA: 0x00176CD5 File Offset: 0x00174ED5
	public void method_0()
	{
		this.int_2 = 1;
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00176CDE File Offset: 0x00174EDE
	public int method_1(GameObject obj)
	{
		if (obj.isStatic)
		{
			return 0;
		}
		this.int_2++;
		if (this.int_2 > 254)
		{
			this.int_2 = 1;
		}
		return this.int_2;
	}

	// Token: 0x06000283 RID: 643 RVA: 0x00176D12 File Offset: 0x00174F12
	public void method_2(ref Material mat)
	{
		if (mat != null)
		{
			UnityEngine.Object.DestroyImmediate(mat);
			mat = null;
		}
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00271534 File Offset: 0x0026F734
	public bool method_3(Material material, string name)
	{
		bool result = true;
		if (!(material == null) && !(material.shader == null))
		{
			if (!material.shader.isSupported)
			{
				Debug.LogWarning("[AmplifyMotion] " + name + " shader not supported on this platform");
				result = false;
			}
		}
		else
		{
			Debug.LogWarning("[AmplifyMotion] Error creating " + name + " material");
			result = false;
		}
		return result;
	}

	// Token: 0x06000285 RID: 645 RVA: 0x00271598 File Offset: 0x0026F798
	public void method_4()
	{
		this.method_2(ref this.material_0);
		this.method_2(ref this.material_1);
		this.method_2(ref this.material_2);
		this.method_2(ref this.material_3);
		this.method_2(ref this.material_4);
		this.method_2(ref this.material_5);
		this.method_2(ref this.material_6);
		this.method_2(ref this.material_7);
		this.method_2(ref this.material_8);
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00271614 File Offset: 0x0026F814
	public bool method_5()
	{
		this.method_4();
		string name = "Hidden/Amplify Motion/MotionBlurSM" + ((SystemInfo.graphicsShaderLevel >= 30) ? 3 : 2).ToString();
		string name2 = "Hidden/Amplify Motion/SolidVectors";
		string name3 = "Hidden/Amplify Motion/SkinnedVectors";
		string name4 = "Hidden/Amplify Motion/ClothVectors";
		string name5 = "Hidden/Amplify Motion/ReprojectionVectors";
		string name6 = "Hidden/Amplify Motion/Combine";
		string name7 = "Hidden/Amplify Motion/Dilation";
		string name8 = "Hidden/Amplify Motion/Depth";
		string name9 = "Hidden/Amplify Motion/Debug";
		try
		{
			this.material_0 = new Material(GClass872.Find(name))
			{
				hideFlags = HideFlags.DontSave
			};
			this.material_1 = new Material(GClass872.Find(name2))
			{
				hideFlags = HideFlags.DontSave
			};
			this.material_2 = new Material(GClass872.Find(name3))
			{
				hideFlags = HideFlags.DontSave
			};
			this.material_3 = new Material(GClass872.Find(name4))
			{
				hideFlags = HideFlags.DontSave
			};
			this.material_4 = new Material(GClass872.Find(name5))
			{
				hideFlags = HideFlags.DontSave
			};
			this.material_5 = new Material(GClass872.Find(name6))
			{
				hideFlags = HideFlags.DontSave
			};
			this.material_6 = new Material(GClass872.Find(name7))
			{
				hideFlags = HideFlags.DontSave
			};
			this.material_7 = new Material(GClass872.Find(name8))
			{
				hideFlags = HideFlags.DontSave
			};
			this.material_8 = new Material(GClass872.Find(name9))
			{
				hideFlags = HideFlags.DontSave
			};
		}
		catch (Exception)
		{
		}
		return this.method_3(this.material_0, name) && this.method_3(this.material_1, name2) && this.method_3(this.material_2, name3) && this.method_3(this.material_3, name4) && this.method_3(this.material_4, name5) && this.method_3(this.material_5, name6) && this.method_3(this.material_6, name7) && this.method_3(this.material_7, name8) && this.method_3(this.material_8, name9);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00176D28 File Offset: 0x00174F28
	public RenderTexture method_6(string name, int depth, RenderTextureFormat fmt, RenderTextureReadWrite rw, FilterMode fm)
	{
		RenderTexture renderTexture = new RenderTexture(this.int_0, this.int_1, depth, fmt, rw);
		renderTexture.hideFlags = HideFlags.DontSave;
		renderTexture.name = name;
		renderTexture.wrapMode = TextureWrapMode.Clamp;
		renderTexture.filterMode = fm;
		renderTexture.Create();
		return renderTexture;
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00176D64 File Offset: 0x00174F64
	public void method_7(ref RenderTexture rt)
	{
		if (rt != null)
		{
			RenderTexture.active = null;
			rt.Release();
			UnityEngine.Object.DestroyImmediate(rt);
			rt = null;
		}
	}

	// Token: 0x06000289 RID: 649 RVA: 0x00176D87 File Offset: 0x00174F87
	public void method_8(ref Texture tex)
	{
		if (tex != null)
		{
			UnityEngine.Object.DestroyImmediate(tex);
			tex = null;
		}
	}

	// Token: 0x0600028A RID: 650 RVA: 0x00176D9D File Offset: 0x00174F9D
	public void method_9()
	{
		RenderTexture.active = null;
		this.method_7(ref this.renderTexture_0);
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0027181C File Offset: 0x0026FA1C
	public void method_10(bool qualityChanged)
	{
		int num = Mathf.Max(Mathf.FloorToInt((float)this.camera_0.pixelWidth + 0.5f), 1);
		int num2 = Mathf.Max(Mathf.FloorToInt((float)this.camera_0.pixelHeight + 0.5f), 1);
		if (this.QualityLevel == Quality.Mobile)
		{
			num /= 2;
			num2 /= 2;
		}
		if (this.int_0 != num || this.int_1 != num2)
		{
			this.int_0 = num;
			this.int_1 = num2;
			this.method_9();
		}
		if (this.renderTexture_0 == null)
		{
			this.renderTexture_0 = this.method_6("AM-MotionVectors", 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear, FilterMode.Point);
		}
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00176DB1 File Offset: 0x00174FB1
	public bool CheckSupport()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			Debug.LogError("[AmplifyMotion] Initialization failed. This plugin requires support for Image Effects and Render Textures.");
			return false;
		}
		return true;
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00176DC7 File Offset: 0x00174FC7
	public void method_11()
	{
		if (this.WorkerThreads <= 0)
		{
			this.WorkerThreads = Mathf.Max(Environment.ProcessorCount / 2, 1);
		}
		this.class3642_0 = new Class3642();
		this.class3642_0.method_0(this.WorkerThreads, this.SystemThreadPool);
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00176E07 File Offset: 0x00175007
	public void method_12()
	{
		if (this.class3642_0 != null)
		{
			this.class3642_0.method_1();
			this.class3642_0 = null;
		}
	}

	// Token: 0x0600028F RID: 655 RVA: 0x002718C0 File Offset: 0x0026FAC0
	public void method_13()
	{
		this.method_14();
		this.commandBuffer_0 = new CommandBuffer();
		this.commandBuffer_0.name = "AmplifyMotion.Update";
		this.camera_0.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_0);
		this.commandBuffer_1 = new CommandBuffer();
		this.commandBuffer_1.name = "AmplifyMotion.FixedUpdate";
		this.camera_0.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_1);
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00271930 File Offset: 0x0026FB30
	public void method_14()
	{
		if (this.commandBuffer_0 != null)
		{
			this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_0);
			this.commandBuffer_0.Release();
			this.commandBuffer_0 = null;
		}
		if (this.commandBuffer_1 != null)
		{
			this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_1);
			this.commandBuffer_1.Release();
			this.commandBuffer_1 = null;
		}
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00271998 File Offset: 0x0026FB98
	public void OnEnable()
	{
		this.camera_0 = base.GetComponent<Camera>();
		if (!this.CheckSupport())
		{
			base.enabled = false;
			return;
		}
		this.method_11();
		this.bool_0 = true;
		if (!this.method_5())
		{
			Debug.LogError("[AmplifyMotion] Failed loading or compiling necessary shaders. Please try reinstalling Amplify Motion or contact support@amplify.pt");
			base.enabled = false;
			return;
		}
		if (this.AutoRegisterObjs)
		{
			this.UpdateActiveObjects();
		}
		this.method_17();
		this.method_13();
		this.method_10(true);
		this.dictionary_0.TryGetValue(this.camera_0, out this.amplifyMotionCamera_1);
		if (this.amplifyMotionCamera_1 == null)
		{
			Debug.LogError("[AmplifyMotion] Failed setting up Base Camera. Please contact support@amplify.pt");
			base.enabled = false;
			return;
		}
		if (this.amplifyMotionPostProcess_0 != null)
		{
			this.amplifyMotionPostProcess_0.enabled = true;
		}
		this.quality_0 = this.QualityLevel;
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00176E23 File Offset: 0x00175023
	public void OnDisable()
	{
		if (this.amplifyMotionPostProcess_0 != null)
		{
			this.amplifyMotionPostProcess_0.enabled = false;
		}
		this.method_14();
		this.method_12();
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00176E4B File Offset: 0x0017504B
	public void Start()
	{
		this.method_18();
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00176E53 File Offset: 0x00175053
	public void method_15(Camera reference)
	{
		this.dictionary_0.Remove(reference);
	}

	// Token: 0x06000295 RID: 661 RVA: 0x00271A68 File Offset: 0x0026FC68
	public void OnDestroy()
	{
		foreach (AmplifyMotionCamera amplifyMotionCamera in this.dictionary_0.Values.ToArray<AmplifyMotionCamera>())
		{
			if (amplifyMotionCamera != null && amplifyMotionCamera.gameObject != base.gameObject)
			{
				Camera component = amplifyMotionCamera.GetComponent<Camera>();
				if (component != null)
				{
					component.targetTexture = null;
				}
				UnityEngine.Object.DestroyImmediate(amplifyMotionCamera);
			}
		}
		this.method_9();
		this.method_4();
	}

	// Token: 0x06000296 RID: 662 RVA: 0x00271AE0 File Offset: 0x0026FCE0
	public GameObject method_16(GameObject obj, string auxCameraName)
	{
		GameObject gameObject = null;
		if (obj.name == auxCameraName)
		{
			gameObject = obj;
		}
		else
		{
			foreach (object obj2 in obj.transform)
			{
				Transform transform = (Transform)obj2;
				gameObject = this.method_16(transform.gameObject, auxCameraName);
				if (gameObject != null)
				{
					break;
				}
			}
		}
		return gameObject;
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00271B64 File Offset: 0x0026FD64
	public void method_17()
	{
		List<Camera> list = new List<Camera>(this.OverlayCameras.Length);
		for (int i = 0; i < this.OverlayCameras.Length; i++)
		{
			if (this.OverlayCameras[i] != null)
			{
				list.Add(this.OverlayCameras[i]);
			}
		}
		Camera[] array = new Camera[list.Count + 1];
		array[0] = this.camera_0;
		for (int j = 0; j < list.Count; j++)
		{
			array[j + 1] = list[j];
		}
		this.dictionary_0.Clear();
		for (int k = 0; k < array.Length; k++)
		{
			Camera camera = array[k];
			if (!this.dictionary_0.ContainsKey(camera))
			{
				AmplifyMotionCamera amplifyMotionCamera = camera.gameObject.GetComponent<AmplifyMotionCamera>();
				if (amplifyMotionCamera != null)
				{
					amplifyMotionCamera.enabled = false;
					amplifyMotionCamera.enabled = true;
				}
				else
				{
					amplifyMotionCamera = camera.gameObject.AddComponent<AmplifyMotionCamera>();
				}
				amplifyMotionCamera.LinkTo(this, k > 0);
				this.dictionary_0.Add(camera, amplifyMotionCamera);
				this.bool_1 = true;
			}
		}
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00176E62 File Offset: 0x00175062
	public void UpdateActiveCameras()
	{
		this.method_17();
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00271C74 File Offset: 0x0026FE74
	public static void smethod_0(AmplifyMotionCamera cam)
	{
		if (!AmplifyMotionEffectBase.m_activeCameras.ContainsValue(cam))
		{
			AmplifyMotionEffectBase.m_activeCameras.Add(cam.GetComponent<Camera>(), cam);
		}
		foreach (AmplifyMotionObjectBase amplifyMotionObjectBase in AmplifyMotionEffectBase.m_activeObjects.Values)
		{
			amplifyMotionObjectBase.method_0(cam);
		}
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00271CE8 File Offset: 0x0026FEE8
	public static void smethod_1(AmplifyMotionCamera cam)
	{
		foreach (AmplifyMotionObjectBase amplifyMotionObjectBase in AmplifyMotionEffectBase.m_activeObjects.Values)
		{
			amplifyMotionObjectBase.method_1(cam);
		}
		AmplifyMotionEffectBase.m_activeCameras.Remove(cam.GetComponent<Camera>());
	}

	// Token: 0x0600029B RID: 667 RVA: 0x00271D50 File Offset: 0x0026FF50
	public void UpdateActiveObjects()
	{
		GameObject[] array = GClass870.FindUnityObjectsOfType(typeof(GameObject)) as GameObject[];
		for (int i = 0; i < array.Length; i++)
		{
			if (!AmplifyMotionEffectBase.m_activeObjects.ContainsKey(array[i]))
			{
				AmplifyMotionEffectBase.smethod_6(array[i], true);
			}
		}
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00271D98 File Offset: 0x0026FF98
	public static void smethod_2(AmplifyMotionObjectBase obj)
	{
		AmplifyMotionEffectBase.m_activeObjects.Add(obj.gameObject, obj);
		foreach (AmplifyMotionCamera camera in AmplifyMotionEffectBase.m_activeCameras.Values)
		{
			obj.method_0(camera);
		}
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00271E04 File Offset: 0x00270004
	public static void smethod_3(AmplifyMotionObjectBase obj)
	{
		foreach (AmplifyMotionCamera camera in AmplifyMotionEffectBase.m_activeCameras.Values)
		{
			obj.method_1(camera);
		}
		AmplifyMotionEffectBase.m_activeObjects.Remove(obj.gameObject);
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00271E70 File Offset: 0x00270070
	public static bool smethod_4(Material[] materials)
	{
		foreach (Material material in materials)
		{
			if (material != null)
			{
				string tag = material.GetTag("RenderType", false);
				if (tag == "Opaque" || tag == "TransparentCutout")
				{
					return !material.IsKeywordEnabled("_ALPHABLEND_ON") && !material.IsKeywordEnabled("_ALPHAPREMULTIPLY_ON");
				}
			}
		}
		return false;
	}

	// Token: 0x0600029F RID: 671 RVA: 0x00271EE0 File Offset: 0x002700E0
	public static bool smethod_5(GameObject gameObj, bool autoReg)
	{
		if (gameObj.isStatic)
		{
			return false;
		}
		Renderer component = gameObj.GetComponent<Renderer>();
		if (component == null || component.sharedMaterials == null || component.isPartOfStaticBatch)
		{
			return false;
		}
		if (!component.enabled)
		{
			return false;
		}
		if (component.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
		{
			return false;
		}
		if (component.GetType() == typeof(SpriteRenderer))
		{
			return false;
		}
		if (!AmplifyMotionEffectBase.smethod_4(component.sharedMaterials))
		{
			return false;
		}
		Type type = component.GetType();
		if (type == typeof(MeshRenderer) || type == typeof(SkinnedMeshRenderer))
		{
			return true;
		}
		if (type == typeof(ParticleSystemRenderer) && !autoReg)
		{
			ParticleSystemRenderMode renderMode = (component as ParticleSystemRenderer).renderMode;
			return renderMode == ParticleSystemRenderMode.Mesh || renderMode == ParticleSystemRenderMode.Billboard;
		}
		return false;
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x00176E6A File Offset: 0x0017506A
	public static void smethod_6(GameObject gameObj, bool autoReg)
	{
		if (AmplifyMotionEffectBase.smethod_5(gameObj, autoReg) && gameObj.GetComponent<AmplifyMotionObjectBase>() == null)
		{
			AmplifyMotionObjectBase.bool_0 = false;
			gameObj.AddComponent<AmplifyMotionObjectBase>();
			AmplifyMotionObjectBase.bool_0 = true;
		}
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x00271FBC File Offset: 0x002701BC
	public static void smethod_7(GameObject gameObj)
	{
		AmplifyMotionObjectBase component = gameObj.GetComponent<AmplifyMotionObjectBase>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00176E96 File Offset: 0x00175096
	public void Register(GameObject gameObj)
	{
		if (!AmplifyMotionEffectBase.m_activeObjects.ContainsKey(gameObj))
		{
			AmplifyMotionEffectBase.smethod_6(gameObj, false);
		}
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x00176EAC File Offset: 0x001750AC
	public static void RegisterS(GameObject gameObj)
	{
		if (!AmplifyMotionEffectBase.m_activeObjects.ContainsKey(gameObj))
		{
			AmplifyMotionEffectBase.smethod_6(gameObj, false);
		}
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00271FE0 File Offset: 0x002701E0
	public void RegisterRecursively(GameObject gameObj)
	{
		if (!AmplifyMotionEffectBase.m_activeObjects.ContainsKey(gameObj))
		{
			AmplifyMotionEffectBase.smethod_6(gameObj, false);
		}
		foreach (object obj in gameObj.transform)
		{
			Transform transform = (Transform)obj;
			this.RegisterRecursively(transform.gameObject);
		}
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x00272054 File Offset: 0x00270254
	public static void RegisterRecursivelyS(GameObject gameObj)
	{
		if (!AmplifyMotionEffectBase.m_activeObjects.ContainsKey(gameObj))
		{
			AmplifyMotionEffectBase.smethod_6(gameObj, false);
		}
		foreach (object obj in gameObj.transform)
		{
			AmplifyMotionEffectBase.RegisterRecursivelyS(((Transform)obj).gameObject);
		}
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x00176EC2 File Offset: 0x001750C2
	public void Unregister(GameObject gameObj)
	{
		if (AmplifyMotionEffectBase.m_activeObjects.ContainsKey(gameObj))
		{
			AmplifyMotionEffectBase.smethod_7(gameObj);
		}
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x00176ED7 File Offset: 0x001750D7
	public static void UnregisterS(GameObject gameObj)
	{
		if (AmplifyMotionEffectBase.m_activeObjects.ContainsKey(gameObj))
		{
			AmplifyMotionEffectBase.smethod_7(gameObj);
		}
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x002720C4 File Offset: 0x002702C4
	public void UnregisterRecursively(GameObject gameObj)
	{
		if (AmplifyMotionEffectBase.m_activeObjects.ContainsKey(gameObj))
		{
			AmplifyMotionEffectBase.smethod_7(gameObj);
		}
		foreach (object obj in gameObj.transform)
		{
			Transform transform = (Transform)obj;
			this.UnregisterRecursively(transform.gameObject);
		}
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x00272138 File Offset: 0x00270338
	public static void UnregisterRecursivelyS(GameObject gameObj)
	{
		if (AmplifyMotionEffectBase.m_activeObjects.ContainsKey(gameObj))
		{
			AmplifyMotionEffectBase.smethod_7(gameObj);
		}
		foreach (object obj in gameObj.transform)
		{
			AmplifyMotionEffectBase.UnregisterRecursivelyS(((Transform)obj).gameObject);
		}
	}

	// Token: 0x060002AA RID: 682 RVA: 0x002721A8 File Offset: 0x002703A8
	public void method_18()
	{
		Camera camera = null;
		float num = float.MinValue;
		if (this.bool_1)
		{
			this.method_19();
		}
		for (int i = 0; i < this.camera_1.Length; i++)
		{
			if (this.camera_1[i] != null && this.camera_1[i].isActiveAndEnabled && this.camera_1[i].depth > num)
			{
				camera = this.camera_1[i];
				num = this.camera_1[i].depth;
			}
		}
		if (this.amplifyMotionPostProcess_0 != null && this.amplifyMotionPostProcess_0.gameObject != camera.gameObject)
		{
			UnityEngine.Object.DestroyImmediate(this.amplifyMotionPostProcess_0);
			this.amplifyMotionPostProcess_0 = null;
		}
		if (this.amplifyMotionPostProcess_0 == null && camera != null && camera != this.camera_0)
		{
			AmplifyMotionPostProcess[] components = base.gameObject.GetComponents<AmplifyMotionPostProcess>();
			if (components != null && components.Length != 0)
			{
				for (int j = 0; j < components.Length; j++)
				{
					UnityEngine.Object.DestroyImmediate(components[j]);
				}
			}
			this.amplifyMotionPostProcess_0 = camera.gameObject.AddComponent<AmplifyMotionPostProcess>();
			this.amplifyMotionPostProcess_0.Instance = this;
		}
	}

	// Token: 0x060002AB RID: 683 RVA: 0x002722CC File Offset: 0x002704CC
	public void LateUpdate()
	{
		if (this.amplifyMotionCamera_1.AutoStep)
		{
			float num = Application.isPlaying ? Time.unscaledDeltaTime : Time.fixedDeltaTime;
			float fixedDeltaTime = Time.fixedDeltaTime;
			this.float_0 = ((num >= float.Epsilon) ? num : this.float_0);
			this.float_1 = ((num >= float.Epsilon) ? fixedDeltaTime : this.float_1);
		}
		this.QualitySteps = Mathf.Clamp(this.QualitySteps, 0, 16);
		this.MotionScale = Mathf.Max(this.MotionScale, 0f);
		this.MinVelocity = Mathf.Min(this.MinVelocity, this.MaxVelocity);
		this.DepthThreshold = Mathf.Max(this.DepthThreshold, 0f);
		this.MinResetDeltaDist = Mathf.Max(this.MinResetDeltaDist, 0f);
		this.MinResetDeltaDistSqr = this.MinResetDeltaDist * this.MinResetDeltaDist;
		this.ResetFrameDelay = Mathf.Max(this.ResetFrameDelay, 0);
		this.method_18();
	}

	// Token: 0x060002AC RID: 684 RVA: 0x002723C8 File Offset: 0x002705C8
	public void StopAutoStep()
	{
		foreach (AmplifyMotionCamera amplifyMotionCamera in this.dictionary_0.Values)
		{
			amplifyMotionCamera.StopAutoStep();
		}
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00272420 File Offset: 0x00270620
	public void StartAutoStep()
	{
		foreach (AmplifyMotionCamera amplifyMotionCamera in this.dictionary_0.Values)
		{
			amplifyMotionCamera.StartAutoStep();
		}
	}

	// Token: 0x060002AE RID: 686 RVA: 0x00272478 File Offset: 0x00270678
	public void Step(float delta)
	{
		this.float_0 = delta;
		this.float_1 = delta;
		foreach (AmplifyMotionCamera amplifyMotionCamera in this.dictionary_0.Values)
		{
			amplifyMotionCamera.Step();
		}
	}

	// Token: 0x060002AF RID: 687 RVA: 0x002724DC File Offset: 0x002706DC
	public void method_19()
	{
		Dictionary<Camera, AmplifyMotionCamera>.KeyCollection keys = this.dictionary_0.Keys;
		Dictionary<Camera, AmplifyMotionCamera>.ValueCollection values = this.dictionary_0.Values;
		if (this.camera_1 == null || keys.Count != this.camera_1.Length)
		{
			this.camera_1 = new Camera[keys.Count];
		}
		if (this.amplifyMotionCamera_0 == null || values.Count != this.amplifyMotionCamera_0.Length)
		{
			this.amplifyMotionCamera_0 = new AmplifyMotionCamera[values.Count];
		}
		keys.CopyTo(this.camera_1, 0);
		values.CopyTo(this.amplifyMotionCamera_0, 0);
		this.bool_1 = false;
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x00272574 File Offset: 0x00270774
	public void FixedUpdate()
	{
		if (this.camera_0.enabled)
		{
			if (this.bool_1)
			{
				this.method_19();
			}
			this.commandBuffer_1.Clear();
			for (int i = 0; i < this.amplifyMotionCamera_0.Length; i++)
			{
				if (this.amplifyMotionCamera_0[i] != null && this.amplifyMotionCamera_0[i].isActiveAndEnabled)
				{
					this.amplifyMotionCamera_0[i].FixedUpdateTransform(this, this.commandBuffer_1);
				}
			}
		}
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x002725F0 File Offset: 0x002707F0
	public void OnPreRender()
	{
		if (this.camera_0.enabled && (Time.frameCount == 1 || Mathf.Abs(Time.unscaledDeltaTime) >= 1E-45f))
		{
			if (this.bool_1)
			{
				this.method_19();
			}
			this.commandBuffer_0.Clear();
			for (int i = 0; i < this.amplifyMotionCamera_0.Length; i++)
			{
				if (this.amplifyMotionCamera_0[i] != null && this.amplifyMotionCamera_0[i].isActiveAndEnabled)
				{
					this.amplifyMotionCamera_0[i].UpdateTransform(this, this.commandBuffer_0);
				}
			}
		}
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x00272684 File Offset: 0x00270884
	public void OnPostRender()
	{
		bool qualityChanged = this.QualityLevel != this.quality_0;
		this.quality_0 = this.QualityLevel;
		this.method_10(qualityChanged);
		this.method_0();
		bool flag;
		bool clearColor = !(flag = (this.CameraMotionMult >= float.Epsilon)) || this.bool_0;
		float num = (this.DepthThreshold >= float.Epsilon) ? (1f / this.DepthThreshold) : float.MaxValue;
		this.float_2 = ((this.float_0 >= float.Epsilon) ? (this.MotionScale * (1f / this.float_0)) : 0f);
		this.float_3 = ((this.float_1 >= float.Epsilon) ? (this.MotionScale * (1f / this.float_1)) : 0f);
		float scale = (!this.bool_0) ? this.float_2 : 0f;
		float fixedScale = (!this.bool_0) ? this.float_3 : 0f;
		Shader.SetGlobalFloat("_AM_MIN_VELOCITY", this.MinVelocity);
		Shader.SetGlobalFloat("_AM_MAX_VELOCITY", this.MaxVelocity);
		Shader.SetGlobalFloat("_AM_RCP_TOTAL_VELOCITY", 1f / (this.MaxVelocity - this.MinVelocity));
		Shader.SetGlobalVector("_AM_DEPTH_THRESHOLD", new Vector2(this.DepthThreshold, num));
		this.renderTexture_0.DiscardContents();
		this.amplifyMotionCamera_1.PreRenderVectors(this.renderTexture_0, clearColor, num);
		for (int i = 0; i < this.amplifyMotionCamera_0.Length; i++)
		{
			AmplifyMotionCamera amplifyMotionCamera = this.amplifyMotionCamera_0[i];
			if (amplifyMotionCamera != null && amplifyMotionCamera.Overlay && amplifyMotionCamera.isActiveAndEnabled)
			{
				amplifyMotionCamera.PreRenderVectors(this.renderTexture_0, clearColor, num);
				amplifyMotionCamera.RenderVectors(scale, fixedScale, this.QualityLevel);
			}
		}
		if (flag)
		{
			float num2 = (this.float_0 >= float.Epsilon) ? (this.MotionScale * this.CameraMotionMult * (1f / this.float_0)) : 0f;
			float scale2 = (!this.bool_0) ? num2 : 0f;
			this.renderTexture_0.DiscardContents();
			this.amplifyMotionCamera_1.RenderReprojectionVectors(this.renderTexture_0, scale2);
		}
		this.amplifyMotionCamera_1.RenderVectors(scale, fixedScale, this.QualityLevel);
		for (int j = 0; j < this.amplifyMotionCamera_0.Length; j++)
		{
			AmplifyMotionCamera amplifyMotionCamera2 = this.amplifyMotionCamera_0[j];
			if (amplifyMotionCamera2 != null && amplifyMotionCamera2.Overlay && amplifyMotionCamera2.isActiveAndEnabled)
			{
				amplifyMotionCamera2.RenderVectors(scale, fixedScale, this.QualityLevel);
			}
		}
		this.bool_0 = false;
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x00272928 File Offset: 0x00270B28
	public void method_20(RenderTexture source, RenderTexture destination, Vector4 blurStep)
	{
		bool flag = this.QualityLevel == Quality.Mobile;
		int pass = (int)(this.QualityLevel + (this.Noise ? 4 : 0));
		RenderTexture renderTexture = null;
		if (flag)
		{
			renderTexture = RenderTexture.GetTemporary(this.int_0, this.int_1, 0, RenderTextureFormat.ARGB32);
			renderTexture.name = "AM-DepthTemp";
			renderTexture.wrapMode = TextureWrapMode.Clamp;
			renderTexture.filterMode = FilterMode.Point;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(this.int_0, this.int_1, 0, source.format);
		temporary.name = "AM-CombinedTemp";
		temporary.wrapMode = TextureWrapMode.Clamp;
		temporary.filterMode = FilterMode.Point;
		temporary.DiscardContents();
		this.material_5.SetTexture("_MotionTex", this.renderTexture_0);
		source.filterMode = FilterMode.Point;
		DebugGraphics.Blit(source, temporary, this.material_5, 0);
		this.material_0.SetTexture("_MotionTex", this.renderTexture_0);
		if (flag)
		{
			DebugGraphics.Blit(null, renderTexture, this.material_7, 0);
			this.material_0.SetTexture("_DepthTex", renderTexture);
		}
		if (this.QualitySteps > 1)
		{
			RenderTexture temporary2 = RenderTexture.GetTemporary(this.int_0, this.int_1, 0, source.format);
			temporary2.name = "AM-CombinedTemp2";
			temporary2.filterMode = FilterMode.Point;
			float num = 1f / (float)this.QualitySteps;
			float num2 = 1f;
			RenderTexture renderTexture2 = temporary;
			RenderTexture renderTexture3 = temporary2;
			for (int i = 0; i < this.QualitySteps; i++)
			{
				if (renderTexture3 != destination)
				{
					renderTexture3.DiscardContents();
				}
				this.material_0.SetVector("_AM_BLUR_STEP", blurStep * num2);
				DebugGraphics.Blit(renderTexture2, renderTexture3, this.material_0, pass);
				if (i < this.QualitySteps - 2)
				{
					RenderTexture renderTexture4 = renderTexture3;
					renderTexture3 = renderTexture2;
					renderTexture2 = renderTexture4;
				}
				else
				{
					renderTexture2 = renderTexture3;
					renderTexture3 = destination;
				}
				num2 -= num;
			}
			RenderTexture.ReleaseTemporary(temporary2);
		}
		else
		{
			this.material_0.SetVector("_AM_BLUR_STEP", blurStep);
			DebugGraphics.Blit(temporary, destination, this.material_0, pass);
		}
		if (flag)
		{
			this.material_5.SetTexture("_MotionTex", this.renderTexture_0);
			DebugGraphics.Blit(source, destination, this.material_5, 1);
		}
		RenderTexture.ReleaseTemporary(temporary);
		if (renderTexture != null)
		{
			RenderTexture.ReleaseTemporary(renderTexture);
		}
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x00176EEC File Offset: 0x001750EC
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.amplifyMotionPostProcess_0 == null)
		{
			this.PostProcess(source, destination);
			return;
		}
		GClass860.BlitOrCopy(source, destination);
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x00272B50 File Offset: 0x00270D50
	public void PostProcess(RenderTexture source, RenderTexture destination)
	{
		Vector4 zero = Vector4.zero;
		zero.x = this.MaxVelocity / 1000f;
		zero.y = this.MaxVelocity / 1000f;
		RenderTexture renderTexture = null;
		if (QualitySettings.antiAliasing > 1)
		{
			renderTexture = RenderTexture.GetTemporary(this.int_0, this.int_1, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
			renderTexture.name = "AM-DilatedTemp";
			renderTexture.filterMode = FilterMode.Point;
			this.material_6.SetTexture("_MotionTex", this.renderTexture_0);
			DebugGraphics.Blit(this.renderTexture_0, renderTexture, this.material_6, 0);
			this.material_6.SetTexture("_MotionTex", renderTexture);
			DebugGraphics.Blit(renderTexture, this.renderTexture_0, this.material_6, 1);
		}
		if (this.DebugMode)
		{
			this.material_8.SetTexture("_MotionTex", this.renderTexture_0);
			Graphics.Blit(source, destination, this.material_8);
		}
		else
		{
			this.method_20(source, destination, zero);
		}
		if (renderTexture != null)
		{
			RenderTexture.ReleaseTemporary(renderTexture);
		}
	}

	// Token: 0x0400010B RID: 267
	[Header("Motion Blur")]
	public Quality QualityLevel = Quality.Standard;

	// Token: 0x0400010C RID: 268
	public int QualitySteps = 1;

	// Token: 0x0400010D RID: 269
	public float MotionScale = 3f;

	// Token: 0x0400010E RID: 270
	public float CameraMotionMult = 1f;

	// Token: 0x0400010F RID: 271
	public float MinVelocity = 1f;

	// Token: 0x04000110 RID: 272
	public float MaxVelocity = 10f;

	// Token: 0x04000111 RID: 273
	public float DepthThreshold = 0.01f;

	// Token: 0x04000112 RID: 274
	public bool Noise;

	// Token: 0x04000113 RID: 275
	[Header("Camera")]
	public Camera[] OverlayCameras = new Camera[0];

	// Token: 0x04000114 RID: 276
	public LayerMask CullingMask = -1;

	// Token: 0x04000115 RID: 277
	[Header("Objects")]
	public bool AutoRegisterObjs = true;

	// Token: 0x04000116 RID: 278
	public float MinResetDeltaDist = 1000f;

	// Token: 0x04000117 RID: 279
	[NonSerialized]
	public float MinResetDeltaDistSqr;

	// Token: 0x04000118 RID: 280
	public int ResetFrameDelay = 1;

	// Token: 0x04000119 RID: 281
	[Header("Low-Level")]
	[FormerlySerializedAs("workerThreads")]
	public int WorkerThreads;

	// Token: 0x0400011A RID: 282
	public bool SystemThreadPool;

	// Token: 0x0400011B RID: 283
	public bool ForceCPUOnly;

	// Token: 0x0400011C RID: 284
	public bool DebugMode;

	// Token: 0x0400011D RID: 285
	private Camera camera_0;

	// Token: 0x0400011E RID: 286
	private bool bool_0 = true;

	// Token: 0x0400011F RID: 287
	private int int_0;

	// Token: 0x04000120 RID: 288
	private int int_1;

	// Token: 0x04000121 RID: 289
	private RenderTexture renderTexture_0;

	// Token: 0x04000122 RID: 290
	private Material material_0;

	// Token: 0x04000123 RID: 291
	private Material material_1;

	// Token: 0x04000124 RID: 292
	private Material material_2;

	// Token: 0x04000125 RID: 293
	private Material material_3;

	// Token: 0x04000126 RID: 294
	private Material material_4;

	// Token: 0x04000127 RID: 295
	private Material material_5;

	// Token: 0x04000128 RID: 296
	private Material material_6;

	// Token: 0x04000129 RID: 297
	private Material material_7;

	// Token: 0x0400012A RID: 298
	private Material material_8;

	// Token: 0x0400012B RID: 299
	private Dictionary<Camera, AmplifyMotionCamera> dictionary_0 = new Dictionary<Camera, AmplifyMotionCamera>();

	// Token: 0x0400012C RID: 300
	internal Camera[] camera_1;

	// Token: 0x0400012D RID: 301
	internal AmplifyMotionCamera[] amplifyMotionCamera_0;

	// Token: 0x0400012E RID: 302
	internal bool bool_1 = true;

	// Token: 0x0400012F RID: 303
	private AmplifyMotionPostProcess amplifyMotionPostProcess_0;

	// Token: 0x04000130 RID: 304
	private int int_2 = 1;

	// Token: 0x04000131 RID: 305
	private float float_0;

	// Token: 0x04000132 RID: 306
	private float float_1;

	// Token: 0x04000133 RID: 307
	private float float_2;

	// Token: 0x04000134 RID: 308
	private float float_3;

	// Token: 0x04000135 RID: 309
	private Quality quality_0;

	// Token: 0x04000136 RID: 310
	private AmplifyMotionCamera amplifyMotionCamera_1;

	// Token: 0x04000137 RID: 311
	private Class3642 class3642_0;

	// Token: 0x04000138 RID: 312
	public static Dictionary<GameObject, AmplifyMotionObjectBase> m_activeObjects = new Dictionary<GameObject, AmplifyMotionObjectBase>();

	// Token: 0x04000139 RID: 313
	public static Dictionary<Camera, AmplifyMotionCamera> m_activeCameras = new Dictionary<Camera, AmplifyMotionCamera>();

	// Token: 0x0400013A RID: 314
	private static bool bool_2 = false;

	// Token: 0x0400013B RID: 315
	private bool bool_3;

	// Token: 0x0400013C RID: 316
	private const CameraEvent cameraEvent_0 = CameraEvent.BeforeImageEffectsOpaque;

	// Token: 0x0400013D RID: 317
	private CommandBuffer commandBuffer_0;

	// Token: 0x0400013E RID: 318
	private const CameraEvent cameraEvent_1 = CameraEvent.BeforeImageEffectsOpaque;

	// Token: 0x0400013F RID: 319
	private CommandBuffer commandBuffer_1;

	// Token: 0x04000140 RID: 320
	private static bool bool_4 = false;

	// Token: 0x04000141 RID: 321
	private static AmplifyMotionEffectBase amplifyMotionEffectBase_0 = null;
}
