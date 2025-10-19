using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000089 RID: 137
[ExecuteInEditMode]
[AddComponentMenu("Colorful/White Balance")]
public class CC_WhiteBalance : CC_Base
{
	// Token: 0x06000372 RID: 882 RVA: 0x00177C61 File Offset: 0x00175E61
	public virtual void Reset()
	{
		this.white = (CC_Base.IsLinear() ? new Color(0.72974f, 0.72974f, 0.72974f) : new Color(0.5f, 0.5f, 0.5f));
	}

	// Token: 0x06000373 RID: 883 RVA: 0x00177C9A File Offset: 0x00175E9A
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetColor(CC_WhiteBalance.int_0, this.white);
		DebugGraphics.Blit(source, destination, base.material, this.mode);
	}

	// Token: 0x04000289 RID: 649
	public Color white = new Color(0.5f, 0.5f, 0.5f);

	// Token: 0x0400028A RID: 650
	public int mode = 1;

	// Token: 0x0400028B RID: 651
	private static readonly int int_0 = Shader.PropertyToID("_White");
}
