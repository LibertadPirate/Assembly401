using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x0200007A RID: 122
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Kuwahara")]
public class CC_Kuwahara : CC_Base
{
	// Token: 0x0600033D RID: 829 RVA: 0x00177874 File Offset: 0x00175A74
	public override void Start()
	{
		base.Start();
		this.m_Camera = base.GetComponent<Camera>();
	}

	// Token: 0x0600033E RID: 830 RVA: 0x00274864 File Offset: 0x00272A64
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.radius = Mathf.Clamp(this.radius, 1, 4);
		base.material.SetVector(CC_Kuwahara.int_0, new Vector2(1f / (float)this.m_Camera.pixelWidth, 1f / (float)this.m_Camera.pixelHeight));
		DebugGraphics.Blit(source, destination, base.material, this.radius - 1);
	}

	// Token: 0x04000212 RID: 530
	[Range(1f, 4f)]
	public int radius = 3;

	// Token: 0x04000213 RID: 531
	protected Camera m_Camera;

	// Token: 0x04000214 RID: 532
	private static readonly int int_0 = Shader.PropertyToID("_TexelSize");
}
