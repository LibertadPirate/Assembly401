using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C4A RID: 3146
public class GClass1259 : GClass1258
{
	// Token: 0x06006183 RID: 24963 RVA: 0x001B9201 File Offset: 0x001B7401
	public GClass1259(int coordX, int coordZ)
	{
		this.coordX = coordX;
		this.coordY = 0;
		this.coordZ = coordZ;
	}

	// Token: 0x040056A8 RID: 22184
	public Dictionary<int, Matrix4x4[]> detailInstanceList;

	// Token: 0x040056A9 RID: 22185
	public Dictionary<int, ComputeBuffer> detailInstanceBuffers;

	// Token: 0x040056AA RID: 22186
	public float[] heightMapData;

	// Token: 0x040056AB RID: 22187
	public List<int[]> detailMapData;

	// Token: 0x040056AC RID: 22188
	public List<int> totalDetailCounts;

	// Token: 0x040056AD RID: 22189
	public Vector3 instanceStartPosition;
}
