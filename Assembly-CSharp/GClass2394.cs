using System;
using EFT.Settings.Graphics;
using UnityEngine;

// Token: 0x02001329 RID: 4905
public class GClass2394
{
	// Token: 0x06009D83 RID: 40323 RVA: 0x001E0925 File Offset: 0x001DEB25
	public GClass2394()
	{
	}

	// Token: 0x06009D84 RID: 40324 RVA: 0x004D9914 File Offset: 0x004D7B14
	public GClass2394(GraphicsSettingsClass settings)
	{
		this.Int_0 = settings.TextureQuality.Value;
		this.Int_1 = settings.ShadowsQuality.Value;
		this.EsamplingMode_0 = settings.SuperSampling.Value;
		this.Float_0 = settings.LodBias.Value;
		this.Float_1 = settings.OverallVisibility.Value;
		this.Int_2 = settings.MipStreamingBufferSize.Value;
		this.Int_3 = settings.MipStreamingIOCount.Value;
		this.Essaomode_0 = settings.Ssao.Value;
		this.Float_2 = settings.Sharpen.Value;
		this.Essrmode_0 = settings.SSR.Value;
		this.AnisotropicFiltering_0 = settings.AnisotropicFiltering.Value;
		this.EantialiasingMode_0 = settings.AntiAliasing.Value;
		this.Bool_1 = settings.ZBlur.Value;
		this.Bool_6 = settings.HighQualityColor.Value;
		this.Bool_2 = settings.ChromaticAberrations.Value;
		this.Bool_3 = settings.Noise.Value;
		this.Bool_4 = settings.HighQualityFog.Value;
		this.Bool_5 = settings.GrassShadow.Value;
		this.Bool_7 = settings.MipStreaming.Value;
		this.Bool_8 = settings.SdTarkovStreets.Value;
		this.Efsr2Mode_0 = settings.FSR2Mode.Value;
		this.Efsr3Mode_0 = settings.FSR3Mode.Value;
		this.Edlssmode_0 = settings.DLSSMode.Value;
		this.CloudsMode_0 = settings.CloudsQuality.Value;
		this.Bool_9 = settings.VolumetricLight.Value;
		this.Edlsspreset_0 = settings.DLSSPreset.Value;
	}

	// Token: 0x06009D85 RID: 40325 RVA: 0x004D9AE4 File Offset: 0x004D7CE4
	public void Apply(GraphicsSettingsClass settings)
	{
		settings.TextureQuality.Value = this.Int_0;
		settings.ShadowsQuality.Value = this.Int_1;
		settings.SuperSampling.Value = this.EsamplingMode_0;
		settings.LodBias.Value = this.Float_0;
		settings.OverallVisibility.Value = this.Float_1;
		settings.MipStreamingBufferSize.Value = this.Int_2;
		settings.MipStreamingIOCount.Value = this.Int_3;
		settings.Ssao.Value = this.Essaomode_0;
		settings.Sharpen.Value = this.Float_2;
		settings.SSR.Value = this.Essrmode_0;
		settings.AnisotropicFiltering.Value = this.AnisotropicFiltering_0;
		settings.AntiAliasing.Value = this.EantialiasingMode_0;
		settings.ZBlur.Value = this.Bool_1;
		settings.HighQualityColor.Value = this.Bool_6;
		settings.ChromaticAberrations.Value = this.Bool_2;
		settings.Noise.Value = this.Bool_3;
		settings.GrassShadow.Value = this.Bool_5;
		settings.HighQualityFog.Value = this.Bool_4;
		settings.MipStreaming.Value = this.Bool_7;
		settings.SdTarkovStreets.Value = this.Bool_8;
		settings.FSR2Mode.Value = this.Efsr2Mode_0;
		settings.FSR3Mode.Value = this.Efsr3Mode_0;
		settings.DLSSMode.Value = this.Edlssmode_0;
		settings.CloudsQuality.Value = this.CloudsMode_0;
		settings.VolumetricLight.Value = this.Bool_9;
		settings.DLSSPreset.Value = this.Edlsspreset_0;
	}

