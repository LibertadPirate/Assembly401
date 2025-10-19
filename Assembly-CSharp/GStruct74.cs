using System;
using MultiFlare;
using UnityEngine;

// Token: 0x020009AA RID: 2474
public struct GStruct74
{
	// Token: 0x0600511A RID: 20762 RVA: 0x003CAA84 File Offset: 0x003C8C84
	public GStruct74(MultiFlare.Flare flare, int lightIndex, Rect uv)
	{
		this.LightIndex = lightIndex;
		this.Scale = flare.Scale;
		this.Alpha = flare.Alpha;
		this.MinDist = flare.MinDist;
		this.MaxDist = flare.MaxDist;
		this.MinScale = flare.MinScale;
		this.MaxScale = flare.MaxScale;
		this.MinAlpha = flare.MinAlpha;
		this.MaxAlpha = flare.MaxAlpha;
		this.Color = flare.Color;
		this.Uv = uv;
	}

	// Token: 0x040047B3 RID: 18355
	public int LightIndex;

	// Token: 0x040047B4 RID: 18356
	public Vector2 Scale;

	// Token: 0x040047B5 RID: 18357
	public float Alpha;

	// Token: 0x040047B6 RID: 18358
	public float MinDist;

	// Token: 0x040047B7 RID: 18359
	public float MaxDist;

	// Token: 0x040047B8 RID: 18360
	public float MinScale;

	// Token: 0x040047B9 RID: 18361
	public float MaxScale;

	// Token: 0x040047BA RID: 18362
	public float MinAlpha;

	// Token: 0x040047BB RID: 18363
	public float MaxAlpha;

	// Token: 0x040047BC RID: 18364
	public Color Color;

	// Token: 0x040047BD RID: 18365
	public Rect Uv;
}
