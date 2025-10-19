using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C4D RID: 3149
public class GClass1260 : GClass1258
{
	// Token: 0x06006188 RID: 24968 RVA: 0x001B9240 File Offset: 0x001B7440
	public GClass1260(int coordX, int coordY, int coordZ)
	{
		this.coordX = coordX;
		this.coordY = coordY;
		this.coordZ = coordZ;
	}

	// Token: 0x040056DA RID: 22234
	public Dictionary<int, List<Matrix4x4>> prefabInstanceList;
}
