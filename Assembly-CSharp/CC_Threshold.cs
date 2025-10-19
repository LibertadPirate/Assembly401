using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000086 RID: 134
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Threshold")]
public class CC_Threshold : CC_Base
{
	// Token: 0x0600036A RID: 874 RVA: 0x00275518 File Offset: 0x00273718
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(CC_Threshold.int_0, this.threshold / 255f);
		base.material.SetFloat(CC_Threshold.int_1, this.noiseRange / 255f);
		DebugGraphics.Blit(source, destination, base.material, this.useNoise ? 1 : 0);
	}

	// Token: 0x0400027B RID: 635
	[Range(1f, 255f)]
	public float threshold = 128f;

	// Token: 0x0400027C RID: 636
	[Range(0f, 128f)]
	public float noiseRange = 48f;

	// Token: 0x0400027D RID: 637
	public bool useNoise;

	// Token: 0x0400027E RID: 638
	private static readonly int int_0 = Shader.PropertyToID("_Threshold");

	// Token: 0x0400027F RID: 639
	private static readonly int int_1 = Shader.PropertyToID("_Range");
}
