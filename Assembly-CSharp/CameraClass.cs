using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Audio.AmbientSubsystem;
using BSG.CameraEffects;
using Comfort.Common;
using EFT;
using EFT.CameraControl;
using EFT.Hideout;
using EFT.Settings.Graphics;
using EFT.Visual;
using JetBrains.Annotations;
using Prism.Utils;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityStandardAssets.CinematicEffects;
using UnityStandardAssets.ImageEffects;

// Token: 0x02001C84 RID: 7300
public class CameraClass : IDisposable
{
	// Token: 0x17002659 RID: 9817
	// (get) Token: 0x0600DCB5 RID: 56501 RVA: 0x0020A000 File Offset: 0x00208200
	public static CameraClass Instance
	{
		get
		{
			CameraClass result;
			if ((result = CameraClass.CameraClass) == null)
			{
				result = (CameraClass.CameraClass = new CameraClass());
			}
			return result;
		}
	}

	// Token: 0x1700265A RID: 9818
	// (get) Token: 0x0600DCB6 RID: 56502 RVA: 0x0020A016 File Offset: 0x00208216
	public static bool Exist
	{
		get
		{
			return CameraClass.CameraClass != null;
		}
	}

	// Token: 0x1700265B RID: 9819
	// (get) Token: 0x0600DCB7 RID: 56503 RVA: 0x0020A020 File Offset: 0x00208220
	public GClass3687 OpticCameraManager { get; } = new GClass3687();

	// Token: 0x1700265C RID: 9820
	// (get) Token: 0x0600DCB8 RID: 56504 RVA: 0x0020A028 File Offset: 0x00208228
	// (set) Token: 0x0600DCB9 RID: 56505 RVA: 0x0020A030 File Offset: 0x00208230
	public EffectsController EffectsController { get; set; }

	// Token: 0x1700265D RID: 9821
	// (get) Token: 0x0600DCBA RID: 56506 RVA: 0x0020A039 File Offset: 0x00208239
	// (set) Token: 0x0600DCBB RID: 56507 RVA: 0x0020A041 File Offset: 0x00208241
	public HideoutCameraFlashlight Flashlight { get; set; }

	// Token: 0x1700265E RID: 9822
	// (get) Token: 0x0600DCBC RID: 56508 RVA: 0x0020A04A File Offset: 0x0020824A
	// (set) Token: 0x0600DCBD RID: 56509 RVA: 0x0020A052 File Offset: 0x00208252
	public HighLightMesh MeshHighlighter { get; set; }

	// Token: 0x1700265F RID: 9823
	// (get) Token: 0x0600DCBE RID: 56510 RVA: 0x0020A05B File Offset: 0x0020825B
	// (set) Token: 0x0600DCBF RID: 56511 RVA: 0x0020A063 File Offset: 0x00208263
	public VisorEffect VisorEffect { get; set; }

	// Token: 0x17002660 RID: 9824
	// (get) Token: 0x0600DCC0 RID: 56512 RVA: 0x0020A06C File Offset: 0x0020826C
	// (set) Token: 0x0600DCC1 RID: 56513 RVA: 0x0020A074 File Offset: 0x00208274
	public HysteresisFilter VisorSwitcher { get; set; }

	// Token: 0x17002661 RID: 9825
	// (get) Token: 0x0600DCC2 RID: 56514 RVA: 0x0020A07D File Offset: 0x0020827D
	// (set) Token: 0x0600DCC3 RID: 56515 RVA: 0x0020A085 File Offset: 0x00208285
	public NightVision NightVision { get; set; }

	// Token: 0x17002662 RID: 9826
	// (get) Token: 0x0600DCC4 RID: 56516 RVA: 0x0020A08E File Offset: 0x0020828E
	// (set) Token: 0x0600DCC5 RID: 56517 RVA: 0x0020A096 File Offset: 0x00208296
	public ThermalVision ThermalVision { get; set; }

	// Token: 0x17002663 RID: 9827
	// (get) Token: 0x0600DCC6 RID: 56518 RVA: 0x0020A09F File Offset: 0x0020829F
	// (set) Token: 0x0600DCC7 RID: 56519 RVA: 0x0020A0A7 File Offset: 0x002082A7
	public GradingPostFX PostFX { get; set; }

	// Token: 0x140003A3 RID: 931
	// (add) Token: 0x0600DCC8 RID: 56520 RVA: 0x00584A08 File Offset: 0x00582C08
	// (remove) Token: 0x0600DCC9 RID: 56521 RVA: 0x00584A40 File Offset: 0x00582C40
	public event Action<float> OnFovChanged
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_0;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_0;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002664 RID: 9828
	// (get) Token: 0x0600DCCA RID: 56522 RVA: 0x0020A0B0 File Offset: 0x002082B0
	// (set) Token: 0x0600DCCB RID: 56523 RVA: 0x0020A0B8 File Offset: 0x002082B8
	public Camera Camera { get; set; }

	// Token: 0x140003A4 RID: 932
	// (add) Token: 0x0600DCCC RID: 56524 RVA: 0x00584A78 File Offset: 0x00582C78
	// (remove) Token: 0x0600DCCD RID: 56525 RVA: 0x00584AB0 File Offset: 0x00582CB0
	public event Action OnCameraChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140003A5 RID: 933
	// (add) Token: 0x0600DCCE RID: 56526 RVA: 0x00584AE8 File Offset: 0x00582CE8
	// (remove) Token: 0x0600DCCF RID: 56527 RVA: 0x00584B20 File Offset: 0x00582D20
	public event Action<int> FoVUpdateAction
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = this.action_2;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = this.action_2;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002665 RID: 9829
	// (get) Token: 0x0600DCD0 RID: 56528 RVA: 0x0020A0C1 File Offset: 0x002082C1
	// (set) Token: 0x0600DCD1 RID: 56529 RVA: 0x0020A0C9 File Offset: 0x002082C9
	public bool ApplyDovFovOnCamera { get; set; } = true;

	// Token: 0x17002666 RID: 9830
	// (get) Token: 0x0600DCD2 RID: 56530 RVA: 0x0020A0D2 File Offset: 0x002082D2
	// (set) Token: 0x0600DCD3 RID: 56531 RVA: 0x0020A0DA File Offset: 0x002082DA
	public float Fov
	{
		get
		{
			return this.Float_1;
		}
		set
		{
			this.Float_1 = value;
			CameraLodBiasController cameraLodBiasController_ = this.CameraLodBiasController_0;
			if (cameraLodBiasController_ != null)
			{
				cameraLodBiasController_.SetBiasByFov(this.Float_1);
			}
			Action<float> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(value);
		}
	}

