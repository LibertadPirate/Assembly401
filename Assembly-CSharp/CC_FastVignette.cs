using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000072 RID: 114
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Fast Vignette")]
public class CC_FastVignette : CC_Base
{
	// Token: 0x06000318 RID: 792 RVA: 0x002740DC File Offset: 0x002722DC
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		base.material.SetVector(CC_FastVignette.int_0, new Vector4(this.center.x, this.center.y, this.sharpness * 0.01f, this.darkness * 0.02f));
		DebugGraphics.Blit(source, destination, base.material, this.desaturate ? 1 : 0);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x040001C5 RID: 453
	public Vector2 center = new Vector2(0.5f, 0.5f);

	// Token: 0x040001C6 RID: 454
	[Range(-100f, 100f)]
	public float sharpness = 10f;

	// Token: 0x040001C7 RID: 455
	[Range(0f, 100f)]
	public float darkness = 30f;

	// Token: 0x040001C8 RID: 456
	public bool desaturate;

	// Token: 0x040001C9 RID: 457
	private static readonly int int_0 = Shader.PropertyToID("_Data");
}
