using System;
using UnityEngine;

// Token: 0x02000081 RID: 129
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Posterize")]
public class CC_Posterize : CC_Base
{
	// Token: 0x06000357 RID: 855 RVA: 0x00177A66 File Offset: 0x00175C66
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(CC_Posterize.int_0, (float)this.levels);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x0400024B RID: 587
	[Range(2f, 255f)]
	public int levels = 4;

	// Token: 0x0400024C RID: 588
	private static readonly int int_0 = Shader.PropertyToID("_Levels");
}
