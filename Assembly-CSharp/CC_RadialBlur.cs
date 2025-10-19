using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000082 RID: 130
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Radial Blur")]
public class CC_RadialBlur : CC_Base
{
	// Token: 0x0600035A RID: 858 RVA: 0x00274E50 File Offset: 0x00273050
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		if (this.amount == 0f)
		{
			GClass860.BlitOrCopy(source, destination);
			if (this._ssaaPropagator != null)
			{
				this._ssaaPropagator.ReleaseSourceDestination(source, destination);
			}
			return;
		}
		base.material.SetFloat(CC_RadialBlur.int_0, this.amount);
		base.material.SetVector(CC_RadialBlur.int_1, this.center);
		base.material.SetFloat(CC_RadialBlur.int_2, (float)this.samples);
		DebugGraphics.Blit(source, destination, base.material, this.quality);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x0400024D RID: 589
	[Range(0f, 1f)]
	public float amount = 0.1f;

	// Token: 0x0400024E RID: 590
	[Range(2f, 24f)]
	public int samples = 10;

	// Token: 0x0400024F RID: 591
	public Vector2 center = new Vector2(0.5f, 0.5f);

	// Token: 0x04000250 RID: 592
	public int quality = 1;

	// Token: 0x04000251 RID: 593
	private static readonly int int_0 = Shader.PropertyToID("_Amount");

	// Token: 0x04000252 RID: 594
	private static readonly int int_1 = Shader.PropertyToID("_Center");

	// Token: 0x04000253 RID: 595
	private static readonly int int_2 = Shader.PropertyToID("_Samples");
}
