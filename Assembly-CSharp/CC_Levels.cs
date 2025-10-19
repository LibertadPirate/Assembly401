using System;
using UnityEngine;

// Token: 0x0200007C RID: 124
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Levels")]
public class CC_Levels : CC_Base
{
	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06000345 RID: 837 RVA: 0x00177914 File Offset: 0x00175B14
	// (set) Token: 0x06000346 RID: 838 RVA: 0x00177921 File Offset: 0x00175B21
	public int mode
	{
		get
		{
			if (!this.isRGB)
			{
				return 0;
			}
			return 1;
		}
		set
		{
			this.isRGB = (value > 0);
		}
	}

	// Token: 0x06000347 RID: 839 RVA: 0x0027498C File Offset: 0x00272B8C
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!this.isRGB)
		{
			base.material.SetVector(CC_Levels.int_0, new Vector4(this.inputMinL / 255f, this.inputMinL / 255f, this.inputMinL / 255f, 1f));
			base.material.SetVector(CC_Levels.int_1, new Vector4(this.inputMaxL / 255f, this.inputMaxL / 255f, this.inputMaxL / 255f, 1f));
			base.material.SetVector(CC_Levels.int_2, new Vector4(this.inputGammaL, this.inputGammaL, this.inputGammaL, 1f));
			base.material.SetVector(CC_Levels.int_3, new Vector4(this.outputMinL / 255f, this.outputMinL / 255f, this.outputMinL / 255f, 1f));
			base.material.SetVector(CC_Levels.int_4, new Vector4(this.outputMaxL / 255f, this.outputMaxL / 255f, this.outputMaxL / 255f, 1f));
		}
		else
		{
			base.material.SetVector(CC_Levels.int_0, new Vector4(this.inputMinR / 255f, this.inputMinG / 255f, this.inputMinB / 255f, 1f));
			base.material.SetVector(CC_Levels.int_1, new Vector4(this.inputMaxR / 255f, this.inputMaxG / 255f, this.inputMaxB / 255f, 1f));
			base.material.SetVector(CC_Levels.int_2, new Vector4(this.inputGammaR, this.inputGammaG, this.inputGammaB, 1f));
			base.material.SetVector(CC_Levels.int_3, new Vector4(this.outputMinR / 255f, this.outputMinG / 255f, this.outputMinB / 255f, 1f));
			base.material.SetVector(CC_Levels.int_4, new Vector4(this.outputMaxR / 255f, this.outputMaxG / 255f, this.outputMaxB / 255f, 1f));
		}
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x0400021E RID: 542
	public bool isRGB;

	// Token: 0x0400021F RID: 543
	public float inputMinL;

	// Token: 0x04000220 RID: 544
	public float inputMaxL = 255f;

	// Token: 0x04000221 RID: 545
	public float inputGammaL = 1f;

	// Token: 0x04000222 RID: 546
	public float inputMinR;

	// Token: 0x04000223 RID: 547
	public float inputMaxR = 255f;

	// Token: 0x04000224 RID: 548
	public float inputGammaR = 1f;

	// Token: 0x04000225 RID: 549
	public float inputMinG;

	// Token: 0x04000226 RID: 550
	public float inputMaxG = 255f;

	// Token: 0x04000227 RID: 551
	public float inputGammaG = 1f;

	// Token: 0x04000228 RID: 552
	public float inputMinB;

	// Token: 0x04000229 RID: 553
	public float inputMaxB = 255f;

	// Token: 0x0400022A RID: 554
	public float inputGammaB = 1f;

	// Token: 0x0400022B RID: 555
	public float outputMinL;

	// Token: 0x0400022C RID: 556
	public float outputMaxL = 255f;

	// Token: 0x0400022D RID: 557
	public float outputMinR;

	// Token: 0x0400022E RID: 558
	public float outputMaxR = 255f;

	// Token: 0x0400022F RID: 559
	public float outputMinG;

	// Token: 0x04000230 RID: 560
	public float outputMaxG = 255f;

	// Token: 0x04000231 RID: 561
	public float outputMinB;

	// Token: 0x04000232 RID: 562
	public float outputMaxB = 255f;

	// Token: 0x04000233 RID: 563
	public int currentChannel;

	// Token: 0x04000234 RID: 564
	public bool logarithmic;

	// Token: 0x04000235 RID: 565
	private static readonly int int_0 = Shader.PropertyToID("_InputMin");

	// Token: 0x04000236 RID: 566
	private static readonly int int_1 = Shader.PropertyToID("_InputMax");

	// Token: 0x04000237 RID: 567
	private static readonly int int_2 = Shader.PropertyToID("_InputGamma");

	// Token: 0x04000238 RID: 568
	private static readonly int int_3 = Shader.PropertyToID("_OutputMin");

	// Token: 0x04000239 RID: 569
	private static readonly int int_4 = Shader.PropertyToID("_OutputMax");
}
