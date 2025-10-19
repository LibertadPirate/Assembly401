using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using BSG.CameraEffects;
using Comfort.Common;
using EFT;
using EFT.CameraControl;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02001C85 RID: 7301
public class GClass3687 : IDisposable
{
	// Token: 0x1700266C RID: 9836
	// (get) Token: 0x0600DD13 RID: 56595 RVA: 0x0020A484 File Offset: 0x00208684
	public int OpticRenderResolution
	{
		get
		{
			return this.OpticFinalResolution;
		}
	}

	// Token: 0x1700266D RID: 9837
	// (get) Token: 0x0600DD14 RID: 56596 RVA: 0x0020A48C File Offset: 0x0020868C
	public int OpticNextRenderResolution
	{
		get
		{
			return this.OpticFinalResolution;
		}
	}

	// Token: 0x1700266E RID: 9838
	// (get) Token: 0x0600DD15 RID: 56597 RVA: 0x0020A494 File Offset: 0x00208694
	public OpticComponentUpdater Updater
	{
		get
		{
			return this.OpticComponentUpdater_0;
		}
	}

	// Token: 0x140003A6 RID: 934
	// (add) Token: 0x0600DD16 RID: 56598 RVA: 0x005860EC File Offset: 0x005842EC
	// (remove) Token: 0x0600DD17 RID: 56599 RVA: 0x00586124 File Offset: 0x00584324
	public event Action OnOpticEnabled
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

