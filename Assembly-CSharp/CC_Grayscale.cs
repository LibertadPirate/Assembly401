using System;
using UnityEngine;

// Token: 0x02000076 RID: 118
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Grayscale")]
public class CC_Grayscale : CC_Base
{
	// Token: 0x0600032A RID: 810 RVA: 0x0027444C File Offset: 0x0027264C
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.amount == 0f)
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		base.material.SetVector(CC_Grayscale.int_0, new Vector4(this.redLuminance, this.greenLuminance, this.blueLuminance, this.amount));
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x040001E2 RID: 482
	[Range(0f, 1f)]
	public float redLuminance = 0.299f;

	// Token: 0x040001E3 RID: 483
	[Range(0f, 1f)]
	public float greenLuminance = 0.587f;

	// Token: 0x040001E4 RID: 484
	[Range(0f, 1f)]
	public float blueLuminance = 0.114f;

	// Token: 0x040001E5 RID: 485
	[Range(0f, 1f)]
	public float amount = 1f;

	// Token: 0x040001E6 RID: 486
	private static readonly int int_0 = Shader.PropertyToID("_Data");
}
