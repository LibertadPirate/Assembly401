using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using EFT.Settings.Graphics;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001336 RID: 4918
public class GraphicsSettingsClass : GClass1081<GraphicsSettingsClass>
{
	// Token: 0x17001757 RID: 5975
	// (get) Token: 0x06009DC4 RID: 40388 RVA: 0x001E0CAA File Offset: 0x001DEEAA
	// (set) Token: 0x06009DC5 RID: 40389 RVA: 0x001E0CB2 File Offset: 0x001DEEB2
	public bool InApplyDisplaySettingsProcess { get; set; }

	// Token: 0x17001758 RID: 5976
	// (get) Token: 0x06009DC6 RID: 40390 RVA: 0x001E0CBB File Offset: 0x001DEEBB
	public bool DLSSEnabled
	{
		get
		{
			return this.DLSSMode > EDLSSMode.Off;
		}
	}

	// Token: 0x17001759 RID: 5977
	// (get) Token: 0x06009DC7 RID: 40391 RVA: 0x001E0CCB File Offset: 0x001DEECB
	public bool FSR2Enabled
	{
		get
		{
			return this.FSR2Mode > EFSR2Mode.Off;
		}
	}

	// Token: 0x1700175A RID: 5978
	// (get) Token: 0x06009DC8 RID: 40392 RVA: 0x001E0CDB File Offset: 0x001DEEDB
	public bool FSR3Enabled
	{
		get
		{
			return this.FSR3Mode > EFSR3Mode.Off;
		}
	}

	// Token: 0x1700175B RID: 5979
	// (get) Token: 0x06009DC9 RID: 40393 RVA: 0x001E0CEB File Offset: 0x001DEEEB
	public float ShadowDistance
	{
		get
		{
			return GraphicsSettingsClass.smethod_4(this.ShadowsQuality);
		}
	}

	// Token: 0x1700175C RID: 5980
	// (get) Token: 0x06009DCA RID: 40394 RVA: 0x001E0CFD File Offset: 0x001DEEFD
	public float SuperSamplingFactor
	{
		get
		{
			return GraphicsSettingsClass.GetSuperSamplingFromQuality(this.SuperSampling);
		}
	}

	// Token: 0x1700175D RID: 5981
	// (set) Token: 0x06009DCB RID: 40395 RVA: 0x001E0D0F File Offset: 0x001DEF0F
	[JsonProperty]
	public string SystemMessage
	{
		set
		{
			this.SystemMessageLocale = value;
		}
	}

	// Token: 0x1700175E RID: 5982
	// (get) Token: 0x06009DCC RID: 40396 RVA: 0x001E0D18 File Offset: 0x001DEF18
	// (set) Token: 0x06009DCD RID: 40397 RVA: 0x001E0D20 File Offset: 0x001DEF20
	[JsonIgnore]
	public string SystemMessageLocale { get; set; }

