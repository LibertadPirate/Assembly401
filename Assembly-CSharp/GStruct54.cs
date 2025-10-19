using System;
using EFT;
using UnityEngine;

// Token: 0x020006B4 RID: 1716
public struct GStruct54 : ISerializer<Bounds>
{
	// Token: 0x060038B0 RID: 14512 RVA: 0x0019C952 File Offset: 0x0019AB52
	public Bounds Deserialize()
	{
		return new Bounds(this.center, this.extents * 2f);
	}

	// Token: 0x060038B1 RID: 14513 RVA: 0x0019C96F File Offset: 0x0019AB6F
	public object Serialize(Bounds t)
	{
		this.center = t.center;
		this.extents = t.extents;
		return this;
	}

	// Token: 0x04002C79 RID: 11385
	public Vector3 center;

	// Token: 0x04002C7A RID: 11386
	public Vector3 extents;
}
