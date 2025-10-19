using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000C4 RID: 196
[RequireComponent(typeof(MeshFilter))]
public class PaintingTarget : MonoBehaviour
{
	// Token: 0x06000523 RID: 1315 RVA: 0x00178D69 File Offset: 0x00176F69
	public void Awake()
	{
	}

	// Token: 0x0400048A RID: 1162
	public bool ApplyVertexColors;

	// Token: 0x0400048B RID: 1163
	public Mesh SharedMesh;

	// Token: 0x0400048C RID: 1164
	public Mesh TargetMesh;

	// Token: 0x0400048D RID: 1165
	public List<Color> VerticesColors;

	// Token: 0x0400048E RID: 1166
	public float GizmosScale = 0.2f;

	// Token: 0x0400048F RID: 1167
	[HideInInspector]
	public Vector4 ChannelScale = new Vector4(1f, 1f, 1f, 1f);

	// Token: 0x04000490 RID: 1168
	[HideInInspector]
	public bool ShowVertices;

	// Token: 0x04000491 RID: 1169
	private Color color_0 = new Color32(0, 0, 0, byte.MaxValue);

	// Token: 0x04000492 RID: 1170
	private List<int> list_0 = new List<int>();
}
