using System;
using UnityEngine;

// Token: 0x020020FD RID: 8445
public struct GStruct455 : IEquatable<GStruct455>
{
	// Token: 0x06010827 RID: 67623 RVA: 0x0022BCB8 File Offset: 0x00229EB8
	public bool Equals(GStruct455 other)
	{
		return this.Weight == other.Weight && this.WorldPosition == other.WorldPosition && this.NormalizedGripPosition == other.NormalizedGripPosition;
	}

	// Token: 0x0400CB5D RID: 52061
	public float Weight;

	// Token: 0x0400CB5E RID: 52062
	public Vector3 WorldPosition;

	// Token: 0x0400CB5F RID: 52063
	public Vector3Int NormalizedGripPosition;

	// Token: 0x0400CB60 RID: 52064
	public Vector3Int Direction;
}
