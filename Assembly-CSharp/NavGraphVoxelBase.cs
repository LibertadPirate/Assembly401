using System;
using UnityEngine;

// Token: 0x02000237 RID: 567
[Serializable]
public abstract class NavGraphVoxelBase
{
	// Token: 0x06000DD0 RID: 3536 RVA: 0x0017ECD1 File Offset: 0x0017CED1
	public NavGraphVoxelBase(Vector3 pos, int indexX, int indexY, int indexZ, int id)
	{
		this.Id = (ushort)id;
		this.Position = pos;
		this.IndexX = (ushort)indexX;
		this.IndexY = (ushort)indexY;
		this.IndexZ = (ushort)indexZ;
	}

	// Token: 0x04000BDF RID: 3039
	public const float SIZE = 10f;

	// Token: 0x04000BE0 RID: 3040
	public const float SIZE_Y = 5f;

	// Token: 0x04000BE1 RID: 3041
	public Vector3 Position;

	// Token: 0x04000BE2 RID: 3042
	public ushort IndexX;

	// Token: 0x04000BE3 RID: 3043
	public ushort IndexZ;

	// Token: 0x04000BE4 RID: 3044
	public ushort IndexY;

	// Token: 0x04000BE5 RID: 3045
	public ushort Id;
}
