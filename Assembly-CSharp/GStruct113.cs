using System;

// Token: 0x02000C29 RID: 3113
public readonly ref struct GStruct113
{
	// Token: 0x06006071 RID: 24689 RVA: 0x001B8580 File Offset: 0x001B6780
	public GStruct113(int cullingGroupId, VisibilityIndicesClass<ushort> indices)
	{
		this.CullingGroupId = cullingGroupId;
		this.Indices = indices;
	}

	// Token: 0x040054BC RID: 21692
	public readonly int CullingGroupId;

	// Token: 0x040054BD RID: 21693
	public readonly VisibilityIndicesClass<ushort> Indices;
}
