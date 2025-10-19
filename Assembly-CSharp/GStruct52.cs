using System;
using EFT;
using UnityEngine;

// Token: 0x020006B2 RID: 1714
public struct GStruct52 : ISerializer<Vector3>
{
	// Token: 0x060038AC RID: 14508 RVA: 0x0019C908 File Offset: 0x0019AB08
	public Vector3 Deserialize()
	{
		return new Vector3(this.x, this.y, this.z);
	}

	// Token: 0x060038AD RID: 14509 RVA: 0x0019C921 File Offset: 0x0019AB21
	public object Serialize(Vector3 t)
	{
		this.x = t.x;
		this.y = t.y;
		this.z = t.z;
		return this;
	}

	// Token: 0x04002C76 RID: 11382
	public float x;

	// Token: 0x04002C77 RID: 11383
	public float y;

	// Token: 0x04002C78 RID: 11384
	public float z;
}
