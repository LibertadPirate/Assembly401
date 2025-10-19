using System;
using UnityEngine;

// Token: 0x02000095 RID: 149
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Grayscale")]
public class GrayscaleEffect : ImageEffectBase
{
	// Token: 0x06000392 RID: 914 RVA: 0x00275AA8 File Offset: 0x00273CA8
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetTexture(GrayscaleEffect.int_0, this.textureRamp);
		base.material.SetFloat(GrayscaleEffect.int_1, this.intensity);
		base.material.SetVector(GrayscaleEffect.int_2, new Vector4(this.rampOffsetR, this.rampOffsetG, this.rampOffsetB, 0f));
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x040002D5 RID: 725
	public float intensity;

	// Token: 0x040002D6 RID: 726
	public Texture textureRamp;

	// Token: 0x040002D7 RID: 727
	public float rampOffsetR;

	// Token: 0x040002D8 RID: 728
	public float rampOffsetG;

	// Token: 0x040002D9 RID: 729
	public float rampOffsetB;

	// Token: 0x040002DA RID: 730
	private static readonly int int_0 = Shader.PropertyToID("_RampTex");

	// Token: 0x040002DB RID: 731
	private static readonly int int_1 = Shader.PropertyToID("_Desat");

	// Token: 0x040002DC RID: 732
	private static readonly int int_2 = Shader.PropertyToID("_RampOffset");
}
