using System;
using UnityEngine;

// Token: 0x020021DD RID: 8669
public abstract class GClass4079
{
	// Token: 0x06010C95 RID: 68757 RVA: 0x0022E857 File Offset: 0x0022CA57
	public static RenderTexture GetTemporary(RenderTexture renderTexture)
	{
		return RenderTexture.GetTemporary(renderTexture.width, renderTexture.height, renderTexture.depth, renderTexture.format);
	}
}
