using System;
using UnityEngine;

// Token: 0x02000068 RID: 104
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Bleach Bypass")]
public class CC_BleachBypass : CC_Base
{
	// Token: 0x060002F7 RID: 759 RVA: 0x0027374C File Offset: 0x0027194C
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

	// Token: 0x060002F8 RID: 760 RVA: 0x001772F5 File Offset: 0x001754F5
	public virtual void OnRenderImageImpl(RenderTexture source, RenderTexture destination)
	{
		if (this.amount == 0f)
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		base.material.SetFloat(CC_BleachBypass.int_0, this.amount);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000174 RID: 372
	[Range(0f, 1f)]
	public float amount = 1f;

	// Token: 0x04000175 RID: 373
	private static readonly int int_0 = Shader.PropertyToID("_Amount");
}