	// Token: 0x06009D86 RID: 40326 RVA: 0x004D9CAC File Offset: 0x004D7EAC
	public static bool operator ==(GClass2394 a, GClass2394 b)
	{
		return a.Int_0 == b.Int_0 && a.Int_1 == b.Int_1 && a.EsamplingMode_0 == b.EsamplingMode_0 && a.Float_0 == b.Float_0 && a.Float_1 == b.Float_1 && a.Int_2 == b.Int_2 && a.Int_3 == b.Int_3 && a.Essaomode_0 == b.Essaomode_0 && a.Float_2 == b.Float_2 && a.Essrmode_0 == b.Essrmode_0 && a.AnisotropicFiltering_0 == b.AnisotropicFiltering_0 && a.EantialiasingMode_0 == b.EantialiasingMode_0 && a.Bool_1 == b.Bool_1 && a.Bool_6 == b.Bool_6 && a.Bool_2 == b.Bool_2 && a.Bool_3 == b.Bool_3 && a.Bool_5 == b.Bool_5 && a.Bool_4 == b.Bool_4 && a.Bool_7 == b.Bool_7 && a.Efsr2Mode_0 == b.Efsr2Mode_0 && a.Efsr3Mode_0 == b.Efsr3Mode_0 && a.Edlssmode_0 == b.Edlssmode_0 && a.CloudsMode_0 == b.CloudsMode_0 && a.Edlssmode_0 == b.Edlssmode_0;
	}

	// Token: 0x06009D87 RID: 40327 RVA: 0x001E092D File Offset: 0x001DEB2D
	public static bool operator !=(GClass2394 a, GClass2394 b)
	{
		return !(a == b);
	}

	// Token: 0x06009D88 RID: 40328 RVA: 0x001E0939 File Offset: 0x001DEB39
	public static int GetIndexFromQuality(int? quality)
	{
		if (quality == null)
		{
			return 0;
		}
		return Mathf.Clamp(quality.Value + GClass2394.Int_4, 0, GClass2394.Gclass2394_4.Length);
	}

	// Token: 0x06009D89 RID: 40329 RVA: 0x001E0960 File Offset: 0x001DEB60
	public static int GetQualityFromIndex(int index)
	{
		return index - GClass2394.Int_4;
	}

	// Token: 0x06009D8A RID: 40330 RVA: 0x001E0969 File Offset: 0x001DEB69
	public static GClass2394 GetPreset(int? quality)
	{
		return GClass2394.Gclass2394_4[GClass2394.GetIndexFromQuality(quality)];
	}

