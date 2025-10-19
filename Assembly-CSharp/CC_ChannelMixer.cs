using System;
using UnityEngine;

// Token: 0x0200006C RID: 108
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Channel Mixer")]
public class CC_ChannelMixer : CC_Base
{
	// Token: 0x06000305 RID: 773 RVA: 0x00273A54 File Offset: 0x00271C54
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetVector(CC_ChannelMixer.int_0, new Vector4(this.redR * 0.01f, this.greenR * 0.01f, this.blueR * 0.01f));
		base.material.SetVector(CC_ChannelMixer.int_1, new Vector4(this.redG * 0.01f, this.greenG * 0.01f, this.blueG * 0.01f));
		base.material.SetVector(CC_ChannelMixer.int_2, new Vector4(this.redB * 0.01f, this.greenB * 0.01f, this.blueB * 0.01f));
		base.material.SetVector(CC_ChannelMixer.int_3, new Vector4(this.constantR * 0.01f, this.constantG * 0.01f, this.constantB * 0.01f));
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000189 RID: 393
	[Range(-200f, 200f)]
	public float redR = 100f;

	// Token: 0x0400018A RID: 394
	[Range(-200f, 200f)]
	public float redG;

	// Token: 0x0400018B RID: 395
	[Range(-200f, 200f)]
	public float redB;

	// Token: 0x0400018C RID: 396
	[Range(-200f, 200f)]
	public float greenR;

	// Token: 0x0400018D RID: 397
	[Range(-200f, 200f)]
	public float greenG = 100f;

	// Token: 0x0400018E RID: 398
	[Range(-200f, 200f)]
	public float greenB;

	// Token: 0x0400018F RID: 399
	[Range(-200f, 200f)]
	public float blueR;

	// Token: 0x04000190 RID: 400
	[Range(-200f, 200f)]
	public float blueG;

	// Token: 0x04000191 RID: 401
	[Range(-200f, 200f)]
	public float blueB = 100f;

	// Token: 0x04000192 RID: 402
	[Range(-200f, 200f)]
	public float constantR;

	// Token: 0x04000193 RID: 403
	[Range(-200f, 200f)]
	public float constantG;

	// Token: 0x04000194 RID: 404
	[Range(-200f, 200f)]
	public float constantB;

	// Token: 0x04000195 RID: 405
	public int currentChannel;

	// Token: 0x04000196 RID: 406
	private static readonly int int_0 = Shader.PropertyToID("_Red");

	// Token: 0x04000197 RID: 407
	private static readonly int int_1 = Shader.PropertyToID("_Green");

	// Token: 0x04000198 RID: 408
	private static readonly int int_2 = Shader.PropertyToID("_Blue");

	// Token: 0x04000199 RID: 409
	private static readonly int int_3 = Shader.PropertyToID("_Constant");
}
