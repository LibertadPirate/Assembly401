using System;
using System.Collections.Generic;
using BSG.CameraEffects;
using EFT.BlitDebug;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x020006FA RID: 1786
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class UltimateBloom : MonoBehaviour
{
	// Token: 0x06003AC1 RID: 15041 RVA: 0x00354A34 File Offset: 0x00352C34
	public MaterialPropertyBlock method_0()
	{
		if (this.int_1 >= this.list_1.Count)
		{
			this.list_1.Add(new MaterialPropertyBlock());
		}
		MaterialPropertyBlock materialPropertyBlock = this.list_1[this.int_1];
		this.int_1++;
		materialPropertyBlock.Clear();
		return materialPropertyBlock;
	}

	// Token: 0x06003AC2 RID: 15042 RVA: 0x0019E7A3 File Offset: 0x0019C9A3
	public void method_1()
	{
		this.int_1 = 0;
	}

	// Token: 0x17000959 RID: 2393
	// (get) Token: 0x06003AC3 RID: 15043 RVA: 0x0019E7AC File Offset: 0x0019C9AC
	public bool Boolean_0
	{
		get
		{
			return this.nightVision_0 != null && this.nightVision_0.On;
		}
	}

	// Token: 0x06003AC4 RID: 15044 RVA: 0x0019E7C9 File Offset: 0x0019C9C9
	public void Start()
	{
		this.nightVision_0 = base.gameObject.GetComponent<NightVision>();
	}

	// Token: 0x06003AC5 RID: 15045 RVA: 0x0019E7DC File Offset: 0x0019C9DC
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x06003AC6 RID: 15046 RVA: 0x0019E7EA File Offset: 0x0019C9EA
	public void method_2(Material mat)
	{
		if (mat)
		{
			UnityEngine.Object.DestroyImmediate(mat);
			mat = null;
		}
	}

	// Token: 0x06003AC7 RID: 15047 RVA: 0x00354A8C File Offset: 0x00352C8C
	public void method_3(ref Material material, ref Shader shader, string shaderPath)
	{
		if (shader != null)
		{
			return;
		}
		shader = GClass872.Find(shaderPath);
		if (shader == null)
		{
			Debug.LogError("Shader not found: " + shaderPath);
			return;
		}
		if (!shader.isSupported)
		{
			Debug.LogError("Shader contains error: " + shaderPath + "\n Maybe include path? Try rebuilding the shader.");
			return;
		}
		material = this.method_4(shader);
	}

	// Token: 0x06003AC8 RID: 15048 RVA: 0x00354AF0 File Offset: 0x00352CF0
	public void CreateMaterials()
	{
		int num = 8;
		if (this.m_BloomIntensities == null || this.m_BloomIntensities.Length < num)
		{
			this.m_BloomIntensities = new float[num];
			for (int i = 0; i < 8; i++)
			{
				this.m_BloomIntensities[i] = 1f;
			}
		}
		if (this.m_BloomColors == null || this.m_BloomColors.Length < num)
		{
			this.m_BloomColors = new Color[num];
			for (int j = 0; j < 8; j++)
			{
				this.m_BloomColors[j] = Color.white;
			}
		}
		if (this.m_BloomUsages == null || this.m_BloomUsages.Length < num)
		{
			this.m_BloomUsages = new bool[num];
			for (int k = 0; k < 8; k++)
			{
				this.m_BloomUsages[k] = true;
			}
		}
		if (this.m_AnamorphicBloomIntensities == null || this.m_AnamorphicBloomIntensities.Length < num)
		{
			this.m_AnamorphicBloomIntensities = new float[num];
			for (int l = 0; l < 8; l++)
			{
				this.m_AnamorphicBloomIntensities[l] = 1f;
			}
		}
		if (this.m_AnamorphicBloomColors == null || this.m_AnamorphicBloomColors.Length < num)
		{
			this.m_AnamorphicBloomColors = new Color[num];
			for (int m = 0; m < 8; m++)
			{
				this.m_AnamorphicBloomColors[m] = Color.white;
			}
		}
		if (this.m_AnamorphicBloomUsages == null || this.m_AnamorphicBloomUsages.Length < num)
		{
			this.m_AnamorphicBloomUsages = new bool[num];
			for (int n = 0; n < 8; n++)
			{
				this.m_AnamorphicBloomUsages[n] = true;
			}
		}
		if (this.m_StarBloomIntensities == null || this.m_StarBloomIntensities.Length < num)
		{
			this.m_StarBloomIntensities = new float[num];
			for (int num2 = 0; num2 < 8; num2++)
			{
				this.m_StarBloomIntensities[num2] = 1f;
			}
		}
		if (this.m_StarBloomColors == null || this.m_StarBloomColors.Length < num)
		{
			this.m_StarBloomColors = new Color[num];
			for (int num3 = 0; num3 < 8; num3++)
			{
				this.m_StarBloomColors[num3] = Color.white;
			}
		}
		if (this.m_StarBloomUsages == null || this.m_StarBloomUsages.Length < num)
		{
			this.m_StarBloomUsages = new bool[num];
			for (int num4 = 0; num4 < 8; num4++)
			{
				this.m_StarBloomUsages[num4] = true;
			}
		}
		if (this.class500_0 == null && this.m_FlareShape != null && this.m_UseBokehFlare)
		{
			if (this.class500_0 != null)
			{
				this.class500_0.Clear(ref this.mesh_0);
			}
			this.class500_0 = new Class500();
		}
		if (this.material_1 == null)
		{
			this.renderTexture_2 = new RenderTexture[this.method_5()];
			this.renderTexture_3 = new RenderTexture[this.m_DownscaleCount];
			this.renderTexture_0 = new RenderTexture[this.m_AnamorphicDownscaleCount];
			this.renderTexture_1 = new RenderTexture[this.m_StarDownscaleCount];
		}
		string shaderPath = (this.m_FlareType == UltimateBloom.FlareType.Single) ? "Hidden/Ultimate/FlareSingle" : "Hidden/Ultimate/FlareDouble";
		this.method_3(ref this.material_0, ref this.shader_0, shaderPath);
		this.method_3(ref this.material_1, ref this.shader_1, "Hidden/Ultimate/Sampling");
		this.method_3(ref this.material_3, ref this.shader_3, "Hidden/Ultimate/BrightpassMask");
		this.method_3(ref this.material_4, ref this.shader_4, "Hidden/Ultimate/BrightpassMask");
		this.method_3(ref this.material_5, ref this.shader_5, "Hidden/Ultimate/FlareMask");
		this.method_3(ref this.material_6, ref this.shader_6, "Hidden/Ultimate/BloomMixer");
		this.method_3(ref this.material_7, ref this.shader_7, "Hidden/Ultimate/FlareMesh");
		bool flag = this.m_UseLensDust || this.m_UseLensFlare || this.m_UseAnamorphicFlare || this.m_UseStarFlare;
		string shaderPath2 = "Hidden/Ultimate/BloomCombine";
		if (flag)
		{
			shaderPath2 = "Hidden/Ultimate/BloomCombineFlareDirt";
		}
		this.method_3(ref this.material_2, ref this.shader_2, shaderPath2);
	}

	// Token: 0x06003AC9 RID: 15049 RVA: 0x0019E7FF File Offset: 0x0019C9FF
	public Material method_4(Shader shader)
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

	// Token: 0x06003ACA RID: 15050 RVA: 0x0019E819 File Offset: 0x0019CA19
	public void OnDisable()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		this.ForceShadersReload();
		if (this.class500_0 != null)
		{
			this.class500_0.Clear(ref this.mesh_0);
			this.class500_0 = null;
		}
	}

	// Token: 0x06003ACB RID: 15051 RVA: 0x00354EA8 File Offset: 0x003530A8
	public void ForceShadersReload()
	{
		this.method_2(this.material_0);
		this.material_0 = null;
		this.shader_0 = null;
		this.method_2(this.material_1);
		this.material_1 = null;
		this.shader_1 = null;
		this.method_2(this.material_2);
		this.material_2 = null;
		this.shader_2 = null;
		this.method_2(this.material_3);
		this.material_3 = null;
		this.shader_3 = null;
		this.method_2(this.material_4);
		this.material_4 = null;
		this.shader_4 = null;
		this.method_2(this.material_7);
		this.material_7 = null;
		this.shader_7 = null;
		this.method_2(this.material_5);
		this.material_5 = null;
		this.shader_5 = null;
		this.method_2(this.material_6);
		this.material_6 = null;
		this.shader_6 = null;
	}

	// Token: 0x06003ACC RID: 15052 RVA: 0x00354F88 File Offset: 0x00353188
	public int method_5()
	{
		return Mathf.Max(Mathf.Max(Mathf.Max(this.m_DownscaleCount, this.m_UseAnamorphicFlare ? this.m_AnamorphicDownscaleCount : 0), this.m_UseLensFlare ? (this.method_7() + 1) : 0), this.m_UseStarFlare ? this.m_StarDownscaleCount : 0);
	}

	// Token: 0x06003ACD RID: 15053 RVA: 0x00354FE0 File Offset: 0x003531E0
	public void method_6()
	{
		if (this.bool_0 == null)
		{
			this.bool_0 = new bool[this.renderTexture_2.Length];
		}
		if (this.bool_0.Length != this.renderTexture_2.Length)
		{
			this.bool_0 = new bool[this.renderTexture_2.Length];
		}
		for (int i = 0; i < this.bool_0.Length; i++)
		{
			this.bool_0[i] = false;
		}
		for (int j = 0; j < this.bool_0.Length; j++)
		{
			this.bool_0[j] = (this.m_BloomUsages[j] || this.bool_0[j]);
		}
		if (this.m_UseAnamorphicFlare)
		{
			for (int k = 0; k < this.bool_0.Length; k++)
			{
				this.bool_0[k] = (this.m_AnamorphicBloomUsages[k] || this.bool_0[k]);
			}
		}
		if (this.m_UseStarFlare)
		{
			for (int l = 0; l < this.bool_0.Length; l++)
			{
				this.bool_0[l] = (this.m_StarBloomUsages[l] || this.bool_0[l]);
			}
		}
	}

	// Token: 0x06003ACE RID: 15054 RVA: 0x003550EC File Offset: 0x003532EC
	public int method_7()
	{
		if (this.m_UseBokehFlare && this.m_FlareShape != null)
		{
			if (this.m_BokehFlareQuality == UltimateBloom.BokehFlareQuality.VeryHigh)
			{
				return 1;
			}
			if (this.m_BokehFlareQuality == UltimateBloom.BokehFlareQuality.High)
			{
				return 2;
			}
			if (this.m_BokehFlareQuality == UltimateBloom.BokehFlareQuality.Medium)
			{
				return 3;
			}
			if (this.m_BokehFlareQuality == UltimateBloom.BokehFlareQuality.Low)
			{
				return 4;
			}
		}
		return 0;
	}

	// Token: 0x06003ACF RID: 15055 RVA: 0x0035513C File Offset: 0x0035333C
	public UltimateBloom.BlurSampleCount method_8()
	{
		if (this.m_SamplingMode == UltimateBloom.SamplingMode.Fixed)
		{
			UltimateBloom.BlurSampleCount result = UltimateBloom.BlurSampleCount.ThrirtyOne;
			if (this.m_UpsamplingQuality == UltimateBloom.BloomSamplingQuality.VerySmallKernel)
			{
				result = UltimateBloom.BlurSampleCount.Nine;
			}
			else if (this.m_UpsamplingQuality == UltimateBloom.BloomSamplingQuality.SmallKernel)
			{
				result = UltimateBloom.BlurSampleCount.Thirteen;
			}
			else if (this.m_UpsamplingQuality == UltimateBloom.BloomSamplingQuality.MediumKernel)
			{
				result = UltimateBloom.BlurSampleCount.Seventeen;
			}
			else if (this.m_UpsamplingQuality == UltimateBloom.BloomSamplingQuality.LargeKernel)
			{
				result = UltimateBloom.BlurSampleCount.TwentyThree;
			}
			else if (this.m_UpsamplingQuality == UltimateBloom.BloomSamplingQuality.LargerKernel)
			{
				result = UltimateBloom.BlurSampleCount.TwentySeven;
			}
			return result;
		}
		float num = (float)Screen.height;
		int num2 = 0;
		float num3 = float.MaxValue;
		for (int i = 0; i < this.m_ResSamplingPixelCount.Length; i++)
		{
			float num4 = Math.Abs(num - this.m_ResSamplingPixelCount[i]);
			if (num4 < num3)
			{
				num3 = num4;
				num2 = i;
			}
		}
		if (num2 == 0)
		{
			return UltimateBloom.BlurSampleCount.Nine;
		}
		if (num2 == 1)
		{
			return UltimateBloom.BlurSampleCount.Thirteen;
		}
		if (num2 == 2)
		{
			return UltimateBloom.BlurSampleCount.Seventeen;
		}
		if (num2 == 3)
		{
			return UltimateBloom.BlurSampleCount.TwentyThree;
		}
		if (num2 == 4)
		{
			return UltimateBloom.BlurSampleCount.TwentySeven;
		}
		return UltimateBloom.BlurSampleCount.ThrirtyOne;
	}

	// Token: 0x06003AD0 RID: 15056 RVA: 0x003551F4 File Offset: 0x003533F4
	public void ComputeResolutionRelativeData()
	{
		float num = this.m_SamplingMinHeight;
		float num2 = 9f;
		for (int i = 0; i < this.m_ResSamplingPixelCount.Length; i++)
		{
			this.m_ResSamplingPixelCount[i] = num;
			float num3 = num2 + 4f;
			float num4 = num3 / num2;
			num *= num4;
			num2 = num3;
		}
	}

	// Token: 0x06003AD1 RID: 15057 RVA: 0x0035523C File Offset: 0x0035343C
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		this.method_9(source, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x06003AD2 RID: 15058 RVA: 0x00355294 File Offset: 0x00353494
	public void method_9(RenderTexture source, RenderTexture destination)
	{
		if (this.commandBuffer_0 == null)
		{
			this.commandBuffer_0 = new CommandBuffer();
			this.commandBuffer_0.name = "UltimateBloomCB";
		}
		this.commandBuffer_0.Clear();
		bool flag;
		if (this.m_HDR == UltimateBloom.HDRBloomMode.Auto)
		{
			flag = (source.format == RuntimeUtilities.defaultHDRRenderTextureFormat && base.GetComponent<Camera>().allowHDR);
		}
		else
		{
			flag = (this.m_HDR == UltimateBloom.HDRBloomMode.On);
		}
		this.renderTextureFormat_0 = (flag ? RuntimeUtilities.defaultHDRRenderTextureFormat : RenderTextureFormat.ARGB32);
		if (this.renderTexture_2 != null && this.renderTexture_2.Length != this.method_5())
		{
			this.OnDisable();
		}
		if (this.int_0 != this.m_DownscaleCount || this.int_2 != this.m_AnamorphicDownscaleCount || this.int_3 != this.m_StarDownscaleCount)
		{
			this.OnDisable();
		}
		this.int_0 = this.m_DownscaleCount;
		this.int_2 = this.m_AnamorphicDownscaleCount;
		this.int_3 = this.m_StarDownscaleCount;
		this.CreateMaterials();
		if (this.m_DirectDownSample || this.m_DirectUpsample)
		{
			this.method_6();
		}
		bool flag2 = false;
		if (this.m_SamplingMode == UltimateBloom.SamplingMode.HeightRelative)
		{
			this.ComputeResolutionRelativeData();
		}
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, this.renderTextureFormat_0);
		temporary.filterMode = FilterMode.Bilinear;
		if (this.m_IntensityManagement == UltimateBloom.BloomIntensityManagement.Threshold)
		{
			float b = this.Boolean_0 ? 0.5f : 1f;
			this.method_16(source, temporary, this.m_BloomThreshhold * this.m_BloomThreshholdColor * b, this.useTriangleBlit ? this.method_0() : null);
		}
		else
		{
			this.m_BloomCurve.UpdateCoefficients();
			if (this.useTriangleBlit)
			{
				GClass860.BlitOrCopy(this.commandBuffer_0, source, temporary);
			}
			else
			{
				GClass860.BlitOrCopy(source, temporary);
			}
		}
		if (this.m_IntensityManagement == UltimateBloom.BloomIntensityManagement.Threshold)
		{
			this.method_15(temporary, this.renderTexture_2, null, flag);
		}
		else
		{
			this.method_15(temporary, this.renderTexture_2, this.m_BloomCurve, flag);
		}
		UltimateBloom.BlurSampleCount upsamplingCount = this.method_8();
		this.method_14(this.renderTexture_2, this.renderTexture_3, source.width, source.height, upsamplingCount);
		Texture texture = Texture2D.blackTexture;
		RenderTexture renderTexture = null;
		if (this.m_UseLensFlare)
		{
			int num = this.method_7();
			int num2 = source.width / (int)Mathf.Pow(2f, (float)num);
			int num3 = source.height / (int)Mathf.Pow(2f, (float)num);
			if (this.m_FlareShape != null && this.m_UseBokehFlare)
			{
				float num4 = 15f;
				if (this.m_BokehFlareQuality == UltimateBloom.BokehFlareQuality.Medium)
				{
					num4 *= 2f;
				}
				if (this.m_BokehFlareQuality == UltimateBloom.BokehFlareQuality.High)
				{
					num4 *= 4f;
				}
				if (this.m_BokehFlareQuality == UltimateBloom.BokehFlareQuality.VeryHigh)
				{
					num4 *= 8f;
				}
				num4 *= this.m_BokehScale;
				this.class500_0.SetMaterial(this.material_7);
				this.class500_0.RebuildMeshIfNeeded(num2, num3, 1f / (float)num2 * num4, 1f / (float)num3 * num4, ref this.mesh_0);
				this.class500_0.SetTexture(this.m_FlareShape);
				renderTexture = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0, this.renderTextureFormat_0);
				int num5 = num;
				RenderTexture temporary2 = RenderTexture.GetTemporary(source.width / (int)Mathf.Pow(2f, (float)(num5 + 1)), source.height / (int)Mathf.Pow(2f, (float)(num5 + 1)), 0, this.renderTextureFormat_0);
				this.method_16(this.renderTexture_2[num], temporary2, this.m_FlareTreshold * Vector4.one, this.useTriangleBlit ? this.method_0() : null);
				this.class500_0.RenderFlare(this.useTriangleBlit ? this.commandBuffer_0 : null, temporary2, renderTexture, this.m_UseBokehFlare ? 1f : this.m_FlareIntensity, ref this.mesh_0);
				this.list_0.Add(temporary2);
				RenderTexture temporary3 = RenderTexture.GetTemporary(renderTexture.width, renderTexture.height, 0, this.renderTextureFormat_0);
				this.material_5.SetTexture(UltimateBloom.int_4, this.m_FlareMask);
				if (this.useTriangleBlit)
				{
					this.commandBuffer_0.BlitFullscreenTriangle(renderTexture, temporary3, this.material_5, 0, null, false, null);
				}
				else
				{
					DebugGraphics.Blit(renderTexture, temporary3, this.material_5, 0);
				}
				this.list_0.Add(renderTexture);
				renderTexture = null;
				this.method_13(temporary3, source, ref texture);
				this.list_0.Add(temporary3);
			}
			else
			{
				int num6 = this.method_7();
				RenderTexture renderTexture2 = this.renderTexture_2[num6];
				RenderTexture temporary4 = RenderTexture.GetTemporary(renderTexture2.width, renderTexture2.height, 0, this.renderTextureFormat_0);
				this.method_17(this.renderTexture_2[num6], temporary4, this.m_FlareTreshold * Vector4.one, this.m_FlareMask, this.useTriangleBlit ? this.method_0() : null);
				this.method_13(temporary4, source, ref texture);
				this.list_0.Add(temporary4);
			}
		}
		if (this.m_UseAnamorphicFlare)
		{
			RenderTexture renderTexture3 = this.method_12(this.renderTexture_2, upsamplingCount, source.width, source.height, UltimateBloom.FlareStripeType.Anamorphic);
			if (renderTexture3 != null)
			{
				if (this.m_UseLensFlare)
				{
					this.method_22(renderTexture3, (RenderTexture)texture, 1f, this.useTriangleBlit ? this.method_0() : null);
					this.list_0.Add(renderTexture3);
				}
				else
				{
					texture = renderTexture3;
				}
			}
		}
		if (this.m_UseStarFlare)
		{
			if (this.m_StarBlurPass == 1)
			{
				RenderTexture renderTexture4 = this.method_12(this.renderTexture_2, upsamplingCount, source.width, source.height, UltimateBloom.FlareStripeType.Star);
				if (renderTexture4 != null)
				{
					if (!this.m_UseLensFlare && !this.m_UseAnamorphicFlare)
					{
						texture = RenderTexture.GetTemporary(source.width, source.height, 0, this.renderTextureFormat_0);
						this.method_23(renderTexture4, (RenderTexture)texture, this.m_StarFlareIntensity);
					}
					else
					{
						this.method_22(renderTexture4, (RenderTexture)texture, this.m_StarFlareIntensity, this.useTriangleBlit ? this.method_0() : null);
					}
					this.list_0.Add(renderTexture4);
				}
			}
			else if (!this.m_UseLensFlare && !this.m_UseAnamorphicFlare)
			{
				RenderTexture renderTexture4 = this.method_12(this.renderTexture_2, upsamplingCount, source.width, source.height, UltimateBloom.FlareStripeType.DiagonalUpleft);
				if (renderTexture4 != null)
				{
					RenderTexture renderTexture5 = this.method_12(this.renderTexture_2, upsamplingCount, source.width, source.height, UltimateBloom.FlareStripeType.DiagonalUpright);
					this.method_24(renderTexture5, renderTexture4, this.m_StarFlareIntensity, this.m_StarFlareIntensity);
					this.list_0.Add(renderTexture5);
					texture = renderTexture4;
				}
			}
			else
			{
				RenderTexture renderTexture4 = this.method_12(this.renderTexture_2, upsamplingCount, source.width, source.height, UltimateBloom.FlareStripeType.DiagonalUpright);
				if (renderTexture4 != null)
				{
					this.method_22(renderTexture4, (RenderTexture)texture, this.m_StarFlareIntensity, this.useTriangleBlit ? this.method_0() : null);
					this.list_0.Add(renderTexture4);
					renderTexture4 = this.method_12(this.renderTexture_2, upsamplingCount, source.width, source.height, UltimateBloom.FlareStripeType.DiagonalUpleft);
					this.method_22(renderTexture4, (RenderTexture)texture, this.m_StarFlareIntensity, this.useTriangleBlit ? this.method_0() : null);
					this.list_0.Add(renderTexture4);
				}
			}
		}
		if (this.m_DirectDownSample)
		{
			for (int i = 0; i < this.renderTexture_2.Length; i++)
			{
				if (this.bool_0[i])
				{
					this.list_0.Add(this.renderTexture_2[i]);
				}
			}
		}
		else
		{
			for (int j = 0; j < this.renderTexture_2.Length; j++)
			{
				this.list_0.Add(this.renderTexture_2[j]);
			}
		}
		MaterialPropertyBlock materialPropertyBlock = null;
		if (this.useTriangleBlit)
		{
			materialPropertyBlock = this.method_0();
			materialPropertyBlock.SetFloat(UltimateBloom.int_5, this.m_BloomIntensity);
			materialPropertyBlock.SetFloat(UltimateBloom.int_6, this.m_FlareIntensity);
			materialPropertyBlock.SetTexture(UltimateBloom.int_7, source);
			materialPropertyBlock.SetTexture(UltimateBloom.int_8, texture);
			materialPropertyBlock.SetTexture(UltimateBloom.int_9, this.m_UseLensDust ? this.m_DustTexture : Texture2D.whiteTexture);
			materialPropertyBlock.SetTexture(UltimateBloom.int_10, temporary);
			if (this.m_UseLensDust)
			{
				materialPropertyBlock.SetFloat(UltimateBloom.int_11, this.m_DustIntensity);
				materialPropertyBlock.SetFloat(UltimateBloom.int_12, this.m_DirtLightIntensity);
			}
			else
			{
				materialPropertyBlock.SetFloat(UltimateBloom.int_11, 1f);
				materialPropertyBlock.SetFloat(UltimateBloom.int_12, 0f);
			}
			if (this.m_BlendMode == UltimateBloom.BlendMode.SCREEN)
			{
				materialPropertyBlock.SetFloat(UltimateBloom.int_13, this.m_ScreenMaxIntensity);
			}
		}
		else
		{
			this.material_2.SetFloat(UltimateBloom.int_5, this.m_BloomIntensity);
			this.material_2.SetFloat(UltimateBloom.int_6, this.m_FlareIntensity);
			this.material_2.SetTexture(UltimateBloom.int_7, source);
			this.material_2.SetTexture(UltimateBloom.int_8, texture);
			this.material_2.SetTexture(UltimateBloom.int_9, this.m_UseLensDust ? this.m_DustTexture : Texture2D.whiteTexture);
			this.material_2.SetTexture(UltimateBloom.int_10, temporary);
			if (this.m_UseLensDust)
			{
				this.material_2.SetFloat(UltimateBloom.int_11, this.m_DustIntensity);
				this.material_2.SetFloat(UltimateBloom.int_12, this.m_DirtLightIntensity);
			}
			else
			{
				this.material_2.SetFloat(UltimateBloom.int_11, 1f);
				this.material_2.SetFloat(UltimateBloom.int_12, 0f);
			}
			if (this.m_BlendMode == UltimateBloom.BlendMode.SCREEN)
			{
				this.material_2.SetFloat(UltimateBloom.int_13, this.m_ScreenMaxIntensity);
			}
		}
		if (this.useTriangleBlit)
		{
			if (this.m_InvertImage)
			{
				this.commandBuffer_0.BlitFullscreenTriangle(this.renderTexture_4, destination, this.material_2, 1, materialPropertyBlock, false, null);
			}
			else
			{
				this.commandBuffer_0.BlitFullscreenTriangle(this.renderTexture_4, destination, this.material_2, 0, materialPropertyBlock, false, null);
			}
		}
		else if (this.m_InvertImage)
		{
			DebugGraphics.Blit(this.renderTexture_4, destination, this.material_2, 1);
		}
		else
		{
			DebugGraphics.Blit(this.renderTexture_4, destination, this.material_2, 0);
		}
		for (int k = 0; k < this.renderTexture_3.Length; k++)
		{
			if (this.renderTexture_3[k] != null)
			{
				this.list_0.Add(this.renderTexture_3[k]);
			}
		}
		if (this.useTriangleBlit)
		{
			Graphics.ExecuteCommandBuffer(this.commandBuffer_0);
		}
		if (flag2)
		{
			Graphics.Blit(renderTexture, destination);
		}
		if ((this.m_UseLensFlare || this.m_UseAnamorphicFlare || this.m_UseStarFlare) && texture != null && texture is RenderTexture)
		{
			this.list_0.Add((RenderTexture)texture);
		}
		this.list_0.Add(temporary);
		if (this.m_FlareShape != null && this.m_UseBokehFlare && renderTexture != null)
		{
			this.list_0.Add(renderTexture);
		}
		if (!this.m_UseLensFlare && this.class500_0 != null)
		{
			this.class500_0.Clear(ref this.mesh_0);
		}
		foreach (RenderTexture temp in this.list_0)
		{
			RenderTexture.ReleaseTemporary(temp);
		}
		this.list_0.Clear();
		this.method_1();
	}

	// Token: 0x06003AD3 RID: 15059 RVA: 0x00355E38 File Offset: 0x00354038
	public RenderTexture method_10(RenderTexture[] sources, UltimateBloom.BlurSampleCount upsamplingCount, int sourceWidth, int sourceHeight)
	{
		for (int i = this.renderTexture_1.Length - 1; i >= 0; i--)
		{
			this.renderTexture_1[i] = RenderTexture.GetTemporary(sourceWidth / (int)Mathf.Pow(2f, (float)i), sourceHeight / (int)Mathf.Pow(2f, (float)i), 0, this.renderTextureFormat_0);
			this.renderTexture_1[i].filterMode = FilterMode.Bilinear;
			float num = 1f / (float)sources[i].width;
			float num2 = 1f / (float)sources[i].height;
			if (i < this.m_StarDownscaleCount - 1)
			{
				this.method_20(sources[i], this.renderTexture_1[i], num * this.m_StarScale, num2 * this.m_StarScale, this.renderTexture_1[i + 1], upsamplingCount, Color.white, 1f);
			}
			else
			{
				this.method_20(sources[i], this.renderTexture_1[i], num * this.m_StarScale, num2 * this.m_StarScale, null, upsamplingCount, Color.white, 1f);
			}
		}
		for (int j = 1; j < this.renderTexture_1.Length; j++)
		{
			if (this.renderTexture_1[j] != null)
			{
				this.list_0.Add(this.renderTexture_1[j]);
			}
		}
		return this.renderTexture_1[0];
	}

	// Token: 0x06003AD4 RID: 15060 RVA: 0x00355F70 File Offset: 0x00354170
	public void method_11(Texture source, RenderTexture destination)
	{
		if (this.useTriangleBlit)
		{
			this.commandBuffer_0.BlitFullscreenTriangle(source, destination, false, null);
			return;
		}
		Graphics.Blit(source, destination);
	}

	// Token: 0x06003AD5 RID: 15061 RVA: 0x00355FB0 File Offset: 0x003541B0
	public RenderTexture method_12(RenderTexture[] sources, UltimateBloom.BlurSampleCount upsamplingCount, int sourceWidth, int sourceHeight, UltimateBloom.FlareStripeType type)
	{
		RenderTexture[] array = this.renderTexture_0;
		bool[] array2 = this.m_AnamorphicBloomUsages;
		float[] array3 = this.m_AnamorphicBloomIntensities;
		Color[] array4 = this.m_AnamorphicBloomColors;
		bool flag = this.m_AnamorphicSmallVerticalBlur;
		float num = (float)this.m_AnamorphicBlurPass;
		float num2 = this.m_AnamorphicScale;
		float num3 = this.m_AnamorphicFlareIntensity;
		float num4 = 1f;
		float num5 = 0f;
		if (this.m_AnamorphicDirection == UltimateBloom.AnamorphicDirection.Vertical)
		{
			num4 = 0f;
			num5 = 1f;
		}
		if (type != UltimateBloom.FlareStripeType.Anamorphic)
		{
			array = this.renderTexture_1;
			array2 = this.m_StarBloomUsages;
			array3 = this.m_StarBloomIntensities;
			array4 = this.m_StarBloomColors;
			flag = false;
			num = (float)this.m_StarBlurPass;
			num2 = this.m_StarScale;
			num3 = this.m_StarFlareIntensity;
			if (type == UltimateBloom.FlareStripeType.DiagonalUpleft)
			{
				num5 = -1f;
			}
			else
			{
				num5 = 1f;
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = null;
		}
		RenderTexture renderTexture = null;
		for (int j = array.Length - 1; j >= 0; j--)
		{
			if ((!(sources[j] == null) || !this.m_DirectUpsample) && (array2[j] || !this.m_DirectUpsample))
			{
				array[j] = RenderTexture.GetTemporary(sourceWidth / (int)Mathf.Pow(2f, (float)j), sourceHeight / (int)Mathf.Pow(2f, (float)j), 0, this.renderTextureFormat_0);
				array[j].filterMode = FilterMode.Bilinear;
				float num6 = 1f / (float)array[j].width;
				float num7 = 1f / (float)array[j].height;
				RenderTexture source = sources[j];
				RenderTexture renderTexture2 = array[j];
				if (!array2[j])
				{
					if (renderTexture != null)
					{
						if (flag)
						{
							this.method_19(renderTexture, renderTexture2, (this.m_AnamorphicDirection == UltimateBloom.AnamorphicDirection.Vertical) ? num6 : 0f, (this.m_AnamorphicDirection == UltimateBloom.AnamorphicDirection.Horizontal) ? num7 : 0f, null, UltimateBloom.BlurSampleCount.FourSimple, Color.white, 1f);
						}
						else
						{
							this.method_11(renderTexture, renderTexture2);
						}
					}
					else
					{
						this.method_11(Texture2D.blackTexture, renderTexture2);
					}
					renderTexture = array[j];
				}
				else
				{
					RenderTexture renderTexture3 = null;
					if (flag && renderTexture != null)
					{
						renderTexture3 = RenderTexture.GetTemporary(renderTexture2.width, renderTexture2.height, 0, this.renderTextureFormat_0);
						this.method_19(renderTexture, renderTexture3, (this.m_AnamorphicDirection == UltimateBloom.AnamorphicDirection.Vertical) ? num6 : 0f, (this.m_AnamorphicDirection == UltimateBloom.AnamorphicDirection.Horizontal) ? num7 : 0f, null, UltimateBloom.BlurSampleCount.FourSimple, Color.white, 1f);
						renderTexture = renderTexture3;
					}
					if (num == 1f)
					{
						if (type != UltimateBloom.FlareStripeType.Anamorphic)
						{
							this.method_20(source, renderTexture2, num6 * num2 * num4, num7 * num2 * num5, renderTexture, upsamplingCount, array4[j], array3[j] * num3);
						}
						else
						{
							this.method_19(source, renderTexture2, num6 * num2 * num4, num7 * num2 * num5, renderTexture, upsamplingCount, array4[j], array3[j] * num3);
						}
					}
					else
					{
						RenderTexture temporary = RenderTexture.GetTemporary(renderTexture2.width, renderTexture2.height, 0, this.renderTextureFormat_0);
						bool flag2 = false;
						int num8 = 0;
						while ((float)num8 < num)
						{
							RenderTexture additiveTexture = ((float)num8 == num - 1f) ? renderTexture : null;
							if (num8 == 0)
							{
								if (type != UltimateBloom.FlareStripeType.Anamorphic)
								{
									this.method_20(source, temporary, num6 * num2 * num4, num7 * num2 * num5, additiveTexture, upsamplingCount, array4[j], array3[j] * num3);
								}
								else
								{
									this.method_19(source, temporary, num6 * num2 * num4, num7 * num2 * num5, additiveTexture, upsamplingCount, array4[j], array3[j] * num3);
								}
							}
							else
							{
								num6 = 1f / (float)renderTexture2.width;
								num7 = 1f / (float)renderTexture2.height;
								if (num8 % 2 == 1)
								{
									if (type != UltimateBloom.FlareStripeType.Anamorphic)
									{
										this.method_20(temporary, renderTexture2, num6 * num2 * num4 * 1.5f, num7 * num2 * num5 * 1.5f, additiveTexture, upsamplingCount, array4[j], array3[j] * num3);
									}
									else
									{
										this.method_19(temporary, renderTexture2, num6 * num2 * num4 * 1.5f, num7 * num2 * num5 * 1.5f, additiveTexture, upsamplingCount, array4[j], array3[j] * num3);
									}
									flag2 = false;
								}
								else
								{
									if (type != UltimateBloom.FlareStripeType.Anamorphic)
									{
										this.method_20(renderTexture2, temporary, num6 * num2 * num4 * 1.5f, num7 * num2 * num5 * 1.5f, additiveTexture, upsamplingCount, array4[j], array3[j] * num3);
									}
									else
									{
										this.method_19(renderTexture2, temporary, num6 * num2 * num4 * 1.5f, num7 * num2 * num5 * 1.5f, additiveTexture, upsamplingCount, array4[j], array3[j] * num3);
									}
									flag2 = true;
								}
							}
							num8++;
						}
						if (flag2)
						{
							this.method_11(temporary, renderTexture2);
						}
						if (renderTexture3 != null)
						{
							this.list_0.Add(renderTexture3);
						}
						this.list_0.Add(temporary);
					}
					renderTexture = array[j];
				}
			}
		}
		RenderTexture renderTexture4 = null;
		for (int k = 0; k < array.Length; k++)
		{
			if (array[k] != null)
			{
				if (renderTexture4 == null)
				{
					renderTexture4 = array[k];
				}
				else
				{
					this.list_0.Add(array[k]);
				}
			}
		}
		return renderTexture4;
	}

	// Token: 0x06003AD6 RID: 15062 RVA: 0x003564D0 File Offset: 0x003546D0
	public void method_13(RenderTexture brightTexture, RenderTexture source, ref Texture flareRT)
	{
		flareRT = RenderTexture.GetTemporary(source.width, source.height, 0, this.renderTextureFormat_0);
		flareRT.filterMode = FilterMode.Bilinear;
		MaterialPropertyBlock materialPropertyBlock = null;
		if (this.useTriangleBlit)
		{
			materialPropertyBlock = this.method_0();
			materialPropertyBlock.Clear();
			materialPropertyBlock.SetVector(UltimateBloom.int_14, this.m_FlareScales * this.m_FlareGlobalScale);
			materialPropertyBlock.SetVector(UltimateBloom.int_15, this.m_FlareScalesNear * this.m_FlareGlobalScale);
			materialPropertyBlock.SetVector(UltimateBloom.int_16, this.m_FlareTint0);
			materialPropertyBlock.SetVector(UltimateBloom.int_17, this.m_FlareTint1);
			materialPropertyBlock.SetVector(UltimateBloom.int_18, this.m_FlareTint2);
			materialPropertyBlock.SetVector(UltimateBloom.int_19, this.m_FlareTint3);
			materialPropertyBlock.SetVector(UltimateBloom.int_20, this.m_FlareTint4);
			materialPropertyBlock.SetVector(UltimateBloom.int_21, this.m_FlareTint5);
			materialPropertyBlock.SetVector(UltimateBloom.int_22, this.m_FlareTint6);
			materialPropertyBlock.SetVector(UltimateBloom.int_23, this.m_FlareTint7);
			materialPropertyBlock.SetFloat(UltimateBloom.int_5, this.m_FlareIntensity);
		}
		else
		{
			this.material_0.SetVector(UltimateBloom.int_14, this.m_FlareScales * this.m_FlareGlobalScale);
			this.material_0.SetVector(UltimateBloom.int_15, this.m_FlareScalesNear * this.m_FlareGlobalScale);
			this.material_0.SetVector(UltimateBloom.int_16, this.m_FlareTint0);
			this.material_0.SetVector(UltimateBloom.int_17, this.m_FlareTint1);
			this.material_0.SetVector(UltimateBloom.int_18, this.m_FlareTint2);
			this.material_0.SetVector(UltimateBloom.int_19, this.m_FlareTint3);
			this.material_0.SetVector(UltimateBloom.int_20, this.m_FlareTint4);
			this.material_0.SetVector(UltimateBloom.int_21, this.m_FlareTint5);
			this.material_0.SetVector(UltimateBloom.int_22, this.m_FlareTint6);
			this.material_0.SetVector(UltimateBloom.int_23, this.m_FlareTint7);
			this.material_0.SetFloat(UltimateBloom.int_5, this.m_FlareIntensity);
		}
		if (this.m_FlareRendering == UltimateBloom.FlareRendering.Sharp)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(source.width / 2, source.height / 2, 0, this.renderTextureFormat_0);
			temporary.filterMode = FilterMode.Bilinear;
			this.method_18(brightTexture, temporary, 1f / (float)brightTexture.width, 1f / (float)brightTexture.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? materialPropertyBlock : null);
			if (this.useTriangleBlit)
			{
				this.commandBuffer_0.BlitFullscreenTriangle(temporary, (RenderTexture)flareRT, this.material_5, 0, materialPropertyBlock, false, null);
			}
			else
			{
				DebugGraphics.Blit(temporary, (RenderTexture)flareRT, this.material_0, 0);
			}
			this.list_0.Add(temporary);
			return;
		}
		if (this.m_FlareBlurQuality == UltimateBloom.FlareBlurQuality.Fast)
		{
			RenderTexture temporary2 = RenderTexture.GetTemporary(brightTexture.width / 2, brightTexture.height / 2, 0, this.renderTextureFormat_0);
			temporary2.filterMode = FilterMode.Bilinear;
			RenderTexture temporary3 = RenderTexture.GetTemporary(brightTexture.width / 4, brightTexture.height / 4, 0, this.renderTextureFormat_0);
			temporary3.filterMode = FilterMode.Bilinear;
			DebugGraphics.Blit(brightTexture, temporary2, this.material_0, 0);
			if (this.m_FlareRendering == UltimateBloom.FlareRendering.Blurred)
			{
				this.method_21(temporary2, temporary3, 1f / (float)temporary2.width, 1f / (float)temporary2.height, null, UltimateBloom.BlurSampleCount.Thirteen, Color.white, 1f, this.useTriangleBlit ? this.method_0() : null);
				this.method_18(temporary3, (RenderTexture)flareRT, 1f / (float)temporary3.width, 1f / (float)temporary3.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			}
			else if (this.m_FlareRendering == UltimateBloom.FlareRendering.MoreBlurred)
			{
				this.method_21(temporary2, temporary3, 1f / (float)temporary2.width, 1f / (float)temporary2.height, null, UltimateBloom.BlurSampleCount.ThrirtyOne, Color.white, 1f, this.useTriangleBlit ? this.method_0() : null);
				this.method_18(temporary3, (RenderTexture)flareRT, 1f / (float)temporary3.width, 1f / (float)temporary3.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			}
			this.list_0.Add(temporary2);
			this.list_0.Add(temporary3);
			return;
		}
		if (this.m_FlareBlurQuality == UltimateBloom.FlareBlurQuality.Normal)
		{
			RenderTexture temporary4 = RenderTexture.GetTemporary(brightTexture.width / 2, brightTexture.height / 2, 0, this.renderTextureFormat_0);
			temporary4.filterMode = FilterMode.Bilinear;
			RenderTexture temporary5 = RenderTexture.GetTemporary(brightTexture.width / 4, brightTexture.height / 4, 0, this.renderTextureFormat_0);
			temporary5.filterMode = FilterMode.Bilinear;
			RenderTexture temporary6 = RenderTexture.GetTemporary(brightTexture.width / 4, brightTexture.height / 4, 0, this.renderTextureFormat_0);
			temporary6.filterMode = FilterMode.Bilinear;
			this.method_18(brightTexture, temporary4, 1f / (float)brightTexture.width, 1f / (float)brightTexture.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			this.method_18(temporary4, temporary5, 1f / (float)temporary4.width, 1f / (float)temporary4.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			DebugGraphics.Blit(temporary5, temporary6, this.material_0, 0);
			if (this.m_FlareRendering == UltimateBloom.FlareRendering.Blurred)
			{
				this.method_21(temporary6, temporary5, 1f / (float)temporary5.width, 1f / (float)temporary5.height, null, UltimateBloom.BlurSampleCount.Thirteen, Color.white, 1f, this.useTriangleBlit ? this.method_0() : null);
				this.method_18(temporary5, (RenderTexture)flareRT, 1f / (float)temporary5.width, 1f / (float)temporary5.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			}
			else if (this.m_FlareRendering == UltimateBloom.FlareRendering.MoreBlurred)
			{
				this.method_21(temporary6, temporary5, 1f / (float)temporary5.width, 1f / (float)temporary5.height, null, UltimateBloom.BlurSampleCount.ThrirtyOne, Color.white, 1f, this.useTriangleBlit ? this.method_0() : null);
				this.method_18(temporary5, (RenderTexture)flareRT, 1f / (float)temporary5.width, 1f / (float)temporary5.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			}
			this.list_0.Add(temporary4);
			this.list_0.Add(temporary5);
			this.list_0.Add(temporary6);
			return;
		}
		if (this.m_FlareBlurQuality == UltimateBloom.FlareBlurQuality.High)
		{
			RenderTexture temporary7 = RenderTexture.GetTemporary(brightTexture.width / 2, brightTexture.height / 2, 0, this.renderTextureFormat_0);
			temporary7.filterMode = FilterMode.Bilinear;
			RenderTexture temporary8 = RenderTexture.GetTemporary(temporary7.width / 2, temporary7.height / 2, 0, this.renderTextureFormat_0);
			temporary8.filterMode = FilterMode.Bilinear;
			RenderTexture temporary9 = RenderTexture.GetTemporary(temporary8.width / 2, temporary8.height / 2, 0, this.renderTextureFormat_0);
			temporary9.filterMode = FilterMode.Bilinear;
			RenderTexture temporary10 = RenderTexture.GetTemporary(temporary8.width / 2, temporary8.height / 2, 0, this.renderTextureFormat_0);
			temporary10.filterMode = FilterMode.Bilinear;
			this.method_18(brightTexture, temporary7, 1f / (float)brightTexture.width, 1f / (float)brightTexture.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			this.method_18(temporary7, temporary8, 1f / (float)temporary7.width, 1f / (float)temporary7.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			this.method_18(temporary8, temporary9, 1f / (float)temporary8.width, 1f / (float)temporary8.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			DebugGraphics.Blit(temporary9, temporary10, this.material_0, 0);
			if (this.m_FlareRendering == UltimateBloom.FlareRendering.Blurred)
			{
				this.method_21(temporary10, temporary9, 1f / (float)temporary9.width, 1f / (float)temporary9.height, null, UltimateBloom.BlurSampleCount.Thirteen, Color.white, 1f, this.useTriangleBlit ? this.method_0() : null);
				this.method_18(temporary9, (RenderTexture)flareRT, 1f / (float)temporary9.width, 1f / (float)temporary9.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			}
			else if (this.m_FlareRendering == UltimateBloom.FlareRendering.MoreBlurred)
			{
				this.method_21(temporary10, temporary9, 1f / (float)temporary9.width, 1f / (float)temporary9.height, null, UltimateBloom.BlurSampleCount.ThrirtyOne, Color.white, 1f, this.useTriangleBlit ? this.method_0() : null);
				this.method_18(temporary9, (RenderTexture)flareRT, 1f / (float)temporary9.width, 1f / (float)temporary9.height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
			}
			this.list_0.Add(temporary7);
			this.list_0.Add(temporary8);
			this.list_0.Add(temporary9);
			this.list_0.Add(temporary10);
		}
	}

	// Token: 0x06003AD7 RID: 15063 RVA: 0x00356E7C File Offset: 0x0035507C
	public void method_14(RenderTexture[] sources, RenderTexture[] destinations, int originalWidth, int originalHeight, UltimateBloom.BlurSampleCount upsamplingCount)
	{
		RenderTexture renderTexture = null;
		for (int i = 0; i < this.renderTexture_3.Length; i++)
		{
			this.renderTexture_3[i] = null;
		}
		for (int j = destinations.Length - 1; j >= 0; j--)
		{
			if (this.m_BloomUsages[j] || !this.m_DirectUpsample)
			{
				this.renderTexture_3[j] = RenderTexture.GetTemporary(originalWidth / (int)Mathf.Pow(2f, (float)j), originalHeight / (int)Mathf.Pow(2f, (float)j), 0, this.renderTextureFormat_0);
				this.renderTexture_3[j].filterMode = FilterMode.Bilinear;
			}
			float num = 1f;
			if (this.m_BloomUsages[j])
			{
				float num2 = 1f / (float)sources[j].width;
				float verticalBlur = 1f / (float)sources[j].height;
				this.method_21(this.renderTexture_2[j], this.renderTexture_3[j], num2 * num, verticalBlur, renderTexture, upsamplingCount, this.m_BloomColors[j], this.m_BloomIntensities[j], this.useTriangleBlit ? this.method_0() : null);
			}
			else if (j < this.m_DownscaleCount - 1)
			{
				if (!this.m_DirectUpsample)
				{
					this.method_18(renderTexture, this.renderTexture_3[j], 1f / (float)this.renderTexture_3[j].width, 1f / (float)this.renderTexture_3[j].height, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? this.method_0() : null);
				}
			}
			else if (this.useTriangleBlit)
			{
				this.commandBuffer_0.BlitFullscreenTriangle(Texture2D.blackTexture, this.renderTexture_3[j], false, null);
			}
			else
			{
				Graphics.Blit(Texture2D.blackTexture, this.renderTexture_3[j]);
			}
			if (this.m_BloomUsages[j] || !this.m_DirectUpsample)
			{
				renderTexture = this.renderTexture_3[j];
			}
		}
		this.renderTexture_4 = renderTexture;
	}

	// Token: 0x06003AD8 RID: 15064 RVA: 0x00357058 File Offset: 0x00355258
	public void method_15(RenderTexture source, RenderTexture[] destinations, DeluxeFilmicCurve intensityCurve, bool hdr)
	{
		int num = destinations.Length;
		RenderTexture renderTexture = source;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			if (!this.m_DirectDownSample || this.bool_0[i])
			{
				destinations[i] = RenderTexture.GetTemporary(source.width / (int)Mathf.Pow(2f, (float)(i + 1)), source.height / (int)Mathf.Pow(2f, (float)(i + 1)), 0, this.renderTextureFormat_0);
				destinations[i].filterMode = FilterMode.Bilinear;
				RenderTexture destination = destinations[i];
				float num2 = 1f;
				float num3 = 1f / (float)renderTexture.width;
				float num4 = 1f / (float)renderTexture.height;
				MaterialPropertyBlock materialPropertyBlock = this.method_0();
				if (intensityCurve != null && !flag)
				{
					intensityCurve.StoreK();
					if (this.useTriangleBlit)
					{
						materialPropertyBlock.SetFloat(UltimateBloom.int_24, intensityCurve.GetExposure());
						materialPropertyBlock.SetFloat(UltimateBloom.int_25, intensityCurve.m_k);
						materialPropertyBlock.SetFloat(UltimateBloom.int_26, intensityCurve.m_CrossOverPoint);
						materialPropertyBlock.SetVector(UltimateBloom.int_27, intensityCurve.m_ToeCoef);
						materialPropertyBlock.SetVector(UltimateBloom.int_28, intensityCurve.m_ShoulderCoef);
					}
					else
					{
						this.material_1.SetFloat(UltimateBloom.int_24, intensityCurve.GetExposure());
						this.material_1.SetFloat(UltimateBloom.int_25, intensityCurve.m_k);
						this.material_1.SetFloat(UltimateBloom.int_26, intensityCurve.m_CrossOverPoint);
						this.material_1.SetVector(UltimateBloom.int_27, intensityCurve.m_ToeCoef);
						this.material_1.SetVector(UltimateBloom.int_28, intensityCurve.m_ShoulderCoef);
					}
					float value = hdr ? 2f : 1f;
					if (this.useTriangleBlit)
					{
						materialPropertyBlock.SetFloat(UltimateBloom.int_29, value);
					}
					else
					{
						this.material_1.SetFloat(UltimateBloom.int_29, value);
					}
					num3 = 1f / (float)renderTexture.width;
					num4 = 1f / (float)renderTexture.height;
					if (this.m_TemporalStableDownsampling)
					{
						this.method_18(renderTexture, destination, num3 * num2, num4 * num2, UltimateBloom.SimpleSampleCount.ThirteenTemporalCurve, this.useTriangleBlit ? materialPropertyBlock : null);
					}
					else
					{
						this.method_18(renderTexture, destination, num3 * num2, num4 * num2, UltimateBloom.SimpleSampleCount.FourCurve, this.useTriangleBlit ? materialPropertyBlock : null);
					}
					flag = true;
				}
				else if (this.m_TemporalStableDownsampling)
				{
					this.method_18(renderTexture, destination, num3 * num2, num4 * num2, UltimateBloom.SimpleSampleCount.ThirteenTemporal, this.useTriangleBlit ? materialPropertyBlock : null);
				}
				else
				{
					this.method_18(renderTexture, destination, num3 * num2, num4 * num2, UltimateBloom.SimpleSampleCount.Four, this.useTriangleBlit ? materialPropertyBlock : null);
				}
				renderTexture = destinations[i];
			}
		}
	}

	// Token: 0x06003AD9 RID: 15065 RVA: 0x003572E8 File Offset: 0x003554E8
	public void method_16(RenderTexture source, RenderTexture destination, Vector4 treshold, MaterialPropertyBlock props)
	{
		if (props != null)
		{
			props.SetTexture(UltimateBloom.int_4, Texture2D.whiteTexture);
			props.SetVector(UltimateBloom.int_30, treshold);
		}
		else
		{
			this.material_3.SetTexture(UltimateBloom.int_4, Texture2D.whiteTexture);
			this.material_3.SetVector(UltimateBloom.int_30, treshold);
		}
		if (this.useTriangleBlit)
		{
			this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_3, 0, props, false, null);
			return;
		}
		DebugGraphics.Blit(source, destination, this.material_3, 0);
	}

	// Token: 0x06003ADA RID: 15066 RVA: 0x0035737C File Offset: 0x0035557C
	public void method_17(RenderTexture source, RenderTexture destination, Vector4 treshold, Texture mask, MaterialPropertyBlock props)
	{
		if (props != null)
		{
			props.SetTexture(UltimateBloom.int_4, mask);
			props.SetVector(UltimateBloom.int_30, treshold);
		}
		else
		{
			this.material_4.SetTexture(UltimateBloom.int_4, mask);
			this.material_4.SetVector(UltimateBloom.int_30, treshold);
		}
		if (this.useTriangleBlit)
		{
			this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_4, 0, props, false, null);
			return;
		}
		DebugGraphics.Blit(source, destination, this.material_4, 0);
	}

	// Token: 0x06003ADB RID: 15067 RVA: 0x0035740C File Offset: 0x0035560C
	public void method_18(RenderTexture source, RenderTexture destination, float horizontalBlur, float verticalBlur, UltimateBloom.SimpleSampleCount sampleCount, MaterialPropertyBlock matBlock)
	{
		if (matBlock != null)
		{
			matBlock.SetVector(UltimateBloom.int_31, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
		}
		else
		{
			this.material_1.SetVector(UltimateBloom.int_31, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
		}
		if (matBlock != null)
		{
			if (sampleCount == UltimateBloom.SimpleSampleCount.Four)
			{
				this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_1, 0, matBlock, false, null);
				return;
			}
			if (sampleCount == UltimateBloom.SimpleSampleCount.Nine)
			{
				this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_1, 1, matBlock, false, null);
				return;
			}
			if (sampleCount == UltimateBloom.SimpleSampleCount.FourCurve)
			{
				this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_1, 5, matBlock, false, null);
				return;
			}
			if (sampleCount == UltimateBloom.SimpleSampleCount.ThirteenTemporal)
			{
				this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_1, 11, matBlock, false, null);
				return;
			}
			if (sampleCount == UltimateBloom.SimpleSampleCount.ThirteenTemporalCurve)
			{
				this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_1, 12, matBlock, false, null);
				return;
			}
		}
		else
		{
			if (sampleCount == UltimateBloom.SimpleSampleCount.Four)
			{
				DebugGraphics.Blit(source, destination, this.material_1, 0);
				return;
			}
			if (sampleCount == UltimateBloom.SimpleSampleCount.Nine)
			{
				DebugGraphics.Blit(source, destination, this.material_1, 1);
				return;
			}
			if (sampleCount == UltimateBloom.SimpleSampleCount.FourCurve)
			{
				DebugGraphics.Blit(source, destination, this.material_1, 5);
				return;
			}
			if (sampleCount == UltimateBloom.SimpleSampleCount.ThirteenTemporal)
			{
				DebugGraphics.Blit(source, destination, this.material_1, 11);
				return;
			}
			if (sampleCount == UltimateBloom.SimpleSampleCount.ThirteenTemporalCurve)
			{
				DebugGraphics.Blit(source, destination, this.material_1, 12);
			}
		}
	}

	// Token: 0x06003ADC RID: 15068 RVA: 0x003575A8 File Offset: 0x003557A8
	public void method_19(RenderTexture source, RenderTexture destination, float horizontalBlur, float verticalBlur, RenderTexture additiveTexture, UltimateBloom.BlurSampleCount sampleCount, Color tint, float intensity)
	{
		int num = 2;
		if (sampleCount == UltimateBloom.BlurSampleCount.Seventeen)
		{
			num = 3;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.Nine)
		{
			num = 4;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.NineCurve)
		{
			num = 6;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.FourSimple)
		{
			num = 7;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.Thirteen)
		{
			num = 8;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.TwentyThree)
		{
			num = 9;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.TwentySeven)
		{
			num = 10;
		}
		Texture value;
		if (additiveTexture == null)
		{
			value = Texture2D.blackTexture;
		}
		else
		{
			value = additiveTexture;
		}
		if (this.useTriangleBlit)
		{
			MaterialPropertyBlock materialPropertyBlock = this.method_0();
			materialPropertyBlock.SetTexture(UltimateBloom.int_9, value);
			materialPropertyBlock.SetVector(UltimateBloom.int_31, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
			materialPropertyBlock.SetVector(UltimateBloom.int_32, tint);
			materialPropertyBlock.SetFloat(UltimateBloom.int_5, intensity);
			this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_1, num, materialPropertyBlock, false, null);
			return;
		}
		this.material_1.SetTexture(UltimateBloom.int_9, value);
		this.material_1.SetVector(UltimateBloom.int_31, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
		this.material_1.SetVector(UltimateBloom.int_32, tint);
		this.material_1.SetFloat(UltimateBloom.int_5, intensity);
		DebugGraphics.Blit(source, destination, this.material_1, num);
	}

	// Token: 0x06003ADD RID: 15069 RVA: 0x003576E8 File Offset: 0x003558E8
	public void method_20(RenderTexture source, RenderTexture destination, float horizontalBlur, float verticalBlur, RenderTexture additiveTexture, UltimateBloom.BlurSampleCount sampleCount, Color tint, float intensity)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(destination.width, destination.height, destination.depth, destination.format);
		temporary.filterMode = FilterMode.Bilinear;
		int num = 2;
		if (sampleCount == UltimateBloom.BlurSampleCount.Seventeen)
		{
			num = 3;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.Nine)
		{
			num = 4;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.NineCurve)
		{
			num = 6;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.FourSimple)
		{
			num = 7;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.Thirteen)
		{
			num = 8;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.TwentyThree)
		{
			num = 9;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.TwentySeven)
		{
			num = 10;
		}
		Texture value;
		if (additiveTexture == null)
		{
			value = Texture2D.blackTexture;
		}
		else
		{
			value = additiveTexture;
		}
		if (this.useTriangleBlit)
		{
			MaterialPropertyBlock materialPropertyBlock = this.method_0();
			materialPropertyBlock.SetTexture(UltimateBloom.int_9, value);
			materialPropertyBlock.SetVector(UltimateBloom.int_31, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
			materialPropertyBlock.SetVector(UltimateBloom.int_32, tint);
			materialPropertyBlock.SetFloat(UltimateBloom.int_5, intensity);
			this.commandBuffer_0.BlitFullscreenTriangle(source, temporary, this.material_1, num, materialPropertyBlock, false, null);
		}
		else
		{
			this.material_1.SetTexture(UltimateBloom.int_9, value);
			this.material_1.SetVector(UltimateBloom.int_31, new Vector4(horizontalBlur, verticalBlur, 0f, 0f));
			this.material_1.SetVector(UltimateBloom.int_32, tint);
			this.material_1.SetFloat(UltimateBloom.int_5, intensity);
			DebugGraphics.Blit(source, temporary, this.material_1, num);
		}
		value = temporary;
		if (this.useTriangleBlit)
		{
			MaterialPropertyBlock materialPropertyBlock2 = this.method_0();
			materialPropertyBlock2.SetTexture(UltimateBloom.int_9, value);
			materialPropertyBlock2.SetVector(UltimateBloom.int_31, new Vector4(-horizontalBlur, verticalBlur, 0f, 0f));
			materialPropertyBlock2.SetVector(UltimateBloom.int_32, tint);
			materialPropertyBlock2.SetFloat(UltimateBloom.int_5, intensity);
			this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_1, num, materialPropertyBlock2, false, null);
		}
		else
		{
			this.material_1.SetTexture(UltimateBloom.int_9, value);
			this.material_1.SetVector(UltimateBloom.int_31, new Vector4(-horizontalBlur, verticalBlur, 0f, 0f));
			this.material_1.SetVector(UltimateBloom.int_32, tint);
			this.material_1.SetFloat(UltimateBloom.int_5, intensity);
			DebugGraphics.Blit(source, destination, this.material_1, num);
		}
		this.list_0.Add(temporary);
	}

	// Token: 0x06003ADE RID: 15070 RVA: 0x0035794C File Offset: 0x00355B4C
	public void method_21(RenderTexture source, RenderTexture destination, float horizontalBlur, float verticalBlur, RenderTexture additiveTexture, UltimateBloom.BlurSampleCount sampleCount, Color tint, float intensity, MaterialPropertyBlock props)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(destination.width, destination.height, destination.depth, destination.format);
		temporary.filterMode = FilterMode.Bilinear;
		int num = 2;
		if (sampleCount == UltimateBloom.BlurSampleCount.Seventeen)
		{
			num = 3;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.Nine)
		{
			num = 4;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.NineCurve)
		{
			num = 6;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.FourSimple)
		{
			num = 7;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.Thirteen)
		{
			num = 8;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.TwentyThree)
		{
			num = 9;
		}
		if (sampleCount == UltimateBloom.BlurSampleCount.TwentySeven)
		{
			num = 10;
		}
		if (props != null)
		{
			props.SetTexture(UltimateBloom.int_9, Texture2D.blackTexture);
			props.SetVector(UltimateBloom.int_31, new Vector4(0f, verticalBlur, 0f, 0f));
			props.SetVector(UltimateBloom.int_32, tint);
			props.SetFloat(UltimateBloom.int_5, intensity);
			this.commandBuffer_0.BlitFullscreenTriangle(source, temporary, this.material_1, num, props, false, null);
		}
		else
		{
			this.material_1.SetTexture(UltimateBloom.int_9, Texture2D.blackTexture);
			this.material_1.SetVector(UltimateBloom.int_31, new Vector4(0f, verticalBlur, 0f, 0f));
			this.material_1.SetVector(UltimateBloom.int_32, tint);
			this.material_1.SetFloat(UltimateBloom.int_5, intensity);
			DebugGraphics.Blit(source, temporary, this.material_1, num);
		}
		Texture value;
		if (additiveTexture == null)
		{
			value = Texture2D.blackTexture;
		}
		else
		{
			value = additiveTexture;
		}
		if (props != null)
		{
			props.SetTexture(UltimateBloom.int_9, value);
			props.SetVector(UltimateBloom.int_31, new Vector4(horizontalBlur, 0f, 1f / (float)destination.width, 1f / (float)destination.height));
			props.SetVector(UltimateBloom.int_32, Color.white);
			props.SetFloat(UltimateBloom.int_5, 1f);
			this.commandBuffer_0.BlitFullscreenTriangle(temporary, destination, this.material_1, num, props, false, null);
		}
		else
		{
			this.material_1.SetTexture(UltimateBloom.int_9, value);
			this.material_1.SetVector(UltimateBloom.int_31, new Vector4(horizontalBlur, 0f, 1f / (float)destination.width, 1f / (float)destination.height));
			this.material_1.SetVector(UltimateBloom.int_32, Color.white);
			this.material_1.SetFloat(UltimateBloom.int_5, 1f);
			DebugGraphics.Blit(temporary, destination, this.material_1, num);
		}
		this.list_0.Add(temporary);
	}

	// Token: 0x06003ADF RID: 15071 RVA: 0x00357BE0 File Offset: 0x00355DE0
	public void method_22(RenderTexture source, RenderTexture destination, float intensity, MaterialPropertyBlock prop)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, source.depth, source.format);
		if (this.useTriangleBlit)
		{
			this.commandBuffer_0.BlitFullscreenTriangle(destination, temporary, false, null);
		}
		else
		{
			Graphics.Blit(destination, temporary);
		}
		if (prop != null)
		{
			prop.SetTexture(UltimateBloom.int_7, temporary);
			prop.SetFloat(UltimateBloom.int_5, intensity);
		}
		else
		{
			this.material_6.SetTexture(UltimateBloom.int_7, temporary);
			this.material_6.SetFloat(UltimateBloom.int_5, intensity);
		}
		if (this.useTriangleBlit)
		{
			this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_6, 0, prop, false, null);
		}
		else
		{
			DebugGraphics.Blit(source, destination, this.material_6, 0);
		}
		this.list_0.Add(temporary);
	}

	// Token: 0x06003AE0 RID: 15072 RVA: 0x0019E84F File Offset: 0x0019CA4F
	public void method_23(RenderTexture source, RenderTexture destination, float intensity)
	{
		this.material_6.SetFloat(UltimateBloom.int_5, intensity);
		DebugGraphics.Blit(source, destination, this.material_6, 2);
	}

	// Token: 0x06003AE1 RID: 15073 RVA: 0x00357CC8 File Offset: 0x00355EC8
	public void method_24(RenderTexture source, RenderTexture destination, float intensitySource, float intensityDestination)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, source.depth, source.format);
		this.method_11(destination, temporary);
		if (this.useTriangleBlit)
		{
			MaterialPropertyBlock materialPropertyBlock = this.method_0();
			materialPropertyBlock.SetTexture(UltimateBloom.int_7, temporary);
			materialPropertyBlock.SetFloat(UltimateBloom.int_33, intensitySource);
			materialPropertyBlock.SetFloat(UltimateBloom.int_34, intensityDestination);
			this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.material_6, 1, materialPropertyBlock, false, null);
		}
		else
		{
			this.material_6.SetTexture(UltimateBloom.int_7, temporary);
			this.material_6.SetFloat(UltimateBloom.int_33, intensitySource);
			this.material_6.SetFloat(UltimateBloom.int_34, intensityDestination);
			DebugGraphics.Blit(source, destination, this.material_6, 1);
		}
		this.list_0.Add(temporary);
	}

	// Token: 0x06003AE2 RID: 15074 RVA: 0x00357DA4 File Offset: 0x00355FA4
	public void SetFilmicCurveParameters(float middle, float dark, float bright, float highlights)
	{
		this.m_BloomCurve.m_ToeStrength = -1f * dark;
		this.m_BloomCurve.m_ShoulderStrength = bright;
		this.m_BloomCurve.m_Highlights = highlights;
		this.m_BloomCurve.m_CrossOverPoint = middle;
		this.m_BloomCurve.UpdateCoefficients();
	}

	// Token: 0x06003AE3 RID: 15075 RVA: 0x0019E870 File Offset: 0x0019CA70
	public void OnDestroy()
	{
		CommandBuffer commandBuffer = this.commandBuffer_0;
		if (commandBuffer != null)
		{
			commandBuffer.Dispose();
		}
		this.commandBuffer_0 = null;
	}

	// Token: 0x04002EF4 RID: 12020
	public float m_SamplingMinHeight = 400f;

	// Token: 0x04002EF5 RID: 12021
	public float[] m_ResSamplingPixelCount = new float[6];

	// Token: 0x04002EF6 RID: 12022
	public UltimateBloom.SamplingMode m_SamplingMode;

	// Token: 0x04002EF7 RID: 12023
	public UltimateBloom.BlendMode m_BlendMode;

	// Token: 0x04002EF8 RID: 12024
	public float m_ScreenMaxIntensity;

	// Token: 0x04002EF9 RID: 12025
	public UltimateBloom.BloomQualityPreset m_QualityPreset;

	// Token: 0x04002EFA RID: 12026
	public UltimateBloom.HDRBloomMode m_HDR;

	// Token: 0x04002EFB RID: 12027
	public UltimateBloom.BloomScreenBlendMode m_ScreenBlendMode = UltimateBloom.BloomScreenBlendMode.Add;

	// Token: 0x04002EFC RID: 12028
	public float m_BloomIntensity = 1f;

	// Token: 0x04002EFD RID: 12029
	public float m_BloomThreshhold = 0.5f;

	// Token: 0x04002EFE RID: 12030
	public Color m_BloomThreshholdColor = Color.white;

	// Token: 0x04002EFF RID: 12031
	public int m_DownscaleCount = 5;

	// Token: 0x04002F00 RID: 12032
	public UltimateBloom.BloomIntensityManagement m_IntensityManagement;

	// Token: 0x04002F01 RID: 12033
	public float[] m_BloomIntensities;

	// Token: 0x04002F02 RID: 12034
	public Color[] m_BloomColors;

	// Token: 0x04002F03 RID: 12035
	public bool[] m_BloomUsages;

	// Token: 0x04002F04 RID: 12036
	[SerializeField]
	public DeluxeFilmicCurve m_BloomCurve = new DeluxeFilmicCurve();

	// Token: 0x04002F05 RID: 12037
	private int int_0 = 5;

	// Token: 0x04002F06 RID: 12038
	public bool useTriangleBlit = true;

	// Token: 0x04002F07 RID: 12039
	private CommandBuffer commandBuffer_0;

	// Token: 0x04002F08 RID: 12040
	private List<RenderTexture> list_0 = new List<RenderTexture>();

	// Token: 0x04002F09 RID: 12041
	private List<MaterialPropertyBlock> list_1 = new List<MaterialPropertyBlock>();

	// Token: 0x04002F0A RID: 12042
	private int int_1;

	// Token: 0x04002F0B RID: 12043
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x04002F0C RID: 12044
	public bool m_UseLensFlare;

	// Token: 0x04002F0D RID: 12045
	public float m_FlareTreshold = 0.8f;

	// Token: 0x04002F0E RID: 12046
	public float m_FlareIntensity = 0.25f;

	// Token: 0x04002F0F RID: 12047
	public Color m_FlareTint0 = new Color(0.5372549f, 0.32156864f, 0f);

	// Token: 0x04002F10 RID: 12048
	public Color m_FlareTint1 = new Color(0f, 0.24705882f, 0.49411765f);

	// Token: 0x04002F11 RID: 12049
	public Color m_FlareTint2 = new Color(0.28235295f, 0.5921569f, 0f);

	// Token: 0x04002F12 RID: 12050
	public Color m_FlareTint3 = new Color(0.44705883f, 0.13725491f, 0f);

	// Token: 0x04002F13 RID: 12051
	public Color m_FlareTint4 = new Color(0.47843137f, 0.34509805f, 0f);

	// Token: 0x04002F14 RID: 12052
	public Color m_FlareTint5 = new Color(0.5372549f, 0.2784314f, 0f);

	// Token: 0x04002F15 RID: 12053
	public Color m_FlareTint6 = new Color(0.38039216f, 0.54509807f, 0f);

	// Token: 0x04002F16 RID: 12054
	public Color m_FlareTint7 = new Color(0.15686275f, 0.5568628f, 0f);

	// Token: 0x04002F17 RID: 12055
	public float m_FlareGlobalScale = 1f;

	// Token: 0x04002F18 RID: 12056
	public Vector4 m_FlareScales = new Vector4(1f, 0.6f, 0.5f, 0.4f);

	// Token: 0x04002F19 RID: 12057
	public Vector4 m_FlareScalesNear = new Vector4(1f, 0.8f, 0.6f, 0.5f);

	// Token: 0x04002F1A RID: 12058
	public Texture2D m_FlareMask;

	// Token: 0x04002F1B RID: 12059
	public UltimateBloom.FlareRendering m_FlareRendering = UltimateBloom.FlareRendering.Blurred;

	// Token: 0x04002F1C RID: 12060
	public UltimateBloom.FlareType m_FlareType = UltimateBloom.FlareType.Double;

	// Token: 0x04002F1D RID: 12061
	public Texture2D m_FlareShape;

	// Token: 0x04002F1E RID: 12062
	public UltimateBloom.FlareBlurQuality m_FlareBlurQuality = UltimateBloom.FlareBlurQuality.High;

	// Token: 0x04002F1F RID: 12063
	private Class500 class500_0;

	// Token: 0x04002F20 RID: 12064
	private Mesh[] mesh_0;

	// Token: 0x04002F21 RID: 12065
	public bool m_UseBokehFlare;

	// Token: 0x04002F22 RID: 12066
	public float m_BokehScale = 0.4f;

	// Token: 0x04002F23 RID: 12067
	public UltimateBloom.BokehFlareQuality m_BokehFlareQuality = UltimateBloom.BokehFlareQuality.Medium;

	// Token: 0x04002F24 RID: 12068
	public bool m_UseAnamorphicFlare;

	// Token: 0x04002F25 RID: 12069
	public float m_AnamorphicFlareTreshold = 0.8f;

	// Token: 0x04002F26 RID: 12070
	public float m_AnamorphicFlareIntensity = 1f;

	// Token: 0x04002F27 RID: 12071
	public int m_AnamorphicDownscaleCount = 3;

	// Token: 0x04002F28 RID: 12072
	public int m_AnamorphicBlurPass = 2;

	// Token: 0x04002F29 RID: 12073
	private int int_2;

	// Token: 0x04002F2A RID: 12074
	private RenderTexture[] renderTexture_0;

	// Token: 0x04002F2B RID: 12075
	public float[] m_AnamorphicBloomIntensities;

	// Token: 0x04002F2C RID: 12076
	public Color[] m_AnamorphicBloomColors;

	// Token: 0x04002F2D RID: 12077
	public bool[] m_AnamorphicBloomUsages;

	// Token: 0x04002F2E RID: 12078
	public bool m_AnamorphicSmallVerticalBlur = true;

	// Token: 0x04002F2F RID: 12079
	public UltimateBloom.AnamorphicDirection m_AnamorphicDirection;

	// Token: 0x04002F30 RID: 12080
	public float m_AnamorphicScale = 3f;

	// Token: 0x04002F31 RID: 12081
	public bool m_UseStarFlare;

	// Token: 0x04002F32 RID: 12082
	public float m_StarFlareTreshol = 0.8f;

	// Token: 0x04002F33 RID: 12083
	public float m_StarFlareIntensity = 1f;

	// Token: 0x04002F34 RID: 12084
	public float m_StarScale = 2f;

	// Token: 0x04002F35 RID: 12085
	public int m_StarDownscaleCount = 3;

	// Token: 0x04002F36 RID: 12086
	public int m_StarBlurPass = 2;

	// Token: 0x04002F37 RID: 12087
	private int int_3;

	// Token: 0x04002F38 RID: 12088
	private RenderTexture[] renderTexture_1;

	// Token: 0x04002F39 RID: 12089
	public float[] m_StarBloomIntensities;

	// Token: 0x04002F3A RID: 12090
	public Color[] m_StarBloomColors;

	// Token: 0x04002F3B RID: 12091
	public bool[] m_StarBloomUsages;

	// Token: 0x04002F3C RID: 12092
	public bool m_UseLensDust;

	// Token: 0x04002F3D RID: 12093
	public float m_DustIntensity = 1f;

	// Token: 0x04002F3E RID: 12094
	public Texture2D m_DustTexture;

	// Token: 0x04002F3F RID: 12095
	public float m_DirtLightIntensity = 5f;

	// Token: 0x04002F40 RID: 12096
	public UltimateBloom.BloomSamplingQuality m_DownsamplingQuality;

	// Token: 0x04002F41 RID: 12097
	public UltimateBloom.BloomSamplingQuality m_UpsamplingQuality;

	// Token: 0x04002F42 RID: 12098
	public bool m_TemporalStableDownsampling = true;

	// Token: 0x04002F43 RID: 12099
	public bool m_InvertImage;

	// Token: 0x04002F44 RID: 12100
	private Material material_0;

	// Token: 0x04002F45 RID: 12101
	private Shader shader_0;

	// Token: 0x04002F46 RID: 12102
	private Material material_1;

	// Token: 0x04002F47 RID: 12103
	private Shader shader_1;

	// Token: 0x04002F48 RID: 12104
	private Material material_2;

	// Token: 0x04002F49 RID: 12105
	private Shader shader_2;

	// Token: 0x04002F4A RID: 12106
	private Material material_3;

	// Token: 0x04002F4B RID: 12107
	private Material material_4;

	// Token: 0x04002F4C RID: 12108
	private Shader shader_3;

	// Token: 0x04002F4D RID: 12109
	private Shader shader_4;

	// Token: 0x04002F4E RID: 12110
	private Material material_5;

	// Token: 0x04002F4F RID: 12111
	private Shader shader_5;

	// Token: 0x04002F50 RID: 12112
	private Material material_6;

	// Token: 0x04002F51 RID: 12113
	private Shader shader_6;

	// Token: 0x04002F52 RID: 12114
	private Material material_7;

	// Token: 0x04002F53 RID: 12115
	private Shader shader_7;

	// Token: 0x04002F54 RID: 12116
	public bool m_DirectDownSample;

	// Token: 0x04002F55 RID: 12117
	public bool m_DirectUpsample;

	// Token: 0x04002F56 RID: 12118
	public bool m_UiShowBloomScales;

	// Token: 0x04002F57 RID: 12119
	public bool m_UiShowAnamorphicBloomScales;

	// Token: 0x04002F58 RID: 12120
	public bool m_UiShowStarBloomScales;

	// Token: 0x04002F59 RID: 12121
	public bool m_UiShowHeightSampling;

	// Token: 0x04002F5A RID: 12122
	public bool m_UiShowBloomSettings;

	// Token: 0x04002F5B RID: 12123
	public bool m_UiShowSampling;

	// Token: 0x04002F5C RID: 12124
	public bool m_UiShowIntensity;

	// Token: 0x04002F5D RID: 12125
	public bool m_UiShowOptimizations;

	// Token: 0x04002F5E RID: 12126
	public bool m_UiShowLensDirt;

	// Token: 0x04002F5F RID: 12127
	public bool m_UiShowLensFlare;

	// Token: 0x04002F60 RID: 12128
	public bool m_UiShowAnamorphic;

	// Token: 0x04002F61 RID: 12129
	public bool m_UiShowStar;

	// Token: 0x04002F62 RID: 12130
	private NightVision nightVision_0;

	// Token: 0x04002F63 RID: 12131
	private static readonly int int_4 = Shader.PropertyToID("_MaskTex");

	// Token: 0x04002F64 RID: 12132
	private static readonly int int_5 = Shader.PropertyToID("_Intensity");

	// Token: 0x04002F65 RID: 12133
	private static readonly int int_6 = Shader.PropertyToID("_FlareIntensity");

	// Token: 0x04002F66 RID: 12134
	private static readonly int int_7 = Shader.PropertyToID("_ColorBuffer");

	// Token: 0x04002F67 RID: 12135
	private static readonly int int_8 = Shader.PropertyToID("_FlareTexture");

	// Token: 0x04002F68 RID: 12136
	private static readonly int int_9 = Shader.PropertyToID("_AdditiveTexture");

	// Token: 0x04002F69 RID: 12137
	private static readonly int int_10 = Shader.PropertyToID("_brightTexture");

	// Token: 0x04002F6A RID: 12138
	private static readonly int int_11 = Shader.PropertyToID("_DirtIntensity");

	// Token: 0x04002F6B RID: 12139
	private static readonly int int_12 = Shader.PropertyToID("_DirtLightIntensity");

	// Token: 0x04002F6C RID: 12140
	private static readonly int int_13 = Shader.PropertyToID("_ScreenMaxIntensity");

	// Token: 0x04002F6D RID: 12141
	private static readonly int int_14 = Shader.PropertyToID("_FlareScales");

	// Token: 0x04002F6E RID: 12142
	private static readonly int int_15 = Shader.PropertyToID("_FlareScalesNear");

	// Token: 0x04002F6F RID: 12143
	private static readonly int int_16 = Shader.PropertyToID("_FlareTint0");

	// Token: 0x04002F70 RID: 12144
	private static readonly int int_17 = Shader.PropertyToID("_FlareTint1");

	// Token: 0x04002F71 RID: 12145
	private static readonly int int_18 = Shader.PropertyToID("_FlareTint2");

	// Token: 0x04002F72 RID: 12146
	private static readonly int int_19 = Shader.PropertyToID("_FlareTint3");

	// Token: 0x04002F73 RID: 12147
	private static readonly int int_20 = Shader.PropertyToID("_FlareTint4");

	// Token: 0x04002F74 RID: 12148
	private static readonly int int_21 = Shader.PropertyToID("_FlareTint5");

	// Token: 0x04002F75 RID: 12149
	private static readonly int int_22 = Shader.PropertyToID("_FlareTint6");

	// Token: 0x04002F76 RID: 12150
	private static readonly int int_23 = Shader.PropertyToID("_FlareTint7");

	// Token: 0x04002F77 RID: 12151
	private static readonly int int_24 = Shader.PropertyToID("_CurveExposure");

	// Token: 0x04002F78 RID: 12152
	private static readonly int int_25 = Shader.PropertyToID("_K");

	// Token: 0x04002F79 RID: 12153
	private static readonly int int_26 = Shader.PropertyToID("_Crossover");

	// Token: 0x04002F7A RID: 12154
	private static readonly int int_27 = Shader.PropertyToID("_Toe");

	// Token: 0x04002F7B RID: 12155
	private static readonly int int_28 = Shader.PropertyToID("_Shoulder");

	// Token: 0x04002F7C RID: 12156
	private static readonly int int_29 = Shader.PropertyToID("_MaxValue");

	// Token: 0x04002F7D RID: 12157
	private static readonly int int_30 = Shader.PropertyToID("_Threshhold");

	// Token: 0x04002F7E RID: 12158
	private static readonly int int_31 = Shader.PropertyToID("_OffsetInfos");

	// Token: 0x04002F7F RID: 12159
	private static readonly int int_32 = Shader.PropertyToID("_Tint");

	// Token: 0x04002F80 RID: 12160
	private static readonly int int_33 = Shader.PropertyToID("_Intensity0");

	// Token: 0x04002F81 RID: 12161
	private static readonly int int_34 = Shader.PropertyToID("_Intensity1");

	// Token: 0x04002F82 RID: 12162
	private RenderTexture[] renderTexture_2;

	// Token: 0x04002F83 RID: 12163
	private RenderTexture[] renderTexture_3;

	// Token: 0x04002F84 RID: 12164
	private RenderTextureFormat renderTextureFormat_0;

	// Token: 0x04002F85 RID: 12165
	private bool[] bool_0;

	// Token: 0x04002F86 RID: 12166
	private RenderTexture renderTexture_4;

	// Token: 0x0200244B RID: 9291
	public enum BloomQualityPreset
	{
		// Token: 0x0400D723 RID: 55075
		Optimized,
		// Token: 0x0400D724 RID: 55076
		Standard,
		// Token: 0x0400D725 RID: 55077
		HighVisuals,
		// Token: 0x0400D726 RID: 55078
		Custom
	}

	// Token: 0x0200244C RID: 9292
	public enum BloomSamplingQuality
	{
		// Token: 0x0400D728 RID: 55080
		VerySmallKernel,
		// Token: 0x0400D729 RID: 55081
		SmallKernel,
		// Token: 0x0400D72A RID: 55082
		MediumKernel,
		// Token: 0x0400D72B RID: 55083
		LargeKernel,
		// Token: 0x0400D72C RID: 55084
		LargerKernel,
		// Token: 0x0400D72D RID: 55085
		VeryLargeKernel
	}

	// Token: 0x0200244D RID: 9293
	public enum BloomScreenBlendMode
	{
		// Token: 0x0400D72F RID: 55087
		Screen,
		// Token: 0x0400D730 RID: 55088
		Add
	}

	// Token: 0x0200244E RID: 9294
	public enum HDRBloomMode
	{
		// Token: 0x0400D732 RID: 55090
		Auto,
		// Token: 0x0400D733 RID: 55091
		On,
		// Token: 0x0400D734 RID: 55092
		Off
	}

	// Token: 0x0200244F RID: 9295
	public enum BlurSampleCount
	{
		// Token: 0x0400D736 RID: 55094
		Nine,
		// Token: 0x0400D737 RID: 55095
		Seventeen,
		// Token: 0x0400D738 RID: 55096
		Thirteen,
		// Token: 0x0400D739 RID: 55097
		TwentyThree,
		// Token: 0x0400D73A RID: 55098
		TwentySeven,
		// Token: 0x0400D73B RID: 55099
		ThrirtyOne,
		// Token: 0x0400D73C RID: 55100
		NineCurve,
		// Token: 0x0400D73D RID: 55101
		FourSimple
	}

	// Token: 0x02002450 RID: 9296
	public enum FlareRendering
	{
		// Token: 0x0400D73F RID: 55103
		Sharp,
		// Token: 0x0400D740 RID: 55104
		Blurred,
		// Token: 0x0400D741 RID: 55105
		MoreBlurred
	}

	// Token: 0x02002451 RID: 9297
	public enum SimpleSampleCount
	{
		// Token: 0x0400D743 RID: 55107
		Four,
		// Token: 0x0400D744 RID: 55108
		Nine,
		// Token: 0x0400D745 RID: 55109
		FourCurve,
		// Token: 0x0400D746 RID: 55110
		ThirteenTemporal,
		// Token: 0x0400D747 RID: 55111
		ThirteenTemporalCurve
	}

	// Token: 0x02002452 RID: 9298
	public enum FlareType
	{
		// Token: 0x0400D749 RID: 55113
		Single,
		// Token: 0x0400D74A RID: 55114
		Double
	}

	// Token: 0x02002453 RID: 9299
	public enum BloomIntensityManagement
	{
		// Token: 0x0400D74C RID: 55116
		FilmicCurve,
		// Token: 0x0400D74D RID: 55117
		Threshold
	}

	// Token: 0x02002454 RID: 9300
	public enum FlareStripeType
	{
		// Token: 0x0400D74F RID: 55119
		Anamorphic,
		// Token: 0x0400D750 RID: 55120
		Star,
		// Token: 0x0400D751 RID: 55121
		DiagonalUpright,
		// Token: 0x0400D752 RID: 55122
		DiagonalUpleft
	}

	// Token: 0x02002455 RID: 9301
	public enum AnamorphicDirection
	{
		// Token: 0x0400D754 RID: 55124
		Horizontal,
		// Token: 0x0400D755 RID: 55125
		Vertical
	}

	// Token: 0x02002456 RID: 9302
	public enum BokehFlareQuality
	{
		// Token: 0x0400D757 RID: 55127
		Low,
		// Token: 0x0400D758 RID: 55128
		Medium,
		// Token: 0x0400D759 RID: 55129
		High,
		// Token: 0x0400D75A RID: 55130
		VeryHigh
	}

	// Token: 0x02002457 RID: 9303
	public enum BlendMode
	{
		// Token: 0x0400D75C RID: 55132
		ADD,
		// Token: 0x0400D75D RID: 55133
		SCREEN
	}

	// Token: 0x02002458 RID: 9304
	public enum SamplingMode
	{
		// Token: 0x0400D75F RID: 55135
		Fixed,
		// Token: 0x0400D760 RID: 55136
		HeightRelative
	}

	// Token: 0x02002459 RID: 9305
	public enum FlareBlurQuality
	{
		// Token: 0x0400D762 RID: 55138
		Fast,
		// Token: 0x0400D763 RID: 55139
		Normal,
		// Token: 0x0400D764 RID: 55140
		High
	}

	// Token: 0x0200245A RID: 9306
	public enum FlarePresets
	{
		// Token: 0x0400D766 RID: 55142
		ChoosePreset,
		// Token: 0x0400D767 RID: 55143
		GhostFast,
		// Token: 0x0400D768 RID: 55144
		Ghost1,
		// Token: 0x0400D769 RID: 55145
		Ghost2,
		// Token: 0x0400D76A RID: 55146
		Ghost3,
		// Token: 0x0400D76B RID: 55147
		Bokeh1,
		// Token: 0x0400D76C RID: 55148
		Bokeh2,
		// Token: 0x0400D76D RID: 55149
		Bokeh3
	}

	// Token: 0x0200245B RID: 9307
	// (Invoke) Token: 0x060113D5 RID: 70613
	public delegate void Delegate2(RenderTexture source, RenderTexture destination, float horizontalBlur, float verticalBlur, RenderTexture additiveTexture, UltimateBloom.BlurSampleCount sampleCount, Color tint, float intensity);
}
