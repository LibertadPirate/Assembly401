using System;
using UnityEngine;
using UnityEngine.XR;

// Token: 0x020008A2 RID: 2210
[AddComponentMenu(null)]
public class HBAO_Core : MonoBehaviour
{
	// Token: 0x17000AC4 RID: 2756
	// (get) Token: 0x060047E3 RID: 18403 RVA: 0x001A7ADC File Offset: 0x001A5CDC
	// (set) Token: 0x060047E4 RID: 18404 RVA: 0x001A7AE4 File Offset: 0x001A5CE4
	public HBAO_Core.Presets presets
	{
		get
		{
			return this.m_Presets;
		}
		set
		{
			this.m_Presets = value;
		}
	}

	// Token: 0x17000AC5 RID: 2757
	// (get) Token: 0x060047E5 RID: 18405 RVA: 0x001A7AED File Offset: 0x001A5CED
	// (set) Token: 0x060047E6 RID: 18406 RVA: 0x001A7AF5 File Offset: 0x001A5CF5
	public HBAO_Core.GeneralSettings generalSettings
	{
		get
		{
			return this.m_GeneralSettings;
		}
		set
		{
			this.m_GeneralSettings = value;
		}
	}

	// Token: 0x17000AC6 RID: 2758
	// (get) Token: 0x060047E7 RID: 18407 RVA: 0x001A7AFE File Offset: 0x001A5CFE
	// (set) Token: 0x060047E8 RID: 18408 RVA: 0x001A7B06 File Offset: 0x001A5D06
	public HBAO_Core.AOSettings aoSettings
	{
		get
		{
			return this.m_AOSettings;
		}
		set
		{
			this.m_AOSettings = value;
		}
	}

	// Token: 0x17000AC7 RID: 2759
	// (get) Token: 0x060047E9 RID: 18409 RVA: 0x001A7B0F File Offset: 0x001A5D0F
	// (set) Token: 0x060047EA RID: 18410 RVA: 0x001A7B17 File Offset: 0x001A5D17
	public HBAO_Core.ColorBleedingSettings colorBleedingSettings
	{
		get
		{
			return this.m_ColorBleedingSettings;
		}
		set
		{
			this.m_ColorBleedingSettings = value;
		}
	}

	// Token: 0x17000AC8 RID: 2760
	// (get) Token: 0x060047EB RID: 18411 RVA: 0x001A7B20 File Offset: 0x001A5D20
	// (set) Token: 0x060047EC RID: 18412 RVA: 0x001A7B28 File Offset: 0x001A5D28
	public HBAO_Core.BlurSettings blurSettings
	{
		get
		{
			return this.m_BlurSettings;
		}
		set
		{
			this.m_BlurSettings = value;
		}
	}

	// Token: 0x060047ED RID: 18413 RVA: 0x001A7B31 File Offset: 0x001A5D31
	public virtual void Start()
	{
		this.int_1 = SystemInfo.supportedRenderTargetCount;
	}

	// Token: 0x060047EE RID: 18414 RVA: 0x00394D28 File Offset: 0x00392F28
	public virtual void OnEnable()
	{
		if (!SystemInfo.supportsImageEffects || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth))
		{
			Debug.LogWarning("HBAO shader is not supported on this platform.");
			base.enabled = false;
			return;
		}
		if (this.hbaoShader != null && !this.hbaoShader.isSupported)
		{
			Debug.LogWarning("HBAO shader is not supported on this platform.");
			base.enabled = false;
			return;
		}
		if (this.hbaoShader == null)
		{
			return;
		}
		this.method_0();
		this._hbaoCamera.depthTextureMode |= DepthTextureMode.Depth;
		if (this.aoSettings.perPixelNormals == HBAO_Core.PerPixelNormals.Camera)
		{
			this._hbaoCamera.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
		this._hbaoCamera.forceIntoRenderTexture = true;
	}

