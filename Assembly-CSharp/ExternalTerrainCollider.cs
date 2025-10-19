using System;
using UnityEngine;

// Token: 0x020005E6 RID: 1510
public class ExternalTerrainCollider : MonoBehaviour
{
	// Token: 0x040026DB RID: 9947
	public Terrain Terrain;

	// Token: 0x040026DC RID: 9948
	[Range(2f, 2048f)]
	public int GridX = 1024;

	// Token: 0x040026DD RID: 9949
	[Range(2f, 2048f)]
	public int GridY = 1024;
}
