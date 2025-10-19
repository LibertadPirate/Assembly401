using System;
using UnityEngine;

// Token: 0x02000078 RID: 120
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Hue Focus")]
public class CC_HueFocus : CC_Base
{
	// Token: 0x06000331 RID: 817 RVA: 0x00274540 File Offset: 0x00272740
	[ImageEffectTransformsToLDR]
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		float num = this.hue / 360f;
		float num2 = this.range / 180f;
		base.material.SetVector(CC_HueFocus.int_0, new Vector2(num - num2, num + num2));
		base.material.SetVector(CC_HueFocus.int_1, new Vector3(num, this.boost + 1f, this.amount));
		Graphics.Blit(source, destination, base.material);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x040001EE RID: 494
	[Range(0f, 360f)]
	public float hue;

	// Token: 0x040001EF RID: 495
	[Range(1f, 180f)]
	public float range = 30f;

	// Token: 0x040001F0 RID: 496
	[Range(0f, 1f)]
	public float boost = 0.5f;

	// Token: 0x040001F1 RID: 497
	[Range(0f, 1f)]
	public float amount = 1f;

	// Token: 0x040001F2 RID: 498
	private static readonly int int_0 = Shader.PropertyToID("_Range");

	// Token: 0x040001F3 RID: 499
	private static readonly int int_1 = Shader.PropertyToID("_Params");
}