	// Token: 0x17002667 RID: 9831
	// (get) Token: 0x0600DCD4 RID: 56532 RVA: 0x0020A10B File Offset: 0x0020830B
	// (set) Token: 0x0600DCD5 RID: 56533 RVA: 0x0020A11D File Offset: 0x0020831D
	public bool IsActive
	{
		get
		{
			return this.Camera.gameObject.activeSelf;
		}
		set
		{
			this.Camera.gameObject.SetActive(value);
		}
	}

	// Token: 0x17002668 RID: 9832
	// (get) Token: 0x0600DCD6 RID: 56534 RVA: 0x0020A130 File Offset: 0x00208330
	public SSAA SSAA
	{
		get
		{
			return this.Ssaa_0;
		}
	}

	// Token: 0x17002669 RID: 9833
	// (get) Token: 0x0600DCD7 RID: 56535 RVA: 0x0020A138 File Offset: 0x00208338
	// (set) Token: 0x0600DCD8 RID: 56536 RVA: 0x0020A140 File Offset: 0x00208340
	public float LaserBeamFovFactor { get; set; } = 1f;

	// Token: 0x1700266A RID: 9834
	// (get) Token: 0x0600DCD9 RID: 56537 RVA: 0x0020A149 File Offset: 0x00208349
	public bool IsOcclusionCullingAllowed
	{
		get
		{
			return this.Nullable_0 == null || this.Nullable_0.Value;
		}
	}

	// Token: 0x1700266B RID: 9835
	// (get) Token: 0x0600DCDA RID: 56538 RVA: 0x0020A165 File Offset: 0x00208365
	public VolumetricLightRenderer VolumetricLightRenderer
	{
		get
		{
			return this.VolumetricLightRenderer_0;
		}
	}

	// Token: 0x0600DCDB RID: 56539 RVA: 0x0020A16D File Offset: 0x0020836D
	public void SetCameraFromSettings([CanBeNull] CameraClass.GInterface465 settings)
	{
		if (settings != null && settings.CameraPrefab != null)
		{
			this.SetCameraFromPrefab(settings.CameraPrefab.gameObject, settings.PrismPresetPrefab, settings.PostProcessProfilePrefab);
			return;
		}
		this.SetCameraFromPrefab(null, null, null);
	}

