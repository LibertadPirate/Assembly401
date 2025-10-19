using System;
using UnityEngine;

// Token: 0x02000BCE RID: 3022
public abstract class GClass1229
{
	// Token: 0x06005E3D RID: 24125 RVA: 0x001B6FAA File Offset: 0x001B51AA
	public static bool HasNullMesh(this Renderer rend)
	{
		return rend is MeshRenderer && (rend as MeshRenderer).GetComponent<MeshFilter>().sharedMesh == null;
	}
}
