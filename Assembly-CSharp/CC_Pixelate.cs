using System;
using UnityEngine;

// Token: 0x02000080 RID: 128
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Pixelate")]
public class CC_Pixelate : CC_Base
{
	// Token: 0x06000353 RID: 851 RVA: 0x00177A14 File Offset: 0x00175C14
	public override void Start()
	{
		base.Start();
		this.m_Camera = base.GetComponent<Camera>();
	}

	// Token: 0x06000354 RID: 852 RVA: 0x00274DB4 File Offset: 0x00272FB4
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		int num = this.mode;
		if (num != 0)
		{
			if (num != 1)
			{
			}
			base.material.SetFloat(CC_Pixelate.int_0, (float)this.m_Camera.pixelWidth / this.scale);
		}
		else
		{
			base.material.SetFloat(CC_Pixelate.int_0, this.scale);
		}
		base.material.SetFloat(CC_Pixelate.int_1, this.automaticRatio ? ((float)this.m_Camera.pixelWidth / (float)this.m_Camera.pixelHeight) : this.ratio);
		Graphics.Blit(source, destination, base.material);
	}

	// Token: 0x04000244 RID: 580
	[Range(1f, 1024f)]
	public float scale = 80f;

	// Token: 0x04000245 RID: 581
	public bool automaticRatio;

	// Token: 0x04000246 RID: 582
	public float ratio = 1f;

	// Token: 0x04000247 RID: 583
	public int mode;

	// Token: 0x04000248 RID: 584
	protected Camera m_Camera;

	// Token: 0x04000249 RID: 585
	private static readonly int int_0 = Shader.PropertyToID("_Scale");

	// Token: 0x0400024A RID: 586
	private static readonly int int_1 = Shader.PropertyToID("_Ratio");
}
