using System;
using UnityEngine;

// Token: 0x0200006F RID: 111
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Convolution Matrix 3x3")]
public class CC_Convolution3x3 : CC_Base
{
	// Token: 0x0600030E RID: 782 RVA: 0x00273DD0 File Offset: 0x00271FD0
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(CC_Convolution3x3.int_0, 1f / (float)Screen.width);
		base.material.SetFloat(CC_Convolution3x3.int_1, 1f / (float)Screen.height);
		base.material.SetFloat(CC_Convolution3x3.int_2, this.amount);
		base.material.SetVector(CC_Convolution3x3.int_3, this.kernelTop / this.divisor);
		base.material.SetVector(CC_Convolution3x3.int_4, this.kernelMiddle / this.divisor);
		base.material.SetVector(CC_Convolution3x3.int_5, this.kernelBottom / this.divisor);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x040001AC RID: 428
	public Vector3 kernelTop = Vector3.zero;

	// Token: 0x040001AD RID: 429
	public Vector3 kernelMiddle = Vector3.up;

	// Token: 0x040001AE RID: 430
	public Vector3 kernelBottom = Vector3.zero;

	// Token: 0x040001AF RID: 431
	public float divisor = 1f;

	// Token: 0x040001B0 RID: 432
	[Range(0f, 1f)]
	public float amount = 1f;

	// Token: 0x040001B1 RID: 433
	private static readonly int int_0 = Shader.PropertyToID("_PX");

	// Token: 0x040001B2 RID: 434
	private static readonly int int_1 = Shader.PropertyToID("_PY");

	// Token: 0x040001B3 RID: 435
	private static readonly int int_2 = Shader.PropertyToID("_Amount");

	// Token: 0x040001B4 RID: 436
	private static readonly int int_3 = Shader.PropertyToID("_KernelT");

	// Token: 0x040001B5 RID: 437
	private static readonly int int_4 = Shader.PropertyToID("_KernelM");

	// Token: 0x040001B6 RID: 438
	private static readonly int int_5 = Shader.PropertyToID("_KernelB");
}
