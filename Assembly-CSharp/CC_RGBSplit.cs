using System;
using UnityEngine;

// Token: 0x02000083 RID: 131
[ExecuteInEditMode]
[AddComponentMenu("Colorful/RGB Split")]
public class CC_RGBSplit : CC_Base
{
	// Token: 0x0600035D RID: 861 RVA: 0x00274F38 File Offset: 0x00273138
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.amount == 0f)
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		base.material.SetFloat(CC_RGBSplit.int_0, this.amount * 0.001f);
		base.material.SetFloat(CC_RGBSplit.int_1, Mathf.Cos(this.angle));
		base.material.SetFloat(CC_RGBSplit.int_2, Mathf.Sin(this.angle));
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000254 RID: 596
	public float amount;

	// Token: 0x04000255 RID: 597
	public float angle;

	// Token: 0x04000256 RID: 598
	private static readonly int int_0 = Shader.PropertyToID("_RGBShiftAmount");

	// Token: 0x04000257 RID: 599
	private static readonly int int_1 = Shader.PropertyToID("_RGBShiftAngleCos");

	// Token: 0x04000258 RID: 600
	private static readonly int int_2 = Shader.PropertyToID("_RGBShiftAngleSin");
}
