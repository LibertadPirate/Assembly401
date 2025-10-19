using System;
using UnityEngine;

// Token: 0x02000096 RID: 150
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Lighten")]
public class LightenEffect : ImageEffectBase
{
	// Token: 0x06000395 RID: 917 RVA: 0x00275B1C File Offset: 0x00273D1C
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetTexture(LightenEffect._rampTex, this.textureRamp);
		base.material.SetFloat(LightenEffect._desat, this.desaturateAmount);
		base.material.SetVector(LightenEffect._rampOffset, new Vector4(this.rampOffsetR, this.rampOffsetG, this.rampOffsetB, 0f));
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x040002DD RID: 733
	public float desaturateAmount;

	// Token: 0x040002DE RID: 734
	public Texture textureRamp;

	// Token: 0x040002DF RID: 735
	public float rampOffsetR;

	// Token: 0x040002E0 RID: 736
	public float rampOffsetG;

	// Token: 0x040002E1 RID: 737
	public float rampOffsetB;

	// Token: 0x040002E2 RID: 738
	private static readonly int _rampTex = Shader.PropertyToID("_RampTex");

	// Token: 0x040002E3 RID: 739
	private static readonly int _desat = Shader.PropertyToID("_Desat");

	// Token: 0x040002E4 RID: 740
	private static readonly int _rampOffset = Shader.PropertyToID("_RampOffset");
}
