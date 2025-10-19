using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x020008A3 RID: 2211
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/HBAO Integrated")]
[RequireComponent(typeof(Camera))]
public class HBAO_Integrated : HBAO_Core
{
	// Token: 0x060047FF RID: 18431 RVA: 0x001A7B6E File Offset: 0x001A5D6E
	public override void OnEnable()
	{
		base.OnEnable();
		if (this.commandBuffer_0 == null)
		{
			this.commandBuffer_0 = new CommandBuffer();
			this.commandBuffer_0.name = "HBAO";
		}
		this.bool_3 = true;
	}

	// Token: 0x06004800 RID: 18432 RVA: 0x001A7BA0 File Offset: 0x001A5DA0
	public override void OnDisable()
	{
		this.method_6();
		base.OnDisable();
	}

	// Token: 0x06004801 RID: 18433 RVA: 0x00395DF0 File Offset: 0x00393FF0
	public override void CheckParameters()
	{
		base.CheckParameters();
		CameraEvent cameraEvent = this.method_7();
		if (cameraEvent != CameraEvent.BeforeImageEffectsOpaque && !base.IsDeferredShading())
		{
			HBAO_Core.GeneralSettings generalSettings = base.generalSettings;
			generalSettings.integrationStage = HBAO_Core.IntegrationStage.BeforeImageEffectsOpaque;
			base.generalSettings = generalSettings;
		}
		if (cameraEvent == CameraEvent.BeforeImageEffectsOpaque && base.aoSettings.perPixelNormals == HBAO_Core.PerPixelNormals.GBuffer)
		{
			HBAO_Core.AOSettings aoSettings = base.aoSettings;
			aoSettings.perPixelNormals = HBAO_Core.PerPixelNormals.Camera;
			base.aoSettings = aoSettings;
			return;
		}
		if (cameraEvent != CameraEvent.BeforeImageEffectsOpaque && base.aoSettings.perPixelNormals == HBAO_Core.PerPixelNormals.Camera)
		{
			HBAO_Core.AOSettings aoSettings2 = base.aoSettings;
			aoSettings2.perPixelNormals = HBAO_Core.PerPixelNormals.GBuffer;
			base.aoSettings = aoSettings2;
		}
	}