	// Token: 0x06009D8B RID: 40331 RVA: 0x004D9E3C File Offset: 0x004D803C
	public static int GetPresetIndexIgnoreMipStreaming(in GClass2394 preset)
	{
		for (int i = 0; i < GClass2394.Gclass2394_4.Length; i++)
		{
			preset.Bool_7 = (i == 0);
			if (preset == GClass2394.Gclass2394_4[i])
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06009D8C RID: 40332 RVA: 0x004D9E7C File Offset: 0x004D807C
	public static int GetRecommendedVRAM(GraphicsSettingsClass settings)
	{
		GClass2394 gclass = new GClass2394(settings);
		bool bool_ = gclass.Bool_7;
		EftResolution resolution = settings.DisplaySettings.Value.Resolution;
		if (resolution.Width * resolution.Height == 2073600)
		{
			int presetIndexIgnoreMipStreaming = GClass2394.GetPresetIndexIgnoreMipStreaming(gclass);
			if (presetIndexIgnoreMipStreaming > -1)
			{
				switch (presetIndexIgnoreMipStreaming)
				{
				case 0:
					if (!bool_)
					{
						return 3200;
					}
					return 3150;
				case 1:
					if (!bool_)
					{
						return 3500;
					}
					return 3150;
				case 2:
					if (!bool_)
					{
						return 4900;
					}
					return 3300;
				case 3:
					if (!bool_)
					{
						return 6600;
					}
					return 3500;
				case 4:
					if (!bool_)
					{
						return 7600;
					}
					return 3600;
				default:
					Debug.LogError("Unknown index!");
					return -1;
				}
			}
		}
		return -1;
	}

	// Token: 0x04007FA7 RID: 32679
	[NonSerialized]
	public int Int_0;

	// Token: 0x04007FA8 RID: 32680
	[NonSerialized]
	public int Int_1;

	// Token: 0x04007FA9 RID: 32681
	[NonSerialized]
	public ESamplingMode EsamplingMode_0;

	// Token: 0x04007FAA RID: 32682
	[NonSerialized]
	public float Float_0;

	// Token: 0x04007FAB RID: 32683
	[NonSerialized]
	public float Float_1;

	// Token: 0x04007FAC RID: 32684
	[NonSerialized]
	public int Int_2;

	// Token: 0x04007FAD RID: 32685
	[NonSerialized]
	public int Int_3;

	// Token: 0x04007FAE RID: 32686
	[NonSerialized]
	public ESSAOMode Essaomode_0;

	// Token: 0x04007FAF RID: 32687
	[NonSerialized]
	public ESSRMode Essrmode_0;

	// Token: 0x04007FB0 RID: 32688
	[NonSerialized]
	public AnisotropicFiltering AnisotropicFiltering_0;

	// Token: 0x04007FB1 RID: 32689
	[NonSerialized]
	public EAntialiasingMode EantialiasingMode_0;

	// Token: 0x04007FB2 RID: 32690
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04007FB3 RID: 32691
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04007FB4 RID: 32692
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04007FB5 RID: 32693
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04007FB6 RID: 32694
	[NonSerialized]
	public float Float_2;

	// Token: 0x04007FB7 RID: 32695
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04007FB8 RID: 32696
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04007FB9 RID: 32697
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04007FBA RID: 32698
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x04007FBB RID: 32699
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x04007FBC RID: 32700
	[NonSerialized]
	public EFSR2Mode Efsr2Mode_0;

	// Token: 0x04007FBD RID: 32701
	[NonSerialized]
	public EFSR3Mode Efsr3Mode_0;

	// Token: 0x04007FBE RID: 32702
	[NonSerialized]
	public EDLSSMode Edlssmode_0;

	// Token: 0x04007FBF RID: 32703
	[NonSerialized]
	public CloudsMode CloudsMode_0;

	// Token: 0x04007FC0 RID: 32704
	[NonSerialized]
	public bool Bool_9;

	// Token: 0x04007FC1 RID: 32705
	[NonSerialized]
	public EDLSSPreset Edlsspreset_0;

	// Token: 0x04007FC2 RID: 32706
	[NonSerialized]
	public static GClass2394 Gclass2394_0 = new GClass2394
	{
		Int_0 = 0,
		Int_1 = 0,
		EsamplingMode_0 = ESamplingMode.DownX05,
		Float_0 = 2f,
		Float_1 = 400f,
		Int_2 = 16,
		Int_3 = 256,
		Essaomode_0 = ESSAOMode.Off,
		Essrmode_0 = ESSRMode.Off,
		AnisotropicFiltering_0 = AnisotropicFiltering.Disable,
		EantialiasingMode_0 = EAntialiasingMode.TAA_Low,
		Bool_0 = false,
		Bool_1 = false,
		Bool_2 = false,
		Bool_3 = false,
		Float_2 = 0f,
		Bool_5 = false,
		Bool_6 = false,
		Bool_7 = true
	};

	// Token: 0x04007FC3 RID: 32707
	[NonSerialized]
	public static GClass2394 Gclass2394_1 = new GClass2394
	{
		Int_0 = 0,
		Int_1 = 0,
		EsamplingMode_0 = ESamplingMode.Off,
		Float_0 = 2f,
		Float_1 = 400f,
		Int_2 = 16,
		Int_3 = 512,
		Essaomode_0 = ESSAOMode.Off,
		Essrmode_0 = ESSRMode.Off,
		AnisotropicFiltering_0 = AnisotropicFiltering.Disable,
		EantialiasingMode_0 = EAntialiasingMode.TAA_Low,
		Bool_0 = false,
		Bool_1 = false,
		Bool_2 = false,
		Bool_3 = true,
		Float_2 = 0.6f,
		Bool_5 = false,
		Bool_6 = true
	};

	// Token: 0x04007FC4 RID: 32708
	[NonSerialized]
	public static GClass2394 Gclass2394_2 = new GClass2394
	{
		Int_0 = 1,
		Int_1 = 1,
		EsamplingMode_0 = ESamplingMode.Off,
		Float_0 = 2f,
		Float_1 = 1000f,
		Int_2 = 32,
		Int_3 = 768,
		Essaomode_0 = ESSAOMode.FastestPerformance,
		Essrmode_0 = ESSRMode.Low,
		AnisotropicFiltering_0 = AnisotropicFiltering.Disable,
		EantialiasingMode_0 = EAntialiasingMode.TAA_Low,
		Bool_0 = false,
		Bool_1 = false,
		Bool_2 = true,
		Bool_3 = true,
		Float_2 = 0.6f,
		Bool_5 = false,
		Bool_6 = true
	};

	// Token: 0x04007FC5 RID: 32709
	[NonSerialized]
	public static GClass2394 Gclass2394_3 = new GClass2394
	{
		Int_0 = 2,
		Int_1 = 2,
		EsamplingMode_0 = ESamplingMode.Off,
		Float_0 = 2f,
		Float_1 = 2000f,
		Int_2 = 32,
		Int_3 = 1024,
		Essaomode_0 = ESSAOMode.FastestPerformance,
		Essrmode_0 = ESSRMode.Medium,
		AnisotropicFiltering_0 = AnisotropicFiltering.Enable,
		EantialiasingMode_0 = EAntialiasingMode.TAA_Low,
		Bool_0 = true,
		Bool_1 = true,
		Bool_2 = true,
		Bool_3 = true,
		Float_2 = 0.6f,
		Bool_5 = false,
		Bool_6 = true
	};

	// Token: 0x04007FC6 RID: 32710
	public static readonly GClass2394 Ultra = new GClass2394
	{
		Int_0 = 2,
		Int_1 = 3,
		EsamplingMode_0 = ESamplingMode.Off,
		Float_0 = 2f,
		Float_1 = 3000f,
		Int_2 = 48,
		Int_3 = 1024,
		Essaomode_0 = ESSAOMode.HighQuality,
		Essrmode_0 = ESSRMode.High,
		AnisotropicFiltering_0 = AnisotropicFiltering.ForceEnable,
		EantialiasingMode_0 = EAntialiasingMode.TAA_Low,
		Bool_0 = true,
		Bool_1 = true,
		Bool_2 = true,
		Bool_3 = true,
		Float_2 = 0.6f,
		Bool_5 = true,
		Bool_6 = true
	};

	// Token: 0x04007FC7 RID: 32711
	[NonSerialized]
	public static GClass2394[] Gclass2394_4 = new GClass2394[]
	{
		GClass2394.Gclass2394_0,
		GClass2394.Gclass2394_1,
		GClass2394.Gclass2394_2,
		GClass2394.Gclass2394_3,
		GClass2394.Ultra
	};

	// Token: 0x04007FC8 RID: 32712
	[NonSerialized]
	public static int Int_4 = Array.IndexOf<GClass2394>(GClass2394.Gclass2394_4, GClass2394.Gclass2394_2);
}
