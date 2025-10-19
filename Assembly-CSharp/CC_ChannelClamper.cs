using System;
using UnityEngine;

// Token: 0x0200006B RID: 107
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Channel Clamper")]
public class CC_ChannelClamper : CC_Base
{
	// Token: 0x06000302 RID: 770 RVA: 0x00273994 File Offset: 0x00271B94
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetVector(CC_ChannelClamper.int_0, this.red);
		base.material.SetVector(CC_ChannelClamper.int_1, this.green);
		base.material.SetVector(CC_ChannelClamper.int_2, this.blue);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000183 RID: 387
	public Vector2 red = new Vector2(0f, 1f);

	// Token: 0x04000184 RID: 388
	public Vector2 green = new Vector2(0f, 1f);

	// Token: 0x04000185 RID: 389
	public Vector2 blue = new Vector2(0f, 1f);

	// Token: 0x04000186 RID: 390
	private static readonly int int_0 = Shader.PropertyToID("_RedClamp");

	// Token: 0x04000187 RID: 391
	private static readonly int int_1 = Shader.PropertyToID("_GreenClamp");

	// Token: 0x04000188 RID: 392
	private static readonly int int_2 = Shader.PropertyToID("_BlueClamp");
}
