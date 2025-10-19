using System;
using UnityEngine;

// Token: 0x0200007E RID: 126
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Negative")]
public class CC_Negative : CC_Base
{
	// Token: 0x0600034D RID: 845 RVA: 0x00177964 File Offset: 0x00175B64
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.amount == 0f)
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		base.material.SetFloat(CC_Negative.int_0, this.amount);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x0400023E RID: 574
	[Range(0f, 1f)]
	public float amount = 1f;

	// Token: 0x0400023F RID: 575
	private static readonly int int_0 = Shader.PropertyToID("_Amount");
}
