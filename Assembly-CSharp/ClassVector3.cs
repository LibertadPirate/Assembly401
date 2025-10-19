using System;
using UnityEngine;

// Token: 0x02000557 RID: 1367
[GAttribute29]
[Serializable]
public class ClassVector3
{
	// Token: 0x06002C6D RID: 11373 RVA: 0x00194361 File Offset: 0x00192561
	public Vector3 ToUnityVector3()
	{
		return new Vector3(this.x, this.y, this.z);
	}

	// Token: 0x06002C6E RID: 11374 RVA: 0x0019437A File Offset: 0x0019257A
	public static ClassVector3 FromUnityVector3(Vector3 v)
	{
		return new ClassVector3
		{
			x = v.x,
			y = v.y,
			z = v.z
		};
	}

	// Token: 0x06002C6F RID: 11375 RVA: 0x001943A5 File Offset: 0x001925A5
	public static implicit operator Vector3(ClassVector3 vec)
	{
		return vec.ToUnityVector3();
	}

	// Token: 0x06002C70 RID: 11376 RVA: 0x001943AD File Offset: 0x001925AD
	public static implicit operator ClassVector3(Vector3 vec)
	{
		return ClassVector3.FromUnityVector3(vec);
	}

	// Token: 0x06002C71 RID: 11377 RVA: 0x001943B5 File Offset: 0x001925B5
	public static Vector3 operator -(ClassVector3 a, ClassVector3 b)
	{
		return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
	}

	// Token: 0x04002365 RID: 9061
	public float x;

	// Token: 0x04002366 RID: 9062
	public float y;

	// Token: 0x04002367 RID: 9063
	public float z;
}
