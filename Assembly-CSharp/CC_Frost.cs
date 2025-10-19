using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000073 RID: 115
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Frost")]
public class CC_Frost : CC_Base
{
	// Token: 0x0600031B RID: 795 RVA: 0x00274188 File Offset: 0x00272388
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.scale == 0f)
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		base.material.SetFloat(CC_Frost.int_0, this.scale);
		base.material.SetFloat(CC_Frost.int_1, this.sharpness * 0.01f);
		base.material.SetFloat(CC_Frost.int_2, this.darkness * 0.02f);
		DebugGraphics.Blit(source, destination, base.material, this.enableVignette ? 1 : 0);
	}

	// Token: 0x040001CA RID: 458
	[Range(0f, 16f)]
	public float scale = 1.2f;

	// Token: 0x040001CB RID: 459
	[Range(-100f, 100f)]
	public float sharpness = 40f;

	// Token: 0x040001CC RID: 460
	[Range(0f, 100f)]
	public float darkness = 35f;

	// Token: 0x040001CD RID: 461
	public bool enableVignette = true;

	// Token: 0x040001CE RID: 462
	private static readonly int int_0 = Shader.PropertyToID("_Scale");

	// Token: 0x040001CF RID: 463
	private static readonly int int_1 = Shader.PropertyToID("_Sharpness");

	// Token: 0x040001D0 RID: 464
	private static readonly int int_2 = Shader.PropertyToID("_Darkness");
}