	// Token: 0x06009DCE RID: 40398 RVA: 0x004DAD60 File Offset: 0x004D8F60
	public GraphicsSettingsClass([CanBeNull] GameGraphicsClass controller)
	{
		this.GameGraphicsClass = controller;
		this.Stored = new List<GClass2396>();
		GStruct293 defaultValue = (controller != null) ? Class1826.smethod_17() : default(GStruct293);
		this.DisplaySettings = base.method_3<GStruct293>("Settings/Graphics/DisplaySettings", defaultValue, new Func<GStruct293, Task<GStruct293>>(this.method_8));
		this.GraphicsQuality = base.method_4<int?>("Settings/Graphics/GraphicsQuality", new int?(0), null);
		this.ShadowsQuality = base.method_2<int>("Settings/Graphics/ShadowsQuality", 0, new Func<int, int>(GraphicsSettingsClass.Class1833.class1833_0.method_0));
		this.TextureQuality = base.method_2<int>("Settings/Graphics/TextureQuality", 0, new Func<int, int>(GraphicsSettingsClass.Class1833.class1833_0.method_1));
		this.LobbyFramerate = base.method_2<int>("Settings/Graphics/LobbyFramerate", 60, null);
		this.GameFramerate = base.method_2<int>("Settings/Graphics/GameFramerate", 120, null);
		this.SuperSampling = base.method_4<ESamplingMode>("Settings/Graphics/SuperSampling", ESamplingMode.Off, null);
		this.AnisotropicFiltering = base.method_4<AnisotropicFiltering>("Settings/Graphics/AnisotropicFiltering", UnityEngine.AnisotropicFiltering.Disable, null);
		this.OverallVisibility = base.method_2<float>("Settings/Graphics/OverallVisibility", 400f, new Func<float, float>(GraphicsSettingsClass.Class1833.class1833_0.method_2));
		this.CloudsQuality = base.method_4<CloudsMode>("Settings/Graphics/CloudsQuality", CloudsMode.Low, null);
		this.MipStreamingBufferSize = base.method_2<int>("Settings/Graphics/MipStreamingBufferSize", 32, new Func<int, int>(GraphicsSettingsClass.Class1833.class1833_0.method_3));
		this.MipStreamingIOCount = base.method_2<int>("Settings/Graphics/MipStreamingIOCount", 512, new Func<int, int>(GraphicsSettingsClass.Class1833.class1833_0.method_4));
		this.LodBias = base.method_2<float>("Settings/Graphics/ObjectLodQuality", 2f, new Func<float, float>(GraphicsSettingsClass.Class1833.class1833_0.method_5));
		this.Ssao = base.method_4<ESSAOMode>("Settings/Graphics/Ssao", ESSAOMode.Off, null);
		this.Sharpen = base.method_2<float>("Settings/Graphics/Sharpen", 0f, new Func<float, float>(GraphicsSettingsClass.Class1833.class1833_0.method_6));
		this.SSR = base.method_4<ESSRMode>("Settings/Graphics/SSR", ESSRMode.Off, null);
		this.AntiAliasing = base.method_4<EAntialiasingMode>("Settings/Graphics/AntiAliasing", EAntialiasingMode.None, null);
		this.NVidiaReflex = base.method_4<ENvidiaReflexMode>("Settings/Graphics/NVidiaReflex", ENvidiaReflexMode.Off, new Func<ENvidiaReflexMode, ENvidiaReflexMode>(GraphicsSettingsClass.Class1833.class1833_0.method_7));
		this.VSync = base.method_2<bool>("Settings/Graphics/VSync", false, null);
		this.GrassShadow = base.method_2<bool>("Settings/Graphics/GrassShadow", false, null);
		this.ChromaticAberrations = base.method_2<bool>("Settings/Graphics/ChromaticAberrations", false, null);
		this.Noise = base.method_2<bool>("Settings/Graphics/Noise", false, null);
		this.ZBlur = base.method_2<bool>("Settings/Graphics/ZBlur", false, null);
		this.HighQualityFog = base.method_2<bool>("Settings/Graphics/HighQualityFog", false, null);
		this.HighQualityColor = base.method_2<bool>("Settings/Graphics/HighQualityColor", true, null);
		this.MipStreaming = base.method_2<bool>("Settings/Graphics/MipStreaming", false, null);
		this.SdTarkovStreets = base.method_2<bool>("Settings/Graphics/SdStreetsOfTarkov", false, null);
		this.VolumetricLight = base.method_2<bool>("Settings/Graphics/VolumetricLight", true, null);
		this.DisableGameFramerateLimit = base.method_2<bool>("Settings/Graphics/DisableGameFramerateLimit", false, null);
		this.DLSSMode = base.method_4<EDLSSMode>("Settings/Graphics/DLSSMode", EDLSSMode.Off, new Func<EDLSSMode, EDLSSMode>(this.method_12));
		this.FSR2Mode = base.method_4<EFSR2Mode>("Settings/Graphics/FSR2Mode", EFSR2Mode.Off, new Func<EFSR2Mode, EFSR2Mode>(this.method_13));
		this.FSR3Mode = base.method_4<EFSR3Mode>("Settings/Graphics/FSR3Mode", EFSR3Mode.Off, new Func<EFSR3Mode, EFSR3Mode>(this.method_14));
		this.DLSSPreset = base.method_4<EDLSSPreset>("Settings/Graphics/DLSSPreset", EDLSSPreset.Default, null);
	}