	// Token: 0x0600DCDC RID: 56540 RVA: 0x00584B58 File Offset: 0x00582D58
	public void SetCameraFromPrefab([CanBeNull] GameObject cameraPrefab = null, [CanBeNull] PrismPreset prismPreset = null, [CanBeNull] PostProcessProfile postProcessProfile = null)
	{
		if (cameraPrefab == null)
		{
			cameraPrefab = (GClass861.Load("Cam2") as GameObject);
			if (cameraPrefab == null)
			{
				Debug.LogError("Can't set camera from InGameResources:Cam2");
				return;
			}
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(cameraPrefab);
		gameObject.tag = "MainCamera";
		gameObject.name = "FPS Camera";
		Camera component = gameObject.GetComponent<Camera>();
		if (prismPreset != null)
		{
			CameraClass.smethod_0(component, prismPreset);
		}
		if (postProcessProfile != null)
		{
			this.method_0(component, postProcessProfile);
		}
		this.SetCamera(component);
		this.method_14<AudioListener>();
		this.method_14<SceneCameraFollow>();
	}

	// Token: 0x0600DCDD RID: 56541 RVA: 0x00584BEC File Offset: 0x00582DEC
	public static void smethod_0([NotNull] Camera camera, [NotNull] PrismPreset prismPreset)
	{
		PrismEffects prismEffects;
		if (camera.TryGetComponent<PrismEffects>(out prismEffects))
		{
			prismEffects.SetPrismPreset(prismPreset);
			return;
		}
		Debug.LogError(string.Format("Can't set PrismEffects prismPreset:{0}", prismPreset), prismPreset);
	}

	// Token: 0x0600DCDE RID: 56542 RVA: 0x00584C1C File Offset: 0x00582E1C
	public void method_0([NotNull] Camera camera, [NotNull] PostProcessProfile postProcessProfile)
	{
		PostProcessVolume postProcessVolume;
		if (camera.TryGetComponent<PostProcessVolume>(out postProcessVolume))
		{
			postProcessVolume.profile = postProcessProfile;
			return;
		}
		Debug.LogError(string.Format("Can't set PostProcessVolume postProcessProfile:{0}", postProcessProfile), postProcessProfile);
	}

	// Token: 0x0600DCDF RID: 56543 RVA: 0x00584C4C File Offset: 0x00582E4C
	public void SetCamera(Camera camera)
	{
		if (this.VramUsageWrapper_0 != null)
		{
			this.VramUsageWrapper_0.Release(this.Camera);
			this.VramUsageWrapper_0 = null;
		}
		if (this.VramUsageWrapper_0 == null)
		{
			try
			{
				this.VramUsageWrapper_0 = new VRamUsageWrapper();
				this.VramUsageWrapper_0.Init(camera);
			}
			catch (Exception)
			{
				this.VramUsageWrapper_0 = null;
			}
		}
		this.Reset();
		this.Camera = camera;
		this.method_2();
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600DCE0 RID: 56544 RVA: 0x00584CD8 File Offset: 0x00582ED8
	public void GetVRamUsage(out ulong totalVRam, out ulong localBudget, out ulong localCurrentUsage)
	{
		if (this.VramUsageWrapper_0 != null)
		{
			this.VramUsageWrapper_0.Update();
			totalVRam = this.VramUsageWrapper_0.totalVRAM;
			localBudget = this.VramUsageWrapper_0.localBudget;
			localCurrentUsage = this.VramUsageWrapper_0.localCurrentUsage;
			return;
		}
		totalVRam = 0UL;
		localBudget = 0UL;
		localCurrentUsage = 0UL;
	}

	// Token: 0x0600DCE1 RID: 56545 RVA: 0x00584D44 File Offset: 0x00582F44
	public void UpdateUseOcclusionCulling()
	{
		OcclusionCullingSwitcher[] array = GClass870.FindUnityObjectsOfType<OcclusionCullingSwitcher>();
		if (array.Length == 0)
		{
			if (this.Nullable_0 != null)
			{
				this.Camera.useOcclusionCulling = this.Nullable_0.Value;
				return;
			}
		}
		else
		{
			bool flag = array.Any(new Func<OcclusionCullingSwitcher, bool>(CameraClass.Class2638.class2638_0.method_0));
			this.Camera.useOcclusionCulling = (flag && this.IsOcclusionCullingAllowed);
		}
	}

	// Token: 0x0600DCE2 RID: 56546 RVA: 0x00584DBC File Offset: 0x00582FBC
	public void Blur(bool isActive, float time = 0.5f)
	{
		if (this.InventoryBlur_0 == null)
		{
			return;
		}
		if (this.Ssaa_0)
		{
			this.Ssaa_0.SetInventoryBlurEnabled(isActive);
		}
		if (isActive)
		{
			this.InventoryBlur_0.enabled = true;
			this.InventoryBlur_0.Enable(time);
			return;
		}
		this.InventoryBlur_0.Disable();
	}

	// Token: 0x0600DCE3 RID: 56547 RVA: 0x0020A1A7 File Offset: 0x002083A7
	public float IncreaseStreamingMipMapBias(float bias)
	{
		if (this.StreamingController_0 != null)
		{
			float streamingMipmapBias = this.StreamingController_0.streamingMipmapBias;
			this.StreamingController_0.streamingMipmapBias += bias;
			return streamingMipmapBias;
		}
		return 0f;
	}

	// Token: 0x0600DCE4 RID: 56548 RVA: 0x0020A1DB File Offset: 0x002083DB
	public float Distance(Vector3 position)
	{
		if (!(this.Camera != null))
		{
			return float.MaxValue;
		}
		return Vector3.Distance(position, this.Camera.transform.position);
	}

	// Token: 0x0600DCE5 RID: 56549 RVA: 0x0020A207 File Offset: 0x00208407
	public float SqrDistance(Vector3 position)
	{
		if (!(this.Camera != null))
		{
			return float.MaxValue;
		}
		return Vector3.SqrMagnitude(position - this.Camera.transform.position);
	}

	// Token: 0x0600DCE6 RID: 56550 RVA: 0x0020A238 File Offset: 0x00208438
	public float SqrDistanceWithZero(Vector3 position)
	{
		if (!(this.Camera != null))
		{
			return 0f;
		}
		return Vector3.SqrMagnitude(position - this.Camera.transform.position);
	}

	// Token: 0x0600DCE7 RID: 56551 RVA: 0x0020A269 File Offset: 0x00208469
	public void ForceSetPosition(Vector3 position)
	{
		this.Camera.transform.position = position;
	}

	// Token: 0x0600DCE8 RID: 56552 RVA: 0x0020A27C File Offset: 0x0020847C
	public void method_1(int fov, float minFov = 55f, float maxFov = 75f)
	{
		this.EffectsController.SetDoFFocalDistance(fov, minFov, maxFov);
	}

	// Token: 0x0600DCE9 RID: 56553 RVA: 0x00584E18 File Offset: 0x00583018
	public void method_2()
	{
		this.Camera.gameObject.SetActive(true);
		this.PostFX = this.Camera.GetComponent<GradingPostFX>();
		this.Flashlight = this.Camera.GetComponent<HideoutCameraFlashlight>();
		this.VisorEffect = this.Camera.GetComponent<VisorEffect>();
		this.NightVision = this.Camera.GetComponent<NightVision>();
		this.VisorSwitcher = this.Camera.GetComponent<HysteresisFilter>();
		this.ThermalVision = this.Camera.GetComponent<ThermalVision>();
		this.MeshHighlighter = this.Camera.GetComponent<HighLightMesh>();
		this.EffectsController = this.Camera.GetComponent<EffectsController>();
		this.Hbao_0 = this.Camera.GetComponent<HBAO>();
		this.InventoryBlur_0 = this.Camera.GetComponent<InventoryBlur>();
		this.Cc_Sharpen_0 = this.Camera.GetComponent<CC_Sharpen>();
		this.DepthOfField_0 = this.Camera.GetComponent<UnityStandardAssets.ImageEffects.DepthOfField>();
		this.PrismEffects_0 = this.Camera.GetComponent<PrismEffects>();
		this.Ssaa_0 = this.Camera.GetComponent<SSAA>();
		this.Ssaaimpl_0 = this.Camera.GetComponent<SSAAImpl>();
		this.PostProcessLayer_0 = this.Camera.GetComponent<PostProcessLayer>();
		this.AmbientOcclusion_0 = this.Camera.GetComponent<UnityStandardAssets.CinematicEffects.AmbientOcclusion>();
		this.PostProcessVolume_0 = this.Camera.GetComponent<PostProcessVolume>();
		this.ChromaticAberration_0 = this.Camera.GetComponent<global::ChromaticAberration>();
		this.CameraLodBiasController_0 = this.Camera.GetComponent<CameraLodBiasController>();
		this.VolumetricLightRenderer_0 = this.Camera.GetComponent<VolumetricLightRenderer>();
		this.PostFX.OnAfterDestroy += this.method_15;
		this.List_0.Add(new Action(this.method_16));
		this.VisorSwitcher.Init(new Action<float>(this.method_17));
		this.Camera.enabled = true;
		this.Camera.eventMask = 0;
		this.UpdateUseOcclusionCulling();
		this.method_7();
		this.OpticCameraManager.Init();
		this.OpticCameraManager.OnOpticEnabled += this.method_10;
		this.OpticCameraManager.OnOpticDisabled += this.method_8;
		this.OpticCameraManager.OnOpticTexturesAreChanged += this.method_6;
		CollimatorSight.OnCollimatorUpdated += this.method_12;
		CollimatorSight.OnCollimatorDisabled += this.method_13;
		this.Camera.SortCommandBuffers(CameraEvent.BeforeImageEffects);
		if (Application.isPlaying)
		{
			this.ApplyDovFovOnCamera = true;
			SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
			GClass1074 gclass = new GClass1074(this);
			gclass.BindTo(instance.Graphics, false);
			this.List_0.Add(instance.Game.Settings.FieldOfView.Bind(new Action<int>(this.method_18)));
			GClass1073 gclass2 = new GClass1073(this.PostFX);
			gclass2.BindTo(instance.PostFx, false);
			gclass2.TryForceUpdate();
			this.List_0.Add(new Action(gclass2.Dispose));
			this.List_0.Add(new Action(gclass.Dispose));
			this.List_0.Add(new Action(this.ReflexController.Dispose));
			this.SetSSR(instance.Graphics.Settings.SSR);
			StaticManager.BeginCoroutine(this.ReflexController.InitNvidiaReflex(instance.Graphics.Settings.NVidiaReflex));
		}
		this.StreamingController_0 = this.Camera.GetComponent<StreamingController>();
		if (this.StreamingController_0 == null)
		{
			this.StreamingController_0 = this.Camera.gameObject.AddComponent<StreamingController>();
		}
		this.method_3();
	}

	// Token: 0x0600DCEA RID: 56554 RVA: 0x005851CC File Offset: 0x005833CC
	public void method_3()
	{
		if (Singleton<SharedGameSettingsClass>.Instantiated && this.StreamingController_0 != null)
		{
			SharedGameSettingsClass.GClass2390<GraphicsSettingsClass, GameGraphicsClass> graphics = Singleton<SharedGameSettingsClass>.Instance.Graphics;
			this.StreamingController_0.streamingMipmapBias = (float)GraphicsSettingsClass.TextureQualityToMipBias(graphics.Settings.TextureQuality);
			if (this.Ssaa_0.UsesDLSSUpscaler() || this.Ssaa_0.UsesFSRUpscaler() || this.Ssaa_0.UsesFSR2Upscaler() || this.Ssaa_0.UsesFSR3Upscaler())
			{
				this.StreamingController_0.streamingMipmapBias -= 1.5f;
			}
		}
	}

	// Token: 0x0600DCEB RID: 56555 RVA: 0x00585268 File Offset: 0x00583468
	public void method_4(int fov, int minFov, int maxFov)
	{
		if (this.ApplyDovFovOnCamera)
		{
			if (this.CameraLodBiasController_0 != null)
			{
				this.CameraLodBiasController_0.SetMaxFov((float)fov);
			}
			this.Fov = (this.Camera.fieldOfView = (float)fov);
			this.method_1(fov, (float)minFov, (float)maxFov);
		}
		Action<int> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(fov);
	}

	// Token: 0x0600DCEC RID: 56556 RVA: 0x0020A28C File Offset: 0x0020848C
	public void SetFov(float x, float time, bool applyFovOnCamera = true)
	{
		if (this.Coroutine_0 != null)
		{
			StaticManager.KillCoroutine(this.Coroutine_0);
		}
		if (this.Camera == null)
		{
			return;
		}
		this.ApplyDovFovOnCamera = applyFovOnCamera;
		this.Coroutine_0 = StaticManager.BeginCoroutine(this.method_5(x, time));
	}

	// Token: 0x0600DCED RID: 56557 RVA: 0x0020A2CA File Offset: 0x002084CA
	public IEnumerator method_5(float x, float time)
	{
		float num = 1f;
		while (num > 0f && this.Camera != null)
		{
			this.Fov = (this.Camera.fieldOfView = Mathf.Lerp(x, this.Camera.fieldOfView, num));
			num -= Time.deltaTime / time;
			yield return null;
		}
		if (this.Camera != null)
		{
			Camera camera = this.Camera;
			this.Fov = x;
			camera.fieldOfView = x;
		}
		this.Coroutine_0 = null;
		yield break;
	}

	// Token: 0x0600DCEE RID: 56558 RVA: 0x0020A2E7 File Offset: 0x002084E7
	public void SetOcclusionCullingEnabled(bool? value)
	{
		this.Nullable_0 = value;
	}

	// Token: 0x0600DCEF RID: 56559 RVA: 0x0020A2F0 File Offset: 0x002084F0
	public void method_6(Texture depthBuffer, Texture mvBuffer)
	{
		this.SSAA.SetLensMaterialTextures(depthBuffer, mvBuffer);
	}

	// Token: 0x0600DCF0 RID: 56560 RVA: 0x005852CC File Offset: 0x005834CC
	public void method_7()
	{
		AudioListenerConsistencyManager instance = Singleton<AudioListenerConsistencyManager>.Instance;
		if (instance == null)
		{
			return;
		}
		instance.Follow(this.Camera.transform);
		if (!Singleton<GameWorld>.Instantiated)
		{
			Debug.LogError("Can't handle AudioSourceCulling, because GameWorld not exist");
			return;
		}
		AudioSourceCulling audioSourceCulling = Singleton<GameWorld>.Instance.AudioSourceCulling;
		audioSourceCulling.SetListenerTransform(this.Camera.transform);
		audioSourceCulling.CleanRegisteredAudioSources();
		foreach (AudioSource audioSource in LocationScene.GetAllObjects<AudioSource>(false).Where(new Func<AudioSource, bool>(CameraClass.Class2638.class2638_0.method_1)))
		{
			if (audioSource.loop && audioSource.spatialBlend > 0f)
			{
				audioSourceCulling.Register(audioSource, !audioSource.playOnAwake);
			}
		}
	}

	// Token: 0x0600DCF1 RID: 56561 RVA: 0x0020A2FF File Offset: 0x002084FF
	public void method_8()
	{
		this.ReflexController.RefreshReflexCmdBuffers();
		this.SSAA.SetLensRenderer(null, null, null);
		this.SSAA.UnityTAAJitterSamplesRepeatCount = 1;
	}

	// Token: 0x0600DCF2 RID: 56562 RVA: 0x005853B4 File Offset: 0x005835B4
	public void SetPlayer(Player p)
	{
		if (p == null)
		{
			this.Renderer_2 = null;
			return;
		}
		LoddedSkin loddedSkin = p.PlayerBody.BodySkins[EBodyModelPart.Hands];
		this.Renderer_2 = loddedSkin.GetRenderers().ToArray<Renderer>();
	}

	// Token: 0x0600DCF3 RID: 56563 RVA: 0x005853F8 File Offset: 0x005835F8
	public bool method_9(int instanceId)
	{
		for (int i = 0; i < this.Renderer_1.Length; i++)
		{
			if (this.Renderer_1[i] != null && instanceId == this.Renderer_1[i].GetInstanceID())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600DCF4 RID: 56564 RVA: 0x00585440 File Offset: 0x00583640
	public void method_10()
	{
		this.ReflexController.RefreshReflexCmdBuffers();
		OpticSight currentOpticSight = this.OpticCameraManager.CurrentOpticSight;
		Renderer renderer = (currentOpticSight != null) ? currentOpticSight.LensRenderer : null;
		this.method_11();
		if (this.OpticCameraManager.CurrentOpticSight != null)
		{
			LODGroup[] componentsInChildren = this.OpticCameraManager.CurrentOpticSight.gameObject.GetComponentInParent<WeaponPrefab>().gameObject.GetComponentsInChildren<LODGroup>();
			if (this.Renderer_0 != null)
			{
				Array.Clear(this.Renderer_0, 0, this.Renderer_0.Length);
			}
			int instanceID = renderer.GetInstanceID();
			int num = 0;
			int num2 = 0;
			while (componentsInChildren != null && num2 < componentsInChildren.Length)
			{
				if (!(componentsInChildren[num2] == null))
				{
					LOD[] lods = componentsInChildren[num2].GetLODs();
					if (lods.Length != 0)
					{
						foreach (Renderer renderer2 in lods[0].renderers)
						{
							if (!(renderer2 == null) && renderer2.GetInstanceID() != instanceID && !this.method_9(renderer2.GetInstanceID()))
							{
								num++;
							}
						}
					}
				}
				num2++;
			}
			if (this.Renderer_2 != null)
			{
				num += this.Renderer_2.Length;
			}
			if (num > 0 && (this.Renderer_0 == null || this.Renderer_0.Length < num))
			{
				this.Renderer_0 = new Renderer[num];
			}
			num = 0;
			int num3 = 0;
			while (componentsInChildren != null && num3 < componentsInChildren.Length)
			{
				if (!(componentsInChildren[num3] == null))
				{
					LOD[] lods2 = componentsInChildren[num3].GetLODs();
					if (lods2.Length != 0)
					{
						foreach (Renderer renderer3 in lods2[0].renderers)
						{
							if (!(renderer3 == null) && renderer3.GetInstanceID() != instanceID && !this.method_9(renderer3.GetInstanceID()))
							{
								this.Renderer_0[num++] = renderer3;
							}
						}
					}
				}
				num3++;
			}
			for (int j = 0; j < this.Renderer_2.Length; j++)
			{
				if (this.Renderer_2[j] != null)
				{
					this.Renderer_0[num++] = this.Renderer_2[j];
				}
			}
		}
		SSAA ssaa = this.SSAA;
		OpticSight currentOpticSight2 = this.OpticCameraManager.CurrentOpticSight;
		ssaa.SetLensRenderer((currentOpticSight2 != null) ? currentOpticSight2.LensRenderer : null, this.Renderer_1, this.Renderer_0);
		this.SSAA.UnityTAAJitterSamplesRepeatCount = 2;
	}

	// Token: 0x0600DCF5 RID: 56565 RVA: 0x00585698 File Offset: 0x00583898
	public void method_11()
	{
		this.ReflexController.RefreshReflexCmdBuffers();
		if (this.OpticCameraManager.CurrentOpticSight != null)
		{
			LODGroup component = this.OpticCameraManager.CurrentOpticSight.gameObject.GetComponentInParent<ScopePrefabCache>().gameObject.GetComponent<LODGroup>();
			if (this.Renderer_1 != null)
			{
				Array.Clear(this.Renderer_1, 0, this.Renderer_1.Length);
			}
			if (component == null)
			{
				this.Renderer_1 = new Renderer[0];
				return;
			}
			LOD[] lods = component.GetLODs();
			if (lods.Length != 0)
			{
				int num = 0;
				Renderer[] renderers = lods[0].renderers;
				for (int i = 0; i < renderers.Length; i++)
				{
					if (renderers[i] != null)
					{
						num++;
					}
				}
				if (num > 0)
				{
					if (this.Renderer_1 == null || this.Renderer_1.Length < num)
					{
						this.Renderer_1 = new Renderer[num];
					}
					num = 0;
					foreach (Renderer renderer in lods[0].renderers)
					{
						if (renderer != null)
						{
							this.Renderer_1[num++] = renderer;
						}
					}
				}
			}
		}
	}

	// Token: 0x0600DCF6 RID: 56566 RVA: 0x0020A326 File Offset: 0x00208526
	public void method_12(CollimatorSight sight)
	{
		this.SSAA.SetCollimatorRenderer(sight.isActiveAndEnabled ? sight.CollimatorMeshRenderer : null, sight.gameObject.GetInstanceID());
	}

	// Token: 0x0600DCF7 RID: 56567 RVA: 0x0020A34F File Offset: 0x0020854F
	public void method_13(CollimatorSight sight)
	{
		this.SSAA.DisableCollimatorRenderer(sight.gameObject.GetInstanceID());
	}

	// Token: 0x0600DCF8 RID: 56568 RVA: 0x005857BC File Offset: 0x005839BC
	public void SetAspectRatio(float division)
	{
		this.Camera.aspect = division;
		TextureMask textureMask;
		if (this.Camera.gameObject.TryGetComponent<TextureMask>(out textureMask) && textureMask.enabled)
		{
			textureMask.ApplySettings();
		}
	}

	// Token: 0x0600DCF9 RID: 56569 RVA: 0x0020A367 File Offset: 0x00208567
	public void SetSuperSampling(float sampling)
	{
		this.SSAA.Switch(sampling);
		this.ReflexController.RefreshReflexCmdBuffers();
	}

	// Token: 0x0600DCFA RID: 56570 RVA: 0x0020A380 File Offset: 0x00208580
	public void SetChromaticAberration(bool enabled)
	{
		this.ChromaticAberration_0.enabled = enabled;
	}

	// Token: 0x0600DCFB RID: 56571 RVA: 0x0020A38E File Offset: 0x0020858E
	public void SetNoise(bool useNoise)
	{
		this.PrismEffects_0.useNoise = useNoise;
	}

	// Token: 0x0600DCFC RID: 56572 RVA: 0x0020A39C File Offset: 0x0020859C
	public void EnableAutoExposure(bool flag)
	{
		this.PrismEffects_0.useExposure = flag;
	}

	// Token: 0x0600DCFD RID: 56573 RVA: 0x005857F8 File Offset: 0x005839F8
	public void SetOverallVisibility(float range)
	{
		this.Camera.farClipPlane = 10000f;
		float[] array = new float[32];
		for (int i = 0; i < this.Camera.layerCullDistances.Length; i++)
		{
			if (i != 28)
			{
				array[i] = range;
			}
			else
			{
				array[i] = 10000f;
			}
		}
		this.Camera.layerCullDistances = array;
	}

	// Token: 0x0600DCFE RID: 56574 RVA: 0x0020A3AA File Offset: 0x002085AA
	public void SetMipStreamingBufferSize(int size)
	{
		QualitySettings.asyncUploadBufferSize = size;
	}

	// Token: 0x0600DCFF RID: 56575 RVA: 0x0020A3B2 File Offset: 0x002085B2
	public void SetMipStreamingIOCount(int count)
	{
		QualitySettings.streamingMipmapsMaxFileIORequests = count;
	}

	// Token: 0x0600DD00 RID: 56576 RVA: 0x00585854 File Offset: 0x00583A54
	public void SetSSAO(ESSAOMode ssaoMode)
	{
		this.Hbao_0.enabled = (ssaoMode > ESSAOMode.Off);
		switch (ssaoMode)
		{
		case ESSAOMode.FastestPerformance:
			this.Hbao_0.ApplyPreset(HBAO_Core.Preset.FastestPerformance);
			break;
		case ESSAOMode.FastPerformance:
			this.Hbao_0.ApplyPreset(HBAO_Core.Preset.FastPerformance);
			break;
		case ESSAOMode.HighQuality:
			this.Hbao_0.ApplyPreset(HBAO_Core.Preset.HighQuality);
			break;
		case ESSAOMode.HighestQuality:
			this.Hbao_0.ApplyPreset(HBAO_Core.Preset.HighestQuality);
			break;
		case ESSAOMode.ColoredHighestQuality:
			this.Hbao_0.ApplyPreset(HBAO_Core.Preset.ColoredHighestQuality);
			break;
		}
		this.AmbientOcclusion_0.enabled = (ssaoMode > ESSAOMode.FastPerformance);
		this.AmbientOcclusion_0.settings.sampleCount = UnityStandardAssets.CinematicEffects.AmbientOcclusion.SampleCount.Low;
	}

	// Token: 0x0600DD01 RID: 56577 RVA: 0x0020A3BA File Offset: 0x002085BA
	public void SetSharpen(float strength)
	{
		this.Cc_Sharpen_0.strength = strength;
	}

	// Token: 0x0600DD02 RID: 56578 RVA: 0x005858F4 File Offset: 0x00583AF4
	public void SetSSR(ESSRMode ssrMode)
	{
		if (this.Camera == null)
		{
			Debug.LogError("The FPS camera was not created.");
			return;
		}
		ScreenSpaceReflections screenSpaceReflections;
		this.PostProcessVolume_0.profile.TryGetSettings<ScreenSpaceReflections>(out screenSpaceReflections);
		bool flag = ssrMode > ESSRMode.Off;
		screenSpaceReflections.enabled.value = flag;
		switch (ssrMode)
		{
		case ESSRMode.Low:
			screenSpaceReflections.preset.value = ScreenSpaceReflectionPreset.Low;
			break;
		case ESSRMode.Medium:
			screenSpaceReflections.preset.value = ScreenSpaceReflectionPreset.Medium;
			break;
		case ESSRMode.High:
			screenSpaceReflections.preset.value = ScreenSpaceReflectionPreset.High;
			break;
		case ESSRMode.Ultra:
			screenSpaceReflections.preset.value = ScreenSpaceReflectionPreset.High;
			break;
		}
		Shader.SetGlobalFloat("SSRenabled", flag ? 1f : 0f);
		if (this.OpticCameraManager.Camera != null)
		{
			this.OpticCameraManager.SetSSR(flag);
		}
	}

	// Token: 0x0600DD03 RID: 56579 RVA: 0x005859C8 File Offset: 0x00583BC8
	public bool GetSSREnabled()
	{
		ScreenSpaceReflections screenSpaceReflections;
		return !(this.Camera == null) && this.PostProcessVolume_0.profile.TryGetSettings<ScreenSpaceReflections>(out screenSpaceReflections) && screenSpaceReflections.enabled.value;
	}

	// Token: 0x0600DD04 RID: 56580 RVA: 0x00585A08 File Offset: 0x00583C08
	public void SetAntiAliasing(EAntialiasingMode quality, EDLSSMode dlssMode, EFSR2Mode fsr2Mode, EFSR3Mode fsr3Mode)
	{
		bool flag = dlssMode > EDLSSMode.Off;
		bool flag2 = fsr2Mode > EFSR2Mode.Off;
		bool flag3 = fsr3Mode > EFSR3Mode.Off;
		if (quality == EAntialiasingMode.FXAA)
		{
			this.PostProcessLayer_0.antialiasingMode = PostProcessLayer.Antialiasing.FastApproximateAntialiasing;
		}
		else
		{
			this.PostProcessLayer_0.antialiasingMode = PostProcessLayer.Antialiasing.None;
		}
		SSAAImpl ssaaimpl_ = this.Ssaaimpl_0;
		if (ssaaimpl_)
		{
			ssaaimpl_.EnableDLSS = false;
		}
		this.SSAA.UseJitter = (flag || flag2 || flag3);
		if (this.PostProcessLayer_0 == null)
		{
			this.method_3();
			return;
		}
		this.PostProcessLayer_0.enabled = true;
		bool flag4;
		if (!(flag4 = (flag || flag2 || flag3 || quality == EAntialiasingMode.TAA_High)) && quality != EAntialiasingMode.TAA_Low)
		{
			this.Camera.depthTextureMode &= ~DepthTextureMode.MotionVectors;
			if (Singleton<SharedGameSettingsClass>.Instantiated)
			{
				this.SetSuperSampling(Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.SuperSamplingFactor);
			}
			this.method_3();
			return;
		}
		if (flag4)
		{
			this.PostProcessLayer_0.SetHighQuality();
		}
		else
		{
			this.PostProcessLayer_0.SetLowQuality();
		}
		this.Camera.depthTextureMode |= DepthTextureMode.MotionVectors;
		this.PostProcessLayer_0.antialiasingMode = PostProcessLayer.Antialiasing.TemporalAntialiasing;
		if (flag2 || flag3)
		{
			this.PostProcessLayer_0.DisableTAAResolvePass(true);
		}
		if (flag)
		{
			this.PostProcessLayer_0.DisableTAAResolvePass(true);
			if (ssaaimpl_)
			{
				ssaaimpl_.DLSSQualityNext = GraphicsSettingsClass.GetDLSSQuality(dlssMode);
				ssaaimpl_.EnableDLSS = true;
				float num = ssaaimpl_.ComputeOptimalResamplingFactor(this.SSAA.GetOutputWidth(), this.SSAA.GetOutputHeight(), ssaaimpl_.DLSSQualityNext);
				this.SSAA.Switch(num);
				float x = Mathf.Log(num, 2f) - 1f;
				Vector4 value = new Vector4(x, 1f, 2f, 3f);
				Shader.SetGlobalVector(CameraClass.Int_0, value);
			}
		}
		else if (!flag2 && !flag3)
		{
			this.PostProcessLayer_0.DisableTAAResolvePass(false);
			if (Singleton<SharedGameSettingsClass>.Instantiated)
			{
				this.SetSuperSampling(Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.SuperSamplingFactor);
			}
		}
		this.method_3();
	}

	// Token: 0x0600DD05 RID: 56581 RVA: 0x0020A3C8 File Offset: 0x002085C8
	public void SetZBlur(bool enable)
	{
		this.DepthOfField_0.enabled = (enable && this.ApplyDovFovOnCamera);
	}

	// Token: 0x0600DD06 RID: 56582 RVA: 0x00585C04 File Offset: 0x00583E04
	public void SetDLSSPreset(EDLSSPreset preset)
	{
		if (this.Ssaaimpl_0 == null)
		{
			throw new NullReferenceException("_ssaaImpl is null");
		}
		DLSSWrapper.PresetController dlsspresetController = this.Ssaaimpl_0.GetDLSSPresetController();
		if (dlsspresetController.IsCreated && dlsspresetController.Get() != preset)
		{
			dlsspresetController.Set(preset);
		}
	}

	// Token: 0x0600DD07 RID: 56583 RVA: 0x00585C54 File Offset: 0x00583E54
	public void SetFSR(EFSRMode fsrMode)
	{
		if (fsrMode == EFSRMode.Off)
		{
			if (this.Ssaaimpl_0.UsesFSRUpscaler())
			{
				this.Ssaa_0.Switch(1f);
				this.VolumetricLightRenderer_0.Resolution = VolumetricLightRenderer.VolumtericResolution.Quarter;
			}
			this.Ssaaimpl_0.EnableFSR = false;
			this.method_3();
			return;
		}
		this.VolumetricLightRenderer_0.Resolution = VolumetricLightRenderer.VolumtericResolution.Half;
		this.Ssaaimpl_0.EnableDLSS = false;
		this.Ssaaimpl_0.EnableFSR3 = false;
		this.Ssaaimpl_0.EnableFSR2 = false;
		this.Ssaaimpl_0.EnableFSR = true;
		switch (fsrMode)
		{
		case EFSRMode.UltraQuality:
			this.Ssaa_0.Switch(0.77f);
			break;
		case EFSRMode.Quality:
			this.Ssaa_0.Switch(0.66f);
			break;
		case EFSRMode.Balanced:
			this.Ssaa_0.Switch(0.59f);
			break;
		case EFSRMode.Performance:
			this.Ssaa_0.Switch(0.5f);
			break;
		default:
			this.Ssaa_0.Switch(1f);
			break;
		}
		this.method_3();
	}

	// Token: 0x0600DD08 RID: 56584 RVA: 0x00585D54 File Offset: 0x00583F54
	public void SetFSR2(EFSR2Mode fsr2Mode)
	{
		if (fsr2Mode == EFSR2Mode.Off)
		{
			if (this.Ssaaimpl_0.UsesFSR2Upscaler())
			{
				this.Ssaa_0.Switch(1f);
				this.VolumetricLightRenderer_0.Resolution = VolumetricLightRenderer.VolumtericResolution.Quarter;
			}
			this.Ssaaimpl_0.EnableFSR2 = false;
			this.method_3();
			return;
		}
		this.VolumetricLightRenderer_0.Resolution = VolumetricLightRenderer.VolumtericResolution.Half;
		this.Ssaaimpl_0.EnableDLSS = false;
		this.Ssaaimpl_0.EnableFSR = false;
		this.Ssaaimpl_0.EnableFSR2 = true;
		this.Ssaaimpl_0.EnableFSR3 = false;
		switch (fsr2Mode)
		{
		case EFSR2Mode.Quality:
			this.Ssaa_0.Switch(0.6666667f);
			break;
		case EFSR2Mode.Balanced:
			this.Ssaa_0.Switch(0.58823526f);
			break;
		case EFSR2Mode.Performance:
			this.Ssaa_0.Switch(0.5f);
			break;
		case EFSR2Mode.UltraPerformance:
			this.Ssaa_0.Switch(0.33333334f);
			break;
		default:
			this.Ssaa_0.Switch(1f);
			break;
		}
		this.method_3();
	}

	// Token: 0x0600DD09 RID: 56585 RVA: 0x00585E54 File Offset: 0x00584054
	public void SetFSR3(EFSR3Mode fsr3Mode)
	{
		if (fsr3Mode == EFSR3Mode.Off)
		{
			if (this.Ssaaimpl_0.UsesFSR3Upscaler())
			{
				this.Ssaa_0.Switch(1f);
				this.VolumetricLightRenderer_0.Resolution = VolumetricLightRenderer.VolumtericResolution.Quarter;
			}
			this.Ssaaimpl_0.EnableFSR3 = false;
			this.method_3();
			return;
		}
		this.VolumetricLightRenderer_0.Resolution = VolumetricLightRenderer.VolumtericResolution.Half;
		this.Ssaaimpl_0.EnableDLSS = false;
		this.Ssaaimpl_0.EnableFSR = false;
		this.Ssaaimpl_0.EnableFSR2 = false;
		this.Ssaaimpl_0.EnableFSR3 = true;
		switch (fsr3Mode)
		{
		case EFSR3Mode.Quality:
			this.Ssaa_0.Switch(0.6666667f);
			break;
		case EFSR3Mode.Balanced:
			this.Ssaa_0.Switch(0.58823526f);
			break;
		case EFSR3Mode.Performance:
			this.Ssaa_0.Switch(0.5f);
			break;
		case EFSR3Mode.UltraPerformance:
			this.Ssaa_0.Switch(0.33333334f);
			break;
		default:
			this.Ssaa_0.Switch(1f);
			break;
		}
		this.method_3();
	}

	// Token: 0x0600DD0A RID: 56586 RVA: 0x00585F54 File Offset: 0x00584154
	public void Reset()
	{
		foreach (Action action in this.List_0)
		{
			action();
		}
		this.List_0.Clear();
		AudioListenerConsistencyManager instance = Singleton<AudioListenerConsistencyManager>.Instance;
		if (instance != null)
		{
			instance.Reset();
		}
		this.EffectsController = null;
		this.Flashlight = null;
		this.MeshHighlighter = null;
		this.VisorEffect = null;
		this.VisorSwitcher = null;
		this.NightVision = null;
		this.ThermalVision = null;
		this.InventoryBlur_0 = null;
		this.Ssaa_0 = null;
		this.Ssaaimpl_0 = null;
		CollimatorSight.OnCollimatorUpdated -= this.method_12;
		CollimatorSight.OnCollimatorDisabled -= this.method_13;
		this.OpticCameraManager.OnOpticEnabled -= this.method_10;
		this.OpticCameraManager.OnOpticDisabled -= this.method_8;
		this.OpticCameraManager.OnOpticTexturesAreChanged -= this.method_6;
		this.OpticCameraManager.Dispose();
		if (this.Camera == null)
		{
			return;
		}
		GClass972.SafeDestroy(this.Camera.gameObject);
		this.Camera = null;
	}

	// Token: 0x0600DD0B RID: 56587 RVA: 0x005860A4 File Offset: 0x005842A4
	public void method_14<T>() where T : Component
	{
		T component = this.Camera.GetComponent<T>();
		if (component == null)
		{
			return;
		}
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(component);
			return;
		}
		UnityEngine.Object.DestroyImmediate(component);
	}

	// Token: 0x0600DD0C RID: 56588 RVA: 0x0020A3E1 File Offset: 0x002085E1
	public void method_15()
	{
		this.Dispose();
	}

	// Token: 0x0600DD0D RID: 56589 RVA: 0x0020A3E9 File Offset: 0x002085E9
	public void Dispose()
	{
		this.Reset();
		this.action_1 = null;
		CameraClass.CameraClass = null;
	}

	// Token: 0x0600DD10 RID: 56592 RVA: 0x0020A450 File Offset: 0x00208650
	[CompilerGenerated]
	public void method_16()
	{
		this.PostFX.OnAfterDestroy -= this.method_15;
	}

	// Token: 0x0600DD11 RID: 56593 RVA: 0x0020A469 File Offset: 0x00208669
	[CompilerGenerated]
	public void method_17(float x)
	{
		this.VisorEffect.SetIntensity(x);
	}

	// Token: 0x0600DD12 RID: 56594 RVA: 0x0020A477 File Offset: 0x00208677
	[CompilerGenerated]
	public void method_18(int x)
	{
		this.method_4(x, 50, 75);
	}

	// Token: 0x0400A838 RID: 43064
	[NonSerialized]
	public static CameraClass CameraClass = null;

	// Token: 0x0400A839 RID: 43065
	public const string CAMERA_NAME = "FPS Camera";

	// Token: 0x0400A83A RID: 43066
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_DLSSParams");

	// Token: 0x0400A83B RID: 43067
	[CompilerGenerated]
	[NonSerialized]
	public GClass3687 Gclass3687_0;

	// Token: 0x0400A83C RID: 43068
	[CompilerGenerated]
	[NonSerialized]
	public EffectsController EffectsController_0;

	// Token: 0x0400A83D RID: 43069
	[CompilerGenerated]
	[NonSerialized]
	public HideoutCameraFlashlight HideoutCameraFlashlight_0;

	// Token: 0x0400A83E RID: 43070
	[CompilerGenerated]
	[NonSerialized]
	public HighLightMesh HighLightMesh_0;

	// Token: 0x0400A83F RID: 43071
	[CompilerGenerated]
	[NonSerialized]
	public VisorEffect VisorEffect_0;

	// Token: 0x0400A840 RID: 43072
	[CompilerGenerated]
	[NonSerialized]
	public HysteresisFilter HysteresisFilter_0;

	// Token: 0x0400A841 RID: 43073
	[CompilerGenerated]
	[NonSerialized]
	public NightVision NightVision_0;

	// Token: 0x0400A842 RID: 43074
	[CompilerGenerated]
	[NonSerialized]
	public ThermalVision ThermalVision_0;

	// Token: 0x0400A843 RID: 43075
	[CompilerGenerated]
	[NonSerialized]
	public GradingPostFX GradingPostFX_0;

	// Token: 0x0400A844 RID: 43076
	[CompilerGenerated]
	private Action<float> action_0;

	// Token: 0x0400A845 RID: 43077
	[CompilerGenerated]
	[NonSerialized]
	public Camera Camera_0;

	// Token: 0x0400A846 RID: 43078
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x0400A847 RID: 43079
	[CompilerGenerated]
	private Action<int> action_2;

	// Token: 0x0400A848 RID: 43080
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A849 RID: 43081
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400A84A RID: 43082
	public readonly GClass3692 ReflexController = new GClass3692();

	// Token: 0x0400A84B RID: 43083
	public const float OpticsFov = 35f;

	// Token: 0x0400A84C RID: 43084
	public const float AimDeltaFov = 15f;

	// Token: 0x0400A84D RID: 43085
	[NonSerialized]
	public CameraLodBiasController CameraLodBiasController_0;

	// Token: 0x0400A84E RID: 43086
	[NonSerialized]
	public PostProcessVolume PostProcessVolume_0;

	// Token: 0x0400A84F RID: 43087
	[NonSerialized]
	public UnityStandardAssets.ImageEffects.DepthOfField DepthOfField_0;

	// Token: 0x0400A850 RID: 43088
	[NonSerialized]
	public PostProcessLayer PostProcessLayer_0;

	// Token: 0x0400A851 RID: 43089
	[NonSerialized]
	public CC_Sharpen Cc_Sharpen_0;

	// Token: 0x0400A852 RID: 43090
	[NonSerialized]
	public HBAO Hbao_0;

	// Token: 0x0400A853 RID: 43091
	[NonSerialized]
	public UnityStandardAssets.CinematicEffects.AmbientOcclusion AmbientOcclusion_0;

	// Token: 0x0400A854 RID: 43092
	[NonSerialized]
	public PrismEffects PrismEffects_0;

	// Token: 0x0400A855 RID: 43093
	[NonSerialized]
	public global::ChromaticAberration ChromaticAberration_0;

	// Token: 0x0400A856 RID: 43094
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400A857 RID: 43095
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x0400A858 RID: 43096
	[NonSerialized]
	public InventoryBlur InventoryBlur_0;

	// Token: 0x0400A859 RID: 43097
	[NonSerialized]
	public SSAA Ssaa_0;

	// Token: 0x0400A85A RID: 43098
	[NonSerialized]
	public SSAAImpl Ssaaimpl_0;

	// Token: 0x0400A85B RID: 43099
	[NonSerialized]
	public bool? Nullable_0;

	// Token: 0x0400A85C RID: 43100
	[NonSerialized]
	public VolumetricLightRenderer VolumetricLightRenderer_0;

	// Token: 0x0400A85D RID: 43101
	[NonSerialized]
	public StreamingController StreamingController_0;

	// Token: 0x0400A85E RID: 43102
	[NonSerialized]
	public VRamUsageWrapper VramUsageWrapper_0;

	// Token: 0x0400A85F RID: 43103
	[NonSerialized]
	public List<Action> List_0 = new List<Action>();

	// Token: 0x0400A860 RID: 43104
	[NonSerialized]
	public Renderer[] Renderer_0;

	// Token: 0x0400A861 RID: 43105
	[NonSerialized]
	public Renderer[] Renderer_1;

	// Token: 0x0400A862 RID: 43106
	[NonSerialized]
	public Renderer[] Renderer_2;

	// Token: 0x0200331B RID: 13083
	public interface GInterface465
	{
		// Token: 0x1700331F RID: 13087
		// (get) Token: 0x0601470F RID: 83727
		[CanBeNull]
		Camera CameraPrefab { get; }

		// Token: 0x17003320 RID: 13088
		// (get) Token: 0x06014710 RID: 83728
		[CanBeNull]
		PrismPreset PrismPresetPrefab { get; }

		// Token: 0x17003321 RID: 13089
		// (get) Token: 0x06014711 RID: 83729
		[CanBeNull]
		PostProcessProfile PostProcessProfilePrefab { get; }
	}

	// Token: 0x0200331C RID: 13084
	[CompilerGenerated]
	[Serializable]
	public class Class2638
	{
		// Token: 0x06014714 RID: 83732 RVA: 0x00256182 File Offset: 0x00254382
		public bool method_0(OcclusionCullingSwitcher switcher)
		{
			return switcher.HasEntered;
		}

		// Token: 0x06014715 RID: 83733 RVA: 0x006EDEA4 File Offset: 0x006EC0A4
		public bool method_1(AudioSource t)
		{
			Component component;
			return !t.TryGetComponent(typeof(ISoundPlayer), out component);
		}

		// Token: 0x04011184 RID: 70020
		public static readonly CameraClass.Class2638 class2638_0 = new CameraClass.Class2638();

		// Token: 0x04011185 RID: 70021
		public static Func<OcclusionCullingSwitcher, bool> func_0;

		// Token: 0x04011186 RID: 70022
		public static Func<AudioSource, bool> func_1;
	}
}
