using System;
using UnityEngine;

// Token: 0x0200006A RID: 106
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Brightness, Contrast, Gamma")]
public class CC_BrightnessContrastGamma : CC_Base
{
	// Token: 0x060002FE RID: 766 RVA: 0x00273880 File Offset: 0x00271A80
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		this.OnRenderImageImpl(source, destination);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x060002FF RID: 767 RVA: 0x002738D8 File Offset: 0x00271AD8
	public virtual void OnRenderImageImpl(RenderTexture source, RenderTexture destination)
	{
		if (this.brightness == 0f && this.contrast == 0f && this.gamma == 1f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetVector(CC_BrightnessContrastGamma.int_0, new Vector4((this.brightness + 100f) * 0.01f, (this.contrast + 100f) * 0.01f, 1f / this.gamma));
		base.material.SetVector(CC_BrightnessContrastGamma.int_1, new Vector4(this.redCoeff, this.greenCoeff, this.blueCoeff, 1f));
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x0400017B RID: 379
	[Range(-100f, 100f)]
	public float brightness;

	// Token: 0x0400017C RID: 380
	[Range(-100f, 100f)]
	public float contrast;

	// Token: 0x0400017D RID: 381
	[Range(0f, 1f)]
	public float redCoeff = 0.5f;

	// Token: 0x0400017E RID: 382
	[Range(0f, 1f)]
	public float greenCoeff = 0.5f;

	// Token: 0x0400017F RID: 383
	[Range(0f, 1f)]
	public float blueCoeff = 0.5f;

	// Token: 0x04000180 RID: 384
	[Range(0.1f, 9.9f)]
	public float gamma = 1f;

	// Token: 0x04000181 RID: 385
	private static readonly int int_0 = Shader.PropertyToID("_BCG");

	// Token: 0x04000182 RID: 386
	private static readonly int int_1 = Shader.PropertyToID("_Coeffs");
}
