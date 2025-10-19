using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x0200007D RID: 125
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Lookup Filter (Color Grading)")]
public class CC_LookupFilter : CC_Base
{
	// Token: 0x0600034A RID: 842 RVA: 0x00274CF0 File Offset: 0x00272EF0
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.lookupTexture == null)
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		base.material.SetTexture(CC_LookupFilter.int_0, this.lookupTexture);
		base.material.SetFloat(CC_LookupFilter.int_1, this.amount);
		DebugGraphics.Blit(source, destination, base.material, CC_Base.IsLinear() ? 1 : 0);
	}

	// Token: 0x0400023A RID: 570
	public Texture lookupTexture;

	// Token: 0x0400023B RID: 571
	[Range(0f, 1f)]
	public float amount = 1f;

	// Token: 0x0400023C RID: 572
	private static readonly int int_0 = Shader.PropertyToID("_LookupTex");

	// Token: 0x0400023D RID: 573
	private static readonly int int_1 = Shader.PropertyToID("_Amount");
}