	// Token: 0x140003A7 RID: 935
	// (add) Token: 0x0600DD18 RID: 56600 RVA: 0x0058615C File Offset: 0x0058435C
	// (remove) Token: 0x0600DD19 RID: 56601 RVA: 0x00586194 File Offset: 0x00584394
	public event Action OnOpticDisabled
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140003A8 RID: 936
	// (add) Token: 0x0600DD1A RID: 56602 RVA: 0x005861CC File Offset: 0x005843CC
	// (remove) Token: 0x0600DD1B RID: 56603 RVA: 0x00586204 File Offset: 0x00584404
	public event Action<Texture, Texture> OnOpticTexturesAreChanged
	{
		[CompilerGenerated]
		add
		{
			Action<Texture, Texture> action = this.action_3;
			Action<Texture, Texture> action2;
			do
			{
				action2 = action;
				Action<Texture, Texture> value2 = (Action<Texture, Texture>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Texture, Texture>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Texture, Texture> action = this.action_3;
			Action<Texture, Texture> action2;
			do
			{
				action2 = action;
				Action<Texture, Texture> value2 = (Action<Texture, Texture>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Texture, Texture>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700266F RID: 9839
	// (get) Token: 0x0600DD1C RID: 56604 RVA: 0x0020A49C File Offset: 0x0020869C
	// (set) Token: 0x0600DD1D RID: 56605 RVA: 0x0020A4A4 File Offset: 0x002086A4
	public Camera Camera { get; set; }

	// Token: 0x17002670 RID: 9840
	// (get) Token: 0x0600DD1E RID: 56606 RVA: 0x0020A4AD File Offset: 0x002086AD
	public bool Boolean_0
	{
		get
		{
			return this.CurrentOpticSight != null;
		}
	}

	// Token: 0x17002671 RID: 9841
	// (get) Token: 0x0600DD1F RID: 56607 RVA: 0x0020A4BB File Offset: 0x002086BB
	// (set) Token: 0x0600DD20 RID: 56608 RVA: 0x0020A4C3 File Offset: 0x002086C3
	public OpticSight CurrentOpticSight { get; set; }

	// Token: 0x17002672 RID: 9842
	// (get) Token: 0x0600DD21 RID: 56609 RVA: 0x0020A4CC File Offset: 0x002086CC
	// (set) Token: 0x0600DD22 RID: 56610 RVA: 0x0020A4D4 File Offset: 0x002086D4
	public NightVision NightVision { get; set; }

	// Token: 0x17002673 RID: 9843
	// (get) Token: 0x0600DD23 RID: 56611 RVA: 0x0020A4DD File Offset: 0x002086DD
	// (set) Token: 0x0600DD24 RID: 56612 RVA: 0x0020A4E5 File Offset: 0x002086E5
	public OpticRetrice OpticRetrice { get; set; }

	// Token: 0x0600DD25 RID: 56613 RVA: 0x0058623C File Offset: 0x0058443C
	public void Init()
	{
		if (this.Camera != null)
		{
			UnityEngine.Object.Destroy(this.Camera.gameObject);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(GClass861.Load("BaseOpticCamera") as GameObject);
		gameObject.tag = "OpticCamera";
		this.Camera = gameObject.GetComponent<Camera>();
		this.Camera.gameObject.SetActive(false);
		this.NightVision = gameObject.GetComponent<NightVision>();
		this.OpticComponentUpdater_0 = gameObject.GetComponent<OpticComponentUpdater>();
		this.PostProcessVolume_0 = gameObject.GetComponent<PostProcessVolume>();
		this.PostProcessLayer_0 = gameObject.GetComponent<PostProcessLayer>();
		if (this.PostProcessLayer_0 != null)
		{
			this.PostProcessLayer_0.computeAutoExposure = false;
		}
		this.OpticRetrice = gameObject.GetComponent<OpticRetrice>();
		this.Camera.SortCommandBuffers(CameraEvent.BeforeImageEffects);
		this.StreamingController_0 = gameObject.GetComponent<StreamingController>();
		if (this.StreamingController_0 == null)
		{
			this.StreamingController_0 = gameObject.AddComponent<StreamingController>();
		}
		if (Singleton<SharedGameSettingsClass>.Instantiated)
		{
			SharedGameSettingsClass.GClass2390<GraphicsSettingsClass, GameGraphicsClass> graphics = Singleton<SharedGameSettingsClass>.Instance.Graphics;
			this.StreamingController_0.streamingMipmapBias = (float)GraphicsSettingsClass.TextureQualityToMipBias(graphics.Settings.TextureQuality);
		}
		this.SetResolution(this.OpticFinalResolution);
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = OpticSight.OpticSightState.Bind(new Action<OpticSight.GStruct432>(this.method_0));
		this.ThermalVision_0 = gameObject.GetComponent<ThermalVision>();
		if (!this.Boolean_0)
		{
			this.Coroutine_0 = StaticManager.BeginCoroutine(this.method_1());
		}
	}

	// Token: 0x0600DD26 RID: 56614 RVA: 0x005863C0 File Offset: 0x005845C0
	public void SetResolution(int resolution)
	{
		this.OpticFinalResolution = resolution;
		if (this.RenderTexture_0 != null)
		{
			this.RenderTexture_0.Release();
			GClass972.SafeDestroy(this.RenderTexture_0);
		}
		RenderTextureFormat format = this.Camera.allowHDR ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
		this.RenderTexture_0 = new RenderTexture(this.OpticFinalResolution, this.OpticFinalResolution, 24, format, RenderTextureReadWrite.Default);
		this.RenderTexture_0.autoGenerateMips = false;
		this.RenderTexture_0.useMipMap = false;
		this.RenderTexture_0.name = "SSAAOpticCurrent";
		this.RenderTexture_0.Create();
		this.Camera.targetTexture = this.RenderTexture_0;
		Shader.SetGlobalTexture(GClass3687.Int_0, this.RenderTexture_0);
	}

	// Token: 0x0600DD27 RID: 56615 RVA: 0x0058647C File Offset: 0x0058467C
	public void SetSSR(bool ssrEnabled)
	{
		ScreenSpaceReflections screenSpaceReflections;
		this.PostProcessVolume_0.profile.TryGetSettings<ScreenSpaceReflections>(out screenSpaceReflections);
		screenSpaceReflections.enabled.value = ssrEnabled;
	}

	// Token: 0x0600DD28 RID: 56616 RVA: 0x0020A4EE File Offset: 0x002086EE
	public void method_0(OpticSight.GStruct432 sightStatus)
	{
		if (sightStatus.IsEnabled)
		{
			this.method_2(sightStatus.OpticSight);
			return;
		}
		this.method_3(sightStatus.OpticSight);
	}

	// Token: 0x0600DD29 RID: 56617 RVA: 0x0020A511 File Offset: 0x00208711
	public IEnumerator method_1()
	{
		GClass3687.Class2640 @class = new GClass3687.Class2640(0);
		@class.gclass3687_0 = this;
		return @class;
	}

	// Token: 0x0600DD2A RID: 56618 RVA: 0x005864A8 File Offset: 0x005846A8
	public void method_2(OpticSight opticSight)
	{
		if (this.Boolean_0)
		{
			this.method_3(this.CurrentOpticSight);
		}
		this.CurrentOpticSight = opticSight;
		if (opticSight.CameraData != null)
		{
			this.OpticRetrice.SetOpticSight(opticSight);
			this.OpticComponentUpdater_0.CopyComponentFromOptic(opticSight);
		}
		if (this.Camera != null)
		{
			this.Camera.gameObject.SetActive(true);
		}
		if (this.Coroutine_0 != null)
		{
			StaticManager.KillCoroutine(ref this.Coroutine_0);
		}
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600DD2B RID: 56619 RVA: 0x0020A520 File Offset: 0x00208720
	public void AttachToCamera(Camera camera)
	{
		this.OpticComponentUpdater_0.SetPivot(camera.transform);
		if (this.Camera != null)
		{
			this.Camera.gameObject.SetActive(true);
		}
	}

	// Token: 0x0600DD2C RID: 56620 RVA: 0x00586534 File Offset: 0x00584734
	public void method_3(OpticSight opticSight)
	{
		if (this.CurrentOpticSight != opticSight)
		{
			return;
		}
		this.CurrentOpticSight = null;
		this.OpticRetrice.SetOpticSight(null);
		if (this.Camera != null)
		{
			this.Camera.gameObject.SetActive(false);
		}
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600DD2D RID: 56621 RVA: 0x00586594 File Offset: 0x00584794
	public void Dispose()
	{
		if (this.Coroutine_0 != null)
		{
			StaticManager.KillCoroutine(ref this.Coroutine_0);
		}
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
		if (this.Camera != null)
		{
			GClass972.SafeDestroy(this.Camera.gameObject);
		}
		if (this.RenderTexture_0 == null)
		{
			return;
		}
		this.RenderTexture_0.Release();
		GClass972.SafeDestroy(this.RenderTexture_0);
		this.RenderTexture_0 = null;
	}

	// Token: 0x0400A863 RID: 43107
	public int OpticFinalResolution = 1024;

	// Token: 0x0400A864 RID: 43108
	[NonSerialized]
	public OpticComponentUpdater OpticComponentUpdater_0;

	// Token: 0x0400A865 RID: 43109
	[NonSerialized]
	public StreamingController StreamingController_0;

	// Token: 0x0400A866 RID: 43110
	[NonSerialized]
	public PostProcessVolume PostProcessVolume_0;

	// Token: 0x0400A867 RID: 43111
	[NonSerialized]
	public PostProcessLayer PostProcessLayer_0;

	// Token: 0x0400A868 RID: 43112
	[NonSerialized]
	public ThermalVision ThermalVision_0;

	// Token: 0x0400A869 RID: 43113
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x0400A86A RID: 43114
	[NonSerialized]
	public Action Action_0;

	// Token: 0x0400A86B RID: 43115
	[NonSerialized]
	public RenderTexture RenderTexture_0;

	// Token: 0x0400A86C RID: 43116
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x0400A86D RID: 43117
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x0400A86E RID: 43118
	[CompilerGenerated]
	private Action<Texture, Texture> action_3;

	// Token: 0x0400A86F RID: 43119
	[CompilerGenerated]
	[NonSerialized]
	public Camera Camera_0;

	// Token: 0x0400A870 RID: 43120
	[CompilerGenerated]
	[NonSerialized]
	public OpticSight OpticSight_0;

	// Token: 0x0400A871 RID: 43121
	[CompilerGenerated]
	[NonSerialized]
	public NightVision NightVision_0;

	// Token: 0x0400A872 RID: 43122
	[CompilerGenerated]
	[NonSerialized]
	public OpticRetrice OpticRetrice_0;

	// Token: 0x0400A873 RID: 43123
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_CamTex");
}
