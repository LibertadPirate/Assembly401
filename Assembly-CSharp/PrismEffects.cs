using System;
using System.Collections.Generic;
using EFT.BlitDebug;
using EFT.EnvironmentEffect;
using Prism.Utils;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x02000700 RID: 1792
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("PRISM/Prism Effects")]
public class PrismEffects : MonoBehaviour
{
	// Token: 0x1700095E RID: 2398
	// (get) Token: 0x06003B01 RID: 15105 RVA: 0x0019E96B File Offset: 0x0019CB6B
	public bool forceSecondChromaticPass
	{
		get
		{
			return ((this.useDof && this.useChromaticAberration) || this.useChromaticBlur) && this.useChromaticAberration;
		}
	}

	// Token: 0x1700095F RID: 2399
	// (get) Token: 0x06003B02 RID: 15106 RVA: 0x0019E98D File Offset: 0x0019CB8D
	public RenderTexture AdaptationTexture
	{
		get
		{
			return this.renderTexture_3;
		}
	}

	// Token: 0x17000960 RID: 2400
	// (get) Token: 0x06003B03 RID: 15107 RVA: 0x0019E995 File Offset: 0x0019CB95
	public bool useMedianDoF
	{
		get
		{
			return (this.useBloom || this.useExposure || this.useDof) && this.dofForceEnableMedian;
		}
	}

	// Token: 0x17000961 RID: 2401
	// (get) Token: 0x06003B04 RID: 15108 RVA: 0x0019E9B7 File Offset: 0x0019CBB7
	public RenderTextureFormat RenderTextureFormat_0
	{
		get
		{
			if (this.bool_2)
			{
				return RenderTextureFormat.R8;
			}
			return RenderTextureFormat.ARGB32;
		}
	}

	// Token: 0x17000962 RID: 2402
	// (get) Token: 0x06003B05 RID: 15109 RVA: 0x00358DAC File Offset: 0x00356FAC
	// (set) Token: 0x06003B06 RID: 15110 RVA: 0x0019E9C5 File Offset: 0x0019CBC5
	public int aoSampleCountValue
	{
		get
		{
			SampleCount sampleCount = this.aoSampleCount;
			if (sampleCount == SampleCount.Low)
			{
				return 10;
			}
			if (sampleCount == SampleCount.Medium)
			{
				return 14;
			}
			if (sampleCount != SampleCount.High)
			{
				return Mathf.Clamp((int)this.aoSampleCount, 1, 256);
			}
			return 18;
		}
		set
		{
			this.aoSampleCount = (SampleCount)value;
		}
	}

	// Token: 0x17000963 RID: 2403
	// (get) Token: 0x06003B07 RID: 15111 RVA: 0x0019E9CE File Offset: 0x0019CBCE
	public bool UsingTerrain
	{
		get
		{
			return Terrain.activeTerrain;
		}
	}

	// Token: 0x17000964 RID: 2404
	// (get) Token: 0x06003B08 RID: 15112 RVA: 0x0019E9DF File Offset: 0x0019CBDF
	public bool IsGBufferAvailable
	{
		get
		{
			return this.camera_0.actualRenderingPath == RenderingPath.DeferredShading;
		}
	}

	// Token: 0x06003B09 RID: 15113 RVA: 0x0019E9EF File Offset: 0x0019CBEF
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x06003B0A RID: 15114 RVA: 0x0019E9FD File Offset: 0x0019CBFD
	public void DontRenderPrismThisFrame()
	{
		this.bool_0 = true;
	}

	// Token: 0x06003B0B RID: 15115 RVA: 0x0019EA06 File Offset: 0x0019CC06
	public Camera GetPrismCamera()
	{
		if (this.camera_0 == null)
		{
			this.camera_0 = base.GetComponent<Camera>();
			this.ssaa_0 = base.GetComponent<SSAA>();
		}
		return this.camera_0;
	}

	// Token: 0x06003B0C RID: 15116 RVA: 0x0019EA34 File Offset: 0x0019CC34
	public void ResetToneParamsRomB()
	{
		this.toneValues = new Vector3(-1f, 2.72f, 0.15f);
		this.secondaryToneValues = new Vector3(0f, 0f, 0f);
	}

	// Token: 0x06003B0D RID: 15117 RVA: 0x0019EA6A File Offset: 0x0019CC6A
	public void ResetToneParamsFilmic()
	{
		this.toneValues = new Vector3(6.2f, 0.5f, 1.7f);
		this.secondaryToneValues = new Vector3(0.004f, 0.06f, 0f);
	}

	// Token: 0x06003B0E RID: 15118 RVA: 0x0019EAA0 File Offset: 0x0019CCA0
	public void ResetToneParamsACES()
	{
		this.toneValues = new Vector3(2.51f, 0.03f, 2.43f);
		this.secondaryToneValues = new Vector3(0.59f, 0.14f, 0f);
	}

	// Token: 0x06003B0F RID: 15119 RVA: 0x0019EAD6 File Offset: 0x0019CCD6
	public void SetGamma(float value)
	{
		this.gammaValue = value;
	}

	// Token: 0x06003B10 RID: 15120 RVA: 0x0019EADF File Offset: 0x0019CCDF
	public void SetChromaticIntensity(float value)
	{
		this.chromaticIntensity = value;
	}

	// Token: 0x06003B11 RID: 15121 RVA: 0x0019EAE8 File Offset: 0x0019CCE8
	public void SetNoiseIntensity(float value)
	{
		this.noiseIntensity = value;
	}

	// Token: 0x06003B12 RID: 15122 RVA: 0x0019EAF1 File Offset: 0x0019CCF1
	public void SetVignetteStrength(float value)
	{
		this.vignetteStrength = value;
	}

	// Token: 0x06003B13 RID: 15123 RVA: 0x0019EAFA File Offset: 0x0019CCFA
	public void SetPrimaryLutStrength(float value)
	{
		this.lutLerpAmount = value;
	}

	// Token: 0x06003B14 RID: 15124 RVA: 0x0019EB03 File Offset: 0x0019CD03
	public void SetSecondaryLutStrength(float value)
	{
		this.secondaryLutLerpAmount = value;
	}

	// Token: 0x06003B15 RID: 15125 RVA: 0x00358DE8 File Offset: 0x00356FE8
	public void SetPrismPreset(PrismPreset preset)
	{
		if (!preset)
		{
			this.useBloom = false;
			this.useDof = false;
			this.useChromaticAberration = false;
			this.useVignette = false;
			this.useNoise = false;
			this.useTonemap = false;
			this.useFog = false;
			this.useNightVision = false;
			this.useExposure = false;
			this.useLut = false;
			this.useSecondLut = false;
			this.useGammaCorrection = false;
			this.useAmbientObscurance = false;
			this.useRays = false;
			this.useUIBlur = false;
			return;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Bloom)
		{
			this.useBloom = preset.useBloom;
			this.bloomType = preset.bloomType;
			this.bloomDownsample = preset.bloomDownsample;
			this.bloomBlurPasses = preset.bloomBlurPasses;
			this.bloomIntensity = preset.bloomIntensity;
			this.bloomThreshold = preset.bloomThreshold;
			this.useBloomStability = preset.useBloomStability;
			this.bloomUseScreenBlend = preset.bloomUseScreenBlend;
			this.useLensDirt = preset.useBloomLensdirt;
			this.dirtIntensity = preset.bloomLensdirtIntensity;
			this.lensDirtTexture = preset.bloomLensdirtTexture;
			this.useFullScreenBlur = preset.useFullScreenBlur;
			this.useUIBlur = preset.useUIBlur;
			this.uiBlurGrabTextureFromPassNumber = preset.uiBlurGrabTextureFromPassNumber;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.DepthOfField)
		{
			this.useDof = preset.useDoF;
			this.dofRadius = preset.dofRadius;
			this.dofSampleAmount = preset.dofSampleCount;
			this.dofBokehFactor = preset.dofBokehFactor;
			this.dofFocusPoint = preset.dofFocusPoint;
			this.dofFocusDistance = preset.dofFocusDistance;
			this.useNearDofBlur = preset.useNearBlur;
			this.dofBlurSkybox = preset.dofBlurSkybox;
			this.dofNearFocusDistance = preset.dofNearFocusDistance;
			this.dofForceEnableMedian = preset.dofForceEnableMedian;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.ChromaticAberration)
		{
			this.useChromaticAberration = preset.useChromaticAb;
			this.aberrationType = preset.aberrationType;
			this.chromaticIntensity = preset.chromIntensity;
			this.chromaticDistanceOne = preset.chromStart;
			this.chromaticDistanceTwo = preset.chromEnd;
			this.useChromaticBlur = preset.useChromaticBlur;
			this.chromaticBlurWidth = preset.chromaticBlurWidth;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Vignette)
		{
			this.useVignette = preset.useVignette;
			this.vignetteStrength = preset.vignetteIntensity;
			this.vignetteEnd = preset.vignetteEnd;
			this.vignetteStart = preset.vignetteStart;
			this.vignetteColor = preset.vignetteColor;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Noise)
		{
			this.useNoise = preset.useNoise;
			this.noiseIntensity = preset.noiseIntensity;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Tonemap)
		{
			this.useTonemap = preset.useTonemap;
			this.tonemapType = preset.toneType;
			this.toneValues = preset.toneValues;
			this.secondaryToneValues = preset.secondaryToneValues;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Exposure)
		{
			this.useExposure = preset.useExposure;
			this.exposureMiddleGrey = preset.exposureMiddleGrey;
			this.exposureLowerLimit = preset.exposureLowerLimit;
			this.exposureUpperLimit = preset.exposureUpperLimit;
			this.exposureSpeed = preset.exposureSpeed;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Gamma)
		{
			this.useGammaCorrection = preset.useGammaCorrection;
			this.gammaValue = preset.gammaValue;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.ColorCorrection)
		{
			this.useLut = preset.useLUT;
			this.lutLerpAmount = preset.lutIntensity;
			this.basedOnTempTex = preset.lutPath;
			this.twoDLookupTex = preset.twoDLookupTex;
			this.useSecondLut = preset.useSecondLut;
			this.secondaryLutLerpAmount = preset.secondaryLutLerpAmount;
			this.secondaryBasedOnTempTex = preset.secondaryLutPath;
			this.secondaryTwoDLookupTex = preset.secondaryTwoDLookupTex;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Nightvision)
		{
			this.useNightVision = preset.useNV;
			this.m_NVColor = preset.nvColor;
			this.m_TargetBleachColor = preset.nvBleachColor;
			this.m_baseLightingContribution = preset.nvLightingContrib;
			this.m_LightSensitivityMultiplier = preset.nvLightSensitivity;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Fog)
		{
			this.useFog = preset.useFog;
			this.fogIntensity = preset.fogIntensity;
			this.fogStartPoint = preset.fogStartPoint;
			this.fogDistance = preset.fogDistance;
			this.fogColor = preset.fogColor;
			this.fogEndColor = preset.fogEndColor;
			this.fogHeight = preset.fogHeight;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.AmbientObscurance)
		{
			this.useAmbientObscurance = preset.useAmbientObscurance;
			this.useAODistanceCutoff = preset.useAODistanceCutoff;
			this.aoIntensity = preset.aoIntensity;
			this.aoRadius = preset.aoRadius;
			this.aoDistanceCutoffStart = preset.aoDistanceCutoffStart;
			this.aoDownsample = preset.aoDownsample;
			this.aoBlurIterations = preset.aoBlurIterations;
			this.aoDistanceCutoffLength = preset.aoDistanceCutoffLength;
			this.aoSampleCount = preset.aoSampleCount;
			this.aoBias = preset.aoBias;
			this.aoBlurFilterDistance = preset.aoBlurFilterDistance;
			this.aoBlurType = preset.aoBlurType;
			this.aoLightingContribution = preset.aoLightingContribution;
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Godrays)
		{
			this.useRays = preset.useRays;
			this.rayWeight = preset.rayWeight;
			this.rayColor = preset.rayColor;
			this.rayThreshold = preset.rayThreshold;
		}
		if (preset.presetType == PrismPresetType.Full || !this.currentPrismPreset)
		{
			this.currentPrismPreset = preset;
		}
		this.Reset();
	}

