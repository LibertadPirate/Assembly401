using System;
using EFT.BlitDebug;
using Prism.Utils;
using UnityEngine;

// Token: 0x02000701 RID: 1793
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("PRISM/Prism Effects SSAO")]
public class PrismSSAO : MonoBehaviour
{
	// Token: 0x17000965 RID: 2405
	// (get) Token: 0x06003B34 RID: 15156 RVA: 0x0019EBC2 File Offset: 0x0019CDC2
	public RenderTextureFormat RenderTextureFormat_0
	{
		get
		{
			if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.R8))
			{
				return RenderTextureFormat.R8;
			}
			return RenderTextureFormat.ARGB32;
		}
	}

	// Token: 0x17000966 RID: 2406
	// (get) Token: 0x06003B35 RID: 15157 RVA: 0x0035CE80 File Offset: 0x0035B080
	// (set) Token: 0x06003B36 RID: 15158 RVA: 0x0019EBD1 File Offset: 0x0019CDD1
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

	// Token: 0x17000967 RID: 2407
	// (get) Token: 0x06003B37 RID: 15159 RVA: 0x0019EBDA File Offset: 0x0019CDDA
	public bool UsingTerrain
	{
		get
		{
			return Terrain.activeTerrain;
		}
	}

	// Token: 0x17000968 RID: 2408
	// (get) Token: 0x06003B38 RID: 15160 RVA: 0x0019EBEB File Offset: 0x0019CDEB
	public bool IsGBufferAvailable
	{
		get
		{
			return this.camera_0.actualRenderingPath == RenderingPath.DeferredShading;
		}
	}

	// Token: 0x06003B39 RID: 15161 RVA: 0x0019EBFB File Offset: 0x0019CDFB
	public Camera GetPrismCamera()
	{
		if (this.camera_0 == null)
		{
			this.camera_0 = base.GetComponent<Camera>();
			this.ssaa_0 = base.GetComponent<SSAA>();
		}
		return this.camera_0;
	}

	// Token: 0x06003B3A RID: 15162 RVA: 0x0035CEBC File Offset: 0x0035B0BC
	public void SetPrismPreset(PrismPreset preset)
	{
		if (!preset)
		{
			this.useAmbientObscurance = true;
			return;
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
		this.Reset();
	}

	// Token: 0x06003B3B RID: 15163 RVA: 0x0035CF94 File Offset: 0x0035B194
	public void OnEnable()
	{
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
		this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
		if (this.useAmbientObscurance && (!this.IsGBufferAvailable || this.UsingTerrain))
		{
			this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
			this.camera_0.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
	}

	// Token: 0x06003B3C RID: 15164 RVA: 0x0019EC29 File Offset: 0x0019CE29
	[ContextMenu("DontRenderDepthTexture")]
	public void method_0()
	{
		this.camera_0.depthTextureMode = DepthTextureMode.None;
	}

	// Token: 0x06003B3D RID: 15165 RVA: 0x0019EC37 File Offset: 0x0019CE37
	public void OnDestroy()
	{
	}

	// Token: 0x06003B3E RID: 15166 RVA: 0x0035D0DC File Offset: 0x0035B2DC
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
	}

	// Token: 0x06003B3F RID: 15167 RVA: 0x0019EC39 File Offset: 0x0019CE39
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

	// Token: 0x06003B40 RID: 15168 RVA: 0x0019EC53 File Offset: 0x0019CE53
	public void Reset()
	{
		this.OnDisable();
		this.OnEnable();
	}

	// Token: 0x06003B41 RID: 15169 RVA: 0x0035D1B4 File Offset: 0x0035B3B4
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
		}
		if (!this.m_AOShader.isSupported)
		{
			Debug.LogError("Prism (AO) is not supported on this platform, or you have a shader compilation error somewhere. Disabling AO.");
			this.m_AOShader = this.m_Shader;
			this.useAmbientObscurance = false;
		}
		return true;
	}

	// Token: 0x06003B42 RID: 15170 RVA: 0x0035D33C File Offset: 0x0035B53C
	public void UpdateShaderValues()
	{
		if (this.m_Material == null)
		{
			return;
		}
		this.m_Material.shaderKeywords = null;
		this.m_Material2.shaderKeywords = null;
		this.m_AOMaterial.shaderKeywords = null;
		this.m_Material.SetFloat(PrismSSAO.int_0, 0f);
		this.m_Material.SetFloat(PrismSSAO.int_1, 0f);
		this.m_Material.SetFloat(PrismSSAO.int_2, 0f);
		this.m_Material.SetFloat(PrismSSAO.int_3, 0f);
		this.m_Material.SetFloat(PrismSSAO.int_4, 0f);
		Shader.DisableKeyword("PRISM_USE_EXPOSURE");
		this.m_Material.SetFloat(PrismSSAO.int_5, 0f);
		this.m_Material.SetFloat(PrismSSAO.int_6, 0f);
		this.m_Material.DisableKeyword("PRISM_GAMMA_LOOKUP");
		this.m_Material.DisableKeyword("PRISM_LINEAR_LOOKUP");
		Shader.DisableKeyword("PRISM_FILMIC_TONEMAP");
		Shader.DisableKeyword("PRISM_ROMB_TONEMAP");
		Shader.DisableKeyword("PRISM_ACES_TONEMAP");
		this.m_Material.SetFloat(PrismSSAO.int_7, 0f);
		this.m_Material.SetFloat(PrismSSAO.int_8, 0f);
		Shader.DisableKeyword("PRISM_USE_NIGHTVISION");
		this.m_Material.SetFloat(PrismSSAO.int_9, 0f);
		if (this.useAmbientObscurance)
		{
			if (!this.IsGBufferAvailable || this.UsingTerrain)
			{
				this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
				this.camera_0.depthTextureMode |= DepthTextureMode.DepthNormals;
			}
			this.m_Material.SetFloat(PrismSSAO.int_10, this.aoIntensity);
			this.m_Material.SetFloat(PrismSSAO.int_11, this.aoLightingContribution);
			if (this.useAODistanceCutoff)
			{
				this.m_AOMaterial.EnableKeyword("_AOCUTOFF_ON");
			}
			else
			{
				this.m_AOMaterial.DisableKeyword("_AOCUTOFF_ON");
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
				this.m_AOMaterial.SetInt(PrismSSAO.int_22, this.aoSampleCountValue);
			}
			else
			{
				this.m_AOMaterial.EnableKeyword("_AOSAMPLECOUNT_CUSTOM");
				this.m_AOMaterial.DisableKeyword("_AOSAMPLECOUNT_LOWEST");
				this.m_AOMaterial.SetInt(PrismSSAO.int_22, this.aoSampleCountValue);
			}
			this.m_AOMaterial.SetInt(PrismSSAO.int_12, this.aoSampleCountValue);
			return;
		}
		this.m_Material.SetFloat(PrismSSAO.int_10, this.aoMinIntensity);
	}

	// Token: 0x06003B43 RID: 15171 RVA: 0x0035D610 File Offset: 0x0035B810
	public void method_3(Material aoMaterial)
	{
		this.m_Material.SetFloat(PrismSSAO.int_11, this.aoLightingContribution);
		aoMaterial.SetFloat(PrismSSAO.int_10, this.aoIntensity);
		aoMaterial.SetFloat(PrismSSAO.int_13, this.aoRadius);
		aoMaterial.SetFloat(PrismSSAO.int_14, this.aoBias * 0.02f);
		aoMaterial.SetFloat(PrismSSAO.int_15, this.aoDownsample ? 0.5f : 1f);
		aoMaterial.SetFloat(PrismSSAO.int_16, this.aoDistanceCutoffStart);
		aoMaterial.SetFloat(PrismSSAO.int_17, this.aoDistanceCutoffLength);
		aoMaterial.SetMatrix(PrismSSAO.int_18, this.camera_0.cameraToWorldMatrix);
		int num = this.ssaa_0 ? this.ssaa_0.GetInputWidth() : Screen.width;
		int num2 = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : Screen.height;
		Matrix4x4 projectionMatrix = this.camera_0.projectionMatrix;
		Vector4 value = new Vector4(-2f / ((float)num * projectionMatrix[0]), -2f / ((float)num2 * projectionMatrix[5]), (1f - projectionMatrix[2]) / projectionMatrix[0], (1f + projectionMatrix[6]) / projectionMatrix[5]);
		aoMaterial.SetVector(PrismSSAO.int_19, value);
	}

	// Token: 0x06003B44 RID: 15172 RVA: 0x0035D774 File Offset: 0x0035B974
	[ImageEffectOpaque]
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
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
			this.UpdateShaderValues();
			int num = 1;
			if (this.aoDownsample)
			{
				num = 2;
			}
			int width = source.width / num;
			int height = source.height / num;
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
			temporary.name = "PrismSSAO RT";
			this.method_3(this.m_AOMaterial);
			DebugGraphics.Blit(null, temporary, this.m_AOMaterial, 0);
			if (this.aoBlurType == AOBlurType.Fast)
			{
				for (int i = 0; i < this.aoBlurIterations; i++)
				{
					this.m_AOMaterial.SetVector(PrismSSAO.int_20, new Vector4(-1f, 0f, 0f, 0f));
					RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
					temporary2.name = "PrismSSAO TmpRT3";
					DebugGraphics.Blit(temporary, temporary2, this.m_AOMaterial, (int)this.aoBlurType);
					RenderTexture.ReleaseTemporary(temporary);
					this.m_AOMaterial.SetVector(PrismSSAO.int_20, new Vector4(0f, 1f, 0f, 0f));
					temporary = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
					temporary.name = "PrismSSAO RT";
					DebugGraphics.Blit(temporary2, temporary, this.m_AOMaterial, (int)this.aoBlurType);
					RenderTexture.ReleaseTemporary(temporary2);
				}
			}
			else
			{
				for (int j = 0; j < this.aoBlurIterations; j++)
				{
					for (int k = 0; k < 2; k++)
					{
						this.m_AOMaterial.SetVector(PrismSSAO.int_20, new Vector4(-1f, 0f, 0f, 0f));
						RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
						temporary2.name = "PrismSSAO TmpRT3";
						DebugGraphics.Blit(temporary, temporary2, this.m_AOMaterial, (int)(this.aoBlurType + k));
						RenderTexture.ReleaseTemporary(temporary);
						this.m_AOMaterial.SetVector(PrismSSAO.int_20, new Vector4(0f, 1f, 0f, 0f));
						temporary = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
						temporary.name = "PrismSSAO RT";
						DebugGraphics.Blit(temporary2, temporary, this.m_AOMaterial, (int)(this.aoBlurType + k));
						RenderTexture.ReleaseTemporary(temporary2);
					}
				}
			}
			if (this.aoShowDebug)
			{
				DebugGraphics.Blit(temporary, destination, this.m_AOMaterial, 2);
			}
			else
			{
				this.m_Material.SetTexture(PrismSSAO.int_21, temporary);
				if (this.isParentPrism)
				{
					Shader.SetGlobalFloat(PrismSSAO.int_10, this.aoIntensity);
					Shader.SetGlobalTexture(PrismSSAO.int_21, temporary);
				}
				DebugGraphics.Blit(source, destination, this.m_Material, 0);
			}
			RenderTexture.ReleaseTemporary(temporary);
			return;
		}
		Graphics.CopyTexture(source, destination);
	}

	// Token: 0x04003089 RID: 12425
	public PrismPreset currentPrismPreset;

	// Token: 0x0400308A RID: 12426
	private bool bool_0;

	// Token: 0x0400308B RID: 12427
	public bool isParentPrism;

	// Token: 0x0400308C RID: 12428
	public bool isChildPrism;

	// Token: 0x0400308D RID: 12429
	private RenderTexture renderTexture_0;

	// Token: 0x0400308E RID: 12430
	public Material m_Material;

	// Token: 0x0400308F RID: 12431
	public Shader m_Shader;

	// Token: 0x04003090 RID: 12432
	public Material m_Material2;

	// Token: 0x04003091 RID: 12433
	public Shader m_Shader2;

	// Token: 0x04003092 RID: 12434
	public Material m_AOMaterial;

	// Token: 0x04003093 RID: 12435
	public Shader m_AOShader;

	// Token: 0x04003094 RID: 12436
	public Material m_Material3;

	// Token: 0x04003095 RID: 12437
	public Shader m_Shader3;

	// Token: 0x04003096 RID: 12438
	private Camera camera_0;

	// Token: 0x04003097 RID: 12439
	private SSAA ssaa_0;

	// Token: 0x04003098 RID: 12440
	public Texture2D lensDirtTexture;

	// Token: 0x04003099 RID: 12441
	public bool useLensDirt = true;

	// Token: 0x0400309A RID: 12442
	public bool useAmbientObscurance;

	// Token: 0x0400309B RID: 12443
	public SampleCount aoSampleCount = SampleCount.Low;

	// Token: 0x0400309C RID: 12444
	public bool useAODistanceCutoff;

	// Token: 0x0400309D RID: 12445
	public float aoDistanceCutoffLength = 50f;

	// Token: 0x0400309E RID: 12446
	public float aoDistanceCutoffStart = 500f;

	// Token: 0x0400309F RID: 12447
	public float aoIntensity = 0.7f;

	// Token: 0x040030A0 RID: 12448
	public float aoMinIntensity;

	// Token: 0x040030A1 RID: 12449
	public float aoRadius = 1f;

	// Token: 0x040030A2 RID: 12450
	public bool aoDownsample;

	// Token: 0x040030A3 RID: 12451
	public AOBlurType aoBlurType = AOBlurType.Fast;

	// Token: 0x040030A4 RID: 12452
	[Range(0f, 3f)]
	public int aoBlurIterations = 1;

	// Token: 0x040030A5 RID: 12453
	public float aoBias = 0.1f;

	// Token: 0x040030A6 RID: 12454
	public float aoBlurFilterDistance = 1.25f;

	// Token: 0x040030A7 RID: 12455
	public float aoLightingContribution = 1f;

	// Token: 0x040030A8 RID: 12456
	public bool aoShowDebug;

	// Token: 0x040030A9 RID: 12457
	[Space(10f)]
	public bool advancedVignette;

	// Token: 0x040030AA RID: 12458
	public bool advancedAO;

	// Token: 0x040030AB RID: 12459
	private static readonly int int_0 = Shader.PropertyToID("_FogIntensity");

	// Token: 0x040030AC RID: 12460
	private static readonly int int_1 = Shader.PropertyToID("_VignetteIntensity");

	// Token: 0x040030AD RID: 12461
	private static readonly int int_2 = Shader.PropertyToID("_ChromaticIntensity");

	// Token: 0x040030AE RID: 12462
	private static readonly int int_3 = Shader.PropertyToID("_Gamma");

	// Token: 0x040030AF RID: 12463
	private static readonly int int_4 = Shader.PropertyToID("_DirtIntensity");

	// Token: 0x040030B0 RID: 12464
	private static readonly int int_5 = Shader.PropertyToID("_LutAmount");

	// Token: 0x040030B1 RID: 12465
	private static readonly int int_6 = Shader.PropertyToID("_SecondLutAmount");

	// Token: 0x040030B2 RID: 12466
	private static readonly int int_7 = Shader.PropertyToID("useNoise");

	// Token: 0x040030B3 RID: 12467
	private static readonly int int_8 = Shader.PropertyToID("useNightVision");

	// Token: 0x040030B4 RID: 12468
	private static readonly int int_9 = Shader.PropertyToID("_SunWeight");

	// Token: 0x040030B5 RID: 12469
	private static readonly int int_10 = Shader.PropertyToID("_AOIntensity");

	// Token: 0x040030B6 RID: 12470
	private static readonly int int_11 = Shader.PropertyToID("_AOLuminanceWeighting");

	// Token: 0x040030B7 RID: 12471
	private static readonly int int_12 = Shader.PropertyToID("_AOSpiralTurns");

	// Token: 0x040030B8 RID: 12472
	private static readonly int int_13 = Shader.PropertyToID("_AORadius");

	// Token: 0x040030B9 RID: 12473
	private static readonly int int_14 = Shader.PropertyToID("_AOBias");

	// Token: 0x040030BA RID: 12474
	private static readonly int int_15 = Shader.PropertyToID("_AOTargetScale");

	// Token: 0x040030BB RID: 12475
	private static readonly int int_16 = Shader.PropertyToID("_AOCutoff");

	// Token: 0x040030BC RID: 12476
	private static readonly int int_17 = Shader.PropertyToID("_AOCutoffRange");

	// Token: 0x040030BD RID: 12477
	private static readonly int int_18 = Shader.PropertyToID("_AOCameraModelView");

	// Token: 0x040030BE RID: 12478
	private static readonly int int_19 = Shader.PropertyToID("_AOProjInfo");

	// Token: 0x040030BF RID: 12479
	private static readonly int int_20 = Shader.PropertyToID("_AOBlurVector");

	// Token: 0x040030C0 RID: 12480
	private static readonly int int_21 = Shader.PropertyToID("_AOTex");

	// Token: 0x040030C1 RID: 12481
	private static readonly int int_22 = Shader.PropertyToID("_AOSampleCount");
}
