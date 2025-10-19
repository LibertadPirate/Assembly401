using System;
using UnityEngine;

// Token: 0x0200007F RID: 127
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Photo Filter")]
public class CC_PhotoFilter : CC_Base
{
	// Token: 0x06000350 RID: 848 RVA: 0x00274D58 File Offset: 0x00272F58
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.density == 0f)
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		base.material.SetColor(CC_PhotoFilter.int_0, this.color);
		base.material.SetFloat(CC_PhotoFilter.int_1, this.density);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000240 RID: 576
	public Color color = new Color(1f, 0.5f, 0.2f, 1f);

	// Token: 0x04000241 RID: 577
	[Range(0f, 1f)]
	public float density = 0.35f;

	// Token: 0x04000242 RID: 578
	private static readonly int int_0 = Shader.PropertyToID("_RGB");

	// Token: 0x04000243 RID: 579
	private static readonly int int_1 = Shader.PropertyToID("_Density");
}
