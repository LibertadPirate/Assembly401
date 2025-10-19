using System;
using UnityEngine;

// Token: 0x020005EB RID: 1515
public class GClass739
{
	// Token: 0x0600313D RID: 12605 RVA: 0x00197770 File Offset: 0x00195970
	public GClass739(int id, int layer, bool isTrigger, Vector3 center, Vector3 size, Quaternion orientation)
	{
		this.Id = id;
		this.Layer = layer;
		this.IsTrigger = isTrigger;
		this.Obb = new GStruct32(center, size, orientation);
	}

	// Token: 0x040026EF RID: 9967
	public readonly int Id;

	// Token: 0x040026F0 RID: 9968
	public readonly int Layer;

	// Token: 0x040026F1 RID: 9969
	public readonly bool IsTrigger;

	// Token: 0x040026F2 RID: 9970
	public readonly GStruct32 Obb;
}
