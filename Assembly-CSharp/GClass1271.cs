using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C50 RID: 3152
public class GClass1271
{
	// Token: 0x17000E0E RID: 3598
	// (get) Token: 0x06006195 RID: 24981 RVA: 0x001B929B File Offset: 0x001B749B
	public int argsBufferOffset
	{
		get
		{
			if (this.renderers != null && this.renderers.Count != 0)
			{
				return this.renderers[0].argsBufferOffset;
			}
			return -1;
		}
	}

	// Token: 0x040056F7 RID: 22263
	public List<GClass1272> renderers;

	// Token: 0x040056F8 RID: 22264
	public ComputeBuffer transformationMatrixAppendBuffer;

	// Token: 0x040056F9 RID: 22265
	public ComputeBuffer shadowAppendBuffer;

	// Token: 0x040056FA RID: 22266
	public bool excludeBounds;

	// Token: 0x040056FB RID: 22267
	public RenderTexture transformationMatrixAppendTexture;

	// Token: 0x040056FC RID: 22268
	public RenderTexture shadowAppendTexture;
}
