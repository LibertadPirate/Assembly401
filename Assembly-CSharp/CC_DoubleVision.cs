using System;
using UnityEngine;

// Token: 0x02000071 RID: 113
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Double Vision")]
public class CC_DoubleVision : CC_Base
{
	// Token: 0x06000315 RID: 789 RVA: 0x00273FF0 File Offset: 0x002721F0
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		if (this.amount == 0f)
		{
			GClass860.BlitOrCopy(source, destination);
			if (this._ssaaPropagator != null)
			{
				this._ssaaPropagator.ReleaseSourceDestination(source, destination);
			}
			return;
		}
		base.material.SetVector(CC_DoubleVision.int_0, new Vector2(this.displace.x / (float)Screen.width, this.displace.y / (float)Screen.height));
		base.material.SetFloat(CC_DoubleVision.int_1, this.amount);
		Graphics.Blit(source, destination, base.material);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x040001C1 RID: 449
	public Vector2 displace = new Vector2(0.7f, 0f);

	// Token: 0x040001C2 RID: 450
	[Range(0f, 1f)]
	public float amount = 1f;

	// Token: 0x040001C3 RID: 451
	private static readonly int int_0 = Shader.PropertyToID("_Displace");

	// Token: 0x040001C4 RID: 452
	private static readonly int int_1 = Shader.PropertyToID("_Amount");
}
