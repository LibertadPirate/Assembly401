using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000070 RID: 112
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Cross Stitch")]
public class CC_CrossStitch : CC_Base
{
	// Token: 0x06000311 RID: 785 RVA: 0x001774F4 File Offset: 0x001756F4
	public override void Start()
	{
		base.Start();
		this.m_Camera = base.GetComponent<Camera>();
		this.m_SSAA = base.GetComponent<SSAA>();
	}

	// Token: 0x06000312 RID: 786 RVA: 0x00273F14 File Offset: 0x00272114
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(CC_CrossStitch.int_0, (float)this.size);
		base.material.SetFloat(CC_CrossStitch.int_1, this.brightness);
		int num = this.invert ? 1 : 0;
		if (this.pixelize)
		{
			int num2 = this.m_SSAA ? this.m_SSAA.GetInputWidth() : this.m_Camera.pixelWidth;
			int num3 = this.m_SSAA ? this.m_SSAA.GetInputHeight() : this.m_Camera.pixelHeight;
			num += 2;
			base.material.SetFloat(CC_CrossStitch.int_2, (float)(num2 / this.size));
			base.material.SetFloat(CC_CrossStitch.int_3, (float)(num2 / num3));
		}
		DebugGraphics.Blit(source, destination, base.material, num);
	}

	// Token: 0x040001B7 RID: 439
	[Range(1f, 128f)]
	public int size = 8;

	// Token: 0x040001B8 RID: 440
	public float brightness = 1.5f;

	// Token: 0x040001B9 RID: 441
	public bool invert;

	// Token: 0x040001BA RID: 442
	public bool pixelize = true;

	// Token: 0x040001BB RID: 443
	protected Camera m_Camera;

	// Token: 0x040001BC RID: 444
	protected SSAA m_SSAA;

	// Token: 0x040001BD RID: 445
	private static readonly int int_0 = Shader.PropertyToID("_StitchSize");

	// Token: 0x040001BE RID: 446
	private static readonly int int_1 = Shader.PropertyToID("_Brightness");

	// Token: 0x040001BF RID: 447
	private static readonly int int_2 = Shader.PropertyToID("_Scale");

	// Token: 0x040001C0 RID: 448
	private static readonly int int_3 = Shader.PropertyToID("_Ratio");
}