	// Token: 0x06004802 RID: 18434 RVA: 0x00395E80 File Offset: 0x00394080
	public void OnPreRender()
	{
		if (!(this.hbaoShader == null) && !(this._hbaoCamera == null))
		{
			this._hbaoCamera.depthTextureMode |= DepthTextureMode.Depth;
			if (base.aoSettings.perPixelNormals == HBAO_Core.PerPixelNormals.Camera)
			{
				this._hbaoCamera.depthTextureMode |= DepthTextureMode.DepthNormals;
			}
			this.CheckParameters();
			this.UpdateShaderProperties();
			base.UpdateShaderKeywords();
			bool flag = false;
			if (this.integrationStage_0 != base.generalSettings.integrationStage || this.resolution_0 != base.generalSettings.resolution || this.displayMode_0 != base.generalSettings.displayMode || this.renderingPath_0 != this._renderTarget.renderingPath || this.bool_0 != this._renderTarget.hdr || this.int_2 != this._renderTarget.fullWidth || this.int_3 != this._renderTarget.fullHeight || this.quality_1 != base.generalSettings.quality || this.deinterleaving_0 != base.generalSettings.deinterleaving || this.bool_1 != base.aoSettings.useMultiBounce || this.bool_2 != base.colorBleedingSettings.enabled || this.blur_0 != base.blurSettings.amount)
			{
				this.integrationStage_0 = base.generalSettings.integrationStage;
				this.resolution_0 = base.generalSettings.resolution;
				this.displayMode_0 = base.generalSettings.displayMode;
				this.renderingPath_0 = this._renderTarget.renderingPath;
				this.bool_0 = this._renderTarget.hdr;
				this.int_2 = this._renderTarget.fullWidth;
				this.int_3 = this._renderTarget.fullHeight;
				this.quality_1 = base.generalSettings.quality;
				this.deinterleaving_0 = base.generalSettings.deinterleaving;
				this.bool_1 = base.aoSettings.useMultiBounce;
				this.bool_2 = base.colorBleedingSettings.enabled;
				this.blur_0 = base.blurSettings.amount;
				flag = true;
			}
			if (flag || this.bool_3)
			{
				this.method_6();
				CameraEvent cameraEvent = this.method_7();
				if (base.generalSettings.deinterleaving == HBAO_Core.Deinterleaving._2x)
				{
					this.method_3(cameraEvent);
				}
				else if (base.generalSettings.deinterleaving == HBAO_Core.Deinterleaving._4x)
				{
					this.method_4(cameraEvent);
				}
				else
				{
					this.method_2(cameraEvent);
				}
				this._hbaoCamera.AddCommandBuffer(cameraEvent, this.commandBuffer_0);
				this.bool_3 = false;
			}
			return;
		}
		Shader.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, Texture2D.whiteTexture);
	}

	// Token: 0x06004803 RID: 18435 RVA: 0x00396134 File Offset: 0x00394334
	public void method_2(CameraEvent cameraEvent)
	{
		RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.mainTex);
		RenderTargetIdentifier renderTargetIdentifier2 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.hbaoTex);
		this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.hbaoTex, this._renderTarget.fullWidth / this._renderTarget.downsamplingFactor, this._renderTarget.fullHeight / this._renderTarget.downsamplingFactor);
		this.commandBuffer_0.SetRenderTarget(renderTargetIdentifier2);
		this.commandBuffer_0.ClearRenderTarget(false, true, Color.white);
		this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, renderTargetIdentifier2, this._hbaoMaterial, base.GetAoPass());
		if (base.blurSettings.amount != HBAO_Core.Blur.None)
		{
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mainTex, this._renderTarget.fullWidth / this._renderTarget.downsamplingFactor / this._renderTarget.blurDownsamplingFactor, this._renderTarget.fullHeight / this._renderTarget.downsamplingFactor / this._renderTarget.blurDownsamplingFactor);
			this.commandBuffer_0.Blit(renderTargetIdentifier2, renderTargetIdentifier, this._hbaoMaterial, base.GetBlurXPass());
			this.commandBuffer_0.Blit(renderTargetIdentifier, renderTargetIdentifier2, this._hbaoMaterial, base.GetBlurYPass());
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mainTex);
		}
		this.commandBuffer_0.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, renderTargetIdentifier2);
		this.method_5(cameraEvent);
		this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.hbaoTex);
	}

	// Token: 0x06004804 RID: 18436 RVA: 0x003962A4 File Offset: 0x003944A4
	public void method_3(CameraEvent cameraEvent)
	{
		RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.mainTex);
		RenderTargetIdentifier renderTargetIdentifier2 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.hbaoTex);
		RenderTargetIdentifier[] array = new RenderTargetIdentifier[]
		{
			HBAO_Core.ShaderProperties.mrtDepthTex[0],
			HBAO_Core.ShaderProperties.mrtDepthTex[1],
			HBAO_Core.ShaderProperties.mrtDepthTex[2],
			HBAO_Core.ShaderProperties.mrtDepthTex[3]
		};
		RenderTargetIdentifier[] array2 = new RenderTargetIdentifier[]
		{
			HBAO_Core.ShaderProperties.mrtNrmTex[0],
			HBAO_Core.ShaderProperties.mrtNrmTex[1],
			HBAO_Core.ShaderProperties.mrtNrmTex[2],
			HBAO_Core.ShaderProperties.mrtNrmTex[3]
		};
		RenderTargetIdentifier[] array3 = new RenderTargetIdentifier[]
		{
			HBAO_Core.ShaderProperties.mrtHBAOTex[0],
			HBAO_Core.ShaderProperties.mrtHBAOTex[1],
			HBAO_Core.ShaderProperties.mrtHBAOTex[2],
			HBAO_Core.ShaderProperties.mrtHBAOTex[3]
		};
		for (int i = 0; i < 4; i++)
		{
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mrtDepthTex[i], this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, FilterMode.Point, RenderTextureFormat.RFloat);
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mrtNrmTex[i], this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mrtHBAOTex[i], this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
		}
		this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.deinterleavingOffset[0], new Vector2(0f, 0f));
		this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.deinterleavingOffset[1], new Vector2(1f, 0f));
		this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.deinterleavingOffset[2], new Vector2(0f, 1f));
		this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.deinterleavingOffset[3], new Vector2(1f, 1f));
		this.commandBuffer_0.SetRenderTarget(array, array[0]);
		this.commandBuffer_0.DrawMesh(this.quadMesh, Matrix4x4.identity, this._hbaoMaterial, 0, 10);
		this.commandBuffer_0.SetRenderTarget(array2, array2[0]);
		this.commandBuffer_0.DrawMesh(this.quadMesh, Matrix4x4.identity, this._hbaoMaterial, 0, 12);
		for (int j = 0; j < 4; j++)
		{
			this.commandBuffer_0.SetGlobalTexture(HBAO_Core.ShaderProperties.depthTex, array[j]);
			this.commandBuffer_0.SetGlobalTexture(HBAO_Core.ShaderProperties.normalsTex, array2[j]);
			this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.jitter, this._jitter[j]);
			this.commandBuffer_0.SetRenderTarget(array3[j]);
			this.commandBuffer_0.ClearRenderTarget(false, true, Color.white);
			this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, array3[j], this._hbaoMaterial, base.GetAoDeinterleavedPass());
		}
		this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mainTex, this._renderTarget.fullWidth, this._renderTarget.fullHeight);
		for (int k = 0; k < 4; k++)
		{
			this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.layerOffset, new Vector2((float)((k & 1) * this._renderTarget.layerWidth), (float)((k >> 1) * this._renderTarget.layerHeight)));
			this.commandBuffer_0.Blit(array3[k], renderTargetIdentifier, this._hbaoMaterial, 14);
		}
		this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.hbaoTex, this._renderTarget.fullWidth, this._renderTarget.fullHeight);
		this.commandBuffer_0.Blit(renderTargetIdentifier, renderTargetIdentifier2, this._hbaoMaterial, 15);
		if (base.blurSettings.amount != HBAO_Core.Blur.None)
		{
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mainTex);
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mainTex, this._renderTarget.fullWidth / this._renderTarget.blurDownsamplingFactor, this._renderTarget.fullHeight / this._renderTarget.blurDownsamplingFactor);
			this.commandBuffer_0.Blit(renderTargetIdentifier2, renderTargetIdentifier, this._hbaoMaterial, base.GetBlurXPass());
			this.commandBuffer_0.Blit(renderTargetIdentifier, renderTargetIdentifier2, this._hbaoMaterial, base.GetBlurYPass());
		}
		this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mainTex);
		for (int l = 0; l < 4; l++)
		{
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mrtHBAOTex[l]);
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mrtNrmTex[l]);
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mrtDepthTex[l]);
		}
		this.commandBuffer_0.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, renderTargetIdentifier2);
		this.method_5(cameraEvent);
		this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.hbaoTex);
	}

	// Token: 0x06004805 RID: 18437 RVA: 0x003967E8 File Offset: 0x003949E8
	public void method_4(CameraEvent cameraEvent)
	{
		RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.mainTex);
		RenderTargetIdentifier renderTargetIdentifier2 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.hbaoTex);
		RenderTargetIdentifier[] array = new RenderTargetIdentifier[16];
		RenderTargetIdentifier[] array2 = new RenderTargetIdentifier[16];
		RenderTargetIdentifier[] array3 = new RenderTargetIdentifier[16];
		for (int i = 0; i < 16; i++)
		{
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mrtDepthTex[i], this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, FilterMode.Point, RenderTextureFormat.RFloat);
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mrtNrmTex[i], this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mrtHBAOTex[i], this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
			array[i] = HBAO_Core.ShaderProperties.mrtDepthTex[i];
			array2[i] = HBAO_Core.ShaderProperties.mrtNrmTex[i];
			array3[i] = HBAO_Core.ShaderProperties.mrtHBAOTex[i];
		}
		for (int j = 0; j < 4; j++)
		{
			int num = (j & 1) << 1;
			int num2 = j >> 1 << 1;
			this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.deinterleavingOffset[0], new Vector2((float)num, (float)num2));
			this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.deinterleavingOffset[1], new Vector2((float)(num + 1), (float)num2));
			this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.deinterleavingOffset[2], new Vector2((float)num, (float)(num2 + 1)));
			this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.deinterleavingOffset[3], new Vector2((float)(num + 1), (float)(num2 + 1)));
			RenderTargetIdentifier[] array4 = new RenderTargetIdentifier[]
			{
				array[j << 2],
				array[(j << 2) + 1],
				array[(j << 2) + 2],
				array[(j << 2) + 3]
			};
			RenderTargetIdentifier[] array5 = new RenderTargetIdentifier[]
			{
				array2[j << 2],
				array2[(j << 2) + 1],
				array2[(j << 2) + 2],
				array2[(j << 2) + 3]
			};
			this.commandBuffer_0.SetRenderTarget(array4, array4[0]);
			this.commandBuffer_0.DrawMesh(this.quadMesh, Matrix4x4.identity, this._hbaoMaterial, 0, 11);
			this.commandBuffer_0.SetRenderTarget(array5, array5[0]);
			this.commandBuffer_0.DrawMesh(this.quadMesh, Matrix4x4.identity, this._hbaoMaterial, 0, 13);
		}
		for (int k = 0; k < 16; k++)
		{
			this.commandBuffer_0.SetGlobalTexture(HBAO_Core.ShaderProperties.depthTex, array[k]);
			this.commandBuffer_0.SetGlobalTexture(HBAO_Core.ShaderProperties.normalsTex, array2[k]);
			this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.jitter, this._jitter[k]);
			this.commandBuffer_0.SetRenderTarget(array3[k]);
			this.commandBuffer_0.ClearRenderTarget(false, true, Color.white);
			this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, array3[k], this._hbaoMaterial, base.GetAoDeinterleavedPass());
		}
		this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mainTex, this._renderTarget.fullWidth, this._renderTarget.fullHeight);
		for (int l = 0; l < 16; l++)
		{
			this.commandBuffer_0.SetGlobalVector(HBAO_Core.ShaderProperties.layerOffset, new Vector2((float)(((l & 1) + ((l & 7) >> 2 << 1)) * this._renderTarget.layerWidth), (float)((((l & 3) >> 1) + (l >> 3 << 1)) * this._renderTarget.layerHeight)));
			this.commandBuffer_0.Blit(array3[l], renderTargetIdentifier, this._hbaoMaterial, 14);
		}
		this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.hbaoTex, this._renderTarget.fullWidth, this._renderTarget.fullHeight);
		this.commandBuffer_0.Blit(renderTargetIdentifier, renderTargetIdentifier2, this._hbaoMaterial, 16);
		if (base.blurSettings.amount != HBAO_Core.Blur.None)
		{
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mainTex);
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mainTex, this._renderTarget.fullWidth / this._renderTarget.blurDownsamplingFactor, this._renderTarget.fullHeight / this._renderTarget.blurDownsamplingFactor);
			this.commandBuffer_0.Blit(renderTargetIdentifier2, renderTargetIdentifier, this._hbaoMaterial, base.GetBlurXPass());
			this.commandBuffer_0.Blit(renderTargetIdentifier, renderTargetIdentifier2, this._hbaoMaterial, base.GetBlurYPass());
		}
		this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mainTex);
		for (int m = 0; m < 16; m++)
		{
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mrtHBAOTex[m]);
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mrtNrmTex[m]);
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mrtDepthTex[m]);
		}
		this.commandBuffer_0.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, renderTargetIdentifier2);
		this.method_5(cameraEvent);
		this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.hbaoTex);
	}

	// Token: 0x06004806 RID: 18438 RVA: 0x00396D68 File Offset: 0x00394F68
	public void method_5(CameraEvent cameraEvent)
	{
		if (base.generalSettings.displayMode == HBAO_Core.DisplayMode.Normal)
		{
			if (cameraEvent == CameraEvent.BeforeReflections)
			{
				RenderTargetIdentifier[] colors = new RenderTargetIdentifier[]
				{
					BuiltinRenderTextureType.GBuffer0,
					this._renderTarget.hdr ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3
				};
				if (this._renderTarget.hdr)
				{
					RenderTargetIdentifier dest = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt3Tex);
					this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, dest);
					this.commandBuffer_0.SetRenderTarget(colors, BuiltinRenderTextureType.CameraTarget);
					this.commandBuffer_0.DrawMesh(this.quadMesh, Matrix4x4.identity, this._hbaoMaterial, 0, 37);
					if (base.colorBleedingSettings.enabled)
					{
						this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, 42);
					}
					this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex);
				}
				else
				{
					RenderTargetIdentifier dest2 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt0Tex);
					RenderTargetIdentifier dest3 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt3Tex);
					this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt0Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RenderTextureFormat.ARGB32);
					this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RenderTextureFormat.ARGB2101010);
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.GBuffer0, dest2);
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.GBuffer3, dest3);
					this.commandBuffer_0.SetRenderTarget(colors, BuiltinRenderTextureType.GBuffer3);
					this.commandBuffer_0.DrawMesh(this.quadMesh, Matrix4x4.identity, this._hbaoMaterial, 0, 36);
					this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex);
					this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt0Tex);
				}
			}
			if (cameraEvent == CameraEvent.AfterLighting)
			{
				if (!this._renderTarget.hdr)
				{
					RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt3Tex);
					this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.GBuffer3, renderTargetIdentifier);
					this.commandBuffer_0.Blit(renderTargetIdentifier, BuiltinRenderTextureType.GBuffer3, this._hbaoMaterial, this.bool_1 ? 39 : 38);
					this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex);
					return;
				}
				if (this.bool_1)
				{
					RenderTargetIdentifier dest4 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt3Tex);
					this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, dest4);
				}
				this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, this.bool_1 ? 41 : 40);
				if (base.colorBleedingSettings.enabled)
				{
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, 42);
				}
				if (this.bool_1)
				{
					this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex);
					return;
				}
			}
			else if (cameraEvent == CameraEvent.BeforeImageEffectsOpaque)
			{
				if (this.bool_1)
				{
					RenderTargetIdentifier renderTargetIdentifier2 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt3Tex);
					this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, renderTargetIdentifier2);
					this.commandBuffer_0.Blit(renderTargetIdentifier2, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, 41);
				}
				else
				{
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, 40);
				}
				if (base.colorBleedingSettings.enabled)
				{
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, 42);
				}
				if (this.bool_1)
				{
					this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex);
					return;
				}
			}
		}
		else if (base.generalSettings.displayMode == HBAO_Core.DisplayMode.AOOnly)
		{
			if (this.bool_1)
			{
				RenderTargetIdentifier dest5 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt3Tex);
				this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
				this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, dest5);
			}
			RenderTargetIdentifier renderTargetIdentifier3 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.mainTex);
			this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mainTex, this._renderTarget.width, this._renderTarget.height);
			this.commandBuffer_0.SetRenderTarget(renderTargetIdentifier3);
			this.commandBuffer_0.ClearRenderTarget(false, true, Color.white);
			this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, renderTargetIdentifier3, this._hbaoMaterial, this.bool_1 ? 41 : 40);
			this.commandBuffer_0.Blit(renderTargetIdentifier3, BuiltinRenderTextureType.CameraTarget);
			this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mainTex);
			if (this.bool_1)
			{
				this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex);
				return;
			}
		}
		else
		{
			if (base.generalSettings.displayMode == HBAO_Core.DisplayMode.ColorBleedingOnly)
			{
				RenderTargetIdentifier renderTargetIdentifier4 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.mainTex);
				this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.mainTex, this._renderTarget.width, this._renderTarget.height);
				this.commandBuffer_0.SetRenderTarget(renderTargetIdentifier4);
				this.commandBuffer_0.ClearRenderTarget(false, true, Color.black);
				this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, renderTargetIdentifier4, this._hbaoMaterial, 42);
				this.commandBuffer_0.Blit(renderTargetIdentifier4, BuiltinRenderTextureType.CameraTarget);
				this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.mainTex);
				return;
			}
			if (base.generalSettings.displayMode == HBAO_Core.DisplayMode.SplitWithAOAndAOOnly)
			{
				if (this.bool_1)
				{
					RenderTargetIdentifier dest6 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt3Tex);
					this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, dest6);
				}
				this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, this.bool_1 ? 41 : 40);
				this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, this.bool_1 ? 44 : 43);
				if (this.bool_1)
				{
					this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex);
					return;
				}
			}
			else if (base.generalSettings.displayMode == HBAO_Core.DisplayMode.SplitWithoutAOAndAOOnly)
			{
				if (this.bool_1)
				{
					RenderTargetIdentifier dest7 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt3Tex);
					this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, dest7);
				}
				this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, this.bool_1 ? 44 : 43);
				if (this.bool_1)
				{
					this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex);
					return;
				}
			}
			else if (base.generalSettings.displayMode == HBAO_Core.DisplayMode.SplitWithoutAOAndWithAO)
			{
				if (this.bool_1)
				{
					RenderTargetIdentifier dest8 = new RenderTargetIdentifier(HBAO_Core.ShaderProperties.rt3Tex);
					this.commandBuffer_0.GetTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex, this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0, FilterMode.Point, RuntimeUtilities.defaultHDRRenderTextureFormat);
					this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, dest8);
				}
				this.commandBuffer_0.Blit(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget, this._hbaoMaterial, this.bool_1 ? 46 : 45);
				if (this.bool_1)
				{
					this.commandBuffer_0.ReleaseTemporaryRT(HBAO_Core.ShaderProperties.rt3Tex);
				}
			}
		}
	}

	// Token: 0x06004807 RID: 18439 RVA: 0x0039759C File Offset: 0x0039579C
	public void method_6()
	{
		if (this.commandBuffer_0 != null)
		{
			if (this._hbaoCamera != null)
			{
				this._hbaoCamera.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_0);
				this._hbaoCamera.RemoveCommandBuffer(CameraEvent.AfterLighting, this.commandBuffer_0);
				this._hbaoCamera.RemoveCommandBuffer(CameraEvent.BeforeReflections, this.commandBuffer_0);
			}
			this.commandBuffer_0.Clear();
		}
	}

	// Token: 0x06004808 RID: 18440 RVA: 0x00397604 File Offset: 0x00395804
	public CameraEvent method_7()
	{
		if (base.generalSettings.displayMode != HBAO_Core.DisplayMode.Normal)
		{
			return CameraEvent.BeforeImageEffectsOpaque;
		}
		switch (base.generalSettings.integrationStage)
		{
		default:
			return CameraEvent.BeforeImageEffectsOpaque;
		case HBAO_Core.IntegrationStage.AfterLighting:
			return CameraEvent.AfterLighting;
		case HBAO_Core.IntegrationStage.BeforeReflections:
			return CameraEvent.BeforeReflections;
		}
	}

	// Token: 0x04003D47 RID: 15687
	private CommandBuffer commandBuffer_0;

	// Token: 0x04003D48 RID: 15688
	private HBAO_Core.IntegrationStage integrationStage_0;

	// Token: 0x04003D49 RID: 15689
	private HBAO_Core.Resolution resolution_0;

	// Token: 0x04003D4A RID: 15690
	private HBAO_Core.DisplayMode displayMode_0;

	// Token: 0x04003D4B RID: 15691
	private RenderingPath renderingPath_0;

	// Token: 0x04003D4C RID: 15692
	private bool bool_0;

	// Token: 0x04003D4D RID: 15693
	private int int_2;

	// Token: 0x04003D4E RID: 15694
	private int int_3;

	// Token: 0x04003D4F RID: 15695
	private HBAO_Core.Quality quality_1;

	// Token: 0x04003D50 RID: 15696
	private HBAO_Core.Deinterleaving deinterleaving_0;

	// Token: 0x04003D51 RID: 15697
	private bool bool_1;

	// Token: 0x04003D52 RID: 15698
	private bool bool_2;

	// Token: 0x04003D53 RID: 15699
	private HBAO_Core.Blur blur_0;

	// Token: 0x04003D54 RID: 15700
	private bool bool_3;
}
