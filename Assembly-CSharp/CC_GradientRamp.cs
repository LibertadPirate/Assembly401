using System;
using UnityEngine;

// Token: 0x02000075 RID: 117
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Gradient Ramp")]
public class CC_GradientRamp : CC_Base
{
	// Token: 0x06000327 RID: 807 RVA: 0x002743E0 File Offset: 0x002725E0
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!(this.rampTexture == null))
		{
			if (this.amount != 0f)
			{
				base.material.SetTexture(CC_GradientRamp.int_0, this.rampTexture);
				base.material.SetFloat(CC_GradientRamp.int_1, this.amount);
				Graphics.Blit(source, destination, base.material);
				return;
			}
		}
		Graphics.Blit(source, destination);
	}

	// Token: 0x040001DE RID: 478
	public Texture rampTexture;

	// Token: 0x040001DF RID: 479
	[Range(0f, 1f)]
	public float amount = 1f;

	// Token: 0x040001E0 RID: 480
	private static readonly int int_0 = Shader.PropertyToID("_RampTex");

	// Token: 0x040001E1 RID: 481
	private static readonly int int_1 = Shader.PropertyToID("_Amount");
}
