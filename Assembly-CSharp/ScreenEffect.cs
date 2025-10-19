using System;
using UnityEngine;

// Token: 0x02000098 RID: 152
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Screen")]
public class ScreenEffect : ImageEffectBase
{
	// Token: 0x0600039B RID: 923 RVA: 0x00275C04 File Offset: 0x00273E04
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetTexture(ScreenEffect.int_0, this.textureRamp);
		base.material.SetFloat(ScreenEffect.int_1, this.desaturateAmount);
		base.material.SetVector(ScreenEffect.int_2, new Vector4(this.rampOffsetR, this.rampOffsetG, this.rampOffsetB, 0f));
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x040002ED RID: 749
	public float desaturateAmount;

	// Token: 0x040002EE RID: 750
	public Texture textureRamp;

	// Token: 0x040002EF RID: 751
	public float rampOffsetR;

	// Token: 0x040002F0 RID: 752
	public float rampOffsetG;

	// Token: 0x040002F1 RID: 753
	public float rampOffsetB;

	// Token: 0x040002F2 RID: 754
	private static readonly int int_0 = Shader.PropertyToID("_RampTex");

	// Token: 0x040002F3 RID: 755
	private static readonly int int_1 = Shader.PropertyToID("_Desat");

	// Token: 0x040002F4 RID: 756
	private static readonly int int_2 = Shader.PropertyToID("_RampOffset");
}