	// Token: 0x06009DCF RID: 40399 RVA: 0x004DB140 File Offset: 0x004D9340
	public Task<GStruct293> method_8(GStruct293 displaySettings)
	{
		GameGraphicsClass gameGraphicsClass = this.GameGraphicsClass;
		if (gameGraphicsClass != null && gameGraphicsClass.IsBound)
		{
			this.InApplyDisplaySettingsProcess = true;
			return this.method_9(displaySettings);
		}
		return Task.FromResult<GStruct293>(displaySettings);
	}

	// Token: 0x06009DD0 RID: 40400 RVA: 0x004DB174 File Offset: 0x004D9374
	public Task<GStruct293> method_9(GStruct293 displaySettings)
	{
		GraphicsSettingsClass.Struct596 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct293>.Create();
		@struct.GraphicsSettingsClass = this;
		@struct.displaySettings = displaySettings;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GraphicsSettingsClass.Struct596>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009DD1 RID: 40401 RVA: 0x004DB1C0 File Offset: 0x004D93C0
	public GStruct293 GetStoredDisplaySettings(byte displayIndex)
	{
		GStruct293 value = this.DisplaySettings.Value;
		if (value.Display == displayIndex)
		{
			return value;
		}
		value.Display = displayIndex;
		this.method_10(ref value);
		return value;
	}

	// Token: 0x06009DD2 RID: 40402 RVA: 0x004DB1F8 File Offset: 0x004D93F8
	public GStruct293 GetStoredDisplaySettings(FullScreenMode mode)
	{
		GStruct293 value = this.DisplaySettings.Value;
		if (value.FullScreenMode == mode)
		{
			return value;
		}
		value.FullScreenMode = mode;
		this.method_10(ref value);
		return value;
	}

	// Token: 0x06009DD3 RID: 40403 RVA: 0x004DB230 File Offset: 0x004D9430
	public void method_10(ref GStruct293 displaySettings)
	{
		GraphicsSettingsClass.Class1834 @class = new GraphicsSettingsClass.Class1834();
		@class.displayIndex = displaySettings.Display;
		GClass2396 gclass = this.Stored.FirstOrDefault(new Func<GClass2396, bool>(@class.method_0));
		if (gclass != null)
		{
			gclass.ApplyTo(ref displaySettings);
		}
		GraphicsSettingsClass.smethod_0(ref displaySettings);
	}

	// Token: 0x06009DD4 RID: 40404 RVA: 0x004DB278 File Offset: 0x004D9478
	public static void smethod_0(ref GStruct293 displaySettings)
	{
		DisplayInfo displayInfo;
		if (!Class1826.smethod_16(displaySettings.Display, out displayInfo))
		{
			Debug.LogError(string.Format("Cannot find display info for {0}", displaySettings.Display));
			return;
		}
		if (displaySettings.Resolution.Width > displayInfo.width)
		{
			displaySettings.Resolution.Width = displayInfo.width;
		}
		if (displaySettings.Resolution.Height > displayInfo.height)
		{
			displaySettings.Resolution.Height = displayInfo.height;
		}
	}

	// Token: 0x06009DD5 RID: 40405 RVA: 0x004DB2F8 File Offset: 0x004D94F8
	public void method_11(GStruct293 displaySettings)
	{
		GraphicsSettingsClass.Class1835 @class = new GraphicsSettingsClass.Class1835();
		@class.displaySettings = displaySettings;
		GClass2396 gclass = this.Stored.FirstOrDefault(new Func<GClass2396, bool>(@class.method_0));
		if (gclass == null)
		{
			gclass = GClass2396.Create(@class.displaySettings);
			this.Stored.Add(gclass);
			return;
		}
		gclass.Update(@class.displaySettings);
	}

	// Token: 0x06009DD6 RID: 40406 RVA: 0x001E0D29 File Offset: 0x001DEF29
	public static int TextureQualityToMipBias(int quality)
	{
		return Mathf.Clamp(2 - quality + (GameGraphicsClass.ApplySDModeOnRuntime ? 1 : 0), 0, 2);
	}

	// Token: 0x06009DD7 RID: 40407 RVA: 0x001E0D41 File Offset: 0x001DEF41
	public float GetMipStreamingBias()
	{
		if (!this.MipStreaming.Value)
		{
			return 0f;
		}
		return (float)GraphicsSettingsClass.TextureQualityToMipBias(this.TextureQuality);
	}

	// Token: 0x06009DD8 RID: 40408 RVA: 0x001E0D67 File Offset: 0x001DEF67
	public bool IsDLSSModeAllowed(EDLSSMode mode)
	{
		return mode == GraphicsSettingsClass.smethod_1(mode, this.DisplaySettings.Value.Resolution);
	}

	// Token: 0x06009DD9 RID: 40409 RVA: 0x001E0D82 File Offset: 0x001DEF82
	public EDLSSMode method_12(EDLSSMode mode)
	{
		return GraphicsSettingsClass.smethod_1(mode, this.DisplaySettings.Value.Resolution);
	}

	// Token: 0x06009DDA RID: 40410 RVA: 0x004DB354 File Offset: 0x004D9554
	public static EDLSSMode smethod_1(EDLSSMode mode, EftResolution resolution)
	{
		if (!DLSSWrapper.IsDLSSSupported())
		{
			return EDLSSMode.Off;
		}
		long num = (long)resolution.Width * (long)resolution.Height;
		if (mode > EDLSSMode.Balanced && num < 3686400L)
		{
			return EDLSSMode.Balanced;
		}
		if (mode >= EDLSSMode.Performance && num < 8294400L)
		{
			return EDLSSMode.Performance;
		}
		return mode;
	}

	// Token: 0x06009DDB RID: 40411 RVA: 0x001E0D9A File Offset: 0x001DEF9A
	public bool IsFSR2ModeAllowed(EFSR2Mode mode)
	{
		return mode == GraphicsSettingsClass.smethod_2(mode, this.DisplaySettings.Value.Resolution);
	}

	// Token: 0x06009DDC RID: 40412 RVA: 0x001E0DB5 File Offset: 0x001DEFB5
	public bool IsFSR3ModeAllowed(EFSR3Mode mode)
	{
		return mode == GraphicsSettingsClass.smethod_3(mode, this.DisplaySettings.Value.Resolution);
	}

	// Token: 0x06009DDD RID: 40413 RVA: 0x001E0DD0 File Offset: 0x001DEFD0
	public EFSR2Mode method_13(EFSR2Mode mode)
	{
		return GraphicsSettingsClass.smethod_2(mode, this.DisplaySettings.Value.Resolution);
	}

	// Token: 0x06009DDE RID: 40414 RVA: 0x001E0DE8 File Offset: 0x001DEFE8
	public EFSR3Mode method_14(EFSR3Mode mode)
	{
		return GraphicsSettingsClass.smethod_3(mode, this.DisplaySettings.Value.Resolution);
	}

	// Token: 0x06009DDF RID: 40415 RVA: 0x001E0E00 File Offset: 0x001DF000
	public static EFSR2Mode smethod_2(EFSR2Mode mode, EftResolution resolution)
	{
		return mode;
	}

	// Token: 0x06009DE0 RID: 40416 RVA: 0x001E0E03 File Offset: 0x001DF003
	public static EFSR3Mode smethod_3(EFSR3Mode mode, EftResolution resolution)
	{
		return mode;
	}

	// Token: 0x06009DE1 RID: 40417 RVA: 0x001E0E06 File Offset: 0x001DF006
	public static float smethod_4(int shadowQuality)
	{
		switch (shadowQuality)
		{
		case 0:
			return 30f;
		case 1:
			return 40f;
		case 2:
			return 60f;
		case 3:
			return 80f;
		default:
			return 40f;
		}
	}

	// Token: 0x06009DE2 RID: 40418 RVA: 0x004DB3A0 File Offset: 0x004D95A0
	public static float GetSuperSamplingFromQuality(ESamplingMode quality)
	{
		switch (quality)
		{
		case ESamplingMode.DownX05:
			return Mathf.Sqrt(0.5f);
		case ESamplingMode.DownX075:
			return Mathf.Sqrt(0.75f);
		case ESamplingMode.SuperX2:
			return Mathf.Sqrt(2f);
		case ESamplingMode.SuperX4:
			return 2f;
		default:
			return 1f;
		}
	}

	// Token: 0x06009DE3 RID: 40419 RVA: 0x001E0E3B File Offset: 0x001DF03B
	public static bool Is1XSampling(ESamplingMode samplingQuality)
	{
		return (GraphicsSettingsClass.GetSuperSamplingFromQuality(samplingQuality) - 1f).IsZero();
	}

	// Token: 0x06009DE4 RID: 40420 RVA: 0x001E0E4E File Offset: 0x001DF04E
	public static int GetDLSSQuality(EDLSSMode mode)
	{
		switch (mode)
		{
		case EDLSSMode.Off:
		case EDLSSMode.Performance:
			return 0;
		default:
			throw new ArgumentOutOfRangeException();
		case EDLSSMode.Quality:
			return 2;
		case EDLSSMode.Balanced:
			return 1;
		case EDLSSMode.UltraPerformance:
			return 3;
		}
	}

	// Token: 0x06009DE5 RID: 40421 RVA: 0x001E0E7B File Offset: 0x001DF07B
	public bool IsTaaEnabled()
	{
		return this.AntiAliasing == EAntialiasingMode.TAA_Low || this.IsTaaHigh();
	}

	// Token: 0x06009DE6 RID: 40422 RVA: 0x001E0E93 File Offset: 0x001DF093
	public bool IsTaaHigh()
	{
		return this.AntiAliasing == EAntialiasingMode.TAA_High;
	}

	// Token: 0x06009DE7 RID: 40423 RVA: 0x001E0EA3 File Offset: 0x001DF0A3
	public bool IsDLSSEnabled()
	{
		return this.DLSSMode > EDLSSMode.Off;
	}

	// Token: 0x06009DE8 RID: 40424 RVA: 0x001E0EB3 File Offset: 0x001DF0B3
	public bool IsFSR2Enabled()
	{
		return this.FSR2Mode > EFSR2Mode.Off;
	}

	// Token: 0x06009DE9 RID: 40425 RVA: 0x001E0EC3 File Offset: 0x001DF0C3
	public bool IsFSR3Enabled()
	{
		return this.FSR3Mode > EFSR3Mode.Off;
	}

	// Token: 0x06009DEA RID: 40426 RVA: 0x001E0ED3 File Offset: 0x001DF0D3
	public override GraphicsSettingsClass Clone()
	{
		GraphicsSettingsClass graphicsSettingsClass = new GraphicsSettingsClass(null);
		graphicsSettingsClass.TakeSettingsFrom(this);
		return graphicsSettingsClass;
	}

	// Token: 0x04008013 RID: 32787
	[NonSerialized]
	public const long Long_0 = 3686400L;

	// Token: 0x04008014 RID: 32788
	[NonSerialized]
	public const long Long_1 = 8294400L;

	// Token: 0x04008015 RID: 32789
	public readonly List<GClass2396> Stored;

	// Token: 0x04008016 RID: 32790
	public readonly GameSetting<GStruct293> DisplaySettings;

	// Token: 0x04008017 RID: 32791
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008018 RID: 32792
	public readonly GameSetting<int?> GraphicsQuality;

	// Token: 0x04008019 RID: 32793
	public readonly GameSetting<int> ShadowsQuality;

	// Token: 0x0400801A RID: 32794
	public readonly GameSetting<int> TextureQuality;

	// Token: 0x0400801B RID: 32795
	public readonly GameSetting<CloudsMode> CloudsQuality;

	// Token: 0x0400801C RID: 32796
	public readonly GameSetting<bool> SDMode;

	// Token: 0x0400801D RID: 32797
	public readonly GameSetting<bool> VSync;

	// Token: 0x0400801E RID: 32798
	public readonly GameSetting<int> LobbyFramerate;

	// Token: 0x0400801F RID: 32799
	public readonly GameSetting<int> GameFramerate;

	// Token: 0x04008020 RID: 32800
	public readonly GameSetting<bool> DisableGameFramerateLimit;

	// Token: 0x04008021 RID: 32801
	public readonly GameSetting<ESamplingMode> SuperSampling;

	// Token: 0x04008022 RID: 32802
	public readonly GameSetting<AnisotropicFiltering> AnisotropicFiltering;

	// Token: 0x04008023 RID: 32803
	public readonly GameSetting<float> OverallVisibility;

	// Token: 0x04008024 RID: 32804
	public readonly GameSetting<float> LodBias;

	// Token: 0x04008025 RID: 32805
	public readonly GameSetting<int> MipStreamingBufferSize;

	// Token: 0x04008026 RID: 32806
	public readonly GameSetting<int> MipStreamingIOCount;

	// Token: 0x04008027 RID: 32807
	public readonly GameSetting<ESSAOMode> Ssao;

	// Token: 0x04008028 RID: 32808
	public readonly GameSetting<float> Sharpen;

	// Token: 0x04008029 RID: 32809
	public readonly GameSetting<ESSRMode> SSR;

	// Token: 0x0400802A RID: 32810
	public readonly GameSetting<EAntialiasingMode> AntiAliasing;

	// Token: 0x0400802B RID: 32811
	public readonly GameSetting<ENvidiaReflexMode> NVidiaReflex;

	// Token: 0x0400802C RID: 32812
	public readonly GameSetting<bool> HighQualityFog;

	// Token: 0x0400802D RID: 32813
	public readonly GameSetting<bool> GrassShadow;

	// Token: 0x0400802E RID: 32814
	public readonly GameSetting<bool> ChromaticAberrations;

	// Token: 0x0400802F RID: 32815
	public readonly GameSetting<bool> Noise;

	// Token: 0x04008030 RID: 32816
	public readonly GameSetting<bool> ZBlur;

	// Token: 0x04008031 RID: 32817
	public readonly GameSetting<bool> HighQualityColor;

	// Token: 0x04008032 RID: 32818
	public readonly GameSetting<bool> MipStreaming;

	// Token: 0x04008033 RID: 32819
	public readonly GameSetting<bool> SdTarkovStreets;

	// Token: 0x04008034 RID: 32820
	public readonly GameSetting<bool> VolumetricLight;

	// Token: 0x04008035 RID: 32821
	public readonly GameSetting<EDLSSMode> DLSSMode;

	// Token: 0x04008036 RID: 32822
	public readonly GameSetting<EFSR2Mode> FSR2Mode;

	// Token: 0x04008037 RID: 32823
	public readonly GameSetting<EFSR3Mode> FSR3Mode;

	// Token: 0x04008038 RID: 32824
	public readonly GameSetting<EDLSSPreset> DLSSPreset;

	// Token: 0x04008039 RID: 32825
	[CanBeNull]
	[NonSerialized]
	public GameGraphicsClass GameGraphicsClass;

	// Token: 0x0400803A RID: 32826
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x02002CD7 RID: 11479
	[CompilerGenerated]
	[Serializable]
	public class Class1833
	{
		// Token: 0x06013200 RID: 78336 RVA: 0x00247C3D File Offset: 0x00245E3D
		public int method_0(int value)
		{
			return Mathf.Clamp(value, 0, 3);
		}

		// Token: 0x06013201 RID: 78337 RVA: 0x00247C47 File Offset: 0x00245E47
		public int method_1(int value)
		{
			return Mathf.Clamp(value, 0, 2);
		}

		// Token: 0x06013202 RID: 78338 RVA: 0x00247C51 File Offset: 0x00245E51
		public float method_2(float value)
		{
			return Mathf.Clamp(value, 400f, 3000f);
		}

		// Token: 0x06013203 RID: 78339 RVA: 0x00247C63 File Offset: 0x00245E63
		public int method_3(int value)
		{
			return Mathf.Clamp(value, 16, 64);
		}

		// Token: 0x06013204 RID: 78340 RVA: 0x00247C6F File Offset: 0x00245E6F
		public int method_4(int value)
		{
			return Mathf.Clamp(value, 256, 4096);
		}

		// Token: 0x06013205 RID: 78341 RVA: 0x00247C81 File Offset: 0x00245E81
		public float method_5(float value)
		{
			return Mathf.Clamp(value, 2f, 4f);
		}

		// Token: 0x06013206 RID: 78342 RVA: 0x00247C93 File Offset: 0x00245E93
		public float method_6(float value)
		{
			return Mathf.Clamp(value, 0f, 5f);
		}

		// Token: 0x06013207 RID: 78343 RVA: 0x00247CA5 File Offset: 0x00245EA5
		public ENvidiaReflexMode method_7(ENvidiaReflexMode value)
		{
			if (!GClass3692.IsReflexAvailable())
			{
				return ENvidiaReflexMode.Off;
			}
			return value;
		}

		// Token: 0x0400FBE2 RID: 64482
		public static readonly GraphicsSettingsClass.Class1833 class1833_0 = new GraphicsSettingsClass.Class1833();

		// Token: 0x0400FBE3 RID: 64483
		public static Func<int, int> func_0;

		// Token: 0x0400FBE4 RID: 64484
		public static Func<int, int> func_1;

		// Token: 0x0400FBE5 RID: 64485
		public static Func<float, float> func_2;

		// Token: 0x0400FBE6 RID: 64486
		public static Func<int, int> func_3;

		// Token: 0x0400FBE7 RID: 64487
		public static Func<int, int> func_4;

		// Token: 0x0400FBE8 RID: 64488
		public static Func<float, float> func_5;

		// Token: 0x0400FBE9 RID: 64489
		public static Func<float, float> func_6;

		// Token: 0x0400FBEA RID: 64490
		public static Func<ENvidiaReflexMode, ENvidiaReflexMode> func_7;
	}

	// Token: 0x02002CD8 RID: 11480
	[CompilerGenerated]
	public class Class1834
	{
		// Token: 0x06013209 RID: 78345 RVA: 0x00247CB9 File Offset: 0x00245EB9
		public bool method_0(GClass2396 stored)
		{
			return stored.Index == this.displayIndex;
		}

		// Token: 0x0400FBEB RID: 64491
		public byte displayIndex;
	}

	// Token: 0x02002CD9 RID: 11481
	[CompilerGenerated]
	public class Class1835
	{
		// Token: 0x0601320B RID: 78347 RVA: 0x00247CD1 File Offset: 0x00245ED1
		public bool method_0(GClass2396 stored)
		{
			return stored.Index == this.displaySettings.Display;
		}

		// Token: 0x0400FBEC RID: 64492
		public GStruct293 displaySettings;
	}
}
