using System;
using UnityEngine;

// Token: 0x0200006D RID: 109
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Channel Swapper")]
public class CC_ChannelSwapper : CC_Base
{
	// Token: 0x06000308 RID: 776 RVA: 0x00273B54 File Offset: 0x00271D54
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetVector(CC_ChannelSwapper.int_0, CC_ChannelSwapper.vector4_0[this.red]);
		base.material.SetVector(CC_ChannelSwapper.int_1, CC_ChannelSwapper.vector4_0[this.green]);
		base.material.SetVector(CC_ChannelSwapper.int_2, CC_ChannelSwapper.vector4_0[this.blue]);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x0400019A RID: 410
	public int red;

	// Token: 0x0400019B RID: 411
	public int green = 1;

	// Token: 0x0400019C RID: 412
	public int blue = 2;

	// Token: 0x0400019D RID: 413
	private static Vector4[] vector4_0 = new Vector4[]
	{
		new Vector4(1f, 0f, 0f, 0f),
		new Vector4(0f, 1f, 0f, 0f),
		new Vector4(0f, 0f, 1f, 0f)
	};

	// Token: 0x0400019E RID: 414
	private static readonly int int_0 = Shader.PropertyToID("_Red");

	// Token: 0x0400019F RID: 415
	private static readonly int int_1 = Shader.PropertyToID("_Green");

	// Token: 0x040001A0 RID: 416
	private static readonly int int_2 = Shader.PropertyToID("_Blue");
}
