using System;
using UnityEngine;

// Token: 0x0200007B RID: 123
[ExecuteInEditMode]
[AddComponentMenu("Colorful/LED")]
public class CC_Led : CC_Base
{
	// Token: 0x06000341 RID: 833 RVA: 0x001778A8 File Offset: 0x00175AA8
	public override void Start()
	{
		base.Start();
		this.m_Camera = base.GetComponent<Camera>();
	}

	// Token: 0x06000342 RID: 834 RVA: 0x002748D8 File Offset: 0x00272AD8
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		int num = this.mode;
		if (num != 0)
		{
			if (num != 1)
			{
			}
			base.material.SetFloat(CC_Led.int_0, (float)this.m_Camera.pixelWidth / this.scale);
		}
		else
		{
			base.material.SetFloat(CC_Led.int_0, this.scale);
		}
		base.material.SetFloat(CC_Led.int_1, this.automaticRatio ? ((float)this.m_Camera.pixelWidth / (float)this.m_Camera.pixelHeight) : this.ratio);
		base.material.SetFloat(CC_Led.int_2, this.brightness);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000215 RID: 533
	[Range(1f, 255f)]
	public float scale = 80f;

	// Token: 0x04000216 RID: 534
	[Range(0f, 10f)]
	public float brightness = 1f;

	// Token: 0x04000217 RID: 535
	public bool automaticRatio;

	// Token: 0x04000218 RID: 536
	public float ratio = 1f;

	// Token: 0x04000219 RID: 537
	public int mode;

	// Token: 0x0400021A RID: 538
	protected Camera m_Camera;

	// Token: 0x0400021B RID: 539
	private static readonly int int_0 = Shader.PropertyToID("_Scale");

	// Token: 0x0400021C RID: 540
	private static readonly int int_1 = Shader.PropertyToID("_Ratio");

	// Token: 0x0400021D RID: 541
	private static readonly int int_2 = Shader.PropertyToID("_Brightness");
}
