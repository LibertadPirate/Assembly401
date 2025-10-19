using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000066 RID: 102
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Analog TV")]
public class CC_AnalogTV : CC_Base
{
	// Token: 0x060002ED RID: 749 RVA: 0x00177225 File Offset: 0x00175425
	public virtual void Update()
	{
		if (this.autoPhase)
		{
			this.phase += Time.deltaTime * 0.25f;
		}
	}

	// Token: 0x060002EE RID: 750 RVA: 0x00273584 File Offset: 0x00271784
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(CC_AnalogTV.int_0, this.phase);
		base.material.SetFloat(CC_AnalogTV.int_1, this.noiseIntensity);
		base.material.SetFloat(CC_AnalogTV.int_2, this.scanlinesIntensity);
		base.material.SetFloat(CC_AnalogTV.int_3, (float)((int)this.scanlinesCount));
		base.material.SetFloat(CC_AnalogTV.int_4, this.scanlinesOffset);
		base.material.SetFloat(CC_AnalogTV.int_5, this.distortion);
		base.material.SetFloat(CC_AnalogTV.int_6, this.cubicDistortion);
		base.material.SetFloat(CC_AnalogTV.int_7, this.scale);
		DebugGraphics.Blit(source, destination, base.material, this.grayscale ? 1 : 0);
	}

	// Token: 0x0400015F RID: 351
	public bool autoPhase = true;

	// Token: 0x04000160 RID: 352
	public float phase = 0.5f;

	// Token: 0x04000161 RID: 353
	public bool grayscale;

	// Token: 0x04000162 RID: 354
	[Range(0f, 1f)]
	public float noiseIntensity = 0.5f;

	// Token: 0x04000163 RID: 355
	[Range(0f, 10f)]
	public float scanlinesIntensity = 2f;

	// Token: 0x04000164 RID: 356
	[Range(0f, 4096f)]
	public float scanlinesCount = 768f;

	// Token: 0x04000165 RID: 357
	public float scanlinesOffset;

	// Token: 0x04000166 RID: 358
	[Range(-2f, 2f)]
	public float distortion = 0.2f;

	// Token: 0x04000167 RID: 359
	[Range(-2f, 2f)]
	public float cubicDistortion = 0.6f;

	// Token: 0x04000168 RID: 360
	[Range(0.01f, 2f)]
	public float scale = 0.8f;

	// Token: 0x04000169 RID: 361
	private static readonly int int_0 = Shader.PropertyToID("_Phase");

	// Token: 0x0400016A RID: 362
	private static readonly int int_1 = Shader.PropertyToID("_NoiseIntensity");

	// Token: 0x0400016B RID: 363
	private static readonly int int_2 = Shader.PropertyToID("_ScanlinesIntensity");

	// Token: 0x0400016C RID: 364
	private static readonly int int_3 = Shader.PropertyToID("_ScanlinesCount");

	// Token: 0x0400016D RID: 365
	private static readonly int int_4 = Shader.PropertyToID("_ScanlinesOffset");

	// Token: 0x0400016E RID: 366
	private static readonly int int_5 = Shader.PropertyToID("_Distortion");

	// Token: 0x0400016F RID: 367
	private static readonly int int_6 = Shader.PropertyToID("_CubicDistortion");

	// Token: 0x04000170 RID: 368
	private static readonly int int_7 = Shader.PropertyToID("_Scale");
}
