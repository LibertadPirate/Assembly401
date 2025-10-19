using System;
using UnityEngine;

// Token: 0x020008AA RID: 2218
public class DynamicStencilShadow : StencilShadow
{
	// Token: 0x17000ACD RID: 2765
	// (get) Token: 0x0600484A RID: 18506 RVA: 0x001A7EAA File Offset: 0x001A60AA
	// (set) Token: 0x0600484B RID: 18507 RVA: 0x001A7EB7 File Offset: 0x001A60B7
	public override Bounds Bounds
	{
		get
		{
			return base.Renderer.bounds;
		}
		set
		{
		}
	}
}
