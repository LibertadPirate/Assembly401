using System;

// Token: 0x02000981 RID: 2433
public class Class708
{
	// Token: 0x06004FDE RID: 20446 RVA: 0x001AD2D9 File Offset: 0x001AB4D9
	public Class708()
	{
		this.Enabled = true;
	}

	// Token: 0x06004FDF RID: 20447 RVA: 0x003C56D0 File Offset: 0x003C38D0
	public Class708(Class708 other)
	{
		this.Enabled = other.Enabled;
		this.PieceId = other.PieceId;
		this.PieceIdHash = other.PieceIdHash;
		this.InstanceOffset = other.InstanceOffset;
		this.VerticesOffset = other.VerticesOffset;
		this.VerticesCount = other.VerticesCount;
		this.VerticesInstancesOffset = other.VerticesInstancesOffset;
		this.VerticesInstancesCount = other.VerticesInstancesCount;
		this.TrianglesOffset = other.TrianglesOffset;
		this.TrianglesCount = other.TrianglesCount;
		this.VerticesLocalOffsetsOffset = other.VerticesLocalOffsetsOffset;
		this.VerticesLocalOffsetsCount = other.VerticesLocalOffsetsCount;
		this.InstanceMeshIndexOffset = other.InstanceMeshIndexOffset;
		this.MeshOffsetOffset = other.MeshOffsetOffset;
		this.InstanceIdToStartVertexIdOffset = other.InstanceIdToStartVertexIdOffset;
		this.MeshesVerticesCountOffset = other.MeshesVerticesCountOffset;
	}

	// Token: 0x06004FE0 RID: 20448 RVA: 0x003C57A4 File Offset: 0x003C39A4
	public Class708(Class708 other, string pieceId, int pieceIdHash)
	{
		this.Enabled = other.Enabled;
		this.PieceId = pieceId;
		this.PieceIdHash = pieceIdHash;
		this.InstanceOffset = other.InstanceOffset;
		this.VerticesOffset = other.VerticesOffset;
		this.VerticesCount = other.VerticesCount;
		this.VerticesInstancesOffset = other.VerticesInstancesOffset;
		this.VerticesInstancesCount = other.VerticesInstancesCount;
		this.TrianglesOffset = other.TrianglesOffset;
		this.TrianglesCount = other.TrianglesCount;
		this.VerticesLocalOffsetsOffset = other.VerticesLocalOffsetsOffset;
		this.VerticesLocalOffsetsCount = other.VerticesLocalOffsetsCount;
		this.InstanceMeshIndexOffset = other.InstanceMeshIndexOffset;
		this.MeshOffsetOffset = other.MeshOffsetOffset;
		this.InstanceIdToStartVertexIdOffset = other.InstanceIdToStartVertexIdOffset;
		this.MeshesVerticesCountOffset = other.MeshesVerticesCountOffset;
	}

	// Token: 0x06004FE1 RID: 20449 RVA: 0x003C5870 File Offset: 0x003C3A70
	public void Reset()
	{
		this.Enabled = false;
		this.PieceId = "";
		this.PieceIdHash = 0;
		this.InstanceOffset = 0;
		this.VerticesOffset = 0;
		this.VerticesCount = 0;
		this.VerticesInstancesOffset = 0;
		this.VerticesInstancesCount = 0;
		this.TrianglesOffset = 0;
		this.TrianglesCount = 0;
		this.VerticesLocalOffsetsOffset = 0;
		this.VerticesLocalOffsetsCount = 0;
		this.InstanceMeshIndexOffset = 0;
		this.MeshOffsetOffset = 0;
		this.InstanceIdToStartVertexIdOffset = 0;
		this.MeshesVerticesCountOffset = 0;
	}

	// Token: 0x0400468E RID: 18062
	public bool Enabled;

	// Token: 0x0400468F RID: 18063
	public string PieceId;

	// Token: 0x04004690 RID: 18064
	public int PieceIdHash;

	// Token: 0x04004691 RID: 18065
	public int InstanceOffset;

	// Token: 0x04004692 RID: 18066
	public int VerticesOffset;

	// Token: 0x04004693 RID: 18067
	public int VerticesCount;

	// Token: 0x04004694 RID: 18068
	public int VerticesInstancesOffset;

	// Token: 0x04004695 RID: 18069
	public int VerticesInstancesCount;

	// Token: 0x04004696 RID: 18070
	public int TrianglesOffset;

	// Token: 0x04004697 RID: 18071
	public int TrianglesCount;

	// Token: 0x04004698 RID: 18072
	public int VerticesLocalOffsetsOffset;

	// Token: 0x04004699 RID: 18073
	public int VerticesLocalOffsetsCount;

	// Token: 0x0400469A RID: 18074
	public int InstanceMeshIndexOffset;

	// Token: 0x0400469B RID: 18075
	public int MeshOffsetOffset;

	// Token: 0x0400469C RID: 18076
	public int InstanceIdToStartVertexIdOffset;

	// Token: 0x0400469D RID: 18077
	public int MeshesVerticesCountOffset;
}
