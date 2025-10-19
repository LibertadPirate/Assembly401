using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000087 RID: 135
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Vibrance")]
public class CC_Vibrance : CC_Base
{
	// Token: 0x0600036D RID: 877 RVA: 0x00275578 File Offset: 0x00273778
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.amount == 0f)
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		if (this.advanced)
		{
			base.material.SetFloat(CC_Vibrance.int_0, this.amount * 0.01f);
			base.material.SetVector(CC_Vibrance.int_1, new Vector3(this.redChannel, this.greenChannel, this.blueChannel));
			DebugGraphics.Blit(source, destination, base.material, 1);
			return;
		}
		base.material.SetFloat(CC_Vibrance.int_0, this.amount * 0.02f);
		DebugGraphics.Blit(source, destination, base.material, 0);
	}

	// Token: 0x04000280 RID: 640
	[Range(-100f, 100f)]
	public float amount;

	// Token: 0x04000281 RID: 641
	[Range(-5f, 5f)]
	public float redChannel = 1f;

	// Token: 0x04000282 RID: 642
	[Range(-5f, 5f)]
	public float greenChannel = 1f;

	// Token: 0x04000283 RID: 643
	[Range(-5f, 5f)]
	public float blueChannel = 1f;

	// Token: 0x04000284 RID: 644
	public bool advanced;

	// Token: 0x04000285 RID: 645
	private static readonly int int_0 = Shader.PropertyToID("_Amount");

	// Token: 0x04000286 RID: 646
	private static readonly int int_1 = Shader.PropertyToID("_Channels");
}
