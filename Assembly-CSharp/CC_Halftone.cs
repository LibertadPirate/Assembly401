using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000077 RID: 119
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Halftone")]
public class CC_Halftone : CC_Base
{
	// Token: 0x0600032D RID: 813 RVA: 0x0017779B File Offset: 0x0017599B
	public override void Start()
	{
		base.Start();
		this.m_Camera = base.GetComponent<Camera>();
	}

	// Token: 0x0600032E RID: 814 RVA: 0x002744A8 File Offset: 0x002726A8
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(CC_Halftone.int_0, this.density);
		base.material.SetFloat(CC_Halftone.int_1, this.m_Camera.aspect);
		int pass = 0;
		if (this.mode == 0)
		{
			if (this.antialiasing && this.showOriginal)
			{
				pass = 3;
			}
			else if (this.antialiasing)
			{
				pass = 1;
			}
			else if (this.showOriginal)
			{
				pass = 2;
			}
		}
		else if (this.mode == 1)
		{
			pass = (this.antialiasing ? 5 : 4);
		}
		DebugGraphics.Blit(source, destination, base.material, pass);
	}

	// Token: 0x040001E7 RID: 487
	[Range(0f, 512f)]
	public float density = 64f;

	// Token: 0x040001E8 RID: 488
	public int mode = 1;

	// Token: 0x040001E9 RID: 489
	public bool antialiasing = true;

	// Token: 0x040001EA RID: 490
	public bool showOriginal;

	// Token: 0x040001EB RID: 491
	protected Camera m_Camera;

	// Token: 0x040001EC RID: 492
	private static readonly int int_0 = Shader.PropertyToID("_Density");

	// Token: 0x040001ED RID: 493
	private static readonly int int_1 = Shader.PropertyToID("_AspectRatio");
}
