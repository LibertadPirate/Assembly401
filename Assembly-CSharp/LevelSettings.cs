using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Settings.Graphics;
using EFT.SpeedTree;
using EFT.Weather;
using Prism.Utils;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000778 RID: 1912
[AddComponentMenu("Scripts/Game/Components/LevelSettings")]
public class LevelSettings : MonoBehaviour, CameraClass.GInterface465
{
	// Token: 0x170009EC RID: 2540
	// (get) Token: 0x06003F95 RID: 16277 RVA: 0x001A1EDD File Offset: 0x001A00DD
	public Camera CameraPrefab
	{
		get
		{
			return this.CameraPrefab;
		}
	}

	// Token: 0x170009ED RID: 2541
	// (get) Token: 0x06003F96 RID: 16278 RVA: 0x001A1EE5 File Offset: 0x001A00E5
	public PrismPreset PrismPresetPrefab
	{
		get
		{
			return this.PrismPresetPrefab;
		}
	}

	// Token: 0x170009EE RID: 2542
	// (get) Token: 0x06003F97 RID: 16279 RVA: 0x001A1EED File Offset: 0x001A00ED
	public PostProcessProfile PostProcessProfilePrefab
	{
		get
		{
			return this.PostProcessProfilePrefab;
		}
	}

	// Token: 0x170009EF RID: 2543
	// (get) Token: 0x06003F98 RID: 16280 RVA: 0x001A1EF5 File Offset: 0x001A00F5
	// (set) Token: 0x06003F99 RID: 16281 RVA: 0x001A1EFD File Offset: 0x001A00FD
	public AmbientType AmbientType { get; set; }

	// Token: 0x170009F0 RID: 2544
	// (get) Token: 0x06003F9A RID: 16282 RVA: 0x0036A870 File Offset: 0x00368A70
	public bool isTaaHighEnabled
	{
		get
		{
			if (!Singleton<SharedGameSettingsClass>.Instantiated)
			{
				return false;
			}
			GraphicsSettingsClass settings = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings;
			return settings.IsTaaHigh() || settings.IsDLSSEnabled();
		}
	}

	// Token: 0x170009F1 RID: 2545
	// (get) Token: 0x06003F9B RID: 16283 RVA: 0x001A1F06 File Offset: 0x001A0106
	public Vector3 NorthVector
	{
		get
		{
			return Quaternion.Euler(0f, this.NorthDirection, 0f) * Vector3.forward;
		}
	}

	// Token: 0x170009F2 RID: 2546
	// (get) Token: 0x06003F9C RID: 16284 RVA: 0x001A1F27 File Offset: 0x001A0127
	public float NorthDirection
	{
		get
		{
			return this._northDirection;
		}
	}

