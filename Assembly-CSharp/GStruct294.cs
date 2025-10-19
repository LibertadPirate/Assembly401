using System;
using UnityEngine;

// Token: 0x02001338 RID: 4920
public struct GStruct294
{
	// Token: 0x06009DED RID: 40429 RVA: 0x004DB440 File Offset: 0x004D9640
	public void Apply()
	{
		this.method_0();
		QualitySettings.pixelLightCount = this.Int_0;
		QualitySettings.antiAliasing = this.Int_1;
		QualitySettings.softParticles = this.Bool_1;
		QualitySettings.realtimeReflectionProbes = this.Bool_2;
		QualitySettings.billboardsFaceCameraPosition = this.Bool_3;
		QualitySettings.resolutionScalingFixedDPIFactor = this.Float_0;
		QualitySettings.shadowmaskMode = this.ShadowmaskMode_0;
		QualitySettings.shadows = this.ShadowQuality_0;
		QualitySettings.shadowResolution = this.ShadowResolution_0;
		QualitySettings.shadowProjection = this.ShadowProjection_0;
		QualitySettings.shadowNearPlaneOffset = this.Float_1;
		QualitySettings.shadowCascades = this.Int_2;
		QualitySettings.shadowCascade2Split = this.Float_2;
		QualitySettings.shadowCascade4Split = this.Vector3_0;
		QualitySettings.skinWeights = this.SkinWeights_0;
		QualitySettings.maximumLODLevel = this.Int_3;
		QualitySettings.particleRaycastBudget = this.Int_4;
		QualitySettings.asyncUploadPersistentBuffer = this.Bool_4;
	}

	// Token: 0x06009DEE RID: 40430 RVA: 0x004DB51C File Offset: 0x004D971C
	public static GStruct294 GetPreset(int quality)
	{
		quality = Mathf.Clamp(quality, 0, 3);
		GStruct294.Bool_0 = false;
		switch (quality)
		{
		case 1:
			return GStruct294.Gstruct294_1;
		case 2:
			return GStruct294.Gstruct294_2;
		case 3:
			return GStruct294.Gstruct294_3;
		default:
			GStruct294.Bool_0 = true;
			return GStruct294.Gstruct294_0;
		}
	}

	// Token: 0x06009DEF RID: 40431 RVA: 0x001E0EE9 File Offset: 0x001DF0E9
	public void method_0()
	{
		if (GStruct294.Bool_0)
		{
			Shader.EnableKeyword("SHADOWS_SPLIT_SPHERES_EFT_DISABLED");
			Shader.EnableKeyword("SHADOWS_SINGLE_CASCADE_EFT");
			return;
		}
		Shader.DisableKeyword("SHADOWS_SINGLE_CASCADE_EFT");
		Shader.DisableKeyword("SHADOWS_SPLIT_SPHERES_EFT_DISABLED");
	}

	// Token: 0x0400803D RID: 32829
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x0400803E RID: 32830
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400803F RID: 32831
	[NonSerialized]
	public int Int_1;

	// Token: 0x04008040 RID: 32832
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04008041 RID: 32833
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04008042 RID: 32834
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04008043 RID: 32835
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008044 RID: 32836
	[NonSerialized]
	public ShadowmaskMode ShadowmaskMode_0;

	// Token: 0x04008045 RID: 32837
	[NonSerialized]
	public ShadowQuality ShadowQuality_0;

	// Token: 0x04008046 RID: 32838
	[NonSerialized]
	public ShadowResolution ShadowResolution_0;

	// Token: 0x04008047 RID: 32839
	[NonSerialized]
	public ShadowProjection ShadowProjection_0;

	// Token: 0x04008048 RID: 32840
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008049 RID: 32841
	[NonSerialized]
	public int Int_2;

	// Token: 0x0400804A RID: 32842
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400804B RID: 32843
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400804C RID: 32844
	[NonSerialized]
	public SkinWeights SkinWeights_0;

	// Token: 0x0400804D RID: 32845
	[NonSerialized]
	public int Int_3;

	// Token: 0x0400804E RID: 32846
	[NonSerialized]
	public int Int_4;

	// Token: 0x0400804F RID: 32847
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04008050 RID: 32848
	[NonSerialized]
	public static GStruct294 Gstruct294_0 = new GStruct294
	{
		Int_0 = 2,
		Int_1 = 0,
		Bool_1 = true,
		Bool_2 = false,
		Bool_3 = true,
		Float_0 = 1f,
		ShadowmaskMode_0 = ShadowmaskMode.Shadowmask,
		ShadowQuality_0 = ShadowQuality.All,
		ShadowResolution_0 = ShadowResolution.Low,
		ShadowProjection_0 = ShadowProjection.StableFit,
		Float_1 = 20f,
		Int_2 = 1,
		Float_2 = 0f,
		Vector3_0 = Vector3.zero,
		SkinWeights_0 = SkinWeights.FourBones,
		Int_3 = 0,
		Int_4 = 256,
		Bool_4 = true
	};

	// Token: 0x04008051 RID: 32849
	[NonSerialized]
	public static GStruct294 Gstruct294_1 = new GStruct294
	{
		Int_0 = 5,
		Int_1 = 0,
		Bool_1 = true,
		Bool_2 = false,
		Bool_3 = true,
		Float_0 = 1f,
		ShadowmaskMode_0 = ShadowmaskMode.Shadowmask,
		ShadowQuality_0 = ShadowQuality.All,
		ShadowResolution_0 = ShadowResolution.Medium,
		ShadowProjection_0 = ShadowProjection.StableFit,
		Float_1 = 20f,
		Int_2 = 2,
		Float_2 = 0.33f,
		Vector3_0 = Vector3.zero,
		SkinWeights_0 = SkinWeights.FourBones,
		Int_3 = 0,
		Int_4 = 256,
		Bool_4 = true
	};

	// Token: 0x04008052 RID: 32850
	[NonSerialized]
	public static GStruct294 Gstruct294_2 = new GStruct294
	{
		Int_0 = 8,
		Int_1 = 0,
		Bool_1 = true,
		Bool_2 = false,
		Bool_3 = true,
		Float_0 = 1f,
		ShadowmaskMode_0 = ShadowmaskMode.Shadowmask,
		ShadowQuality_0 = ShadowQuality.All,
		ShadowResolution_0 = ShadowResolution.Low,
		ShadowProjection_0 = ShadowProjection.StableFit,
		Float_1 = 20f,
		Int_2 = 4,
		Float_2 = 0f,
		Vector3_0 = new Vector3(0.05f, 0.14f, 0.33f),
		SkinWeights_0 = SkinWeights.FourBones,
		Int_3 = 0,
		Int_4 = 256,
		Bool_4 = true
	};

	// Token: 0x04008053 RID: 32851
	[NonSerialized]
	public static GStruct294 Gstruct294_3 = new GStruct294
	{
		Int_0 = 10,
		Int_1 = 0,
		Bool_1 = true,
		Bool_2 = false,
		Bool_3 = true,
		Float_0 = 1f,
		ShadowmaskMode_0 = ShadowmaskMode.Shadowmask,
		ShadowQuality_0 = ShadowQuality.All,
		ShadowResolution_0 = ShadowResolution.Medium,
		ShadowProjection_0 = ShadowProjection.StableFit,
		Float_1 = 20f,
		Int_2 = 4,
		Float_2 = 0f,
		Vector3_0 = new Vector3(0.05f, 0.14f, 0.33f),
		SkinWeights_0 = SkinWeights.FourBones,
		Int_3 = 0,
		Int_4 = 256,
		Bool_4 = true
	};
}