	// Token: 0x06003B16 RID: 15126 RVA: 0x0035937C File Offset: 0x0035757C
	public void LerpToPreset(PrismPreset preset, float t)
	{
		t = Mathf.Clamp(t, 0f, 1f);
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Bloom)
		{
			this.bloomDownsample = (int)Mathf.Lerp((float)this.currentPrismPreset.bloomDownsample, (float)preset.bloomDownsample, t);
			this.bloomBlurPasses = (int)Mathf.Lerp((float)this.currentPrismPreset.bloomBlurPasses, (float)preset.bloomBlurPasses, t);
			this.bloomIntensity = Mathf.Lerp(this.currentPrismPreset.bloomIntensity, preset.bloomIntensity, t);
			this.bloomThreshold = Mathf.Lerp(this.currentPrismPreset.bloomThreshold, preset.bloomThreshold, t);
			this.dirtIntensity = Mathf.Lerp(this.currentPrismPreset.bloomLensdirtIntensity, preset.bloomLensdirtIntensity, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.DepthOfField)
		{
			this.dofRadius = Mathf.Lerp(this.currentPrismPreset.dofRadius, preset.dofRadius, t);
			this.dofBokehFactor = Mathf.Lerp(this.currentPrismPreset.dofBokehFactor, preset.dofBokehFactor, t);
			this.dofFocusPoint = Mathf.Lerp(this.currentPrismPreset.dofFocusPoint, preset.dofFocusPoint, t);
			this.dofFocusDistance = Mathf.Lerp(this.currentPrismPreset.dofFocusDistance, preset.dofFocusDistance, t);
			this.dofNearFocusDistance = Mathf.Lerp(this.currentPrismPreset.dofNearFocusDistance, preset.dofNearFocusDistance, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.ChromaticAberration)
		{
			this.chromaticIntensity = Mathf.Lerp(this.currentPrismPreset.chromIntensity, preset.chromIntensity, t);
			this.chromaticDistanceOne = Mathf.Lerp(this.currentPrismPreset.chromStart, preset.chromStart, t);
			this.chromaticDistanceTwo = Mathf.Lerp(this.currentPrismPreset.chromEnd, preset.chromEnd, t);
			this.chromaticBlurWidth = Mathf.Lerp(this.currentPrismPreset.chromaticBlurWidth, preset.chromaticBlurWidth, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Vignette)
		{
			this.vignetteStrength = Mathf.Lerp(this.currentPrismPreset.vignetteIntensity, preset.vignetteIntensity, t);
			this.vignetteEnd = Mathf.Lerp(this.currentPrismPreset.vignetteEnd, preset.vignetteEnd, t);
			this.vignetteStart = Mathf.Lerp(this.currentPrismPreset.vignetteStart, preset.vignetteStart, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Noise)
		{
			this.noiseIntensity = Mathf.Lerp(this.currentPrismPreset.noiseIntensity, preset.noiseIntensity, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Tonemap)
		{
			this.toneValues = Vector3.Lerp(this.currentPrismPreset.toneValues, preset.toneValues, t);
			this.secondaryToneValues = Vector3.Lerp(this.currentPrismPreset.secondaryToneValues, preset.secondaryToneValues, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Exposure)
		{
			this.exposureMiddleGrey = Mathf.Lerp(this.currentPrismPreset.exposureMiddleGrey, preset.exposureMiddleGrey, t);
			this.exposureLowerLimit = Mathf.Lerp(this.currentPrismPreset.exposureLowerLimit, preset.exposureLowerLimit, t);
			this.exposureUpperLimit = Mathf.Lerp(this.currentPrismPreset.exposureUpperLimit, preset.exposureUpperLimit, t);
			this.exposureSpeed = Mathf.Lerp(this.currentPrismPreset.exposureSpeed, preset.exposureSpeed, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Gamma)
		{
			this.gammaValue = Mathf.Lerp(this.currentPrismPreset.gammaValue, preset.gammaValue, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.ColorCorrection)
		{
			this.lutLerpAmount = Mathf.Lerp(this.currentPrismPreset.lutIntensity, preset.lutIntensity, t);
			this.secondaryLutLerpAmount = Mathf.Lerp(this.currentPrismPreset.secondaryLutLerpAmount, preset.secondaryLutLerpAmount, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Fog)
		{
			this.fogIntensity = Mathf.Lerp(this.currentPrismPreset.fogIntensity, preset.fogIntensity, t);
			this.fogStartPoint = Mathf.Lerp(this.currentPrismPreset.fogStartPoint, preset.fogStartPoint, t);
			this.fogDistance = Mathf.Lerp(this.currentPrismPreset.fogDistance, preset.fogDistance, t);
			this.fogColor = Color.Lerp(this.currentPrismPreset.fogColor, preset.fogColor, t);
			this.fogEndColor = Color.Lerp(this.currentPrismPreset.fogEndColor, preset.fogEndColor, t);
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.AmbientObscurance)
		{
			this.aoDistanceCutoffStart = Mathf.Lerp(this.currentPrismPreset.aoDistanceCutoffStart, preset.aoDistanceCutoffStart, t);
			this.aoIntensity = Mathf.Lerp(this.currentPrismPreset.aoIntensity, preset.aoIntensity, t);
			this.aoRadius = Mathf.Lerp(this.currentPrismPreset.aoRadius, preset.aoRadius, t);
			this.aoBias = Mathf.Lerp(this.currentPrismPreset.aoBias, preset.aoBias, t);
			this.aoDistanceCutoffLength = Mathf.Lerp(this.currentPrismPreset.aoDistanceCutoffLength, preset.aoDistanceCutoffLength, t);
			this.aoBlurIterations = (int)Mathf.Lerp((float)this.currentPrismPreset.aoBlurIterations, (float)preset.aoBlurIterations, t);
			this.aoLightingContribution = (float)((int)Mathf.Lerp(this.currentPrismPreset.aoLightingContribution, preset.aoLightingContribution, t));
		}
		if (preset.presetType == PrismPresetType.Full || preset.presetType == PrismPresetType.Godrays)
		{
			this.rayWeight = Mathf.Lerp(this.currentPrismPreset.rayWeight, preset.rayWeight, t);
			this.rayColor = Color.Lerp(this.currentPrismPreset.rayColor, preset.rayColor, t);
			this.rayThreshold = Color.Lerp(this.currentPrismPreset.rayThreshold, preset.rayThreshold, t);
		}
	}

	// Token: 0x06003B17 RID: 15127 RVA: 0x0035994C File Offset: 0x00357B4C
	public void OnEnable()
	{
		this.bool_2 = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.R8);
		this.camera_0 = base.GetComponent<Camera>();
		this.ssaa_0 = base.GetComponent<SSAA>();
		if (!this.m_Shader)
		{
			this.m_Shader = GClass872.Find("Hidden/PrismEffects");
			if (!this.m_Shader)
			{
				Debug.LogError("Couldn't find shader for PRISM! You shouldn't see this error.");
			}
		}
		if (!this.m_Shader2)
		{
			this.m_Shader2 = GClass872.Find("Hidden/PrismEffectsSecondary");
			if (!this.m_Shader2)
			{
				Debug.LogError("Couldn't find secondary shader for PRISM! You shouldn't see this error.");
			}
		}
		if (!this.m_Shader3)
		{
			this.m_Shader3 = GClass872.Find("Hidden/PrismEffectsTertiary");
			if (!this.m_Shader3)
			{
				Debug.LogError("Couldn't find tertiary shader for PRISM! You shouldn't see this error.");
			}
		}
		if (!this.m_AOShader)
		{
			this.m_AOShader = GClass872.Find("Hidden/PrismKinoObscurance");
			if (!this.m_AOShader)
			{
				Debug.LogError("Couldn't find ao shader for PRISM! You shouldn't see this error.");
			}
		}
		if (!this.renderTexture_3)
		{
			this.renderTexture_3 = new RenderTexture(this.histWidth, this.histHeight, 0, RenderTextureFormat.ARGB32)
			{
				name = "Current Adaptation Tex"
			};
			this.renderTexture_3.filterMode = FilterMode.Bilinear;
			this.renderTexture_3.autoGenerateMips = false;
		}
		if (this.useUIBlur)
		{
			int num = this.ssaa_0 ? this.ssaa_0.GetInputWidth() : Screen.width;
			int num2 = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : Screen.height;
			this.renderTexture_2 = new RenderTexture(num / this.bloomDownsample, num2 / this.bloomDownsample, 0, RenderTextureFormat.ARGB32);
			this.renderTexture_2.name = "UI Blur Tex";
			this.renderTexture_3.filterMode = FilterMode.Bilinear;
			this.renderTexture_3.autoGenerateMips = false;
		}
		if (this.useDof || this.useFog)
		{
			this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
		}
		if (this.useAmbientObscurance && (!this.IsGBufferAvailable || this.UsingTerrain))
		{
			this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
			this.camera_0.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
		this.bool_1 = true;
	}

	// Token: 0x06003B18 RID: 15128 RVA: 0x0019EB0C File Offset: 0x0019CD0C
	[ContextMenu("DontRenderDepthTexture")]
	public void method_0()
	{
		this.camera_0.depthTextureMode = DepthTextureMode.None;
	}

	// Token: 0x06003B19 RID: 15129 RVA: 0x00359B90 File Offset: 0x00357D90
	public void OnDestroy()
	{
		if (this.list_0 != null)
		{
			foreach (PrismEffects prismEffects in this.list_0)
			{
				prismEffects.m_MasterEffectExposure = null;
			}
		}
		if (this.threeDLookupTex)
		{
			UnityEngine.Object.DestroyImmediate(this.threeDLookupTex);
		}
		this.threeDLookupTex = null;
		this.basedOnTempTex = "";
		this.twoDLookupTex = null;
		if (this.secondaryThreeDLookupTex)
		{
			UnityEngine.Object.DestroyImmediate(this.secondaryThreeDLookupTex);
		}
		this.secondaryThreeDLookupTex = null;
		this.secondaryBasedOnTempTex = "";
		this.secondaryTwoDLookupTex = null;
		this.ssaa_0 = null;
	}

	// Token: 0x06003B1A RID: 15130 RVA: 0x00359C54 File Offset: 0x00357E54
	public void OnDisable()
	{
		if (this.m_Material)
		{
			UnityEngine.Object.DestroyImmediate(this.m_Material);
			this.m_Material = null;
		}
		if (this.m_Material2)
		{
			UnityEngine.Object.DestroyImmediate(this.m_Material2);
			this.m_Material2 = null;
		}
		if (this.m_Material3)
		{
			UnityEngine.Object.DestroyImmediate(this.m_Material3);
			this.m_Material3 = null;
		}
		if (this.m_AOMaterial)
		{
			UnityEngine.Object.DestroyImmediate(this.m_AOMaterial);
			this.m_AOMaterial = null;
		}
		if (this.m_AOShader == this.m_Shader || this.m_Shader2 == this.m_Shader || this.m_Shader3 == this.m_Shader)
		{
			this.m_AOShader = null;
			this.m_Shader2 = null;
			this.m_Shader3 = null;
		}
		if (this.threeDLookupTex)
		{
			UnityEngine.Object.DestroyImmediate(this.threeDLookupTex);
			this.basedOnTempTex = "";
		}
		if (this.secondaryThreeDLookupTex)
		{
			UnityEngine.Object.DestroyImmediate(this.secondaryThreeDLookupTex);
			this.secondaryBasedOnTempTex = "";
		}
		if (this.renderTexture_3)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_3);
			this.renderTexture_3 = null;
		}
		if (this.renderTexture_2)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_2);
			this.renderTexture_2 = null;
		}
	}

	// Token: 0x06003B1B RID: 15131 RVA: 0x0019EB1A File Offset: 0x0019CD1A
	public Material method_1(Shader shader)
	{
		if (!shader)
		{
			return null;
		}
		return new Material(shader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	// Token: 0x06003B1C RID: 15132 RVA: 0x0019EB34 File Offset: 0x0019CD34
	public void Reset()
	{
		this.OnDisable();
		this.OnEnable();
	}

	// Token: 0x06003B1D RID: 15133 RVA: 0x00359DB0 File Offset: 0x00357FB0
	public bool method_2()
	{
		if (this.m_Material == null && this.m_Shader != null && this.m_Shader.isSupported)
		{
			this.m_Material = this.method_1(this.m_Shader);
		}
		if (this.m_Material2 == null && this.m_Shader2 != null && this.m_Shader2.isSupported)
		{
			this.m_Material2 = this.method_1(this.m_Shader2);
		}
		if (this.m_Material3 == null && this.m_Shader3 != null && this.m_Shader3.isSupported)
		{
			this.m_Material3 = this.method_1(this.m_Shader3);
		}
		if (this.m_AOMaterial == null && this.m_AOShader != null && this.m_AOShader.isSupported)
		{
			this.m_AOMaterial = this.method_1(this.m_AOShader);
		}
		if (!this.m_Shader.isSupported)
		{
			Debug.LogError("Prism is not supported on this platform, or you have a shader compilation error somewhere. Disabling.");
			base.enabled = false;
			return false;
		}
		if (!this.m_Shader2.isSupported)
		{
			Debug.LogError("Prism (secondary shader) is not supported on this platform. Disabling.");
			base.enabled = false;
			return false;
		}
		if (!this.m_Shader3.isSupported)
		{
			Debug.LogError("Prism (tertiary shader) is not supported on this platform. Disabling some effects.");
			this.m_Shader3 = this.m_Shader;
			this.useRays = false;
		}
		if (!this.m_AOShader.isSupported)
		{
			Debug.LogError("Prism (AO) is not supported on this platform, or you have a shader compilation error somewhere. Disabling AO.");
			this.m_AOShader = this.m_Shader;
			this.useAmbientObscurance = false;
		}
		if (this.useLut && this.threeDLookupTex == null && this.twoDLookupTex)
		{
			this.Convert(this.twoDLookupTex, false);
			if (this.threeDLookupTex == null)
			{
				this.useLut = false;
				Debug.LogWarning("No LUT found - disabling LookupTexture");
			}
		}
		if (this.useLut && this.useSecondLut && this.secondaryThreeDLookupTex == null && this.secondaryTwoDLookupTex)
		{
			this.Convert(this.secondaryTwoDLookupTex, true);
			if (this.secondaryThreeDLookupTex == null)
			{
				this.useSecondLut = false;
				Debug.LogWarning("No secondary LUT found - disabling secondary LookupTexture");
			}
		}
		return true;
	}

	// Token: 0x06003B1E RID: 15134 RVA: 0x00359FE4 File Offset: 0x003581E4
	public void UpdateShaderValues()
	{
		if (this.m_Material == null)
		{
			return;
		}
		this.m_Material.shaderKeywords = null;
		this.m_Material2.shaderKeywords = null;
		this.m_AOMaterial.shaderKeywords = null;
		if (this.useBloom)
		{
			if (this.bloomType == BloomType.Simple)
			{
				Shader.DisableKeyword("PRISM_HDR_BLOOM");
				Shader.EnableKeyword("PRISM_SIMPLE_BLOOM");
				this.m_Material2.SetFloat(PrismEffects.int_0, this.bloomIntensity);
				this.m_Material2.SetFloat(PrismEffects.int_1, this.bloomThreshold);
				this.m_Material.SetFloat(PrismEffects.int_0, this.bloomIntensity);
				this.m_Material.SetFloat(PrismEffects.int_1, this.bloomThreshold);
				if (!this.camera_0.allowHDR)
				{
					Shader.EnableKeyword("PRISM_BLOOM_SCREENBLEND");
				}
				else
				{
					Shader.DisableKeyword("PRISM_BLOOM_SCREENBLEND");
				}
			}
			else if (this.bloomType == BloomType.HDR)
			{
				Shader.DisableKeyword("PRISM_SIMPLE_BLOOM");
				Shader.EnableKeyword("PRISM_HDR_BLOOM");
				Shader.DisableKeyword("PRISM_BLOOM_SCREENBLEND");
				this.m_Material.SetFloat(PrismEffects.int_1, this.bloomThreshold);
				this.m_Material2.SetFloat(PrismEffects.int_1, this.bloomThreshold);
				this.m_Material2.SetFloat(PrismEffects.int_0, this.bloomIntensity);
				this.m_Material.SetFloat(PrismEffects.int_0, this.bloomIntensity);
			}
			float value = this.dirtIntensity * this.dirtIntensity;
			this.m_Material.SetFloat(PrismEffects.int_2, value);
			this.m_Material2.SetFloat(PrismEffects.int_2, value);
			if (this.useUIBlur)
			{
				Shader.EnableKeyword("PRISM_UIBLUR");
			}
			else
			{
				Shader.DisableKeyword("PRISM_UIBLUR");
			}
		}
		else
		{
			Shader.DisableKeyword("PRISM_HDR_BLOOM");
			Shader.EnableKeyword("PRISM_SIMPLE_BLOOM");
			Shader.DisableKeyword("PRISM_BLOOM_SCREENBLEND");
			Shader.DisableKeyword("PRISM_USE_STABLEBLOOM");
			Shader.DisableKeyword("PRISM_USE_BLOOM");
			Shader.DisableKeyword("PRISM_UIBLUR");
		}
		this.method_3();
		if (this.useFog)
		{
			this.method_5(this.m_Material);
		}
		else
		{
			this.m_Material.SetFloat(PrismEffects.int_3, 0f);
		}
		if (this.useVignette)
		{
			this.m_Material.SetFloat(PrismEffects.int_4, this.vignetteStart);
			this.m_Material.SetFloat(PrismEffects.int_5, this.vignetteEnd);
			this.m_Material.SetFloat(PrismEffects.int_6, this.vignetteStrength);
			this.m_Material.SetColor(PrismEffects.int_7, this.vignetteColor);
		}
		else
		{
			this.m_Material.SetFloat(PrismEffects.int_6, 0f);
		}
		if (this.useNightVision)
		{
			this.m_Material.SetVector(PrismEffects.int_8, this.m_NVColor);
			this.m_Material.SetVector(PrismEffects.int_9, this.m_TargetBleachColor);
			this.m_Material.SetFloat(PrismEffects.int_10, this.m_baseLightingContribution);
			this.m_Material.SetFloat(PrismEffects.int_11, this.m_LightSensitivityMultiplier);
		}
		if (this.useNoise)
		{
			new Vector2(this.noiseIntensity * 0.01f, this.noiseIntensity);
			this.m_Material.SetVector(PrismEffects.int_12, new Vector2(this.noiseIntensity * 0.01f, this.noiseIntensity));
			this.m_Material.SetTexture(PrismEffects.int_13, this.noiseTexture);
			Vector2 v = new Vector2(0.5f - UnityEngine.Random.value, 0.5f - UnityEngine.Random.value);
			this.m_Material.SetVector(PrismEffects.int_14, v);
		}
		if (this.useChromaticAberration)
		{
			float value2 = this.chromaticIntensity * this.chromaticIntensity;
			float z;
			if (this.aberrationType == AberrationType.Vertical)
			{
				z = 1f;
			}
			else
			{
				z = 0f;
			}
			this.m_Material.SetFloat(PrismEffects.int_15, value2);
			this.m_Material2.SetFloat(PrismEffects.int_15, value2);
			this.m_Material.SetVector(PrismEffects.int_16, new Vector4(this.chromaticDistanceOne, this.chromaticDistanceTwo, z, 0f));
			this.m_Material2.SetVector(PrismEffects.int_16, new Vector4(this.chromaticDistanceOne, this.chromaticDistanceTwo, z, 0f));
		}
		else
		{
			this.m_Material.SetFloat(PrismEffects.int_15, 0f);
		}
		if (this.useTonemap)
		{
			this.m_Material.SetVector(PrismEffects.int_17, new Vector4(this.toneValues.x, this.toneValues.y, this.toneValues.z, this.toneValues.z));
			this.m_Material.SetVector(PrismEffects.int_18, new Vector4(this.secondaryToneValues.x, this.secondaryToneValues.y, this.secondaryToneValues.z, this.secondaryToneValues.z));
		}
		if (this.useGammaCorrection)
		{
			this.m_Material.SetFloat(PrismEffects.int_19, this.gammaValue);
		}
		else
		{
			this.m_Material.SetFloat(PrismEffects.int_19, 0f);
		}
		if (this.useDof)
		{
			this.method_9(this.m_Material);
		}
		if (this.useSharpen)
		{
			this.m_Material2.SetFloat(PrismEffects.int_20, this.sharpenAmount);
		}
		if (this.useLensDirt)
		{
			this.m_Material.SetTexture(PrismEffects.int_21, this.lensDirtTexture);
			this.m_Material2.SetTexture(PrismEffects.int_21, this.lensDirtTexture);
		}
		else
		{
			this.m_Material.SetFloat(PrismEffects.int_2, 0f);
		}
		if (this.useExposure)
		{
			this.m_Material.SetFloat(PrismEffects.int_22, this.exposureLowerLimit);
			this.m_Material.SetFloat(PrismEffects.int_23, this.exposureUpperLimit);
			this.m_Material.SetFloat(PrismEffects.int_24, this.exposureMiddleGrey);
			this.m_Material2.SetFloat(PrismEffects.int_25, this.exposureSpeed);
			this.m_Material2.SetFloat(PrismEffects.int_22, this.exposureLowerLimit);
			this.m_Material2.SetFloat(PrismEffects.int_23, this.exposureUpperLimit);
			this.m_Material2.SetFloat(PrismEffects.int_24, this.exposureMiddleGrey);
			Shader.EnableKeyword("PRISM_USE_EXPOSURE");
		}
		else
		{
			Shader.DisableKeyword("PRISM_USE_EXPOSURE");
		}
		Shader.DisableKeyword("PRISM_DOF_LOWSAMPLE");
		Shader.DisableKeyword("PRISM_DOF_MEDSAMPLE");
		if (this.useDof)
		{
			if (this.dofSampleAmount == DoFSamples.Low)
			{
				Shader.EnableKeyword("PRISM_DOF_LOWSAMPLE");
			}
			else if (this.dofSampleAmount == DoFSamples.Medium)
			{
				Shader.EnableKeyword("PRISM_DOF_MEDSAMPLE");
			}
			else
			{
				Shader.EnableKeyword("PRISM_DOF_MEDSAMPLE");
				Debug.LogWarning("High sample DoF is currently deprecated. If you want to increase your DoF samples, change around line 81 ('DOF_SAMPLES') in PRISM.cginc to a higher number");
				this.dofSampleAmount = DoFSamples.Medium;
			}
			if (this.useNearDofBlur)
			{
				Shader.EnableKeyword("PRISM_DOF_USENEARBLUR");
			}
			else
			{
				Shader.DisableKeyword("PRISM_DOF_USENEARBLUR");
			}
		}
		else
		{
			Shader.DisableKeyword("PRISM_DOF_USENEARBLUR");
			if (this.useFullScreenBlur)
			{
				this.m_Material.EnableKeyword("PRISM_DOF_USENEARBLUR");
				this.m_Material2.EnableKeyword("PRISM_DOF_USENEARBLUR");
			}
			else
			{
				this.m_Material.DisableKeyword("PRISM_DOF_USENEARBLUR");
				this.m_Material2.DisableKeyword("PRISM_DOF_USENEARBLUR");
			}
		}
		this.method_7();
		this.method_8();
		if (!this.useLut)
		{
			this.m_Material.DisableKeyword("PRISM_GAMMA_LOOKUP");
			this.m_Material.DisableKeyword("PRISM_LINEAR_LOOKUP");
		}
		else if (this.camera_0.allowHDR)
		{
			this.m_Material.EnableKeyword("PRISM_LINEAR_LOOKUP");
			this.m_Material.DisableKeyword("PRISM_GAMMA_LOOKUP");
		}
		else
		{
			this.m_Material.EnableKeyword("PRISM_GAMMA_LOOKUP");
			this.m_Material.DisableKeyword("PRISM_LINEAR_LOOKUP");
		}
		if (this.useTonemap && this.tonemapType == TonemapType.Filmic)
		{
			this.m_Material.EnableKeyword("PRISM_FILMIC_TONEMAP");
			Shader.EnableKeyword("PRISM_FILMIC_TONEMAP");
			Shader.DisableKeyword("PRISM_ROMB_TONEMAP");
			Shader.DisableKeyword("PRISM_ACES_TONEMAP");
		}
		else if (this.useTonemap && this.tonemapType == TonemapType.RomB)
		{
			this.m_Material.EnableKeyword("PRISM_ROMB_TONEMAP");
			Shader.EnableKeyword("PRISM_ROMB_TONEMAP");
			Shader.DisableKeyword("PRISM_FILMIC_TONEMAP");
			Shader.DisableKeyword("PRISM_ACES_TONEMAP");
		}
		else if (this.useTonemap && this.tonemapType == TonemapType.ACES)
		{
			this.m_Material.EnableKeyword("PRISM_ACES_TONEMAP");
			Shader.EnableKeyword("PRISM_ACES_TONEMAP");
			Shader.DisableKeyword("PRISM_FILMIC_TONEMAP");
			Shader.DisableKeyword("PRISM_ROMB_TONEMAP");
		}
		else
		{
			Shader.DisableKeyword("PRISM_FILMIC_TONEMAP");
			Shader.DisableKeyword("PRISM_ROMB_TONEMAP");
			Shader.DisableKeyword("PRISM_ACES_TONEMAP");
		}
		if (this.useNoise)
		{
			if (this.ssaa_0 != null && this.ssaa_0.UsesDLSSUpscaler())
			{
				this.m_Material.SetFloat(PrismEffects.int_26, 0f);
			}
			else
			{
				this.m_Material.SetFloat(PrismEffects.int_26, 1f);
			}
		}
		else
		{
			this.m_Material.SetFloat(PrismEffects.int_26, 0f);
		}
		if (this.useNightVision)
		{
			this.m_Material.SetFloat(PrismEffects.int_27, 1f);
			Shader.EnableKeyword("PRISM_USE_NIGHTVISION");
		}
		else
		{
			this.m_Material.SetFloat(PrismEffects.int_27, 0f);
			Shader.DisableKeyword("PRISM_USE_NIGHTVISION");
		}
		if (this.useRays)
		{
			this.method_4(this.m_Material3);
			this.method_4(this.m_Material);
		}
		else
		{
			this.m_Material.SetFloat(PrismEffects.int_28, 0f);
		}
		if (this.useAmbientObscurance)
		{
			if (!this.IsGBufferAvailable || this.UsingTerrain)
			{
				this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
				this.camera_0.depthTextureMode |= DepthTextureMode.DepthNormals;
			}
			this.m_Material.SetFloat(PrismEffects.int_29, this.aoIntensity);
			this.m_Material.SetFloat(PrismEffects.int_30, this.aoLightingContribution);
			if (!this.useAODistanceCutoff && !this.useDof)
			{
				this.m_AOMaterial.DisableKeyword("_AOCUTOFF_ON");
			}
			else
			{
				this.m_AOMaterial.EnableKeyword("_AOCUTOFF_ON");
			}
			if (this.IsGBufferAvailable && !this.UsingTerrain)
			{
				this.m_AOMaterial.EnableKeyword("_SOURCE_GBUFFER");
			}
			else
			{
				this.m_AOMaterial.DisableKeyword("_SOURCE_GBUFFER");
			}
			if (this.aoSampleCount == SampleCount.Low)
			{
				this.m_AOMaterial.EnableKeyword("_AOSAMPLECOUNT_LOWEST");
				this.m_AOMaterial.DisableKeyword("_AOSAMPLECOUNT_CUSTOM");
				this.m_AOMaterial.SetInt(PrismEffects.int_31, this.aoSampleCountValue);
			}
			else
			{
				this.m_AOMaterial.EnableKeyword("_AOSAMPLECOUNT_CUSTOM");
				this.m_AOMaterial.DisableKeyword("_AOSAMPLECOUNT_LOWEST");
				this.m_AOMaterial.SetInt(PrismEffects.int_31, this.aoSampleCountValue);
			}
			this.m_AOMaterial.SetInt(PrismEffects.int_32, this.aoSampleCountValue);
			return;
		}
		this.m_Material.SetFloat(PrismEffects.int_29, this.aoMinIntensity);
	}

	// Token: 0x06003B1F RID: 15135 RVA: 0x0035AAD0 File Offset: 0x00358CD0
	public void method_3()
	{
		if ((this.useBloom && !this.useBloomStability) || (this.useBloom && !this.renderTexture_1))
		{
			Shader.EnableKeyword("PRISM_USE_BLOOM");
			Shader.DisableKeyword("PRISM_USE_STABLEBLOOM");
		}
		else if (this.useBloom && this.useBloomStability)
		{
			Shader.EnableKeyword("PRISM_USE_STABLEBLOOM");
			Shader.DisableKeyword("PRISM_USE_BLOOM");
		}
		else
		{
			Shader.DisableKeyword("PRISM_USE_STABLEBLOOM");
			Shader.DisableKeyword("PRISM_USE_BLOOM");
		}
		if (this.bloomUseScreenBlend)
		{
			Shader.EnableKeyword("PRISM_BLOOM_SCREENBLEND");
			return;
		}
		Shader.DisableKeyword("PRISM_BLOOM_SCREENBLEND");
	}

	// Token: 0x06003B20 RID: 15136 RVA: 0x0035AB70 File Offset: 0x00358D70
	public void method_4(Material raysMaterial)
	{
		raysMaterial.SetFloat(PrismEffects.int_28, this.rayWeight);
		raysMaterial.SetColor(PrismEffects.int_33, this.rayColor);
		raysMaterial.SetColor(PrismEffects.int_34, this.rayThreshold);
		if (!this.rayTransform)
		{
			raysMaterial.SetVector(PrismEffects.int_35, new Vector4(base.transform.position.x, base.transform.position.y, base.transform.position.z, 1f));
			return;
		}
		Vector3 vector = this.camera_0.WorldToViewportPoint(this.rayTransform.position);
		raysMaterial.SetVector(PrismEffects.int_35, new Vector4(vector.x, vector.y, vector.z, this.rayWeight));
		if (vector.z >= 0f)
		{
			raysMaterial.SetColor(PrismEffects.int_33, this.rayColor);
			return;
		}
		raysMaterial.SetColor(PrismEffects.int_33, Color.black);
	}

	// Token: 0x06003B21 RID: 15137 RVA: 0x0035AC74 File Offset: 0x00358E74
	public void method_5(Material fogMaterial)
	{
		fogMaterial.SetFloat(PrismEffects.int_36, this.fogHeight);
		fogMaterial.SetFloat(PrismEffects.int_3, 1f);
		fogMaterial.SetFloat(PrismEffects.int_37, this.fogDistance);
		fogMaterial.SetFloat(PrismEffects.int_38, this.fogStartPoint);
		fogMaterial.SetColor(PrismEffects.int_39, this.fogColor);
		fogMaterial.SetColor(PrismEffects.int_40, this.fogEndColor);
		if (this.fogAffectSkybox)
		{
			fogMaterial.SetFloat(PrismEffects.int_41, 1f);
		}
		else
		{
			fogMaterial.SetFloat(PrismEffects.int_41, 0.9999999f);
		}
		fogMaterial.SetMatrix(PrismEffects.int_42, this.camera_0.cameraToWorldMatrix);
	}

	// Token: 0x06003B22 RID: 15138 RVA: 0x0035AD28 File Offset: 0x00358F28
	public void method_6(Material aoMaterial)
	{
		this.m_Material.SetFloat(PrismEffects.int_30, this.aoLightingContribution);
		aoMaterial.SetFloat(PrismEffects.int_29, this.aoIntensity);
		aoMaterial.SetFloat(PrismEffects.int_43, this.aoRadius);
		aoMaterial.SetFloat(PrismEffects.int_44, this.aoBias * 0.02f);
		aoMaterial.SetFloat(PrismEffects.int_45, this.aoDownsample ? 0.5f : 1f);
		if (this.useDof)
		{
			aoMaterial.SetFloat(PrismEffects.int_46, this.dofFocusPoint);
			aoMaterial.SetFloat(PrismEffects.int_47, this.dofFocusDistance);
		}
		else
		{
			aoMaterial.SetFloat(PrismEffects.int_46, this.aoDistanceCutoffStart);
			aoMaterial.SetFloat(PrismEffects.int_47, this.aoDistanceCutoffLength);
		}
		aoMaterial.SetMatrix(PrismEffects.int_48, this.camera_0.cameraToWorldMatrix);
		int num = this.ssaa_0 ? this.ssaa_0.GetInputWidth() : Screen.width;
		int num2 = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : Screen.height;
		Matrix4x4 projectionMatrix = this.camera_0.projectionMatrix;
		Vector4 value = new Vector4(-2f / ((float)num * projectionMatrix[0]), -2f / ((float)num2 * projectionMatrix[5]), (1f - projectionMatrix[2]) / projectionMatrix[0], (1f + projectionMatrix[6]) / projectionMatrix[5]);
		aoMaterial.SetVector(PrismEffects.int_49, value);
	}

	// Token: 0x06003B23 RID: 15139 RVA: 0x0035AEB8 File Offset: 0x003590B8
	public void method_7()
	{
		if (this.useLut && this.twoDLookupTex && this.threeDLookupTex)
		{
			int width = this.threeDLookupTex.width;
			this.threeDLookupTex.wrapMode = TextureWrapMode.Clamp;
			this.m_Material.SetFloat(PrismEffects.int_50, (float)(width - 1) / (1f * (float)width));
			this.m_Material.SetFloat(PrismEffects.int_51, 1f / (2f * (float)width));
			this.m_Material.SetTexture(PrismEffects.int_52, this.threeDLookupTex);
			this.m_Material.SetFloat(PrismEffects.int_53, this.lutLerpAmount);
			return;
		}
		this.m_Material.SetFloat(PrismEffects.int_53, 0f);
	}

	// Token: 0x06003B24 RID: 15140 RVA: 0x0035AF88 File Offset: 0x00359188
	public void method_8()
	{
		if (this.useSecondLut && this.secondaryTwoDLookupTex && this.secondaryThreeDLookupTex)
		{
			int width = this.secondaryThreeDLookupTex.width;
			this.secondaryThreeDLookupTex.wrapMode = TextureWrapMode.Clamp;
			this.m_Material.SetFloat(PrismEffects.int_54, (float)(width - 1) / (1f * (float)width));
			this.m_Material.SetFloat(PrismEffects.int_55, 1f / (2f * (float)width));
			this.m_Material.SetTexture(PrismEffects.int_56, this.secondaryThreeDLookupTex);
			this.m_Material.SetFloat(PrismEffects.int_57, this.secondaryLutLerpAmount);
			return;
		}
		this.m_Material.SetFloat(PrismEffects.int_57, 0f);
	}

	// Token: 0x06003B25 RID: 15141 RVA: 0x0019EB42 File Offset: 0x0019CD42
	public void SetDofTransform(Transform target)
	{
		this.dofFocusTransform = target;
	}

	// Token: 0x06003B26 RID: 15142 RVA: 0x0019EB4B File Offset: 0x0019CD4B
	public void SetDofPoint(Vector3 point)
	{
		this.dofFocusPoint = Vector3.Distance(this.camera_0.transform.position, point);
	}

	// Token: 0x06003B27 RID: 15143 RVA: 0x0019EB69 File Offset: 0x0019CD69
	public void ResetDofTransform()
	{
		this.dofFocusTransform = null;
	}

	// Token: 0x06003B28 RID: 15144 RVA: 0x0035B058 File Offset: 0x00359258
	public void method_9(Material targetMat)
	{
		if (this.dofFocusTransform)
		{
			targetMat.SetFloat(PrismEffects.int_58, Vector3.Distance(base.transform.position, this.dofFocusTransform.position));
		}
		else
		{
			targetMat.SetFloat(PrismEffects.int_58, this.dofFocusPoint);
		}
		targetMat.SetFloat(PrismEffects.int_59, this.dofFocusDistance);
		targetMat.SetFloat(PrismEffects.int_60, this.dofRadius);
		targetMat.SetFloat(PrismEffects.int_61, this.dofBokehFactor);
		if (this.useNearDofBlur)
		{
			targetMat.SetFloat(PrismEffects.int_62, 1f);
			targetMat.SetFloat(PrismEffects.int_63, this.dofNearFocusDistance);
		}
		else
		{
			targetMat.SetFloat(PrismEffects.int_62, 0f);
		}
		if (this.dofBlurSkybox)
		{
			targetMat.SetFloat(PrismEffects.int_64, 1f);
			return;
		}
		targetMat.SetFloat(PrismEffects.int_64, 0.9999999f);
	}

	// Token: 0x06003B29 RID: 15145 RVA: 0x0035B144 File Offset: 0x00359344
	public void method_10(RenderTexture source, RenderTextureFormat rtFormat)
	{
		RenderTexture renderTexture = RenderTexture.GetTemporary(source.width / 2, source.width / 2, 0, rtFormat);
		renderTexture.name = "PeismEffects DownSampledTex";
		renderTexture.filterMode = FilterMode.Bilinear;
		DebugGraphics.Blit(source, renderTexture, this.m_Material2, 3);
		int num = this.histWidth;
		while (renderTexture.height > num || renderTexture.width > num)
		{
			int num2 = renderTexture.width / 2;
			if (num2 < num)
			{
				num2 = num;
			}
			int num3 = renderTexture.height / 2;
			if (num3 < num)
			{
				num3 = num;
			}
			RenderTexture temporary = RenderTexture.GetTemporary(num2, num3, 0, rtFormat);
			temporary.name = "Prism Effects rtTempDst";
			DebugGraphics.Blit(renderTexture, temporary, this.m_Material2, 2);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
		}
		this.renderTexture_3.MarkRestoreExpected();
		int pass = 4;
		if (this.bool_1)
		{
			Graphics.Blit(renderTexture, this.renderTexture_3);
		}
		else
		{
			DebugGraphics.Blit(renderTexture, this.renderTexture_3, this.m_Material2, pass);
		}
		this.m_Material.SetTexture(PrismEffects.int_65, this.renderTexture_3);
		this.m_Material2.SetTexture(PrismEffects.int_65, this.renderTexture_3);
		RenderTexture.ReleaseTemporary(renderTexture);
	}

	// Token: 0x06003B2A RID: 15146 RVA: 0x0035B264 File Offset: 0x00359464
	public RenderTexture method_11(RenderTexture tex, int iterations = 1)
	{
		for (int i = 0; i < iterations; i++)
		{
			Vector2 v = new Vector2(0f, 1f);
			RenderTexture temporary = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32);
			temporary.name = "Prism Effects BlurOne";
			this.m_Material2.SetVector(PrismEffects.int_66, v);
			DebugGraphics.Blit(tex, temporary, this.m_Material2, 8);
			v = new Vector2(1f, 0f);
			this.m_Material2.SetVector(PrismEffects.int_66, v);
			DebugGraphics.Blit(temporary, tex, this.m_Material2, 8);
			RenderTexture.ReleaseTemporary(temporary);
		}
		RenderTexture.ReleaseTemporary(tex);
		return tex;
	}

	// Token: 0x06003B2B RID: 15147 RVA: 0x0035B31C File Offset: 0x0035951C
	[ImageEffectTransformsToLDR]
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestinationHDRToLDR(out source, out destination);
		}
		this.method_12(source, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestinationHDRToLDR(source, destination);
		}
	}

	// Token: 0x06003B2C RID: 15148 RVA: 0x0035B374 File Offset: 0x00359574
	public void method_12(RenderTexture source, RenderTexture destination)
	{
		bool flag = true;
		if (this.bool_0)
		{
			Graphics.CopyTexture(source, destination);
			this.bool_0 = false;
			return;
		}
		if (this.method_2() && flag)
		{
			EnvironmentManager instance = EnvironmentManager.Instance;
			if (instance != null)
			{
				this.exposureSpeed = instance.PrismExposureSpeed;
				this.exposureMiddleGrey = instance.PrismExposureOffset;
			}
			this.UpdateShaderValues();
			if (this.threeDLookupTex == null && this.useLut)
			{
				this.SetIdentityLut(false);
			}
			if (this.secondaryThreeDLookupTex == null && this.useSecondLut)
			{
				this.SetIdentityLut(true);
			}
			RenderTextureFormat renderTextureFormat = RuntimeUtilities.defaultHDRRenderTextureFormat;
			if (this.camera_0.allowHDR)
			{
				renderTextureFormat = RuntimeUtilities.defaultHDRRenderTextureFormat;
			}
			else
			{
				renderTextureFormat = RenderTextureFormat.ARGB32;
			}
			if (this.isParentPrism)
			{
				if (!this.renderTexture_0 || this.renderTexture_0.width != source.width || this.renderTexture_0.height != source.height)
				{
					this.renderTexture_0 = new RenderTexture(source.width, source.height, 16, RenderTextureFormat.RHalf, RenderTextureReadWrite.Linear);
					this.renderTexture_0.name = "PrismEffects DepthTex";
				}
				Graphics.SetRenderTarget(this.renderTexture_0);
				GL.Clear(true, true, Color.white);
				DebugGraphics.Blit(source, this.renderTexture_0, this.m_Material3, 5);
				Shader.SetGlobalTexture(PrismEffects.int_67, this.renderTexture_0);
				if (this.debugDofPass)
				{
					DebugGraphics.Blit(this.renderTexture_0, destination, this.m_Material3, 6);
					return;
				}
			}
			int num = 1;
			if (this.aoDownsample)
			{
				num = 2;
			}
			int width = source.width / num;
			int height = source.height / num;
			int width2 = source.width / 4;
			int height2 = source.height / 4;
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
			temporary.name = "Prism Effects AO RT";
			RenderTexture temporary2 = RenderTexture.GetTemporary(source.width, source.height, 0, renderTextureFormat);
			temporary2.name = "Prism Effects TempDofDest";
			RenderTexture temporary3 = RenderTexture.GetTemporary(source.width, source.height, 0, renderTextureFormat);
			temporary3.name = "Prism Effects TempDest";
			RenderTexture temporary4 = RenderTexture.GetTemporary(width2, height2, 0, RenderTextureFormat.ARGB32);
			temporary4.name = "Prism Effects Rays Tex";
			RenderTexture temporary5 = RenderTexture.GetTemporary(source.width / 2, source.height / 2, 0, renderTextureFormat);
			temporary5.name = "Prism Effects FullSizeMedian";
			RenderTexture temporary6 = RenderTexture.GetTemporary(source.width, source.height, 0, renderTextureFormat);
			temporary6.name = "Prism Effects DofTex";
			if (this.useAmbientObscurance)
			{
				this.method_6(this.m_AOMaterial);
				DebugGraphics.Blit(null, temporary, this.m_AOMaterial, 0);
				if (this.aoBlurType == AOBlurType.Fast)
				{
					for (int i = 0; i < this.aoBlurIterations; i++)
					{
						this.m_AOMaterial.SetVector(PrismEffects.int_77, new Vector4(-1f, 0f, 0f, 0f));
						RenderTexture temporary7 = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
						temporary7.name = "PrismEffects TmpRT3";
						DebugGraphics.Blit(temporary, temporary7, this.m_AOMaterial, (int)this.aoBlurType);
						RenderTexture.ReleaseTemporary(temporary);
						this.m_AOMaterial.SetVector(PrismEffects.int_77, new Vector4(0f, 1f, 0f, 0f));
						temporary = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
						temporary.name = "PrismEffects AOTex";
						DebugGraphics.Blit(temporary7, temporary, this.m_AOMaterial, (int)this.aoBlurType);
						RenderTexture.ReleaseTemporary(temporary7);
					}
				}
				else
				{
					for (int j = 0; j < this.aoBlurIterations; j++)
					{
						for (int k = 0; k < 2; k++)
						{
							this.m_AOMaterial.SetVector(PrismEffects.int_77, new Vector4(-1f, 0f, 0f, 0f));
							RenderTexture temporary7 = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
							temporary7.name = "PrismEffects TmpRT3";
							DebugGraphics.Blit(temporary, temporary7, this.m_AOMaterial, (int)(this.aoBlurType + k));
							RenderTexture.ReleaseTemporary(temporary);
							this.m_AOMaterial.SetVector(PrismEffects.int_77, new Vector4(0f, 1f, 0f, 0f));
							temporary = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
							temporary.name = "PrismEffects AOTex";
							DebugGraphics.Blit(temporary7, temporary, this.m_AOMaterial, (int)(this.aoBlurType + k));
							RenderTexture.ReleaseTemporary(temporary7);
						}
					}
				}
				if (this.aoShowDebug)
				{
					DebugGraphics.Blit(temporary, destination, this.m_AOMaterial, 2);
					goto IL_FC9;
				}
				this.m_Material.SetTexture(PrismEffects.int_78, temporary);
				if (this.isParentPrism)
				{
					Shader.SetGlobalFloat(PrismEffects.int_29, this.aoIntensity);
					Shader.SetGlobalTexture(PrismEffects.int_78, temporary);
				}
			}
			if (this.useMedianDoF)
			{
				DebugGraphics.Blit(source, temporary5, this.m_Material2, 6);
				this.m_Material.SetTexture(PrismEffects.int_68, temporary5);
				this.m_Material.SetFloat(PrismEffects.int_69, 1f);
			}
			else
			{
				this.m_Material.SetTexture(PrismEffects.int_68, source);
				this.m_Material.SetFloat(PrismEffects.int_69, 0f);
			}
			if (this.debugDofPass && this.useDof)
			{
				this.method_9(this.m_Material2);
				DebugGraphics.Blit(source, destination, this.m_Material2, 9);
			}
			else
			{
				if (this.useExposure)
				{
					bool flag2 = false;
					if (this.m_MasterEffectExposure != null)
					{
						flag2 = true;
						Graphics.Blit(this.m_MasterEffectExposure.AdaptationTexture, this.renderTexture_3);
						this.m_Material.SetTexture(PrismEffects.int_65, this.renderTexture_3);
						this.m_Material2.SetTexture(PrismEffects.int_65, this.renderTexture_3);
					}
					if (!flag2)
					{
						if (this.useMedianDoF)
						{
							this.method_10(temporary5, renderTextureFormat);
						}
						else
						{
							this.method_10(source, renderTextureFormat);
						}
					}
					if (this.debugViewExposure)
					{
						DebugGraphics.Blit(source, destination, this.m_Material2, 11);
						goto IL_FC9;
					}
				}
				if (this.useBloom)
				{
					if (this.bloomType == BloomType.HDR)
					{
						this.bloomDownsample = 2;
					}
					int num2 = source.width / this.bloomDownsample;
					int num3 = source.height / this.bloomDownsample;
					RenderTexture renderTexture = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
					renderTexture.name = "Prism Effects HaldRezColorDown";
					renderTexture.filterMode = FilterMode.Bilinear;
					if (this.useMedianDoF)
					{
						if (this.useBloomStability)
						{
							DebugGraphics.Blit(temporary5, renderTexture, this.m_Material2, 6);
						}
						else
						{
							DebugGraphics.Blit(temporary5, renderTexture, this.m_Material2, 6);
						}
					}
					else
					{
						DebugGraphics.Blit(source, renderTexture, this.m_Material2, 6);
					}
					if (this.useRays)
					{
						DebugGraphics.Blit(renderTexture, temporary4, this.m_Material2, 2);
						this.method_13(temporary4);
						if (this.raysShowDebug)
						{
							Graphics.Blit(temporary4, destination);
							RenderTexture.ReleaseTemporary(renderTexture);
							goto IL_FC9;
						}
					}
					RenderTexture renderTexture2 = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
					renderTexture2.name = "Prism Effects Median Colror";
					if (this.bloomType == BloomType.Simple)
					{
						int num4 = 0;
						DebugGraphics.Blit(renderTexture, renderTexture2, this.m_Material2, 5);
						for (int l = 0; l < this.bloomBlurPasses; l++)
						{
							RenderTexture temporary8 = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
							temporary8.name = "Prism Effects Blur4";
							this.m_Material2.SetInt(PrismEffects.int_70, l + num4);
							DebugGraphics.Blit(renderTexture2, temporary8, this.m_Material2, 7);
							if (this.useUIBlur && this.uiBlurGrabTextureFromPassNumber == l && this.renderTexture_2.width > 0 && this.renderTexture_2.height > 0)
							{
								Graphics.Blit(temporary8, this.renderTexture_2);
								Shader.SetGlobalTexture(PrismEffects.int_71, this.renderTexture_2);
							}
							RenderTexture.ReleaseTemporary(renderTexture2);
							renderTexture2 = temporary8;
						}
						this.m_Material.SetTexture(PrismEffects.int_72, renderTexture2);
						if (this.debugBloomTex)
						{
							this.m_Material3.SetFloat(PrismEffects.int_1, this.bloomThreshold);
							this.m_Material3.SetFloat(PrismEffects.int_0, this.bloomIntensity);
							DebugGraphics.Blit(renderTexture2, destination, this.m_Material3, 4);
							RenderTexture.ReleaseTemporary(renderTexture);
							RenderTexture.ReleaseTemporary(renderTexture2);
							goto IL_FC9;
						}
						if (this.renderTexture_1 && this.useBloomStability)
						{
							this.m_Material.SetTexture(PrismEffects.int_73, this.renderTexture_1);
						}
						if (this.renderTexture_1)
						{
							RenderTexture.ReleaseTemporary(this.renderTexture_1);
							this.renderTexture_1 = null;
						}
						if (this.useBloomStability)
						{
							this.renderTexture_1 = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
							this.renderTexture_1.name = "Prism Effects AccumulationBuffer";
							this.renderTexture_1.filterMode = FilterMode.Bilinear;
							Graphics.Blit(renderTexture2, this.renderTexture_1);
						}
						RenderTexture.ReleaseTemporary(renderTexture);
					}
					else if (this.bloomType == BloomType.HDR)
					{
						RenderTexture renderTexture3 = RenderTexture.GetTemporary(num2 / 2, num3 / 2, 0, renderTextureFormat);
						renderTexture3.name = "Prism Effects QuarterRezColorDown";
						renderTexture3.filterMode = FilterMode.Bilinear;
						RenderTexture renderTexture4 = RenderTexture.GetTemporary(num2 / 4, num3 / 4, 0, renderTextureFormat);
						renderTexture4.name = "PrismEffects EighthRezColorDown";
						renderTexture4.filterMode = FilterMode.Bilinear;
						RenderTexture renderTexture5 = RenderTexture.GetTemporary(num2 / 8, num3 / 8, 0, renderTextureFormat);
						renderTexture5.name = "PrismEffects SixteenthRezColorDown";
						renderTexture5.filterMode = FilterMode.Bilinear;
						DebugGraphics.Blit(source, renderTexture, this.m_Material2, 10);
						DebugGraphics.Blit(renderTexture, renderTexture3, this.m_Material2, 2);
						DebugGraphics.Blit(renderTexture3, renderTexture4, this.m_Material2, 2);
						DebugGraphics.Blit(renderTexture4, renderTexture5, this.m_Material2, 6);
						renderTexture = this.method_11(renderTexture, 1);
						renderTexture3 = this.method_11(renderTexture3, 1);
						renderTexture4 = this.method_11(renderTexture4, 2);
						renderTexture5 = this.method_11(renderTexture5, 4);
						this.m_Material.SetTexture(PrismEffects.int_72, renderTexture);
						this.m_Material.SetTexture(PrismEffects.int_74, renderTexture3);
						this.m_Material.SetTexture(PrismEffects.int_75, renderTexture4);
						this.m_Material.SetTexture(PrismEffects.int_76, renderTexture5);
						if (this.renderTexture_1 && this.useBloomStability)
						{
							this.m_Material.SetTexture(PrismEffects.int_73, this.renderTexture_1);
						}
						if (this.renderTexture_1)
						{
							RenderTexture.ReleaseTemporary(this.renderTexture_1);
							this.renderTexture_1 = null;
						}
						if (this.useBloomStability)
						{
							this.renderTexture_1 = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
							this.renderTexture_1.name = "PrismEffects AccumulationBuffer";
							this.renderTexture_1.filterMode = FilterMode.Bilinear;
							Graphics.Blit(renderTexture, this.renderTexture_1);
						}
						if (this.useUIBlur && this.renderTexture_2.width > 0 && this.renderTexture_2.height > 0)
						{
							Graphics.Blit(renderTexture, this.renderTexture_2);
							Shader.SetGlobalTexture(PrismEffects.int_71, this.renderTexture_2);
						}
						if (this.debugBloomTex)
						{
							this.m_Material3.EnableKeyword("PRISM_HDR_BLOOM");
							this.m_Material3.EnableKeyword("PRISM_USE_BLOOM");
							this.m_Material3.SetTexture(PrismEffects.int_72, renderTexture);
							this.m_Material3.SetTexture(PrismEffects.int_74, renderTexture3);
							this.m_Material3.SetTexture(PrismEffects.int_75, renderTexture4);
							this.m_Material3.SetTexture(PrismEffects.int_76, renderTexture5);
							this.m_Material3.SetFloat(PrismEffects.int_0, this.bloomIntensity);
							DebugGraphics.Blit(renderTexture, destination, this.m_Material3, 4);
							goto IL_FC9;
						}
					}
					if (this.useSharpen)
					{
						DebugGraphics.Blit(source, temporary3, this.m_Material, 0);
						RenderTexture temporary9 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
						temporary9.name = "PrismEffects ChromDest";
						DebugGraphics.Blit(temporary3, temporary9, this.m_Material2, 0);
						Graphics.CopyTexture(temporary9, destination);
						RenderTexture.ReleaseTemporary(temporary9);
					}
					else if (this.forceSecondChromaticPass)
					{
						DebugGraphics.Blit(source, temporary3, this.m_Material, 0);
						if (this.useChromaticBlur)
						{
							Vector2 v = new Vector2(0f, 1f * this.chromaticBlurWidth);
							RenderTexture temporary10 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
							temporary10.name = "PrismEffects BlurChrom";
							this.m_Material2.SetVector(PrismEffects.int_66, v);
							DebugGraphics.Blit(temporary3, temporary10, this.m_Material2, 12);
							v = new Vector2(1f * this.chromaticBlurWidth, 0f);
							RenderTexture temporary11 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
							temporary11.name = "PrismEffects BlurChrom2";
							this.m_Material2.SetVector(PrismEffects.int_66, v);
							DebugGraphics.Blit(temporary10, temporary11, this.m_Material2, 12);
							RenderTexture temporary12 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
							temporary12.name = "PrismEffects ChromDest";
							DebugGraphics.Blit(temporary11, temporary12, this.m_Material2, 1);
							Graphics.CopyTexture(temporary12, destination);
							RenderTexture.ReleaseTemporary(temporary10);
							RenderTexture.ReleaseTemporary(temporary11);
							RenderTexture.ReleaseTemporary(temporary12);
						}
						else
						{
							RenderTexture temporary13 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
							temporary13.name = "PrismEffects ChromDest";
							DebugGraphics.Blit(temporary3, temporary13, this.m_Material2, 1);
							Graphics.CopyTexture(temporary13, destination);
							RenderTexture.ReleaseTemporary(temporary13);
						}
					}
					else
					{
						DebugGraphics.Blit(source, destination, this.m_Material, 0);
					}
					RenderTexture.ReleaseTemporary(renderTexture2);
				}
				else
				{
					if (this.useRays)
					{
						int width3 = source.width / 2;
						int height3 = source.height / 2;
						RenderTexture temporary14 = RenderTexture.GetTemporary(width3, height3, 0, renderTextureFormat);
						temporary14.name = "PrismEffects HalfRezColorDown";
						temporary14.filterMode = FilterMode.Bilinear;
						if (this.useMedianDoF)
						{
							DebugGraphics.Blit(temporary5, temporary14, this.m_Material2, 2);
						}
						else
						{
							DebugGraphics.Blit(source, temporary14, this.m_Material2, 2);
						}
						DebugGraphics.Blit(temporary14, temporary4, this.m_Material2, 2);
						this.method_13(temporary4);
						if (this.raysShowDebug)
						{
							Graphics.Blit(temporary4, destination);
							RenderTexture.ReleaseTemporary(temporary14);
							goto IL_FC9;
						}
						RenderTexture.ReleaseTemporary(temporary14);
					}
					if (this.useSharpen)
					{
						DebugGraphics.Blit(source, temporary3, this.m_Material, 0);
						RenderTexture temporary15 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
						temporary15.name = "PrismEffects ChromDest";
						DebugGraphics.Blit(temporary3, temporary15, this.m_Material2, 0);
						Graphics.CopyTexture(temporary15, destination);
						RenderTexture.ReleaseTemporary(temporary15);
					}
					else if (this.forceSecondChromaticPass)
					{
						DebugGraphics.Blit(source, temporary3, this.m_Material, 0);
						if (this.useChromaticBlur)
						{
							Vector2 v2 = new Vector2(0f, 1f * this.chromaticBlurWidth);
							RenderTexture temporary16 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
							temporary16.name = "PrismEffects BlurChrom";
							this.m_Material2.SetVector(PrismEffects.int_66, v2);
							DebugGraphics.Blit(temporary3, temporary16, this.m_Material2, 12);
							v2 = new Vector2(1f * this.chromaticBlurWidth, 0f);
							RenderTexture temporary17 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
							temporary17.name = "PrismEffects BlurChrom2";
							this.m_Material2.SetVector(PrismEffects.int_66, v2);
							DebugGraphics.Blit(temporary16, temporary17, this.m_Material2, 12);
							RenderTexture temporary18 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
							temporary18.name = "PrismEffects ChromDest";
							DebugGraphics.Blit(temporary17, temporary18, this.m_Material2, 1);
							Graphics.CopyTexture(temporary18, destination);
							RenderTexture.ReleaseTemporary(temporary16);
							RenderTexture.ReleaseTemporary(temporary17);
							RenderTexture.ReleaseTemporary(temporary18);
						}
						else
						{
							RenderTexture temporary19 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
							temporary19.name = "PrismEffects ChromDest";
							DebugGraphics.Blit(temporary3, temporary19, this.m_Material2, 1);
							Graphics.CopyTexture(temporary19, destination);
							RenderTexture.ReleaseTemporary(temporary19);
						}
					}
					else
					{
						DebugGraphics.Blit(source, destination, this.m_Material, 0);
					}
				}
			}
			IL_FC9:
			RenderTexture.ReleaseTemporary(temporary4);
			RenderTexture.ReleaseTemporary(temporary3);
			RenderTexture.ReleaseTemporary(temporary2);
			RenderTexture.ReleaseTemporary(temporary5);
			RenderTexture.ReleaseTemporary(temporary6);
			RenderTexture.ReleaseTemporary(temporary);
			this.bool_1 = false;
			return;
		}
		Graphics.CopyTexture(source, destination);
	}

	// Token: 0x06003B2D RID: 15149 RVA: 0x0035C384 File Offset: 0x0035A584
	public void method_13(RenderTexture quarterResMain)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(quarterResMain.width, quarterResMain.height, 0, RenderTextureFormat.ARGB32);
		temporary.name = "PrismEffects PreBlurTex";
		RenderTexture temporary2 = RenderTexture.GetTemporary(quarterResMain.width, quarterResMain.height, 0, RenderTextureFormat.ARGB32);
		temporary2.name = "PrismEffects QuaterResSecond";
		DebugGraphics.Blit(quarterResMain, temporary, this.m_Material3, 0);
		DebugGraphics.Blit(temporary, temporary2, this.m_Material3, 1);
		this.m_Material.SetTexture(PrismEffects.int_79, temporary2);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	// Token: 0x06003B2E RID: 15150 RVA: 0x0035C408 File Offset: 0x0035A608
	public void SetIdentityLut(bool secondary = false)
	{
		int num = 16;
		Color[] array = new Color[4096];
		float num2 = (float)0.06666666666666667;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num; k++)
				{
					array[i + j * num + k * num * num] = new Color((float)i * 1f * num2, (float)j * 1f * num2, (float)k * 1f * num2, 1f);
				}
			}
		}
		if (!secondary)
		{
			if (this.threeDLookupTex)
			{
				UnityEngine.Object.DestroyImmediate(this.threeDLookupTex);
			}
			this.threeDLookupTex = new Texture3D(num, num, num, TextureFormat.ARGB32, false);
			this.threeDLookupTex.SetPixels(array);
			this.threeDLookupTex.Apply();
			this.basedOnTempTex = "";
			return;
		}
		if (this.secondaryThreeDLookupTex)
		{
			UnityEngine.Object.DestroyImmediate(this.secondaryThreeDLookupTex);
		}
		this.secondaryThreeDLookupTex = new Texture3D(num, num, num, TextureFormat.ARGB32, false);
		this.secondaryThreeDLookupTex.SetPixels(array);
		this.secondaryThreeDLookupTex.Apply();
		this.secondaryBasedOnTempTex = "";
	}

