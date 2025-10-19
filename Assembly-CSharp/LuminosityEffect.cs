using System;
using UnityEngine;

// Token: 0x02000097 RID: 151
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Luminosity")]
public class LuminosityEffect : ImageEffectBase
{
	// Token: 0x06000398 RID: 920 RVA: 0x00275B90 File Offset: 0x00273D90
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetTexture(LuminosityEffect.int_0, this.textureRamp);
		base.material.SetFloat(LuminosityEffect.int_1, this.desaturateAmount);
		base.material.SetVector(LuminosityEffect.int_2, new Vector4(this.rampOffsetR, this.rampOffsetG, this.rampOffsetB, 0f));
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x040002E5 RID: 741
	public float desaturateAmount;

	// Token: 0x040002E6 RID: 742
	public Texture textureRamp;

	// Token: 0x040002E7 RID: 743
	public float rampOffsetR;

	// Token: 0x040002E8 RID: 744
	public float rampOffsetG;

	// Token: 0x040002E9 RID: 745
	public float rampOffsetB;

	// Token: 0x040002EA RID: 746
	private static readonly int int_0 = Shader.PropertyToID("_RampTex");

	// Token: 0x040002EB RID: 747
	private static readonly int int_1 = Shader.PropertyToID("_Desat");

	// Token: 0x040002EC RID: 748
	private static readonly int int_2 = Shader.PropertyToID("_RampOffset");
}