	// Token: 0x060047EF RID: 18415 RVA: 0x00394DE0 File Offset: 0x00392FE0
	public virtual void OnDisable()
	{
		Shader.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, Texture2D.whiteTexture);
		if (this._hbaoMaterial != null)
		{
			UnityEngine.Object.DestroyImmediate(this._hbaoMaterial);
		}
		if (this.noiseTex != null)
		{
			UnityEngine.Object.DestroyImmediate(this.noiseTex);
		}
		if (this.quadMesh != null)
		{
			UnityEngine.Object.DestroyImmediate(this.quadMesh);
		}
	}

	// Token: 0x060047F0 RID: 18416 RVA: 0x00394E48 File Offset: 0x00393048
	public void method_0()
	{
		if (this._hbaoMaterial == null)
		{
			this._hbaoMaterial = new Material(this.hbaoShader);
			this._hbaoMaterial.hideFlags = HideFlags.HideAndDontSave;
			this._hbaoCamera = base.GetComponent<Camera>();
		}
		if (this.quadMesh != null)
		{
			UnityEngine.Object.DestroyImmediate(this.quadMesh);
		}
		this.quadMesh = new Mesh();
		this.quadMesh.vertices = new Vector3[]
		{
			new Vector3(-0.5f, -0.5f, 0f),
			new Vector3(0.5f, 0.5f, 0f),
			new Vector3(0.5f, -0.5f, 0f),
			new Vector3(-0.5f, 0.5f, 0f)
		};
		this.quadMesh.uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 1f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f)
		};
		this.quadMesh.triangles = new int[]
		{
			0,
			1,
			2,
			1,
			0,
			3
		};
		this._renderTarget = new HBAO_Core.RenderTarget();
	}

	// Token: 0x060047F1 RID: 18417 RVA: 0x00394FC0 File Offset: 0x003931C0
	public virtual void UpdateShaderProperties()
	{
		this._renderTarget.orthographic = this._hbaoCamera.orthographic;
		this._renderTarget.renderingPath = this._hbaoCamera.actualRenderingPath;
		this._renderTarget.hdr = this._hbaoCamera.allowHDR;
		if (XRSettings.enabled)
		{
			this._renderTarget.width = XRSettings.eyeTextureDesc.width;
			this._renderTarget.height = XRSettings.eyeTextureDesc.height;
		}
		else
		{
			this._renderTarget.width = this._hbaoCamera.pixelWidth;
			this._renderTarget.height = this._hbaoCamera.pixelHeight;
		}
		this._renderTarget.downsamplingFactor = ((this.generalSettings.resolution == HBAO_Core.Resolution.Full) ? 1 : ((this.generalSettings.resolution == HBAO_Core.Resolution.Half) ? 2 : 4));
		this._renderTarget.deinterleavingFactor = this.GetDeinterleavingFactor();
		this._renderTarget.blurDownsamplingFactor = (this.blurSettings.downsample ? 2 : 1);
		float num = Mathf.Tan(0.5f * this._hbaoCamera.fieldOfView * 0.017453292f);
		float num2 = 1f / (1f / num * ((float)this._renderTarget.height / (float)this._renderTarget.width));
		float num3 = 1f / (1f / num);
		this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.uvToView, new Vector4(2f * num2, -2f * num3, -1f * num2, 1f * num3));
		this._hbaoMaterial.SetMatrix(HBAO_Core.ShaderProperties.worldToCameraMatrix, this._hbaoCamera.worldToCameraMatrix);
		if (this.generalSettings.deinterleaving != HBAO_Core.Deinterleaving.Disabled)
		{
			this._renderTarget.fullWidth = this._renderTarget.width + ((this._renderTarget.width % this._renderTarget.deinterleavingFactor == 0) ? 0 : (this._renderTarget.deinterleavingFactor - this._renderTarget.width % this._renderTarget.deinterleavingFactor));
			this._renderTarget.fullHeight = this._renderTarget.height + ((this._renderTarget.height % this._renderTarget.deinterleavingFactor == 0) ? 0 : (this._renderTarget.deinterleavingFactor - this._renderTarget.height % this._renderTarget.deinterleavingFactor));
			this._renderTarget.layerWidth = this._renderTarget.fullWidth / this._renderTarget.deinterleavingFactor;
			this._renderTarget.layerHeight = this._renderTarget.fullHeight / this._renderTarget.deinterleavingFactor;
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.fullResTexelSize, new Vector4(1f / (float)this._renderTarget.fullWidth, 1f / (float)this._renderTarget.fullHeight, (float)this._renderTarget.fullWidth, (float)this._renderTarget.fullHeight));
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.layerResTexelSize, new Vector4(1f / (float)this._renderTarget.layerWidth, 1f / (float)this._renderTarget.layerHeight, (float)this._renderTarget.layerWidth, (float)this._renderTarget.layerHeight));
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.targetScale, new Vector4((float)this._renderTarget.fullWidth / (float)this._renderTarget.width, (float)this._renderTarget.fullHeight / (float)this._renderTarget.height, 1f / ((float)this._renderTarget.fullWidth / (float)this._renderTarget.width), 1f / ((float)this._renderTarget.fullHeight / (float)this._renderTarget.height)));
		}
		else
		{
			this._renderTarget.fullWidth = this._renderTarget.width;
			this._renderTarget.fullHeight = this._renderTarget.height;
			if (this.generalSettings.resolution == HBAO_Core.Resolution.Half && this.aoSettings.perPixelNormals == HBAO_Core.PerPixelNormals.Reconstruct)
			{
				this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.targetScale, new Vector4(((float)this._renderTarget.width + 0.5f) / (float)this._renderTarget.width, ((float)this._renderTarget.height + 0.5f) / (float)this._renderTarget.height, 1f, 1f));
			}
			else
			{
				this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.targetScale, new Vector4(1f, 1f, 1f, 1f));
			}
		}
		if (this.noiseTex == null || this.quality_0 != this.generalSettings.quality || this.noiseType_0 != this.generalSettings.noiseType)
		{
			if (this.noiseTex != null)
			{
				UnityEngine.Object.DestroyImmediate(this.noiseTex);
			}
			float num4 = (float)((this.generalSettings.noiseType == HBAO_Core.NoiseType.Dither) ? 4 : 64);
			this.method_1((int)num4);
		}
		this.quality_0 = this.generalSettings.quality;
		this.noiseType_0 = this.generalSettings.noiseType;
		this._hbaoMaterial.SetTexture(HBAO_Core.ShaderProperties.noiseTex, this.noiseTex);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.noiseTexSize, (float)((this.noiseType_0 == HBAO_Core.NoiseType.Dither) ? 4 : 64));
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.radius, this.aoSettings.radius * 0.5f * ((float)this._renderTarget.height / (num * 2f)) / (float)this._renderTarget.deinterleavingFactor);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.maxRadiusPixels, this.aoSettings.maxRadiusPixels / (float)this._renderTarget.deinterleavingFactor);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.negInvRadius2, -1f / (this.aoSettings.radius * this.aoSettings.radius));
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.angleBias, this.aoSettings.bias);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.aoMultiplier, 2f * (1f / (1f - this.aoSettings.bias)));
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.intensity, this.aoSettings.intensity);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.multiBounceInfluence, this.aoSettings.multiBounceInfluence);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.offscreenSamplesContrib, this.aoSettings.offscreenSamplesContribution);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.maxDistance, this.aoSettings.maxDistance);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.distanceFalloff, this.aoSettings.distanceFalloff);
		this._hbaoMaterial.SetColor(HBAO_Core.ShaderProperties.baseColor, this.aoSettings.baseColor);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.colorBleedSaturation, this.colorBleedingSettings.saturation);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.albedoMultiplier, this.colorBleedingSettings.albedoMultiplier);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.colorBleedBrightnessMask, this.colorBleedingSettings.brightnessMask);
		this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.colorBleedBrightnessMaskRange, this.colorBleedingSettings.brightnessMaskRange);
		this._hbaoMaterial.SetFloat(HBAO_Core.ShaderProperties.blurSharpness, this.blurSettings.sharpness);
	}

	// Token: 0x060047F2 RID: 18418 RVA: 0x0039573C File Offset: 0x0039393C
	public void UpdateShaderKeywords()
	{
		this.string_0[0] = (this.colorBleedingSettings.enabled ? "COLOR_BLEEDING_ON" : "__");
		if (this._renderTarget.orthographic)
		{
			this.string_0[1] = "ORTHOGRAPHIC_PROJECTION_ON";
		}
		else
		{
			this.string_0[1] = (this.IsDeferredShading() ? "DEFERRED_SHADING_ON" : "__");
		}
		this.string_0[2] = ((this.aoSettings.perPixelNormals == HBAO_Core.PerPixelNormals.Camera) ? "NORMALS_CAMERA" : ((this.aoSettings.perPixelNormals == HBAO_Core.PerPixelNormals.Reconstruct) ? "NORMALS_RECONSTRUCT" : "__"));
		this.string_0[3] = ((this.aoSettings.offscreenSamplesContribution > 0f) ? "OFFSCREEN_SAMPLES_CONTRIB" : "__");
		this._hbaoMaterial.shaderKeywords = this.string_0;
	}

	// Token: 0x060047F3 RID: 18419 RVA: 0x00395810 File Offset: 0x00393A10
	public virtual void CheckParameters()
	{
		if (!this.IsDeferredShading() && this.aoSettings.perPixelNormals == HBAO_Core.PerPixelNormals.GBuffer)
		{
			this.m_AOSettings.perPixelNormals = HBAO_Core.PerPixelNormals.Camera;
		}
		if (this.generalSettings.deinterleaving != HBAO_Core.Deinterleaving.Disabled && this.int_1 < 4)
		{
			this.m_GeneralSettings.deinterleaving = HBAO_Core.Deinterleaving.Disabled;
		}
	}

	// Token: 0x060047F4 RID: 18420 RVA: 0x001A7B3E File Offset: 0x001A5D3E
	public bool IsDeferredShading()
	{
		return this._hbaoCamera.actualRenderingPath == RenderingPath.DeferredShading;
	}

	// Token: 0x060047F5 RID: 18421 RVA: 0x001A7B4E File Offset: 0x001A5D4E
	public bool IsDeferredShadingOrLighting()
	{
		return this._hbaoCamera.actualRenderingPath == RenderingPath.DeferredShading || this._hbaoCamera.actualRenderingPath == RenderingPath.DeferredLighting;
	}

	// Token: 0x060047F6 RID: 18422 RVA: 0x00395860 File Offset: 0x00393A60
	public int GetDeinterleavingFactor()
	{
		switch (this.generalSettings.deinterleaving)
		{
		default:
			return 1;
		case HBAO_Core.Deinterleaving._2x:
			return 2;
		case HBAO_Core.Deinterleaving._4x:
			return 4;
		}
	}

	// Token: 0x060047F7 RID: 18423 RVA: 0x00395890 File Offset: 0x00393A90
	public int GetAoPass()
	{
		switch (this.generalSettings.quality)
		{
		case HBAO_Core.Quality.Lowest:
			return 0;
		case HBAO_Core.Quality.Low:
			return 1;
		case HBAO_Core.Quality.Medium:
			return 2;
		case HBAO_Core.Quality.High:
			return 3;
		case HBAO_Core.Quality.Highest:
			return 4;
		default:
			return 2;
		}
	}

	// Token: 0x060047F8 RID: 18424 RVA: 0x003958D0 File Offset: 0x00393AD0
	public int GetAoDeinterleavedPass()
	{
		switch (this.generalSettings.quality)
		{
		case HBAO_Core.Quality.Lowest:
			return 5;
		case HBAO_Core.Quality.Low:
			return 6;
		case HBAO_Core.Quality.Medium:
			return 7;
		case HBAO_Core.Quality.High:
			return 8;
		case HBAO_Core.Quality.Highest:
			return 9;
		default:
			return 7;
		}
	}

	// Token: 0x060047F9 RID: 18425 RVA: 0x00395910 File Offset: 0x00393B10
	public int GetBlurXPass()
	{
		switch (this.blurSettings.amount)
		{
		case HBAO_Core.Blur.Narrow:
			return 17;
		case HBAO_Core.Blur.Medium:
			return 18;
		case HBAO_Core.Blur.Wide:
			return 19;
		case HBAO_Core.Blur.ExtraWide:
			return 20;
		default:
			return 18;
		}
	}

	// Token: 0x060047FA RID: 18426 RVA: 0x00395950 File Offset: 0x00393B50
	public int GetBlurYPass()
	{
		switch (this.blurSettings.amount)
		{
		case HBAO_Core.Blur.Narrow:
			return 21;
		case HBAO_Core.Blur.Medium:
			return 22;
		case HBAO_Core.Blur.Wide:
			return 23;
		case HBAO_Core.Blur.ExtraWide:
			return 24;
		default:
			return 22;
		}
	}

	// Token: 0x060047FB RID: 18427 RVA: 0x00395990 File Offset: 0x00393B90
	public int GetFinalPass()
	{
		switch (this.generalSettings.displayMode)
		{
		case HBAO_Core.DisplayMode.Normal:
			if (!this.aoSettings.useMultiBounce)
			{
				return 25;
			}
			return 26;
		case HBAO_Core.DisplayMode.AOOnly:
			if (!this.aoSettings.useMultiBounce)
			{
				return 27;
			}
			return 28;
		case HBAO_Core.DisplayMode.ColorBleedingOnly:
			return 29;
		case HBAO_Core.DisplayMode.SplitWithoutAOAndWithAO:
			if (!this.aoSettings.useMultiBounce)
			{
				return 30;
			}
			return 31;
		case HBAO_Core.DisplayMode.SplitWithAOAndAOOnly:
			if (!this.aoSettings.useMultiBounce)
			{
				return 32;
			}
			return 33;
		case HBAO_Core.DisplayMode.SplitWithoutAOAndAOOnly:
			if (!this.aoSettings.useMultiBounce)
			{
				return 34;
			}
			return 35;
		default:
			return 25;
		}
	}

	// Token: 0x060047FC RID: 18428 RVA: 0x00395A2C File Offset: 0x00393C2C
	public void method_1(int size)
	{
		this.noiseTex = new Texture2D(size, size, TextureFormat.RGB24, false, true);
		this.noiseTex.filterMode = FilterMode.Point;
		this.noiseTex.wrapMode = TextureWrapMode.Repeat;
		int num = 0;
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				float num2 = (this.generalSettings.noiseType == HBAO_Core.NoiseType.Dither) ? HBAO_Core.Class618.Numbers[num++] : UnityEngine.Random.Range(0f, 1f);
				float b = (this.generalSettings.noiseType == HBAO_Core.NoiseType.Dither) ? HBAO_Core.Class618.Numbers[num++] : UnityEngine.Random.Range(0f, 1f);
				float f = 6.2831855f * num2 / (float)this.int_0[this.GetAoPass()];
				Color color = new Color(Mathf.Cos(f), Mathf.Sin(f), b);
				this.noiseTex.SetPixel(i, j, color);
			}
		}
		this.noiseTex.Apply();
		int k = 0;
		int num3 = 0;
		while (k < this._jitter.Length)
		{
			float num4 = HBAO_Core.Class618.Numbers[num3++];
			float z = HBAO_Core.Class618.Numbers[num3++];
			float f2 = 6.2831855f * num4 / (float)this.int_0[this.GetAoPass()];
			this._jitter[k] = new Vector4(Mathf.Cos(f2), Mathf.Sin(f2), z, 0f);
			k++;
		}
	}

	// Token: 0x060047FD RID: 18429 RVA: 0x00395BA0 File Offset: 0x00393DA0
	public void ApplyPreset(HBAO_Core.Preset preset)
	{
		if (preset == HBAO_Core.Preset.Custom)
		{
			this.m_Presets.preset = preset;
			return;
		}
		HBAO_Core.DisplayMode displayMode = this.generalSettings.displayMode;
		this.m_GeneralSettings = HBAO_Core.GeneralSettings.defaultSettings;
		this.m_AOSettings = HBAO_Core.AOSettings.defaultSettings;
		this.m_ColorBleedingSettings = HBAO_Core.ColorBleedingSettings.defaultSettings;
		this.m_BlurSettings = HBAO_Core.BlurSettings.defaultSettings;
		this.m_GeneralSettings.displayMode = displayMode;
		switch (preset)
		{
		case HBAO_Core.Preset.FastestPerformance:
			this.m_GeneralSettings.quality = HBAO_Core.Quality.Lowest;
			this.m_AOSettings.radius = 0.5f;
			this.m_AOSettings.maxRadiusPixels = 64f;
			this.m_BlurSettings.amount = HBAO_Core.Blur.ExtraWide;
			this.m_BlurSettings.downsample = true;
			break;
		case HBAO_Core.Preset.FastPerformance:
			this.m_GeneralSettings.quality = HBAO_Core.Quality.Low;
			this.m_AOSettings.radius = 1f;
			this.m_AOSettings.maxRadiusPixels = 64f;
			this.m_BlurSettings.amount = HBAO_Core.Blur.Wide;
			this.m_BlurSettings.downsample = true;
			break;
		case HBAO_Core.Preset.HighQuality:
			this.m_GeneralSettings.quality = HBAO_Core.Quality.High;
			this.m_AOSettings.radius = 1.46f;
			this.m_BlurSettings.amount = HBAO_Core.Blur.Narrow;
			break;
		case HBAO_Core.Preset.HighestQuality:
			this.m_GeneralSettings.quality = HBAO_Core.Quality.Highest;
			this.m_AOSettings.radius = 1.46f;
			this.m_AOSettings.maxRadiusPixels = 256f;
			this.m_BlurSettings.amount = HBAO_Core.Blur.Narrow;
			break;
		case HBAO_Core.Preset.ColoredHighestQuality:
			this.m_GeneralSettings.quality = HBAO_Core.Quality.Highest;
			this.m_AOSettings.radius = 1.46f;
			this.m_AOSettings.maxRadiusPixels = 256f;
			this.m_BlurSettings.amount = HBAO_Core.Blur.Narrow;
			this.m_ColorBleedingSettings.enabled = true;
			break;
		}
		this.m_Presets.preset = preset;
	}

	// Token: 0x04003D35 RID: 15669
	public Texture2D noiseTex;

	// Token: 0x04003D36 RID: 15670
	public Mesh quadMesh;

	// Token: 0x04003D37 RID: 15671
	public Shader hbaoShader;

	// Token: 0x04003D38 RID: 15672
	[SerializeField]
	[HBAO_Core.GAttribute14]
	private HBAO_Core.Presets m_Presets = HBAO_Core.Presets.defaultPresets;

	// Token: 0x04003D39 RID: 15673
	[SerializeField]
	[HBAO_Core.GAttribute14]
	private HBAO_Core.GeneralSettings m_GeneralSettings = HBAO_Core.GeneralSettings.defaultSettings;

	// Token: 0x04003D3A RID: 15674
	[SerializeField]
	[HBAO_Core.GAttribute14]
	private HBAO_Core.AOSettings m_AOSettings = HBAO_Core.AOSettings.defaultSettings;

	// Token: 0x04003D3B RID: 15675
	[SerializeField]
	[HBAO_Core.GAttribute14]
	private HBAO_Core.ColorBleedingSettings m_ColorBleedingSettings = HBAO_Core.ColorBleedingSettings.defaultSettings;

	// Token: 0x04003D3C RID: 15676
	[SerializeField]
	[HBAO_Core.GAttribute14]
	private HBAO_Core.BlurSettings m_BlurSettings = HBAO_Core.BlurSettings.defaultSettings;

	// Token: 0x04003D3D RID: 15677
	protected Material _hbaoMaterial;

	// Token: 0x04003D3E RID: 15678
	protected Camera _hbaoCamera;

	// Token: 0x04003D3F RID: 15679
	protected HBAO_Core.RenderTarget _renderTarget;

	// Token: 0x04003D40 RID: 15680
	protected const int NUM_MRTS = 4;

	// Token: 0x04003D41 RID: 15681
	protected Vector4[] _jitter = new Vector4[16];

	// Token: 0x04003D42 RID: 15682
	private HBAO_Core.Quality quality_0;

	// Token: 0x04003D43 RID: 15683
	private HBAO_Core.NoiseType noiseType_0;

	// Token: 0x04003D44 RID: 15684
	private string[] string_0 = new string[4];

	// Token: 0x04003D45 RID: 15685
	private int[] int_0 = new int[]
	{
		3,
		4,
		6,
		8,
		8
	};

	// Token: 0x04003D46 RID: 15686
	private int int_1 = 4;

	// Token: 0x0200255B RID: 9563
	public enum Preset
	{
		// Token: 0x0400DC1F RID: 56351
		FastestPerformance,
		// Token: 0x0400DC20 RID: 56352
		FastPerformance,
		// Token: 0x0400DC21 RID: 56353
		Normal,
		// Token: 0x0400DC22 RID: 56354
		HighQuality,
		// Token: 0x0400DC23 RID: 56355
		HighestQuality,
		// Token: 0x0400DC24 RID: 56356
		ColoredHighestQuality,
		// Token: 0x0400DC25 RID: 56357
		Custom
	}

	// Token: 0x0200255C RID: 9564
	public enum IntegrationStage
	{
		// Token: 0x0400DC27 RID: 56359
		BeforeImageEffectsOpaque,
		// Token: 0x0400DC28 RID: 56360
		AfterLighting,
		// Token: 0x0400DC29 RID: 56361
		BeforeReflections
	}

	// Token: 0x0200255D RID: 9565
	public enum Quality
	{
		// Token: 0x0400DC2B RID: 56363
		Lowest,
		// Token: 0x0400DC2C RID: 56364
		Low,
		// Token: 0x0400DC2D RID: 56365
		Medium,
		// Token: 0x0400DC2E RID: 56366
		High,
		// Token: 0x0400DC2F RID: 56367
		Highest
	}

	// Token: 0x0200255E RID: 9566
	public enum Resolution
	{
		// Token: 0x0400DC31 RID: 56369
		Full,
		// Token: 0x0400DC32 RID: 56370
		Half,
		// Token: 0x0400DC33 RID: 56371
		Quarter
	}

	// Token: 0x0200255F RID: 9567
	public enum Deinterleaving
	{
		// Token: 0x0400DC35 RID: 56373
		Disabled,
		// Token: 0x0400DC36 RID: 56374
		_2x,
		// Token: 0x0400DC37 RID: 56375
		_4x
	}

	// Token: 0x02002560 RID: 9568
	public enum DisplayMode
	{
		// Token: 0x0400DC39 RID: 56377
		Normal,
		// Token: 0x0400DC3A RID: 56378
		AOOnly,
		// Token: 0x0400DC3B RID: 56379
		ColorBleedingOnly,
		// Token: 0x0400DC3C RID: 56380
		SplitWithoutAOAndWithAO,
		// Token: 0x0400DC3D RID: 56381
		SplitWithAOAndAOOnly,
		// Token: 0x0400DC3E RID: 56382
		SplitWithoutAOAndAOOnly
	}

	// Token: 0x02002561 RID: 9569
	public enum Blur
	{
		// Token: 0x0400DC40 RID: 56384
		None,
		// Token: 0x0400DC41 RID: 56385
		Narrow,
		// Token: 0x0400DC42 RID: 56386
		Medium,
		// Token: 0x0400DC43 RID: 56387
		Wide,
		// Token: 0x0400DC44 RID: 56388
		ExtraWide
	}

	// Token: 0x02002562 RID: 9570
	public enum NoiseType
	{
		// Token: 0x0400DC46 RID: 56390
		Random,
		// Token: 0x0400DC47 RID: 56391
		Dither
	}

	// Token: 0x02002563 RID: 9571
	public enum PerPixelNormals
	{
		// Token: 0x0400DC49 RID: 56393
		GBuffer,
		// Token: 0x0400DC4A RID: 56394
		Camera,
		// Token: 0x0400DC4B RID: 56395
		Reconstruct
	}

	// Token: 0x02002564 RID: 9572
	[Serializable]
	public struct Presets
	{
		// Token: 0x17002DA9 RID: 11689
		// (get) Token: 0x060116B0 RID: 71344 RVA: 0x0065FD2C File Offset: 0x0065DF2C
		[SerializeField]
		public static HBAO_Core.Presets defaultPresets
		{
			get
			{
				return new HBAO_Core.Presets
				{
					preset = HBAO_Core.Preset.Normal
				};
			}
		}

		// Token: 0x0400DC4C RID: 56396
		public HBAO_Core.Preset preset;
	}

	// Token: 0x02002565 RID: 9573
	[Serializable]
	public struct GeneralSettings
	{
		// Token: 0x17002DAA RID: 11690
		// (get) Token: 0x060116B1 RID: 71345 RVA: 0x0065FD4C File Offset: 0x0065DF4C
		[SerializeField]
		public static HBAO_Core.GeneralSettings defaultSettings
		{
			get
			{
				return new HBAO_Core.GeneralSettings
				{
					integrationStage = HBAO_Core.IntegrationStage.AfterLighting,
					quality = HBAO_Core.Quality.Medium,
					deinterleaving = HBAO_Core.Deinterleaving.Disabled,
					resolution = HBAO_Core.Resolution.Full,
					noiseType = HBAO_Core.NoiseType.Dither,
					displayMode = HBAO_Core.DisplayMode.Normal
				};
			}
		}

		// Token: 0x0400DC4D RID: 56397
		[Tooltip("The stage the AO is integrated into the rendering pipeline.")]
		[Space(6f)]
		public HBAO_Core.IntegrationStage integrationStage;

		// Token: 0x0400DC4E RID: 56398
		[Tooltip("The quality of the AO.")]
		[Space(10f)]
		public HBAO_Core.Quality quality;

		// Token: 0x0400DC4F RID: 56399
		[Tooltip("The deinterleaving factor.")]
		public HBAO_Core.Deinterleaving deinterleaving;

		// Token: 0x0400DC50 RID: 56400
		[Tooltip("The resolution at which the AO is calculated.")]
		public HBAO_Core.Resolution resolution;

		// Token: 0x0400DC51 RID: 56401
		[Tooltip("The type of noise to use.")]
		[Space(10f)]
		public HBAO_Core.NoiseType noiseType;

		// Token: 0x0400DC52 RID: 56402
		[Tooltip("The way the AO is displayed on screen.")]
		[Space(10f)]
		public HBAO_Core.DisplayMode displayMode;
	}

	// Token: 0x02002566 RID: 9574
	[Serializable]
	public struct AOSettings
	{
		// Token: 0x17002DAB RID: 11691
		// (get) Token: 0x060116B2 RID: 71346 RVA: 0x0065FD94 File Offset: 0x0065DF94
		[SerializeField]
		public static HBAO_Core.AOSettings defaultSettings
		{
			get
			{
				return new HBAO_Core.AOSettings
				{
					radius = 0.8f,
					maxRadiusPixels = 128f,
					bias = 0.05f,
					intensity = 0.75f,
					useMultiBounce = false,
					multiBounceInfluence = 1f,
					offscreenSamplesContribution = 0f,
					maxDistance = 150f,
					distanceFalloff = 50f,
					perPixelNormals = HBAO_Core.PerPixelNormals.GBuffer,
					baseColor = Color.black
				};
			}
		}

		// Token: 0x0400DC53 RID: 56403
		[Tooltip("AO radius: this is the distance outside which occluders are ignored.")]
		[Space(6f)]
		[Range(0f, 2f)]
		public float radius;

		// Token: 0x0400DC54 RID: 56404
		[Tooltip("Maximum radius in pixels: this prevents the radius to grow too much with close-up object and impact on performances.")]
		[Range(64f, 512f)]
		public float maxRadiusPixels;

		// Token: 0x0400DC55 RID: 56405
		[Tooltip("For low-tessellated geometry, occlusion variations tend to appear at creases and ridges, which betray the underlying tessellation. To remove these artifacts, we use an angle bias parameter which restricts the hemisphere.")]
		[Range(0f, 0.5f)]
		public float bias;

		// Token: 0x0400DC56 RID: 56406
		[Tooltip("This value allows to scale up the ambient occlusion values.")]
		[Range(0f, 10f)]
		public float intensity;

		// Token: 0x0400DC57 RID: 56407
		[Tooltip("Enable/disable MultiBounce approximation.")]
		public bool useMultiBounce;

		// Token: 0x0400DC58 RID: 56408
		[Tooltip("MultiBounce approximation influence.")]
		[Range(0f, 1f)]
		public float multiBounceInfluence;

		// Token: 0x0400DC59 RID: 56409
		[Tooltip("The amount of AO offscreen samples are contributing.")]
		[Range(0f, 1f)]
		public float offscreenSamplesContribution;

		// Token: 0x0400DC5A RID: 56410
		[Tooltip("The max distance to display AO.")]
		[Space(10f)]
		public float maxDistance;

		// Token: 0x0400DC5B RID: 56411
		[Tooltip("The distance before max distance at which AO start to decrease.")]
		public float distanceFalloff;

		// Token: 0x0400DC5C RID: 56412
		[Tooltip("The type of per pixel normals to use.")]
		[Space(10f)]
		public HBAO_Core.PerPixelNormals perPixelNormals;

		// Token: 0x0400DC5D RID: 56413
		[Tooltip("This setting allow you to set the base color if the AO, the alpha channel value is unused.")]
		[Space(10f)]
		public Color baseColor;
	}

	// Token: 0x02002567 RID: 9575
	[Serializable]
	public struct ColorBleedingSettings
	{
		// Token: 0x17002DAC RID: 11692
		// (get) Token: 0x060116B3 RID: 71347 RVA: 0x0065FE28 File Offset: 0x0065E028
		[SerializeField]
		public static HBAO_Core.ColorBleedingSettings defaultSettings
		{
			get
			{
				return new HBAO_Core.ColorBleedingSettings
				{
					enabled = false,
					saturation = 0.75f,
					albedoMultiplier = 3.2f,
					brightnessMask = 1f,
					brightnessMaskRange = new Vector2(0.8f, 1.2f)
				};
			}
		}

		// Token: 0x0400DC5E RID: 56414
		[Space(6f)]
		public bool enabled;

		// Token: 0x0400DC5F RID: 56415
		[Tooltip("This value allows to control the saturation of the color bleeding.")]
		[Space(10f)]
		[Range(0f, 4f)]
		public float saturation;

		// Token: 0x0400DC60 RID: 56416
		[Tooltip("This value allows to scale the contribution of the color bleeding samples.")]
		[Range(0f, 32f)]
		public float albedoMultiplier;

		// Token: 0x0400DC61 RID: 56417
		[Tooltip("Use masking on emissive pixels")]
		[Range(0f, 1f)]
		public float brightnessMask;

		// Token: 0x0400DC62 RID: 56418
		[Tooltip("Brightness level where masking starts/ends")]
		[GAttribute15(0f, 8f)]
		public Vector2 brightnessMaskRange;
	}

	// Token: 0x02002568 RID: 9576
	[Serializable]
	public struct BlurSettings
	{
		// Token: 0x17002DAD RID: 11693
		// (get) Token: 0x060116B4 RID: 71348 RVA: 0x0065FE80 File Offset: 0x0065E080
		[SerializeField]
		public static HBAO_Core.BlurSettings defaultSettings
		{
			get
			{
				return new HBAO_Core.BlurSettings
				{
					amount = HBAO_Core.Blur.Medium,
					sharpness = 8f,
					downsample = false
				};
			}
		}

		// Token: 0x0400DC63 RID: 56419
		[Tooltip("The type of blur to use.")]
		[Space(6f)]
		public HBAO_Core.Blur amount;

		// Token: 0x0400DC64 RID: 56420
		[Tooltip("This parameter controls the depth-dependent weight of the bilateral filter, to avoid bleeding across edges. A zero sharpness is a pure Gaussian blur. Increasing the blur sharpness removes bleeding by using lower weights for samples with large depth delta from the current pixel.")]
		[Space(10f)]
		[Range(0f, 16f)]
		public float sharpness;

		// Token: 0x0400DC65 RID: 56421
		[Tooltip("Is the blur downsampled.")]
		public bool downsample;
	}

	// Token: 0x02002569 RID: 9577
	[AttributeUsage(AttributeTargets.Field)]
	public class GAttribute14 : Attribute
	{
	}

	// Token: 0x0200256A RID: 9578
	public abstract class Class618
	{
		// Token: 0x0400DC66 RID: 56422
		public static float[] Numbers = new float[]
		{
			0.463937f,
			0.340042f,
			0.223035f,
			0.468465f,
			0.322224f,
			0.979269f,
			0.031798f,
			0.973392f,
			0.778313f,
			0.456168f,
			0.258593f,
			0.330083f,
			0.387332f,
			0.380117f,
			0.179842f,
			0.910755f,
			0.511623f,
			0.092933f,
			0.180794f,
			0.620153f,
			0.101348f,
			0.556342f,
			0.642479f,
			0.442008f,
			0.215115f,
			0.475218f,
			0.157357f,
			0.568868f,
			0.501241f,
			0.629229f,
			0.699218f,
			0.707733f
		};
	}

	// Token: 0x0200256B RID: 9579
	public abstract class Pass
	{
		// Token: 0x0400DC67 RID: 56423
		public const int AO_LowestQuality = 0;

		// Token: 0x0400DC68 RID: 56424
		public const int AO_LowQuality = 1;

		// Token: 0x0400DC69 RID: 56425
		public const int AO_MediumQuality = 2;

		// Token: 0x0400DC6A RID: 56426
		public const int AO_HighQuality = 3;

		// Token: 0x0400DC6B RID: 56427
		public const int AO_HighestQuality = 4;

		// Token: 0x0400DC6C RID: 56428
		public const int AO_Deinterleaved_LowestQuality = 5;

		// Token: 0x0400DC6D RID: 56429
		public const int AO_Deinterleaved_LowQuality = 6;

		// Token: 0x0400DC6E RID: 56430
		public const int AO_Deinterleaved_MediumQuality = 7;

		// Token: 0x0400DC6F RID: 56431
		public const int AO_Deinterleaved_HighQuality = 8;

		// Token: 0x0400DC70 RID: 56432
		public const int AO_Deinterleaved_HighestQuality = 9;

		// Token: 0x0400DC71 RID: 56433
		public const int Depth_Deinterleaving_2x2 = 10;

		// Token: 0x0400DC72 RID: 56434
		public const int Depth_Deinterleaving_4x4 = 11;

		// Token: 0x0400DC73 RID: 56435
		public const int Normals_Deinterleaving_2x2 = 12;

		// Token: 0x0400DC74 RID: 56436
		public const int Normals_Deinterleaving_4x4 = 13;

		// Token: 0x0400DC75 RID: 56437
		public const int Atlas = 14;

		// Token: 0x0400DC76 RID: 56438
		public const int Reinterleaving_2x2 = 15;

		// Token: 0x0400DC77 RID: 56439
		public const int Reinterleaving_4x4 = 16;

		// Token: 0x0400DC78 RID: 56440
		public const int Blur_X_Narrow = 17;

		// Token: 0x0400DC79 RID: 56441
		public const int Blur_X_Medium = 18;

		// Token: 0x0400DC7A RID: 56442
		public const int Blur_X_Wide = 19;

		// Token: 0x0400DC7B RID: 56443
		public const int Blur_X_ExtraWide = 20;

		// Token: 0x0400DC7C RID: 56444
		public const int Blur_Y_Narrow = 21;

		// Token: 0x0400DC7D RID: 56445
		public const int Blur_Y_Medium = 22;

		// Token: 0x0400DC7E RID: 56446
		public const int Blur_Y_Wide = 23;

		// Token: 0x0400DC7F RID: 56447
		public const int Blur_Y_ExtraWide = 24;

		// Token: 0x0400DC80 RID: 56448
		public const int Composite = 25;

		// Token: 0x0400DC81 RID: 56449
		public const int Composite_MultiBounce = 26;

		// Token: 0x0400DC82 RID: 56450
		public const int Debug_AO_Only = 27;

		// Token: 0x0400DC83 RID: 56451
		public const int Debug_AO_Only_MultiBounce = 28;

		// Token: 0x0400DC84 RID: 56452
		public const int Debug_ColorBleeding_Only = 29;

		// Token: 0x0400DC85 RID: 56453
		public const int Debug_Split_WithoutAO_WithAO = 30;

		// Token: 0x0400DC86 RID: 56454
		public const int Debug_Split_WithoutAO_WithAO_MultiBounce = 31;

		// Token: 0x0400DC87 RID: 56455
		public const int Debug_Split_WithAO_AOOnly = 32;

		// Token: 0x0400DC88 RID: 56456
		public const int Debug_Split_WithAO_AOOnly_MultiBounce = 33;

		// Token: 0x0400DC89 RID: 56457
		public const int Debug_Split_WithoutAO_AOOnly = 34;

		// Token: 0x0400DC8A RID: 56458
		public const int Debug_Split_WithoutAO_AOOnly_MultiBounce = 35;

		// Token: 0x0400DC8B RID: 56459
		public const int Combine_Deffered = 36;

		// Token: 0x0400DC8C RID: 56460
		public const int Combine_Deffered_Multiplicative = 37;

		// Token: 0x0400DC8D RID: 56461
		public const int Combine_Integrated = 38;

		// Token: 0x0400DC8E RID: 56462
		public const int Combine_Integrated_MultiBounce = 39;

		// Token: 0x0400DC8F RID: 56463
		public const int Combine_Integrated_Multiplicative = 40;

		// Token: 0x0400DC90 RID: 56464
		public const int Combine_Integrated_Multiplicative_MultiBounce = 41;

		// Token: 0x0400DC91 RID: 56465
		public const int Combine_ColorBleeding = 42;

		// Token: 0x0400DC92 RID: 56466
		public const int Debug_Split_Additive = 43;

		// Token: 0x0400DC93 RID: 56467
		public const int Debug_Split_Additive_MultiBounce = 44;

		// Token: 0x0400DC94 RID: 56468
		public const int Debug_Split_Multiplicative = 45;

		// Token: 0x0400DC95 RID: 56469
		public const int Debug_Split_Multiplicative_MultiBounce = 46;
	}

	// Token: 0x0200256C RID: 9580
	public class RenderTarget
	{
		// Token: 0x0400DC96 RID: 56470
		public bool orthographic;

		// Token: 0x0400DC97 RID: 56471
		public RenderingPath renderingPath;

		// Token: 0x0400DC98 RID: 56472
		public bool hdr;

		// Token: 0x0400DC99 RID: 56473
		public int width;

		// Token: 0x0400DC9A RID: 56474
		public int height;

		// Token: 0x0400DC9B RID: 56475
		public int fullWidth;

		// Token: 0x0400DC9C RID: 56476
		public int fullHeight;

		// Token: 0x0400DC9D RID: 56477
		public int layerWidth;

		// Token: 0x0400DC9E RID: 56478
		public int layerHeight;

		// Token: 0x0400DC9F RID: 56479
		public int downsamplingFactor;

		// Token: 0x0400DCA0 RID: 56480
		public int deinterleavingFactor;

		// Token: 0x0400DCA1 RID: 56481
		public int blurDownsamplingFactor;
	}

	// Token: 0x0200256D RID: 9581
	public abstract class ShaderProperties
	{
		// Token: 0x060116B8 RID: 71352 RVA: 0x0065FEB4 File Offset: 0x0065E0B4
		static ShaderProperties()
		{
			for (int i = 0; i < 16; i++)
			{
				HBAO_Core.ShaderProperties.mrtDepthTex[i] = Shader.PropertyToID("_DepthLayerTex" + i.ToString());
				HBAO_Core.ShaderProperties.mrtNrmTex[i] = Shader.PropertyToID("_NormalLayerTex" + i.ToString());
				HBAO_Core.ShaderProperties.mrtHBAOTex[i] = Shader.PropertyToID("_HBAOLayerTex" + i.ToString());
			}
			HBAO_Core.ShaderProperties.deinterleavingOffset = new int[]
			{
				Shader.PropertyToID("_Deinterleaving_Offset00"),
				Shader.PropertyToID("_Deinterleaving_Offset10"),
				Shader.PropertyToID("_Deinterleaving_Offset01"),
				Shader.PropertyToID("_Deinterleaving_Offset11")
			};
			HBAO_Core.ShaderProperties.layerOffset = Shader.PropertyToID("_LayerOffset");
			HBAO_Core.ShaderProperties.jitter = Shader.PropertyToID("_Jitter");
			HBAO_Core.ShaderProperties.uvToView = Shader.PropertyToID("_UVToView");
			HBAO_Core.ShaderProperties.worldToCameraMatrix = Shader.PropertyToID("_WorldToCameraMatrix");
			HBAO_Core.ShaderProperties.fullResTexelSize = Shader.PropertyToID("_FullRes_TexelSize");
			HBAO_Core.ShaderProperties.layerResTexelSize = Shader.PropertyToID("_LayerRes_TexelSize");
			HBAO_Core.ShaderProperties.targetScale = Shader.PropertyToID("_TargetScale");
			HBAO_Core.ShaderProperties.noiseTexSize = Shader.PropertyToID("_NoiseTexSize");
			HBAO_Core.ShaderProperties.radius = Shader.PropertyToID("_Radius");
			HBAO_Core.ShaderProperties.maxRadiusPixels = Shader.PropertyToID("_MaxRadiusPixels");
			HBAO_Core.ShaderProperties.negInvRadius2 = Shader.PropertyToID("_NegInvRadius2");
			HBAO_Core.ShaderProperties.angleBias = Shader.PropertyToID("_AngleBias");
			HBAO_Core.ShaderProperties.aoMultiplier = Shader.PropertyToID("_AOmultiplier");
			HBAO_Core.ShaderProperties.intensity = Shader.PropertyToID("_Intensity");
			HBAO_Core.ShaderProperties.multiBounceInfluence = Shader.PropertyToID("_MultiBounceInfluence");
			HBAO_Core.ShaderProperties.offscreenSamplesContrib = Shader.PropertyToID("_OffscreenSamplesContrib");
			HBAO_Core.ShaderProperties.maxDistance = Shader.PropertyToID("_MaxDistance");
			HBAO_Core.ShaderProperties.distanceFalloff = Shader.PropertyToID("_DistanceFalloff");
			HBAO_Core.ShaderProperties.baseColor = Shader.PropertyToID("_BaseColor");
			HBAO_Core.ShaderProperties.colorBleedSaturation = Shader.PropertyToID("_ColorBleedSaturation");
			HBAO_Core.ShaderProperties.albedoMultiplier = Shader.PropertyToID("_AlbedoMultiplier");
			HBAO_Core.ShaderProperties.colorBleedBrightnessMask = Shader.PropertyToID("_ColorBleedBrightnessMask");
			HBAO_Core.ShaderProperties.colorBleedBrightnessMaskRange = Shader.PropertyToID("_ColorBleedBrightnessMaskRange");
			HBAO_Core.ShaderProperties.blurSharpness = Shader.PropertyToID("_BlurSharpness");
		}

		// Token: 0x0400DCA2 RID: 56482
		public static int mainTex = Shader.PropertyToID("_MainTex");

		// Token: 0x0400DCA3 RID: 56483
		public static int hbaoTex = Shader.PropertyToID("_HBAOTex");

		// Token: 0x0400DCA4 RID: 56484
		public static int noiseTex = Shader.PropertyToID("_NoiseTex");

		// Token: 0x0400DCA5 RID: 56485
		public static int rt0Tex = Shader.PropertyToID("_rt0Tex");

		// Token: 0x0400DCA6 RID: 56486
		public static int rt3Tex = Shader.PropertyToID("_rt3Tex");

		// Token: 0x0400DCA7 RID: 56487
		public static int depthTex = Shader.PropertyToID("_DepthTex");

		// Token: 0x0400DCA8 RID: 56488
		public static int normalsTex = Shader.PropertyToID("_NormalsTex");

		// Token: 0x0400DCA9 RID: 56489
		public static int[] mrtDepthTex = new int[16];

		// Token: 0x0400DCAA RID: 56490
		public static int[] mrtNrmTex = new int[16];

		// Token: 0x0400DCAB RID: 56491
		public static int[] mrtHBAOTex = new int[16];

		// Token: 0x0400DCAC RID: 56492
		public static int[] deinterleavingOffset;

		// Token: 0x0400DCAD RID: 56493
		public static int layerOffset;

		// Token: 0x0400DCAE RID: 56494
		public static int jitter;

		// Token: 0x0400DCAF RID: 56495
		public static int uvToView;

		// Token: 0x0400DCB0 RID: 56496
		public static int worldToCameraMatrix;

		// Token: 0x0400DCB1 RID: 56497
		public static int fullResTexelSize;

		// Token: 0x0400DCB2 RID: 56498
		public static int layerResTexelSize;

		// Token: 0x0400DCB3 RID: 56499
		public static int targetScale;

		// Token: 0x0400DCB4 RID: 56500
		public static int noiseTexSize;

		// Token: 0x0400DCB5 RID: 56501
		public static int radius;

		// Token: 0x0400DCB6 RID: 56502
		public static int maxRadiusPixels;

		// Token: 0x0400DCB7 RID: 56503
		public static int negInvRadius2;

		// Token: 0x0400DCB8 RID: 56504
		public static int angleBias;

		// Token: 0x0400DCB9 RID: 56505
		public static int aoMultiplier;

		// Token: 0x0400DCBA RID: 56506
		public static int intensity;

		// Token: 0x0400DCBB RID: 56507
		public static int multiBounceInfluence;

		// Token: 0x0400DCBC RID: 56508
		public static int offscreenSamplesContrib;

		// Token: 0x0400DCBD RID: 56509
		public static int maxDistance;

		// Token: 0x0400DCBE RID: 56510
		public static int distanceFalloff;

		// Token: 0x0400DCBF RID: 56511
		public static int baseColor;

		// Token: 0x0400DCC0 RID: 56512
		public static int colorBleedSaturation;

		// Token: 0x0400DCC1 RID: 56513
		public static int albedoMultiplier;

		// Token: 0x0400DCC2 RID: 56514
		public static int colorBleedBrightnessMask;

		// Token: 0x0400DCC3 RID: 56515
		public static int colorBleedBrightnessMaskRange;

		// Token: 0x0400DCC4 RID: 56516
		public static int blurSharpness;
	}
}
