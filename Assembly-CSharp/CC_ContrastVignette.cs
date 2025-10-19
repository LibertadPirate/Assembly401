using System;
using UnityEngine;

// Token: 0x0200006E RID: 110
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Contrast Vignette")]
public class CC_ContrastVignette : CC_Base
{
	// Token: 0x0600030B RID: 779 RVA: 0x00273C78 File Offset: 0x00271E78
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		base.material.SetVector(CC_ContrastVignette.int_0, new Vector4(this.sharpness * 0.01f, this.darkness * 0.02f, this.contrast * 0.01f, this.edge * 0.01f));
		base.material.SetVector(CC_ContrastVignette.int_1, new Vector4(this.redCoeff, this.greenCoeff, this.blueCoeff, 1f));
		base.material.SetVector(CC_ContrastVignette.int_2, this.center);
		Graphics.Blit(source, destination, base.material);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x040001A1 RID: 417
	public Vector2 center = new Vector2(0.5f, 0.5f);

	// Token: 0x040001A2 RID: 418
	[Range(-100f, 100f)]
	public float sharpness = 32f;

	// Token: 0x040001A3 RID: 419
	[Range(0f, 100f)]
	public float darkness = 28f;

	// Token: 0x040001A4 RID: 420
	[Range(0f, 200f)]
	public float contrast = 20f;

	// Token: 0x040001A5 RID: 421
	[Range(0f, 1f)]
	public float redCoeff = 0.5f;

	// Token: 0x040001A6 RID: 422
	[Range(0f, 1f)]
	public float greenCoeff = 0.5f;

	// Token: 0x040001A7 RID: 423
	[Range(0f, 1f)]
	public float blueCoeff = 0.5f;

	// Token: 0x040001A8 RID: 424
	[Range(0f, 200f)]
	public float edge;

	// Token: 0x040001A9 RID: 425
	private static readonly int int_0 = Shader.PropertyToID("_Data");

	// Token: 0x040001AA RID: 426
	private static readonly int int_1 = Shader.PropertyToID("_Coeffs");

	// Token: 0x040001AB RID: 427
	private static readonly int int_2 = Shader.PropertyToID("_Center");
}
