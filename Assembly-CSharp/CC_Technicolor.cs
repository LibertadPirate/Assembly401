using System;
using UnityEngine;

// Token: 0x02000085 RID: 133
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Technicolor")]
public class CC_Technicolor : CC_Base
{
	// Token: 0x06000367 RID: 871 RVA: 0x00275464 File Offset: 0x00273664
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		base.material.SetFloat(CC_Technicolor.int_0, 8f - this.exposure);
		base.material.SetVector(CC_Technicolor.int_1, Vector3.one - this.balance);
		base.material.SetFloat(CC_Technicolor.int_2, this.amount);
		Graphics.Blit(source, destination, base.material);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x04000275 RID: 629
	[Range(0f, 8f)]
	public float exposure = 4f;

	// Token: 0x04000276 RID: 630
	public Vector3 balance = new Vector3(0.25f, 0.25f, 0.25f);

	// Token: 0x04000277 RID: 631
	[Range(0f, 1f)]
	public float amount = 0.5f;

	// Token: 0x04000278 RID: 632
	private static readonly int int_0 = Shader.PropertyToID("_Exposure");

	// Token: 0x04000279 RID: 633
	private static readonly int int_1 = Shader.PropertyToID("_Balance");

	// Token: 0x0400027A RID: 634
	private static readonly int int_2 = Shader.PropertyToID("_Amount");
}
