using System;
using EFT.Weather;
using UnityEngine;

// Token: 0x02000914 RID: 2324
[Serializable]
public class WaterSettings
{
	// Token: 0x17000AF9 RID: 2809
	// (get) Token: 0x06004B32 RID: 19250 RVA: 0x001A9C09 File Offset: 0x001A7E09
	// (set) Token: 0x06004B33 RID: 19251 RVA: 0x001A9C11 File Offset: 0x001A7E11
	public bool IsDirty { get; set; } = true;

	// Token: 0x17000AFA RID: 2810
	// (get) Token: 0x06004B34 RID: 19252 RVA: 0x001A9C1A File Offset: 0x001A7E1A
	// (set) Token: 0x06004B35 RID: 19253 RVA: 0x001A9C22 File Offset: 0x001A7E22
	public Texture2D RippleTexture
	{
		get
		{
			return this._rippleTexture;
		}
		set
		{
			this._rippleTexture = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000AFB RID: 2811
	// (get) Token: 0x06004B36 RID: 19254 RVA: 0x001A9C32 File Offset: 0x001A7E32
	// (set) Token: 0x06004B37 RID: 19255 RVA: 0x001A9C3A File Offset: 0x001A7E3A
	public Texture Normals
	{
		get
		{
			return this._normals;
		}
		set
		{
			this._normals = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000AFC RID: 2812
	// (get) Token: 0x06004B38 RID: 19256 RVA: 0x001A9C4A File Offset: 0x001A7E4A
	// (set) Token: 0x06004B39 RID: 19257 RVA: 0x001A9C52 File Offset: 0x001A7E52
	public Texture NormalsDetails
	{
		get
		{
			return this._normalsDetails;
		}
		set
		{
			this._normalsDetails = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000AFD RID: 2813
	// (get) Token: 0x06004B3A RID: 19258 RVA: 0x001A9C62 File Offset: 0x001A7E62
	// (set) Token: 0x06004B3B RID: 19259 RVA: 0x001A9C6A File Offset: 0x001A7E6A
	public float NormalsDetailsMipMapBias
	{
		get
		{
			return this._normalsDetailsMipMapBias;
		}
		set
		{
			this._normalsDetailsMipMapBias = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000AFE RID: 2814
	// (get) Token: 0x06004B3C RID: 19260 RVA: 0x001A9C7A File Offset: 0x001A7E7A
	// (set) Token: 0x06004B3D RID: 19261 RVA: 0x001A9C82 File Offset: 0x001A7E82
	public Texture Foam
	{
		get
		{
			return this._foam;
		}
		set
		{
			this._foam = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000AFF RID: 2815
	// (get) Token: 0x06004B3E RID: 19262 RVA: 0x001A9C92 File Offset: 0x001A7E92
	// (set) Token: 0x06004B3F RID: 19263 RVA: 0x001A9C9A File Offset: 0x001A7E9A
	public WaterSettings.TextureBlendSetting NormalsA
	{
		get
		{
			return this._normalsA;
		}
		set
		{
			this._normalsA = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B00 RID: 2816
	// (get) Token: 0x06004B40 RID: 19264 RVA: 0x001A9CAA File Offset: 0x001A7EAA
	// (set) Token: 0x06004B41 RID: 19265 RVA: 0x001A9CB2 File Offset: 0x001A7EB2
	public WaterSettings.TextureBlendSetting NormalsB
	{
		get
		{
			return this._normalsB;
		}
		set
		{
			this._normalsB = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B01 RID: 2817
	// (get) Token: 0x06004B42 RID: 19266 RVA: 0x001A9CC2 File Offset: 0x001A7EC2
	// (set) Token: 0x06004B43 RID: 19267 RVA: 0x001A9CCA File Offset: 0x001A7ECA
	public WaterSettings.TextureBlendSetting NormalsDetails0
	{
		get
		{
			return this._normalsDetails0;
		}
		set
		{
			this._normalsDetails0 = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B02 RID: 2818
	// (get) Token: 0x06004B44 RID: 19268 RVA: 0x001A9CDA File Offset: 0x001A7EDA
	// (set) Token: 0x06004B45 RID: 19269 RVA: 0x001A9CE2 File Offset: 0x001A7EE2
	public WaterSettings.TextureBlendSetting FoamA
	{
		get
		{
			return this._foamA;
		}
		set
		{
			this._foamA = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B03 RID: 2819
	// (get) Token: 0x06004B46 RID: 19270 RVA: 0x001A9CF2 File Offset: 0x001A7EF2
	// (set) Token: 0x06004B47 RID: 19271 RVA: 0x001A9CFA File Offset: 0x001A7EFA
	public WaterSettings.TextureBlendSetting FoamB
	{
		get
		{
			return this._foamB;
		}
		set
		{
			this._foamB = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B04 RID: 2820
	// (get) Token: 0x06004B48 RID: 19272 RVA: 0x001A9D0A File Offset: 0x001A7F0A
	// (set) Token: 0x06004B49 RID: 19273 RVA: 0x001A9D12 File Offset: 0x001A7F12
	public float BorderFade
	{
		get
		{
			return this._borderFade;
		}
		set
		{
			this._borderFade = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B05 RID: 2821
	// (get) Token: 0x06004B4A RID: 19274 RVA: 0x001A9D22 File Offset: 0x001A7F22
	// (set) Token: 0x06004B4B RID: 19275 RVA: 0x001A9D2A File Offset: 0x001A7F2A
	public float BorderFadeDistStart
	{
		get
		{
			return this._borderFadeDistStart;
		}
		set
		{
			this._borderFadeDistStart = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B06 RID: 2822
	// (get) Token: 0x06004B4C RID: 19276 RVA: 0x001A9D3A File Offset: 0x001A7F3A
	// (set) Token: 0x06004B4D RID: 19277 RVA: 0x001A9D42 File Offset: 0x001A7F42
	public float BorderFadeDistRange
	{
		get
		{
			return this._borderFadeDistRange;
		}
		set
		{
			this._borderFadeDistRange = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B07 RID: 2823
	// (get) Token: 0x06004B4E RID: 19278 RVA: 0x001A9D52 File Offset: 0x001A7F52
	// (set) Token: 0x06004B4F RID: 19279 RVA: 0x001A9D5A File Offset: 0x001A7F5A
	public float DepthFade
	{
		get
		{
			return this._depthFade;
		}
		set
		{
			this._depthFade = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B08 RID: 2824
	// (get) Token: 0x06004B50 RID: 19280 RVA: 0x001A9D6A File Offset: 0x001A7F6A
	// (set) Token: 0x06004B51 RID: 19281 RVA: 0x001A9D72 File Offset: 0x001A7F72
	public float DepthColorFade
	{
		get
		{
			return this._depthColorFade;
		}
		set
		{
			this._depthColorFade = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B09 RID: 2825
	// (get) Token: 0x06004B52 RID: 19282 RVA: 0x001A9D82 File Offset: 0x001A7F82
	// (set) Token: 0x06004B53 RID: 19283 RVA: 0x001A9D8A File Offset: 0x001A7F8A
	public float DepthRefractions
	{
		get
		{
			return this._depthRefractions;
		}
		set
		{
			this._depthRefractions = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B0A RID: 2826
	// (get) Token: 0x06004B54 RID: 19284 RVA: 0x001A9D9A File Offset: 0x001A7F9A
	// (set) Token: 0x06004B55 RID: 19285 RVA: 0x001A9DA2 File Offset: 0x001A7FA2
	public Color DepthColorDeep
	{
		get
		{
			return this._depthColorDeep;
		}
		set
		{
			this._depthColorDeep = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B0B RID: 2827
	// (get) Token: 0x06004B56 RID: 19286 RVA: 0x001A9DB2 File Offset: 0x001A7FB2
	// (set) Token: 0x06004B57 RID: 19287 RVA: 0x001A9DBA File Offset: 0x001A7FBA
	public Color DepthColorShallow
	{
		get
		{
			return this._depthColorShallow;
		}
		set
		{
			this._depthColorShallow = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B0C RID: 2828
	// (get) Token: 0x06004B58 RID: 19288 RVA: 0x001A9DCA File Offset: 0x001A7FCA
	// (set) Token: 0x06004B59 RID: 19289 RVA: 0x001A9DD2 File Offset: 0x001A7FD2
	public float Bumpiness
	{
		get
		{
			return this._bumpiness;
		}
		set
		{
			this._bumpiness = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B0D RID: 2829
	// (get) Token: 0x06004B5A RID: 19290 RVA: 0x001A9DE2 File Offset: 0x001A7FE2
	// (set) Token: 0x06004B5B RID: 19291 RVA: 0x001A9DEA File Offset: 0x001A7FEA
	public float RippleScale
	{
		get
		{
			return this._rippleScale;
		}
		set
		{
			this._rippleScale = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B0E RID: 2830
	// (get) Token: 0x06004B5C RID: 19292 RVA: 0x001A9DFA File Offset: 0x001A7FFA
	// (set) Token: 0x06004B5D RID: 19293 RVA: 0x001A9E02 File Offset: 0x001A8002
	public float RippleBumpness
	{
		get
		{
			return this._rippleBumpness;
		}
		set
		{
			this._rippleBumpness = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B0F RID: 2831
	// (get) Token: 0x06004B5E RID: 19294 RVA: 0x001A9E12 File Offset: 0x001A8012
	// (set) Token: 0x06004B5F RID: 19295 RVA: 0x001A9E1A File Offset: 0x001A801A
	public float FoamSize
	{
		get
		{
			return this._foamSize;
		}
		set
		{
			this._foamSize = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B10 RID: 2832
	// (get) Token: 0x06004B60 RID: 19296 RVA: 0x001A9E2A File Offset: 0x001A802A
	// (set) Token: 0x06004B61 RID: 19297 RVA: 0x001A9E32 File Offset: 0x001A8032
	public float FoamIntensity
	{
		get
		{
			return this._foamIntensity;
		}
		set
		{
			this._foamIntensity = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B11 RID: 2833
	// (get) Token: 0x06004B62 RID: 19298 RVA: 0x001A9E42 File Offset: 0x001A8042
	// (set) Token: 0x06004B63 RID: 19299 RVA: 0x001A9E4A File Offset: 0x001A804A
	public Color FoamColor
	{
		get
		{
			return this._foamColor;
		}
		set
		{
			this._foamColor = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B12 RID: 2834
	// (get) Token: 0x06004B64 RID: 19300 RVA: 0x001A9E5A File Offset: 0x001A805A
	// (set) Token: 0x06004B65 RID: 19301 RVA: 0x001A9E62 File Offset: 0x001A8062
	public float FresnelIntensity
	{
		get
		{
			return this._fresnelIntensity;
		}
		set
		{
			this._fresnelIntensity = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B13 RID: 2835
	// (get) Token: 0x06004B66 RID: 19302 RVA: 0x001A9E72 File Offset: 0x001A8072
	// (set) Token: 0x06004B67 RID: 19303 RVA: 0x001A9E7A File Offset: 0x001A807A
	public float FresnelPower
	{
		get
		{
			return this._fresnelPower;
		}
		set
		{
			this._fresnelPower = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B14 RID: 2836
	// (get) Token: 0x06004B68 RID: 19304 RVA: 0x001A9E8A File Offset: 0x001A808A
	// (set) Token: 0x06004B69 RID: 19305 RVA: 0x001A9E92 File Offset: 0x001A8092
	public Color ReflectionColor
	{
		get
		{
			return this._reflectionColor;
		}
		set
		{
			this._reflectionColor = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B15 RID: 2837
	// (get) Token: 0x06004B6A RID: 19306 RVA: 0x001A9EA2 File Offset: 0x001A80A2
	// (set) Token: 0x06004B6B RID: 19307 RVA: 0x001A9EAA File Offset: 0x001A80AA
	public Color DiffuseColor
	{
		get
		{
			return this._diffuseColor;
		}
		set
		{
			this._diffuseColor = value;
			this.IsDirty = true;
		}
	}

	// Token: 0x17000B16 RID: 2838
	// (get) Token: 0x06004B6C RID: 19308 RVA: 0x001A9EBA File Offset: 0x001A80BA
	// (set) Token: 0x06004B6D RID: 19309 RVA: 0x001A9EC2 File Offset: 0x001A80C2
	public float AdditionalCubemapReflectionMinWetting
	{
		get
		{
			return this._additionalCubemapReflectionMinWetting;
		}
		set
		{
			this._additionalCubemapReflectionMinWetting = value;
		}
	}

	// Token: 0x17000B17 RID: 2839
	// (get) Token: 0x06004B6E RID: 19310 RVA: 0x001A9ECB File Offset: 0x001A80CB
	// (set) Token: 0x06004B6F RID: 19311 RVA: 0x001A9ED3 File Offset: 0x001A80D3
	public float AdditionalCubemapReflectionMaxWetting
	{
		get
		{
			return this._additionalCubemapReflectionMaxWetting;
		}
		set
		{
			this._additionalCubemapReflectionMaxWetting = value;
		}
	}

	// Token: 0x17000B18 RID: 2840
	// (get) Token: 0x06004B70 RID: 19312 RVA: 0x001A9EDC File Offset: 0x001A80DC
	// (set) Token: 0x06004B71 RID: 19313 RVA: 0x001A9EE4 File Offset: 0x001A80E4
	public AnimationCurve ReflectionWettingFunc
	{
		get
		{
			return this._reflectionWettingFunc;
		}
		set
		{
			this._reflectionWettingFunc = value;
		}
	}

	// Token: 0x06004B72 RID: 19314 RVA: 0x003AD83C File Offset: 0x003ABA3C
	public void Wet(MaterialPropertyBlock block)
	{
		float t = 0f;
		if (WeatherController.Instance != null)
		{
			t = this.ReflectionWettingFunc.Evaluate(RainController.Intensity);
		}
		block.SetFloat(WaterSettings.AdditionalCubemapReflectionID, Mathf.Lerp(this.AdditionalCubemapReflectionMinWetting, this.AdditionalCubemapReflectionMaxWetting, t));
	}

	// Token: 0x06004B73 RID: 19315 RVA: 0x003AD88C File Offset: 0x003ABA8C
	public void Update(MaterialPropertyBlock block)
	{
		this.NormalsDetails.mipMapBias = this.NormalsDetailsMipMapBias;
		block.SetTexture(WaterSettings.BumpMapID, this.Normals);
		block.SetTexture(WaterSettings.BumpMapDetailsID, this.NormalsDetails);
		block.SetTexture(WaterSettings.FoamTexID, this.Foam);
		block.SetVector(WaterSettings.DepthValsID, new Vector4(this.DepthFade, this.DepthRefractions, this.DepthColorFade, this.BorderFade));
		block.SetVector(WaterSettings.BorderFadeDistValsID, new Vector4(this.BorderFadeDistStart, 1f / this.BorderFadeDistRange));
		block.SetFloat(WaterSettings.BumpinessID, this.Bumpiness);
		block.SetColor(WaterSettings.DepthColorDeepID, this.DepthColorDeep);
		block.SetColor(WaterSettings.DepthColorShallowID, this.DepthColorShallow);
		block.SetVector(WaterSettings.FoamValsID, new Vector4(this.FoamSize, 1f / this.FoamSize, this.FoamIntensity));
		block.SetColor(WaterSettings.FoamColorID, this.FoamColor);
		block.SetColor(WaterSettings.ReflectionColorID, this.ReflectionColor);
		block.SetColor(WaterSettings.DiffuseColorID, this.DiffuseColor);
		block.SetVector(WaterSettings.ValsNormAID, this.NormalsA.Pack());
		block.SetVector(WaterSettings.ValsNormBID, this.NormalsB.Pack());
		block.SetVector(WaterSettings.ValsNormDID, this.NormalsDetails0.Pack());
		block.SetVector(WaterSettings.ValsFoamAID, this.FoamA.Pack());
		block.SetVector(WaterSettings.ValsFoamBID, this.FoamB.Pack());
		block.SetFloat(WaterSettings.RippleScaleID, this.RippleScale);
		block.SetFloat(WaterSettings.RippleBumpnessID, this.RippleBumpness);
		block.SetVector(WaterSettings.FresnelValsID, new Vector4(this.FresnelIntensity, this.FresnelPower));
		block.SetTexture(WaterSettings.RippleTexID, this.RippleTexture);
		this.IsDirty = false;
	}

	// Token: 0x06004B74 RID: 19316 RVA: 0x003ADA7C File Offset: 0x003ABC7C
	public void Validate()
	{
		if (float.IsNaN(this._normalsA.Blend) || float.IsNaN(this._normalsB.Blend) || float.IsNaN(this._normalsDetails0.Blend))
		{
			WaterSettings.TextureBlendSetting normalsA = this._normalsA;
			WaterSettings.TextureBlendSetting normalsB = this._normalsB;
			WaterSettings.TextureBlendSetting normalsDetails = this._normalsDetails0;
			float blend = 0.5f;
			float num = 0.5f;
			normalsDetails.Blend = blend;
			float blend2 = num;
			num = 0.5f;
			normalsB.Blend = blend2;
			normalsA.Blend = num;
		}
		float num2 = this._normalsA.Blend + this._normalsB.Blend + this._normalsDetails0.Blend;
		num2 = 1f / num2;
		this._normalsA.Blend *= num2;
		this._normalsB.Blend *= num2;
		this._normalsDetails0.Blend *= num2;
		if (float.IsNaN(this._foamA.Blend) || float.IsNaN(this._foamB.Blend))
		{
			WaterSettings.TextureBlendSetting foamA = this._foamA;
			WaterSettings.TextureBlendSetting foamB = this._foamB;
			float blend3 = 0.5f;
			float num = 0.5f;
			foamB.Blend = blend3;
			foamA.Blend = num;
		}
		num2 = this._foamA.Blend + this._foamB.Blend;
		num2 = 1f / num2;
		this._foamA.Blend *= num2;
		this._foamB.Blend *= num2;
		this.IsDirty = true;
	}

	// Token: 0x04004206 RID: 16902
	[NonSerialized]
	public static int BumpMapID = Shader.PropertyToID("_BumpMap");

	// Token: 0x04004207 RID: 16903
	[NonSerialized]
	public static int BumpMapDetailsID = Shader.PropertyToID("_BumpMapDetails");

	// Token: 0x04004208 RID: 16904
	[NonSerialized]
	public static int FoamTexID = Shader.PropertyToID("_FoamTex");

	// Token: 0x04004209 RID: 16905
	[NonSerialized]
	public static int DepthValsID = Shader.PropertyToID("_DepthVals");

	// Token: 0x0400420A RID: 16906
	[NonSerialized]
	public static int BorderFadeDistValsID = Shader.PropertyToID("_BorderFadeDistVals");

	// Token: 0x0400420B RID: 16907
	[NonSerialized]
	public static int BumpinessID = Shader.PropertyToID("_Bumpiness");

	// Token: 0x0400420C RID: 16908
	[NonSerialized]
	public static int DepthColorDeepID = Shader.PropertyToID("_DepthColorDeep");

	// Token: 0x0400420D RID: 16909
	[NonSerialized]
	public static int DepthColorShallowID = Shader.PropertyToID("_DepthColorShallow");

	// Token: 0x0400420E RID: 16910
	[NonSerialized]
	public static int FoamValsID = Shader.PropertyToID("_FoamVals");

	// Token: 0x0400420F RID: 16911
	[NonSerialized]
	public static int FoamColorID = Shader.PropertyToID("_FoamColor");

	// Token: 0x04004210 RID: 16912
	[NonSerialized]
	public static int ReflectionColorID = Shader.PropertyToID("_ReflectionColor");

	// Token: 0x04004211 RID: 16913
	[NonSerialized]
	public static int DiffuseColorID = Shader.PropertyToID("_DiffuseColor");

	// Token: 0x04004212 RID: 16914
	[NonSerialized]
	public static int ValsNormAID = Shader.PropertyToID("_ValsNormA");

	// Token: 0x04004213 RID: 16915
	[NonSerialized]
	public static int ValsNormBID = Shader.PropertyToID("_ValsNormB");

	// Token: 0x04004214 RID: 16916
	[NonSerialized]
	public static int ValsNormDID = Shader.PropertyToID("_ValsNormD");

	// Token: 0x04004215 RID: 16917
	[NonSerialized]
	public static int ValsFoamAID = Shader.PropertyToID("_ValsFoamA");

	// Token: 0x04004216 RID: 16918
	[NonSerialized]
	public static int ValsFoamBID = Shader.PropertyToID("_ValsFoamB");

	// Token: 0x04004217 RID: 16919
	[NonSerialized]
	public static int AdditionalCubemapReflectionID = Shader.PropertyToID("_AdditionalCubemapReflection");

	// Token: 0x04004218 RID: 16920
	[NonSerialized]
	public static int RippleScaleID = Shader.PropertyToID("_RippleScale");

	// Token: 0x04004219 RID: 16921
	[NonSerialized]
	public static int RippleBumpnessID = Shader.PropertyToID("_RippleBumpness");

	// Token: 0x0400421A RID: 16922
	[NonSerialized]
	public static int FresnelValsID = Shader.PropertyToID("_FresnelVals");

	// Token: 0x0400421B RID: 16923
	[NonSerialized]
	public static int RippleTexID = Shader.PropertyToID("_RippleTex");

	// Token: 0x0400421C RID: 16924
	[Space]
	[Header("Textures")]
	[SerializeField]
	public Texture2D _rippleTexture;

	// Token: 0x0400421D RID: 16925
	[SerializeField]
	public Texture _normals;

	// Token: 0x0400421E RID: 16926
	[SerializeField]
	public Texture _normalsDetails;

	// Token: 0x0400421F RID: 16927
	[SerializeField]
	public float _normalsDetailsMipMapBias;

	// Token: 0x04004220 RID: 16928
	[SerializeField]
	public Texture _foam;

	// Token: 0x04004221 RID: 16929
	[Space(32f)]
	[Header("Layers Settings")]
	[SerializeField]
	public WaterSettings.TextureBlendSetting _normalsA = new WaterSettings.TextureBlendSetting();

	// Token: 0x04004222 RID: 16930
	[SerializeField]
	public WaterSettings.TextureBlendSetting _normalsB = new WaterSettings.TextureBlendSetting();

	// Token: 0x04004223 RID: 16931
	[SerializeField]
	public WaterSettings.TextureBlendSetting _normalsDetails0 = new WaterSettings.TextureBlendSetting();

	// Token: 0x04004224 RID: 16932
	[Space]
	[SerializeField]
	public WaterSettings.TextureBlendSetting _foamA = new WaterSettings.TextureBlendSetting();

	// Token: 0x04004225 RID: 16933
	[SerializeField]
	public WaterSettings.TextureBlendSetting _foamB = new WaterSettings.TextureBlendSetting();

	// Token: 0x04004226 RID: 16934
	[Space(32f)]
	[Header("Depth Settings")]
	[SerializeField]
	public float _borderFade;

	// Token: 0x04004227 RID: 16935
	[SerializeField]
	public float _borderFadeDistStart;

	// Token: 0x04004228 RID: 16936
	[SerializeField]
	public float _borderFadeDistRange;

	// Token: 0x04004229 RID: 16937
	[SerializeField]
	public float _depthFade;

	// Token: 0x0400422A RID: 16938
	[SerializeField]
	public float _depthColorFade;

	// Token: 0x0400422B RID: 16939
	[SerializeField]
	public float _depthRefractions;

	// Token: 0x0400422C RID: 16940
	[ColorUsage(false)]
	[SerializeField]
	public Color _depthColorDeep;

	// Token: 0x0400422D RID: 16941
	[ColorUsage(false)]
	[SerializeField]
	public Color _depthColorShallow;

	// Token: 0x0400422E RID: 16942
	[Space(32f)]
	[Header("Other")]
	[SerializeField]
	public float _bumpiness;

	// Token: 0x0400422F RID: 16943
	[Space]
	[SerializeField]
	public float _rippleScale;

	// Token: 0x04004230 RID: 16944
	[SerializeField]
	public float _rippleBumpness;

	// Token: 0x04004231 RID: 16945
	[Space]
	[SerializeField]
	public float _foamSize;

	// Token: 0x04004232 RID: 16946
	[SerializeField]
	public float _foamIntensity;

	// Token: 0x04004233 RID: 16947
	[ColorUsage(false)]
	[SerializeField]
	public Color _foamColor;

	// Token: 0x04004234 RID: 16948
	[Space]
	[Range(0f, 1f)]
	[SerializeField]
	public float _fresnelIntensity = 0.9f;

	// Token: 0x04004235 RID: 16949
	[SerializeField]
	public float _fresnelPower = 5f;

	// Token: 0x04004236 RID: 16950
	[Space]
	[SerializeField]
	public float _additionalCubemapReflectionMinWetting = 0.05f;

	// Token: 0x04004237 RID: 16951
	[SerializeField]
	public float _additionalCubemapReflectionMaxWetting = 0.35f;

	// Token: 0x04004238 RID: 16952
	[SerializeField]
	public AnimationCurve _reflectionWettingFunc = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04004239 RID: 16953
	[SerializeField]
	public Color _reflectionColor;

	// Token: 0x0400423A RID: 16954
	[SerializeField]
	public Color _diffuseColor;

	// Token: 0x020025B6 RID: 9654
	[Serializable]
	public class TextureBlendSetting
	{
		// Token: 0x060117B2 RID: 71602 RVA: 0x00235B14 File Offset: 0x00233D14
		public Vector4 Pack()
		{
			return new Vector4(this.MovementDirection.x, this.MovementDirection.y, this.Scale, this.Blend);
		}

		// Token: 0x0400DDD6 RID: 56790
		public float Scale = 0.1f;

		// Token: 0x0400DDD7 RID: 56791
		public Vector2 MovementDirection = Vector2.one;

		// Token: 0x0400DDD8 RID: 56792
		[Range(0f, 1f)]
		public float Blend = 0.5f;
	}
}