	// Token: 0x06003F9D RID: 16285 RVA: 0x001A1F2F File Offset: 0x001A012F
	public void Awake()
	{
		Singleton<LevelSettings>.Create(this);
		this.ApplySettings();
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_0));
	}

	// Token: 0x06003F9E RID: 16286 RVA: 0x0036A8A8 File Offset: 0x00368AA8
	public void OnPostLoadingScene()
	{
		this.ienumerable_0 = LocationScene.GetAllObjects<TreeWind>(false);
		this.ApplySettings();
		this.ApplyTreeWindSettings();
		this.action_0 = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.AntiAliasing.Bind(new Action<EAntialiasingMode>(this.method_4));
		AirdropManagerClass airdropManager = new AirdropManagerClass();
		Singleton<GameWorld>.Instance.SynchronizableObjectLogicProcessor.method_0(airdropManager, null);
		Singleton<GameWorld>.Instance.SynchronizableObjectLogicProcessor.AirdropManager.Init(false);
	}

	// Token: 0x06003F9F RID: 16287 RVA: 0x001A1F5D File Offset: 0x001A015D
	public void OnDestroy()
	{
		this.method_3();
		Singleton<LevelSettings>.Release(this);
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_0));
	}

	// Token: 0x06003FA0 RID: 16288 RVA: 0x0036A924 File Offset: 0x00368B24
	public void ApplySettings()
	{
		if (Singleton<SharedGameSettingsClass>.Instantiated)
		{
			Singleton<SharedGameSettingsClass>.Instance.Graphics.Controller.RefreshStreamingMemoryBudget(this.MaxMapTextureMemory, null);
		}
		RenderSettings.ambientMode = this.AmbientMode;
		RenderSettings.ambientEquatorColor = this.EquatorColor;
		RenderSettings.ambientGroundColor = this.GroundColor;
		RenderSettings.ambientSkyColor = this.SkyColor;
		RenderSettings.ambientLight = this.SkyColor;
		RenderSettings.ambientIntensity = this.AmbientIntensity;
		RenderSettings.fog = this.fog;
		RenderSettings.fogColor = this.fogColor;
		RenderSettings.fogDensity = this.fogDensity;
		RenderSettings.fogEndDistance = this.fogEndDistance;
		RenderSettings.fogMode = this.fogMode;
		RenderSettings.fogStartDistance = this.fogStartDistance;
		RenderSettings.skybox = this.skybox;
		Shader.SetGlobalFloat(LevelSettings.int_0, this.DirectionLightShadowForUnshadowedShaders);
		Shader.SetGlobalFloat(LevelSettings.int_1, this.LyingWater);
		Shader.SetGlobalColor(LevelSettings.int_3, this._minSmokeAmbientColor);
		Shader.SetGlobalColor(LevelSettings.int_2, Color.clear);
		Shader.SetGlobalFloat(LevelSettings.int_4, this.SSRFactor);
	}

	// Token: 0x06003FA1 RID: 16289 RVA: 0x0036AA3C File Offset: 0x00368C3C
	public void GetSceneParameters()
	{
		this.AmbientMode = RenderSettings.ambientMode;
		this.EquatorColor = RenderSettings.ambientEquatorColor;
		this.GroundColor = RenderSettings.ambientGroundColor;
		this.SkyColor = RenderSettings.ambientSkyColor;
		if (this.AmbientMode == AmbientMode.Flat)
		{
			this.SkyColor = RenderSettings.ambientLight;
		}
		this.AmbientIntensity = RenderSettings.ambientIntensity;
		this.fog = RenderSettings.fog;
		this.fogColor = RenderSettings.fogColor;
		this.fogDensity = RenderSettings.fogDensity;
		this.fogEndDistance = RenderSettings.fogEndDistance;
		this.fogMode = RenderSettings.fogMode;
		this.fogStartDistance = RenderSettings.fogStartDistance;
		this.skybox = RenderSettings.skybox;
	}

	// Token: 0x06003FA2 RID: 16290 RVA: 0x0036AAE4 File Offset: 0x00368CE4
	public void method_0(Camera cam)
	{
		if (Singleton<LevelSettings>.Instance != this)
		{
			return;
		}
		AmbientType ambientType = this.AmbientType;
		if (ambientType == AmbientType.Default)
		{
			RenderSettings.ambientMode = this.AmbientMode;
			RenderSettings.ambientEquatorColor = this.EquatorColor;
			RenderSettings.ambientGroundColor = this.GroundColor;
			RenderSettings.ambientSkyColor = this.SkyColor;
			RenderSettings.ambientLight = this.SkyColor;
			RenderSettings.ambientIntensity = this.AmbientIntensity;
			return;
		}
		if (ambientType != AmbientType.NightVision)
		{
			return;
		}
		RenderSettings.ambientEquatorColor = this.NightVisionEquatorColor;
		RenderSettings.ambientGroundColor = this.NightVisionGroundColor;
		RenderSettings.ambientSkyColor = this.NightVisionSkyColor;
		RenderSettings.ambientLight = this.NightVisionSkyColor;
		RenderSettings.ambientIntensity = this.NightVisionAmbientIntensity;
	}

	// Token: 0x06003FA3 RID: 16291 RVA: 0x001A1F8B File Offset: 0x001A018B
	public void method_1()
	{
		this.method_2();
	}

	// Token: 0x06003FA4 RID: 16292 RVA: 0x0036AB88 File Offset: 0x00368D88
	public void method_2()
	{
		if (!this.ienumerable_0.Any<TreeWind>())
		{
			this.method_3();
			return;
		}
		foreach (TreeWind treeWind in this.ienumerable_0)
		{
			if (!(treeWind == null) && treeWind.hideFlags != HideFlags.NotEditable && treeWind.hideFlags != HideFlags.HideAndDontSave)
			{
				LODGroup component = treeWind.transform.parent.GetComponent<LODGroup>();
				bool flag = false;
				bool flag2 = false;
				if (component != null)
				{
					LOD[] lods = component.GetLODs();
					Renderer renderer = (lods.Length != 0) ? lods[0].renderers[0] : null;
					Renderer renderer2 = (lods.Length > 1) ? lods[1].renderers[0] : null;
					flag = (renderer != null && !(renderer is BillboardRenderer) && renderer.gameObject == treeWind.gameObject);
					flag2 = (renderer2 != null && !(renderer2 is BillboardRenderer) && renderer2.gameObject == treeWind.gameObject);
				}
				if (flag || flag2)
				{
					treeWind.SetDrawMotionVectors(this.isTaaHighEnabled);
				}
			}
		}
	}

	// Token: 0x06003FA5 RID: 16293 RVA: 0x001A1F93 File Offset: 0x001A0193
	public void method_3()
	{
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		this.action_0 = null;
	}

	// Token: 0x06003FA6 RID: 16294 RVA: 0x0036ACE0 File Offset: 0x00368EE0
	public void ApplyTreeWindSettings()
	{
		Dictionary<TreeWind.Settings, MaterialPropertyBlock> dictionary = new Dictionary<TreeWind.Settings, MaterialPropertyBlock>(TreeWind.Settings.SettingsComparer);
		using (GClass4062.BeginSampleWithToken("ApplyTreeWindSettings fill", "ApplyTreeWindSettings"))
		{
			int num = 0;
			TreeWind.Settings[] array = LocationScene.GetAll<TreeWind.Settings>().ToArray<TreeWind.Settings>();
			foreach (TreeWind.Settings settings in array)
			{
				dictionary[settings] = TreeWind.CreateMaterialPropertyBlock(settings.BaseMinWindData, settings.BaseMaxWindData, settings.MinWindData, settings.MaxWindData, num);
				num++;
			}
			if (WeatherController.Instance != null && WeatherController.Instance.WindController != null)
			{
				WeatherController.Instance.WindController.SetWind(array);
			}
		}
		using (GClass4062.BeginSampleWithToken("ApplyTreeWindSettings apply", "ApplyTreeWindSettings"))
		{
			foreach (TreeWind treeWind in this.ienumerable_0)
			{
				MaterialPropertyBlock mpb;
				dictionary.TryGetValue(treeWind.settings, out mpb);
				treeWind.Init(mpb);
			}
		}
	}

	// Token: 0x06003FA9 RID: 16297 RVA: 0x001A1FAD File Offset: 0x001A01AD
	[CompilerGenerated]
	public void method_4(EAntialiasingMode x)
	{
		this.method_1();
	}

	// Token: 0x040033BF RID: 13247
	public Camera CameraPrefab;

	// Token: 0x040033C0 RID: 13248
	public PrismPreset PrismPresetPrefab;

	// Token: 0x040033C1 RID: 13249
	public PostProcessProfile PostProcessProfilePrefab;

	// Token: 0x040033C2 RID: 13250
	public Material skybox;

	// Token: 0x040033C3 RID: 13251
	public Bounds RainBounds = new Bounds(Vector3.zero, new Vector3(1000f, 220f, 1000f));

	// Token: 0x040033C4 RID: 13252
	[Header("Ambient")]
	public AmbientMode AmbientMode = AmbientMode.Flat;

	// Token: 0x040033C5 RID: 13253
	public Color SkyColor = Color.black;

	// Token: 0x040033C6 RID: 13254
	public Color EquatorColor = new Color(0.6039216f, 0.63529414f, 0.6509804f);

	// Token: 0x040033C7 RID: 13255
	public Color GroundColor = new Color(0.6039216f, 0.63529414f, 0.6509804f);

	// Token: 0x040033C8 RID: 13256
	public float AmbientIntensity;

	// Token: 0x040033C9 RID: 13257
	[Header("NightVisionAmbient")]
	public Color NightVisionSkyColor = Color.black;

	// Token: 0x040033CA RID: 13258
	public Color NightVisionEquatorColor = Color.black;

	// Token: 0x040033CB RID: 13259
	public Color NightVisionGroundColor = Color.black;

	// Token: 0x040033CC RID: 13260
	public float NightVisionAmbientIntensity;

	// Token: 0x040033CD RID: 13261
	[Space]
	[SerializeField]
	private Color _minSmokeAmbientColor = Color.clear;

	// Token: 0x040033CE RID: 13262
	public float SSRFactor = 1f;

	// Token: 0x040033CF RID: 13263
	[Header("Fog")]
	public bool fog;

	// Token: 0x040033D0 RID: 13264
	public Color fogColor;

	// Token: 0x040033D1 RID: 13265
	public float fogDensity;

	// Token: 0x040033D2 RID: 13266
	public float fogEndDistance;

	// Token: 0x040033D3 RID: 13267
	public FogMode fogMode;

	// Token: 0x040033D4 RID: 13268
	public float fogStartDistance;

	// Token: 0x040033D5 RID: 13269
	[Header("Sun")]
	public Color SunColor = new Color32(byte.MaxValue, 209, 145, byte.MaxValue);

	// Token: 0x040033D6 RID: 13270
	public float SunScratchesIntensity = 6f;

	// Token: 0x040033D7 RID: 13271
	public float SunShaftsIntensity = 0.2f;

	// Token: 0x040033D8 RID: 13272
	public float SunShaftsDensity = 0.15f;

	// Token: 0x040033D9 RID: 13273
	public bool SunLensFlares = true;

	// Token: 0x040033DA RID: 13274
	public bool SunBackGroung = true;

	// Token: 0x040033DB RID: 13275
	public float LyingWater;

	// Token: 0x040033DC RID: 13276
	[Range(0f, 1f)]
	public float DirectionLightShadowForUnshadowedShaders;

	// Token: 0x040033DD RID: 13277
	[Header("Scattering")]
	[Range(0f, 1f)]
	public float HeightFalloff = 0.029f;

	// Token: 0x040033DE RID: 13278
	public float ZeroLevel = -78.64f;

	// Token: 0x040033DF RID: 13279
	private static readonly int int_0 = Shader.PropertyToID("_DirectionLightShadow");

	// Token: 0x040033E0 RID: 13280
	private static readonly int int_1 = Shader.PropertyToID("_WaterLevel");

	// Token: 0x040033E1 RID: 13281
	private static readonly int int_2 = Shader.PropertyToID("_TopHorizontSkyColor");

	// Token: 0x040033E2 RID: 13282
	private static readonly int int_3 = Shader.PropertyToID("_MinAmbientColor");

	// Token: 0x040033E3 RID: 13283
	private static readonly int int_4 = Shader.PropertyToID("_SSRFactor");

	// Token: 0x040033E4 RID: 13284
	[Header("Compass")]
	[SerializeField]
	[Range(0f, 360f)]
	private float _northDirection;

	// Token: 0x040033E5 RID: 13285
	[SerializeField]
	public Vector4 MaxMapTextureMemory = new Vector4(1024f, 1024f, 1024f, 1024f);

	// Token: 0x040033E6 RID: 13286
	[CompilerGenerated]
	private AmbientType ambientType_0;

	// Token: 0x040033E7 RID: 13287
	private Action action_0;

	// Token: 0x040033E8 RID: 13288
	private IEnumerable<TreeWind> ienumerable_0 = new List<TreeWind>();

	// Token: 0x040033E9 RID: 13289
	private Color color_0;

	// Token: 0x040033EA RID: 13290
	private float float_0;

	// Token: 0x040033EB RID: 13291
	private bool bool_0;

	// Token: 0x040033EC RID: 13292
	private Color color_1;

	// Token: 0x040033ED RID: 13293
	private float float_1;

	// Token: 0x040033EE RID: 13294
	private float float_2;

	// Token: 0x040033EF RID: 13295
	private FogMode fogMode_0;

	// Token: 0x040033F0 RID: 13296
	private float float_3;

	// Token: 0x040033F1 RID: 13297
	private float float_4;

	// Token: 0x040033F2 RID: 13298
	private Material material_0;
}
