using System;
using UnityEngine;

// Token: 0x020009B2 RID: 2482
public class GClass1026 : GClass1025
{
	// Token: 0x06005146 RID: 20806 RVA: 0x001AE325 File Offset: 0x001AC525
	public GClass1026(Camera camera) : base(camera)
	{
		this.Ssaa_0 = camera.GetComponent<SSAA>();
	}

	// Token: 0x06005147 RID: 20807 RVA: 0x001AE33A File Offset: 0x001AC53A
	public override void StartRendering()
	{
		base.StartRendering();
		if (!this.Ssaa_0)
		{
			return;
		}
		base.CommandBuffer_0.SetRenderTarget(this.Ssaa_0.GetRTIdentifier());
	}

	// Token: 0x040047DB RID: 18395
	[NonSerialized]
	public SSAA Ssaa_0;
}
