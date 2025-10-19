using System;
using EFT.BlitDebug;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x020008A1 RID: 2209
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/HBAO")]
[RequireComponent(typeof(Camera))]
public class HBAO : HBAO_Core
{
	// Token: 0x060047DA RID: 18394 RVA: 0x001A7AB3 File Offset: 0x001A5CB3
	public override void OnEnable()
	{
		this.commandBuffer_0 = new CommandBuffer();
		this.commandBuffer_0.name = "HBAO";
		base.OnEnable();
		this.method_3();
	}

	// Token: 0x060047DB RID: 18395 RVA: 0x00393DF8 File Offset: 0x00391FF8
	public override void OnDisable()
	{
		base.OnDisable();
		if (this.renderTexture_3 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_3);
		}
		if (this.renderTexture_4 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_4);
		}
		CommandBuffer commandBuffer = this.commandBuffer_0;
		if (commandBuffer != null)
		{
			commandBuffer.Dispose();
		}
		this.commandBuffer_0 = null;
	}

	// Token: 0x060047DC RID: 18396 RVA: 0x00393E58 File Offset: 0x00392058
	[ImageEffectOpaque]
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.hbaoShader == null || this._hbaoCamera == null)
		{
			Shader.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, Texture2D.whiteTexture);
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		this._hbaoCamera.depthTextureMode |= DepthTextureMode.Depth;
		if (base.aoSettings.perPixelNormals == HBAO_Core.PerPixelNormals.Camera)
		{
			this._hbaoCamera.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
		this.CheckParameters();
		this.UpdateShaderProperties();
		base.UpdateShaderKeywords();
		if (this.method_2())
		{
			this.method_3();
		}
		if (base.generalSettings.deinterleaving == HBAO_Core.Deinterleaving._2x)
		{
			this.method_5(source, destination);
			return;
		}
		if (base.generalSettings.deinterleaving == HBAO_Core.Deinterleaving._4x)
		{
			this.method_6(source, destination);
			return;
		}
		this.method_4(source, destination);
	}

	// Token: 0x060047DD RID: 18397 RVA: 0x00393F28 File Offset: 0x00392128
	public bool method_2()
	{
		if (!(this.renderTexture_3 == null) && !(this.renderTexture_4 == null))
		{
			if (this.renderTexture_4.width == this._renderTarget.width)
			{
				if (this.renderTexture_4.height == this._renderTarget.height)
				{
					if (this.renderTexture_3.width == this._renderTarget.fullWidth / this._renderTarget.downsamplingFactor)
					{
						if (this.renderTexture_3.height == this._renderTarget.fullHeight / this._renderTarget.downsamplingFactor)
						{
							return false;
						}
					}
					return true;
				}
			}
			return true;
		}
		return true;
	}

	// Token: 0x060047DE RID: 18398 RVA: 0x00393FDC File Offset: 0x003921DC
	public void method_3()
	{
		if (this._renderTarget == null)
		{
			return;
		}
		if (this.renderTexture_4 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_4);
		}
		this.renderTexture_4 = new RenderTexture(this._renderTarget.fullWidth, this._renderTarget.fullHeight, 0);
		if (this.renderTexture_3 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_3);
		}
		if (this._renderTarget.downsamplingFactor == 0)
		{
			return;
		}
		this.renderTexture_3 = new RenderTexture(this._renderTarget.fullWidth / this._renderTarget.downsamplingFactor, this._renderTarget.fullHeight / this._renderTarget.downsamplingFactor, 0);
	}

	// Token: 0x060047DF RID: 18399 RVA: 0x00394090 File Offset: 0x00392290
	public void method_4(RenderTexture source, RenderTexture destination)
	{
		if (this.useTriangleBlit)
		{
			this.commandBuffer_0.Clear();
			RenderTexture renderTexture = null;
			RenderTexture active = RenderTexture.active;
			this.commandBuffer_0.SetRenderTarget(this.renderTexture_3);
			this.commandBuffer_0.ClearRenderTarget(false, true, Color.white);
			this.commandBuffer_0.SetRenderTarget(active);
			this.commandBuffer_0.BlitFullscreenTriangle(source, this.renderTexture_3, this._hbaoMaterial, base.GetAoPass(), null, false, null);
			if (base.blurSettings.amount != HBAO_Core.Blur.None)
			{
				renderTexture = RenderTexture.GetTemporary(this._renderTarget.fullWidth / this._renderTarget.downsamplingFactor / this._renderTarget.blurDownsamplingFactor, this._renderTarget.fullHeight / this._renderTarget.downsamplingFactor / this._renderTarget.blurDownsamplingFactor);
				this.commandBuffer_0.BlitFullscreenTriangle(this.renderTexture_3, renderTexture, this._hbaoMaterial, base.GetBlurXPass(), null, false, null);
				this.commandBuffer_0.BlitFullscreenTriangle(renderTexture, this.renderTexture_3, this._hbaoMaterial, base.GetBlurYPass(), null, false, null);
			}
			this._hbaoMaterial.SetTexture(HBAO_Core.ShaderProperties.hbaoTex, this.renderTexture_3);
			Shader.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, this.renderTexture_3);
			this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this._hbaoMaterial, base.GetFinalPass(), null, false, null);
			Graphics.ExecuteCommandBuffer(this.commandBuffer_0);
			if (renderTexture != null)
			{
				RenderTexture.ReleaseTemporary(renderTexture);
				return;
			}
		}
		else
		{
			RenderTexture active2 = RenderTexture.active;
			RenderTexture.active = this.renderTexture_3;
			GL.Clear(false, true, Color.white);
			RenderTexture.active = active2;
			DebugGraphics.Blit(source, this.renderTexture_3, this._hbaoMaterial, base.GetAoPass());
			if (base.blurSettings.amount != HBAO_Core.Blur.None)
			{
				RenderTexture temporary = RenderTexture.GetTemporary(this._renderTarget.fullWidth / this._renderTarget.downsamplingFactor / this._renderTarget.blurDownsamplingFactor, this._renderTarget.fullHeight / this._renderTarget.downsamplingFactor / this._renderTarget.blurDownsamplingFactor);
				DebugGraphics.Blit(this.renderTexture_3, temporary, this._hbaoMaterial, base.GetBlurXPass());
				this.renderTexture_3.DiscardContents();
				DebugGraphics.Blit(temporary, this.renderTexture_3, this._hbaoMaterial, base.GetBlurYPass());
				RenderTexture.ReleaseTemporary(temporary);
			}
			this._hbaoMaterial.SetTexture(HBAO_Core.ShaderProperties.hbaoTex, this.renderTexture_3);
			Shader.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, this.renderTexture_3);
			DebugGraphics.Blit(source, destination, this._hbaoMaterial, base.GetFinalPass());
		}
	}

	// Token: 0x060047E0 RID: 18400 RVA: 0x00394358 File Offset: 0x00392558
	public void method_5(RenderTexture source, RenderTexture destination)
	{
		RenderTexture active = RenderTexture.active;
		for (int i = 0; i < 4; i++)
		{
			this.renderTexture_0[i] = RenderTexture.GetTemporary(this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, RenderTextureFormat.RFloat);
			this.renderTexture_1[i] = RenderTexture.GetTemporary(this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, RenderTextureFormat.ARGB2101010);
			this.renderTexture_2[i] = RenderTexture.GetTemporary(this._renderTarget.layerWidth, this._renderTarget.layerHeight);
			this.renderBuffer_0[0][i] = this.renderTexture_0[i].colorBuffer;
			this.renderBuffer_1[0][i] = this.renderTexture_1[i].colorBuffer;
			RenderTexture.active = this.renderTexture_2[i];
			GL.Clear(false, true, Color.white);
		}
		this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.deinterleavingOffset[0], new Vector2(0f, 0f));
		this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.deinterleavingOffset[1], new Vector2(1f, 0f));
		this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.deinterleavingOffset[2], new Vector2(0f, 1f));
		this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.deinterleavingOffset[3], new Vector2(1f, 1f));
		Graphics.SetRenderTarget(this.renderBuffer_0[0], this.renderTexture_0[0].depthBuffer);
		this._hbaoMaterial.SetPass(10);
		Graphics.DrawMeshNow(this.quadMesh, Matrix4x4.identity);
		Graphics.SetRenderTarget(this.renderBuffer_1[0], this.renderTexture_1[0].depthBuffer);
		this._hbaoMaterial.SetPass(12);
		Graphics.DrawMeshNow(this.quadMesh, Matrix4x4.identity);
		RenderTexture.active = active;
		for (int j = 0; j < 4; j++)
		{
			this._hbaoMaterial.SetTexture(HBAO_Core.ShaderProperties.depthTex, this.renderTexture_0[j]);
			this._hbaoMaterial.SetTexture(HBAO_Core.ShaderProperties.normalsTex, this.renderTexture_1[j]);
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.jitter, this._jitter[j]);
			DebugGraphics.Blit(source, this.renderTexture_2[j], this._hbaoMaterial, base.GetAoDeinterleavedPass());
			this.renderTexture_0[j].DiscardContents();
			this.renderTexture_1[j].DiscardContents();
		}
		RenderTexture temporary = RenderTexture.GetTemporary(this._renderTarget.fullWidth, this._renderTarget.fullHeight);
		for (int k = 0; k < 4; k++)
		{
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.layerOffset, new Vector2((float)((k & 1) * this._renderTarget.layerWidth), (float)((k >> 1) * this._renderTarget.layerHeight)));
			DebugGraphics.Blit(this.renderTexture_2[k], temporary, this._hbaoMaterial, 14);
			RenderTexture.ReleaseTemporary(this.renderTexture_2[k]);
			RenderTexture.ReleaseTemporary(this.renderTexture_1[k]);
			RenderTexture.ReleaseTemporary(this.renderTexture_0[k]);
		}
		DebugGraphics.Blit(temporary, this.renderTexture_4, this._hbaoMaterial, 15);
		temporary.DiscardContents();
		if (base.blurSettings.amount != HBAO_Core.Blur.None)
		{
			if (base.blurSettings.downsample)
			{
				RenderTexture temporary2 = RenderTexture.GetTemporary(this._renderTarget.fullWidth / this._renderTarget.blurDownsamplingFactor, this._renderTarget.fullHeight / this._renderTarget.blurDownsamplingFactor);
				DebugGraphics.Blit(this.renderTexture_4, temporary2, this._hbaoMaterial, base.GetBlurXPass());
				this.renderTexture_4.DiscardContents();
				DebugGraphics.Blit(temporary2, this.renderTexture_4, this._hbaoMaterial, base.GetBlurYPass());
				RenderTexture.ReleaseTemporary(temporary2);
			}
			else
			{
				DebugGraphics.Blit(this.renderTexture_4, temporary, this._hbaoMaterial, base.GetBlurXPass());
				this.renderTexture_4.DiscardContents();
				DebugGraphics.Blit(temporary, this.renderTexture_4, this._hbaoMaterial, base.GetBlurYPass());
			}
		}
		RenderTexture.ReleaseTemporary(temporary);
		this._hbaoMaterial.SetTexture(HBAO_Core.ShaderProperties.hbaoTex, this.renderTexture_4);
		Shader.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, this.renderTexture_4);
		DebugGraphics.Blit(source, destination, this._hbaoMaterial, base.GetFinalPass());
	}

	// Token: 0x060047E1 RID: 18401 RVA: 0x003947B8 File Offset: 0x003929B8
	public void method_6(RenderTexture source, RenderTexture destination)
	{
		RenderTexture active = RenderTexture.active;
		for (int i = 0; i < 16; i++)
		{
			this.renderTexture_0[i] = RenderTexture.GetTemporary(this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, RenderTextureFormat.RFloat);
			this.renderTexture_1[i] = RenderTexture.GetTemporary(this._renderTarget.layerWidth, this._renderTarget.layerHeight, 0, RenderTextureFormat.ARGB2101010);
			this.renderTexture_2[i] = RenderTexture.GetTemporary(this._renderTarget.layerWidth, this._renderTarget.layerHeight);
			RenderTexture.active = this.renderTexture_2[i];
			GL.Clear(false, true, Color.white);
		}
		for (int j = 0; j < 4; j++)
		{
			for (int k = 0; k < 4; k++)
			{
				this.renderBuffer_0[j][k] = this.renderTexture_0[k + 4 * j].colorBuffer;
				this.renderBuffer_1[j][k] = this.renderTexture_1[k + 4 * j].colorBuffer;
			}
		}
		for (int l = 0; l < 4; l++)
		{
			int num = (l & 1) << 1;
			int num2 = l >> 1 << 1;
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.deinterleavingOffset[0], new Vector2((float)num, (float)num2));
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.deinterleavingOffset[1], new Vector2((float)(num + 1), (float)num2));
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.deinterleavingOffset[2], new Vector2((float)num, (float)(num2 + 1)));
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.deinterleavingOffset[3], new Vector2((float)(num + 1), (float)(num2 + 1)));
			Graphics.SetRenderTarget(this.renderBuffer_0[l], this.renderTexture_0[4 * l].depthBuffer);
			this._hbaoMaterial.SetPass(11);
			Graphics.DrawMeshNow(this.quadMesh, Matrix4x4.identity);
			Graphics.SetRenderTarget(this.renderBuffer_1[l], this.renderTexture_1[4 * l].depthBuffer);
			this._hbaoMaterial.SetPass(13);
			Graphics.DrawMeshNow(this.quadMesh, Matrix4x4.identity);
		}
		RenderTexture.active = active;
		for (int m = 0; m < 16; m++)
		{
			this._hbaoMaterial.SetTexture(HBAO_Core.ShaderProperties.depthTex, this.renderTexture_0[m]);
			this._hbaoMaterial.SetTexture(HBAO_Core.ShaderProperties.normalsTex, this.renderTexture_1[m]);
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.jitter, this._jitter[m]);
			DebugGraphics.Blit(source, this.renderTexture_2[m], this._hbaoMaterial, base.GetAoDeinterleavedPass());
			this.renderTexture_0[m].DiscardContents();
			this.renderTexture_1[m].DiscardContents();
		}
		RenderTexture temporary = RenderTexture.GetTemporary(this._renderTarget.fullWidth, this._renderTarget.fullHeight);
		for (int n = 0; n < 16; n++)
		{
			this._hbaoMaterial.SetVector(HBAO_Core.ShaderProperties.layerOffset, new Vector2((float)(((n & 1) + ((n & 7) >> 2 << 1)) * this._renderTarget.layerWidth), (float)((((n & 3) >> 1) + (n >> 3 << 1)) * this._renderTarget.layerHeight)));
			DebugGraphics.Blit(this.renderTexture_2[n], temporary, this._hbaoMaterial, 14);
			RenderTexture.ReleaseTemporary(this.renderTexture_2[n]);
			RenderTexture.ReleaseTemporary(this.renderTexture_1[n]);
			RenderTexture.ReleaseTemporary(this.renderTexture_0[n]);
		}
		DebugGraphics.Blit(temporary, this.renderTexture_4, this._hbaoMaterial, 16);
		temporary.DiscardContents();
		if (base.blurSettings.amount != HBAO_Core.Blur.None)
		{
			if (base.blurSettings.downsample)
			{
				RenderTexture temporary2 = RenderTexture.GetTemporary(this._renderTarget.fullWidth / this._renderTarget.blurDownsamplingFactor, this._renderTarget.fullHeight / this._renderTarget.blurDownsamplingFactor);
				DebugGraphics.Blit(this.renderTexture_4, temporary2, this._hbaoMaterial, base.GetBlurXPass());
				this.renderTexture_4.DiscardContents();
				DebugGraphics.Blit(temporary2, this.renderTexture_4, this._hbaoMaterial, base.GetBlurYPass());
				RenderTexture.ReleaseTemporary(temporary2);
			}
			else
			{
				DebugGraphics.Blit(this.renderTexture_4, temporary, this._hbaoMaterial, base.GetBlurXPass());
				this.renderTexture_4.DiscardContents();
				DebugGraphics.Blit(temporary, this.renderTexture_4, this._hbaoMaterial, base.GetBlurYPass());
			}
		}
		RenderTexture.ReleaseTemporary(temporary);
		this._hbaoMaterial.SetTexture(HBAO_Core.ShaderProperties.hbaoTex, this.renderTexture_4);
		Shader.SetGlobalTexture(HBAO_Core.ShaderProperties.hbaoTex, this.renderTexture_4);
		DebugGraphics.Blit(source, destination, this._hbaoMaterial, base.GetFinalPass());
	}

	// Token: 0x04003D2C RID: 15660
	private RenderTexture[] renderTexture_0 = new RenderTexture[16];

	// Token: 0x04003D2D RID: 15661
	private RenderTexture[] renderTexture_1 = new RenderTexture[16];

	// Token: 0x04003D2E RID: 15662
	private RenderTexture[] renderTexture_2 = new RenderTexture[16];

	// Token: 0x04003D2F RID: 15663
	private RenderBuffer[][] renderBuffer_0 = new RenderBuffer[][]
	{
		new RenderBuffer[4],
		new RenderBuffer[4],
		new RenderBuffer[4],
		new RenderBuffer[4]
	};

	// Token: 0x04003D30 RID: 15664
	private RenderBuffer[][] renderBuffer_1 = new RenderBuffer[][]
	{
		new RenderBuffer[4],
		new RenderBuffer[4],
		new RenderBuffer[4],
		new RenderBuffer[4]
	};

	// Token: 0x04003D31 RID: 15665
	private RenderTexture renderTexture_3;

	// Token: 0x04003D32 RID: 15666
	private RenderTexture renderTexture_4;

	// Token: 0x04003D33 RID: 15667
	private CommandBuffer commandBuffer_0;

	// Token: 0x04003D34 RID: 15668
	public bool useTriangleBlit = true;
}