	// Token: 0x06003B2F RID: 15151 RVA: 0x0019EB72 File Offset: 0x0019CD72
	public bool ValidDimensions(Texture2D tex2d)
	{
		return tex2d && tex2d.height == Mathf.FloorToInt(Mathf.Sqrt((float)tex2d.width));
	}

	// Token: 0x06003B30 RID: 15152 RVA: 0x0019EB9A File Offset: 0x0019CD9A
	public void AddDependantEffectExposure(PrismEffects pe)
	{
		if (this.list_0 == null)
		{
			this.list_0 = new List<PrismEffects>();
		}
		this.list_0.Add(pe);
		pe.m_MasterEffectExposure = this;
	}

	// Token: 0x06003B31 RID: 15153 RVA: 0x0035C530 File Offset: 0x0035A730
	public void Convert(Texture2D temp2DTex, bool secondaryLut = false)
	{
		if (!temp2DTex)
		{
			Debug.LogError("Couldn't color correct with 3D LUT texture. PRISM will be disabled.");
			base.enabled = false;
			return;
		}
		int num = temp2DTex.width * temp2DTex.height;
		num = temp2DTex.height;
		if (!this.ValidDimensions(temp2DTex))
		{
			Debug.LogWarning("The given 2D texture " + temp2DTex.name + " cannot be used as a 3D LUT.");
			if (!secondaryLut)
			{
				this.secondaryBasedOnTempTex = "";
				return;
			}
			this.basedOnTempTex = "";
			return;
		}
		else
		{
			Color[] pixels = temp2DTex.GetPixels();
			Color[] array = new Color[pixels.Length];
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num; j++)
				{
					for (int k = 0; k < num; k++)
					{
						int num2 = num - j - 1;
						array[i + j * num + k * num * num] = pixels[k * num + i + num2 * num * num];
					}
				}
			}
			if (!secondaryLut)
			{
				if (this.threeDLookupTex)
				{
					UnityEngine.Object.DestroyImmediate(this.threeDLookupTex);
				}
				this.threeDLookupTex = new Texture3D(num, num, num, TextureFormat.ARGB32, false);
				this.threeDLookupTex.SetPixels(array);
				this.threeDLookupTex.Apply();
				this.basedOnTempTex = temp2DTex.name;
				this.twoDLookupTex = temp2DTex;
				return;
			}
			if (this.secondaryThreeDLookupTex)
			{
				UnityEngine.Object.DestroyImmediate(this.secondaryThreeDLookupTex);
			}
			this.secondaryThreeDLookupTex = new Texture3D(num, num, num, TextureFormat.ARGB32, false);
			this.secondaryThreeDLookupTex.SetPixels(array);
			this.secondaryThreeDLookupTex.Apply();
			this.secondaryBasedOnTempTex = temp2DTex.name;
			this.secondaryTwoDLookupTex = temp2DTex;
			return;
		}
	}

	// Token: 0x04002FB6 RID: 12214
	public PrismPreset currentPrismPreset;

	// Token: 0x04002FB7 RID: 12215
	private bool bool_0;

	// Token: 0x04002FB8 RID: 12216
	public bool isParentPrism;

	// Token: 0x04002FB9 RID: 12217
	public bool isChildPrism;

	// Token: 0x04002FBA RID: 12218
	private RenderTexture renderTexture_0;

	// Token: 0x04002FBB RID: 12219
	public Material m_Material;

	// Token: 0x04002FBC RID: 12220
	public Shader m_Shader;

	// Token: 0x04002FBD RID: 12221
	public Material m_Material2;

	// Token: 0x04002FBE RID: 12222
	public Shader m_Shader2;

	// Token: 0x04002FBF RID: 12223
	public PrismEffects m_MasterEffectExposure;

	// Token: 0x04002FC0 RID: 12224
	private List<PrismEffects> list_0;

	// Token: 0x04002FC1 RID: 12225
	public Material m_AOMaterial;

	// Token: 0x04002FC2 RID: 12226
	public Shader m_AOShader;

	// Token: 0x04002FC3 RID: 12227
	public Material m_Material3;

	// Token: 0x04002FC4 RID: 12228
	public Shader m_Shader3;

	// Token: 0x04002FC5 RID: 12229
	private Camera camera_0;

	// Token: 0x04002FC6 RID: 12230
	private SSAA ssaa_0;

	// Token: 0x04002FC7 RID: 12231
	public bool doBigPass = true;

	// Token: 0x04002FC8 RID: 12232
	public bool useSeparableBlur = true;

	// Token: 0x04002FC9 RID: 12233
	public Texture2D lensDirtTexture;

	// Token: 0x04002FCA RID: 12234
	public bool useLensDirt = true;

	// Token: 0x04002FCB RID: 12235
	[Space(10f)]
	public bool useBloom;

	// Token: 0x04002FCC RID: 12236
	public bool bloomUseScreenBlend;

	// Token: 0x04002FCD RID: 12237
	public BloomType bloomType = BloomType.HDR;

	// Token: 0x04002FCE RID: 12238
	public bool debugBloomTex;

	// Token: 0x04002FCF RID: 12239
	[Range(1f, 12f)]
	public int bloomDownsample = 2;

	// Token: 0x04002FD0 RID: 12240
	[Range(0f, 12f)]
	public int bloomBlurPasses = 4;

	// Token: 0x04002FD1 RID: 12241
	public float bloomIntensity = 0.15f;

	// Token: 0x04002FD2 RID: 12242
	[Range(-2f, 2f)]
	public float bloomThreshold = 0.01f;

	// Token: 0x04002FD3 RID: 12243
	public float dirtIntensity = 1f;

	// Token: 0x04002FD4 RID: 12244
	public bool useBloomStability = true;

	// Token: 0x04002FD5 RID: 12245
	private RenderTexture renderTexture_1;

	// Token: 0x04002FD6 RID: 12246
	public bool useUIBlur;

	// Token: 0x04002FD7 RID: 12247
	public int uiBlurGrabTextureFromPassNumber = 2;

	// Token: 0x04002FD8 RID: 12248
	private RenderTexture renderTexture_2;

	// Token: 0x04002FD9 RID: 12249
	[Space(10f)]
	public bool useVignette;

	// Token: 0x04002FDA RID: 12250
	public float vignetteStart = 0.9f;

	// Token: 0x04002FDB RID: 12251
	public float vignetteEnd = 0.4f;

	// Token: 0x04002FDC RID: 12252
	public float vignetteStrength = 1f;

	// Token: 0x04002FDD RID: 12253
	public Color vignetteColor = Color.black;

	// Token: 0x04002FDE RID: 12254
	[Space(10f)]
	public bool useNightVision;

	// Token: 0x04002FDF RID: 12255
	[SerializeField]
	[Tooltip("The main color of the NV effect")]
	public Color m_NVColor = new Color(0f, 1f, 0.1724138f, 0f);

	// Token: 0x04002FE0 RID: 12256
	[SerializeField]
	[Tooltip("The color that the NV effect will 'bleach' towards (white = default)")]
	public Color m_TargetBleachColor = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04002FE1 RID: 12257
	[Range(0f, 0.1f)]
	[Tooltip("How much base lighting does the NV effect pick up")]
	public float m_baseLightingContribution = 0.025f;

	// Token: 0x04002FE2 RID: 12258
	[Range(0f, 128f)]
	[Tooltip("The higher this value, the more bright areas will get 'bleached out'")]
	public float m_LightSensitivityMultiplier = 100f;

	// Token: 0x04002FE3 RID: 12259
	[Space(10f)]
	public bool useNoise;

	// Token: 0x04002FE4 RID: 12260
	public Texture2D noiseTexture;

	// Token: 0x04002FE5 RID: 12261
	public float noiseScale = 1f;

	// Token: 0x04002FE6 RID: 12262
	public float noiseIntensity = 0.2f;

	// Token: 0x04002FE7 RID: 12263
	public NoiseType noiseType = NoiseType.RandomTimeNoise;

	// Token: 0x04002FE8 RID: 12264
	[Space(10f)]
	public bool useChromaticAberration;

	// Token: 0x04002FE9 RID: 12265
	public AberrationType aberrationType = AberrationType.Vertical;

	// Token: 0x04002FEA RID: 12266
	[Range(0f, 1f)]
	public float chromaticDistanceOne = 0.29f;

	// Token: 0x04002FEB RID: 12267
	[Range(0f, 1f)]
	public float chromaticDistanceTwo = 0.599f;

	// Token: 0x04002FEC RID: 12268
	public float chromaticIntensity = 0.03f;

	// Token: 0x04002FED RID: 12269
	public float chromaticBlurWidth = 1f;

	// Token: 0x04002FEE RID: 12270
	public bool useChromaticBlur;

	// Token: 0x04002FEF RID: 12271
	[Space(10f)]
	public bool useTonemap;

	// Token: 0x04002FF0 RID: 12272
	public TonemapType tonemapType = TonemapType.RomB;

	// Token: 0x04002FF1 RID: 12273
	public Vector3 toneValues = new Vector3(-1f, 2.72f, 0.15f);

	// Token: 0x04002FF2 RID: 12274
	public Vector3 secondaryToneValues = new Vector3(0.59f, 0.14f, 0.14f);

	// Token: 0x04002FF3 RID: 12275
	public bool useExposure;

	// Token: 0x04002FF4 RID: 12276
	public bool debugViewExposure;

	// Token: 0x04002FF5 RID: 12277
	private RenderTexture renderTexture_3;

	// Token: 0x04002FF6 RID: 12278
	public float exposureMiddleGrey = 0.12f;

	// Token: 0x04002FF7 RID: 12279
	public float exposureLowerLimit = -6f;

	// Token: 0x04002FF8 RID: 12280
	public float exposureUpperLimit = 6f;

	// Token: 0x04002FF9 RID: 12281
	public float exposureSpeed = 6f;

	// Token: 0x04002FFA RID: 12282
	public int histWidth = 1;

	// Token: 0x04002FFB RID: 12283
	public int histHeight = 1;

	// Token: 0x04002FFC RID: 12284
	private bool bool_1 = true;

	// Token: 0x04002FFD RID: 12285
	public bool useGammaCorrection;

	// Token: 0x04002FFE RID: 12286
	public float gammaValue = 1f;

	// Token: 0x04002FFF RID: 12287
	[Space(10f)]
	public bool useDof;

	// Token: 0x04003000 RID: 12288
	public bool dofForceEnableMedian;

	// Token: 0x04003001 RID: 12289
	public bool useNearDofBlur;

	// Token: 0x04003002 RID: 12290
	public bool useFullScreenBlur;

	// Token: 0x04003003 RID: 12291
	public float dofNearFocusDistance = 15f;

	// Token: 0x04003004 RID: 12292
	public float dofFocusPoint = 5f;

	// Token: 0x04003005 RID: 12293
	public float dofFocusDistance = 15f;

	// Token: 0x04003006 RID: 12294
	public float dofRadius = 0.6f;

	// Token: 0x04003007 RID: 12295
	public float dofBokehFactor = 60f;

	// Token: 0x04003008 RID: 12296
	public DoFSamples dofSampleAmount = DoFSamples.Medium;

	// Token: 0x04003009 RID: 12297
	public bool dofBlurSkybox = true;

	// Token: 0x0400300A RID: 12298
	public bool debugDofPass;

	// Token: 0x0400300B RID: 12299
	public Transform dofFocusTransform;

	// Token: 0x0400300C RID: 12300
	[Space(10f)]
	public bool useLut;

	// Token: 0x0400300D RID: 12301
	public Texture2D twoDLookupTex;

	// Token: 0x0400300E RID: 12302
	public Texture3D threeDLookupTex;

	// Token: 0x0400300F RID: 12303
	public string basedOnTempTex = "";

	// Token: 0x04003010 RID: 12304
	public float lutLerpAmount = 0.6f;

	// Token: 0x04003011 RID: 12305
	public bool useSecondLut;

	// Token: 0x04003012 RID: 12306
	public Texture2D secondaryTwoDLookupTex;

	// Token: 0x04003013 RID: 12307
	public Texture3D secondaryThreeDLookupTex;

	// Token: 0x04003014 RID: 12308
	public string secondaryBasedOnTempTex = "";

	// Token: 0x04003015 RID: 12309
	public float secondaryLutLerpAmount;

	// Token: 0x04003016 RID: 12310
	[Space(10f)]
	public bool useSharpen;

	// Token: 0x04003017 RID: 12311
	public float sharpenAmount = 1f;

	// Token: 0x04003018 RID: 12312
	public bool useFog;

	// Token: 0x04003019 RID: 12313
	public bool fogAffectSkybox;

	// Token: 0x0400301A RID: 12314
	public float fogIntensity;

	// Token: 0x0400301B RID: 12315
	public float fogStartPoint = 50f;

	// Token: 0x0400301C RID: 12316
	public float fogDistance = 170f;

	// Token: 0x0400301D RID: 12317
	public Color fogColor = Color.white;

	// Token: 0x0400301E RID: 12318
	public Color fogEndColor = Color.gray;

	// Token: 0x0400301F RID: 12319
	public float fogHeight = 2f;

	// Token: 0x04003020 RID: 12320
	public bool useAmbientObscurance;

	// Token: 0x04003021 RID: 12321
	public SampleCount aoSampleCount = SampleCount.Low;

	// Token: 0x04003022 RID: 12322
	public bool useAODistanceCutoff;

	// Token: 0x04003023 RID: 12323
	public float aoDistanceCutoffLength = 50f;

	// Token: 0x04003024 RID: 12324
	public float aoDistanceCutoffStart = 500f;

	// Token: 0x04003025 RID: 12325
	public float aoIntensity = 0.7f;

	// Token: 0x04003026 RID: 12326
	public float aoMinIntensity;

	// Token: 0x04003027 RID: 12327
	public float aoRadius = 1f;

	// Token: 0x04003028 RID: 12328
	public bool aoDownsample;

	// Token: 0x04003029 RID: 12329
	public AOBlurType aoBlurType = AOBlurType.Fast;

	// Token: 0x0400302A RID: 12330
	[Range(0f, 3f)]
	public int aoBlurIterations = 1;

	// Token: 0x0400302B RID: 12331
	public float aoBias = 0.1f;

	// Token: 0x0400302C RID: 12332
	public float aoBlurFilterDistance = 1.25f;

	// Token: 0x0400302D RID: 12333
	public float aoLightingContribution = 1f;

	// Token: 0x0400302E RID: 12334
	public bool aoShowDebug;

	// Token: 0x0400302F RID: 12335
	public bool useRays;

	// Token: 0x04003030 RID: 12336
	public Transform rayTransform;

	// Token: 0x04003031 RID: 12337
	public float rayWeight = 0.58767f;

	// Token: 0x04003032 RID: 12338
	public Color rayColor = Color.white;

	// Token: 0x04003033 RID: 12339
	public Color rayThreshold = new Color(0.87f, 0.74f, 0.65f);

	// Token: 0x04003034 RID: 12340
	public bool raysShowDebug;

	// Token: 0x04003035 RID: 12341
	[Space(10f)]
	public bool advancedVignette;

	// Token: 0x04003036 RID: 12342
	public bool advancedAO;

	// Token: 0x04003037 RID: 12343
	private static readonly int int_0 = Shader.PropertyToID("_BloomIntensity");

	// Token: 0x04003038 RID: 12344
	private static readonly int int_1 = Shader.PropertyToID("_BloomThreshold");

	// Token: 0x04003039 RID: 12345
	private static readonly int int_2 = Shader.PropertyToID("_DirtIntensity");

	// Token: 0x0400303A RID: 12346
	private static readonly int int_3 = Shader.PropertyToID("_FogIntensity");

	// Token: 0x0400303B RID: 12347
	private static readonly int int_4 = Shader.PropertyToID("_VignetteStart");

	// Token: 0x0400303C RID: 12348
	private static readonly int int_5 = Shader.PropertyToID("_VignetteEnd");

	// Token: 0x0400303D RID: 12349
	private static readonly int int_6 = Shader.PropertyToID("_VignetteIntensity");

	// Token: 0x0400303E RID: 12350
	private static readonly int int_7 = Shader.PropertyToID("_VignetteColor");

	// Token: 0x0400303F RID: 12351
	private static readonly int int_8 = Shader.PropertyToID("_NVColor");

	// Token: 0x04003040 RID: 12352
	private static readonly int int_9 = Shader.PropertyToID("_TargetWhiteColor");

	// Token: 0x04003041 RID: 12353
	private static readonly int int_10 = Shader.PropertyToID("_BaseLightingContribution");

	// Token: 0x04003042 RID: 12354
	private static readonly int int_11 = Shader.PropertyToID("_LightSensitivityMultiplier");

	// Token: 0x04003043 RID: 12355
	private static readonly int int_12 = Shader.PropertyToID("_GrainIntensity");

	// Token: 0x04003044 RID: 12356
	private static readonly int int_13 = Shader.PropertyToID("_GrainTex");

	// Token: 0x04003045 RID: 12357
	private static readonly int int_14 = Shader.PropertyToID("_RandomInts");

	// Token: 0x04003046 RID: 12358
	private static readonly int int_15 = Shader.PropertyToID("_ChromaticIntensity");

	// Token: 0x04003047 RID: 12359
	private static readonly int int_16 = Shader.PropertyToID("_ChromaticParams");

	// Token: 0x04003048 RID: 12360
	private static readonly int int_17 = Shader.PropertyToID("_ToneParams");

	// Token: 0x04003049 RID: 12361
	private static readonly int int_18 = Shader.PropertyToID("_SecondaryToneParams");

	// Token: 0x0400304A RID: 12362
	private static readonly int int_19 = Shader.PropertyToID("_Gamma");

	// Token: 0x0400304B RID: 12363
	private static readonly int int_20 = Shader.PropertyToID("_SharpenAmount");

	// Token: 0x0400304C RID: 12364
	private static readonly int int_21 = Shader.PropertyToID("_DirtTex");

	// Token: 0x0400304D RID: 12365
	private static readonly int int_22 = Shader.PropertyToID("_ExposureLowerLimit");

	// Token: 0x0400304E RID: 12366
	private static readonly int int_23 = Shader.PropertyToID("_ExposureUpperLimit");

	// Token: 0x0400304F RID: 12367
	private static readonly int int_24 = Shader.PropertyToID("_ExposureMiddleGrey");

	// Token: 0x04003050 RID: 12368
	private static readonly int int_25 = Shader.PropertyToID("_ExposureSpeed");

	// Token: 0x04003051 RID: 12369
	private static readonly int int_26 = Shader.PropertyToID("useNoise");

	// Token: 0x04003052 RID: 12370
	private static readonly int int_27 = Shader.PropertyToID("useNightVision");

	// Token: 0x04003053 RID: 12371
	private static readonly int int_28 = Shader.PropertyToID("_SunWeight");

	// Token: 0x04003054 RID: 12372
	private static readonly int int_29 = Shader.PropertyToID("_AOIntensity");

	// Token: 0x04003055 RID: 12373
	private static readonly int int_30 = Shader.PropertyToID("_AOLuminanceWeighting");

	// Token: 0x04003056 RID: 12374
	private static readonly int int_31 = Shader.PropertyToID("_AOSampleCount");

	// Token: 0x04003057 RID: 12375
	private static readonly int int_32 = Shader.PropertyToID("_AOSpiralTurns");

	// Token: 0x04003058 RID: 12376
	private static readonly int int_33 = Shader.PropertyToID("_SunColor");

	// Token: 0x04003059 RID: 12377
	private static readonly int int_34 = Shader.PropertyToID("_SunThreshold");

	// Token: 0x0400305A RID: 12378
	private static readonly int int_35 = Shader.PropertyToID("_SunPosition");

	// Token: 0x0400305B RID: 12379
	private static readonly int int_36 = Shader.PropertyToID("_FogHeight");

	// Token: 0x0400305C RID: 12380
	private static readonly int int_37 = Shader.PropertyToID("_FogDistance");

	// Token: 0x0400305D RID: 12381
	private static readonly int int_38 = Shader.PropertyToID("_FogStart");

	// Token: 0x0400305E RID: 12382
	private static readonly int int_39 = Shader.PropertyToID("_FogColor");

	// Token: 0x0400305F RID: 12383
	private static readonly int int_40 = Shader.PropertyToID("_FogEndColor");

	// Token: 0x04003060 RID: 12384
	private static readonly int int_41 = Shader.PropertyToID("_FogBlurSkybox");

	// Token: 0x04003061 RID: 12385
	private static readonly int int_42 = Shader.PropertyToID("_InverseView");

	// Token: 0x04003062 RID: 12386
	private static readonly int int_43 = Shader.PropertyToID("_AORadius");

	// Token: 0x04003063 RID: 12387
	private static readonly int int_44 = Shader.PropertyToID("_AOBias");

	// Token: 0x04003064 RID: 12388
	private static readonly int int_45 = Shader.PropertyToID("_AOTargetScale");

	// Token: 0x04003065 RID: 12389
	private static readonly int int_46 = Shader.PropertyToID("_AOCutoff");

	// Token: 0x04003066 RID: 12390
	private static readonly int int_47 = Shader.PropertyToID("_AOCutoffRange");

	// Token: 0x04003067 RID: 12391
	private static readonly int int_48 = Shader.PropertyToID("_AOCameraModelView");

	// Token: 0x04003068 RID: 12392
	private static readonly int int_49 = Shader.PropertyToID("_AOProjInfo");

	// Token: 0x04003069 RID: 12393
	private static readonly int int_50 = Shader.PropertyToID("_LutScale");

	// Token: 0x0400306A RID: 12394
	private static readonly int int_51 = Shader.PropertyToID("_LutOffset");

	// Token: 0x0400306B RID: 12395
	private static readonly int int_52 = Shader.PropertyToID("_LutTex");

	// Token: 0x0400306C RID: 12396
	private static readonly int int_53 = Shader.PropertyToID("_LutAmount");

	// Token: 0x0400306D RID: 12397
	private static readonly int int_54 = Shader.PropertyToID("_SecondLutScale");

	// Token: 0x0400306E RID: 12398
	private static readonly int int_55 = Shader.PropertyToID("_SecondLutOffset");

	// Token: 0x0400306F RID: 12399
	private static readonly int int_56 = Shader.PropertyToID("_SecondLutTex");

	// Token: 0x04003070 RID: 12400
	private static readonly int int_57 = Shader.PropertyToID("_SecondLutAmount");

	// Token: 0x04003071 RID: 12401
	private static readonly int int_58 = Shader.PropertyToID("_DofFocusPoint");

	// Token: 0x04003072 RID: 12402
	private static readonly int int_59 = Shader.PropertyToID("_DofFocusDistance");

	// Token: 0x04003073 RID: 12403
	private static readonly int int_60 = Shader.PropertyToID("_DofRadius");

	// Token: 0x04003074 RID: 12404
	private static readonly int int_61 = Shader.PropertyToID("_DofFactor");

	// Token: 0x04003075 RID: 12405
	private static readonly int int_62 = Shader.PropertyToID("_DofUseNearBlur");

	// Token: 0x04003076 RID: 12406
	private static readonly int int_63 = Shader.PropertyToID("_DofNearFocusDistance");

	// Token: 0x04003077 RID: 12407
	private static readonly int int_64 = Shader.PropertyToID("_DofBlurSkybox");

	// Token: 0x04003078 RID: 12408
	private static readonly int int_65 = Shader.PropertyToID("_BrightnessTexture");

	// Token: 0x04003079 RID: 12409
	private static readonly int int_66 = Shader.PropertyToID("_BlurVector");

	// Token: 0x0400307A RID: 12410
	private static readonly int int_67 = Shader.PropertyToID("_LastCameraDepthTexture1");

	// Token: 0x0400307B RID: 12411
	private static readonly int int_68 = Shader.PropertyToID("_DoF1");

	// Token: 0x0400307C RID: 12412
	private static readonly int int_69 = Shader.PropertyToID("_DofUseLerp");

	// Token: 0x0400307D RID: 12413
	private static readonly int int_70 = Shader.PropertyToID("currentIteration");

	// Token: 0x0400307E RID: 12414
	private static readonly int int_71 = Shader.PropertyToID("_BlurredScreenTex");

	// Token: 0x0400307F RID: 12415
	private static readonly int int_72 = Shader.PropertyToID("_Bloom1");

	// Token: 0x04003080 RID: 12416
	private static readonly int int_73 = Shader.PropertyToID("_BloomAcc");

	// Token: 0x04003081 RID: 12417
	private static readonly int int_74 = Shader.PropertyToID("_Bloom2");

	// Token: 0x04003082 RID: 12418
	private static readonly int int_75 = Shader.PropertyToID("_Bloom3");

	// Token: 0x04003083 RID: 12419
	private static readonly int int_76 = Shader.PropertyToID("_Bloom4");

	// Token: 0x04003084 RID: 12420
	private static readonly int int_77 = Shader.PropertyToID("_AOBlurVector");

	// Token: 0x04003085 RID: 12421
	private static readonly int int_78 = Shader.PropertyToID("_AOTex");

	// Token: 0x04003086 RID: 12422
	private static readonly int int_79 = Shader.PropertyToID("_RaysTexture");

	// Token: 0x04003087 RID: 12423
	private bool bool_2;

	// Token: 0x04003088 RID: 12424
	private SSAAPropagator ssaapropagator_0;
}
