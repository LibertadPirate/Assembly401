using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000069 RID: 105
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Blend")]
public class CC_Blend : CC_Base
{
	// Token: 0x060002FB RID: 763 RVA: 0x002737A4 File Offset: 0x002719A4
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		if (!(this.texture == null))
		{
			if (this.amount != 0f)
			{
				base.material.SetTexture(CC_Blend.int_0, this.texture);
				base.material.SetFloat(CC_Blend.int_1, this.amount);
				DebugGraphics.Blit(source, destination, base.material, this.mode);
				if (this._ssaaPropagator != null)
				{
					this._ssaaPropagator.ReleaseSourceDestination(source, destination);
				}
				return;
			}
		}
		GClass860.BlitOrCopy(source, destination);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x04000176 RID: 374
	public Texture texture;

	// Token: 0x04000177 RID: 375
	[Range(0f, 1f)]
	public float amount = 1f;

	// Token: 0x04000178 RID: 376
	public int mode;

	// Token: 0x04000179 RID: 377
	private static readonly int int_0 = Shader.PropertyToID("_OverlayTex");

	// Token: 0x0400017A RID: 378
	private static readonly int int_1 = Shader.PropertyToID("_Amount");
}
