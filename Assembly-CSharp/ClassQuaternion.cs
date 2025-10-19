using System;
using UnityEngine;

// Token: 0x02000555 RID: 1365
[GAttribute29]
[Serializable]
public class ClassQuaternion
{
	// Token: 0x06002C63 RID: 11363 RVA: 0x00194293 File Offset: 0x00192493
	public Quaternion ToUnityQuaternion()
	{
		return new Quaternion(this.x, this.y, this.z, this.w);
	}

	// Token: 0x06002C64 RID: 11364 RVA: 0x001942B2 File Offset: 0x001924B2
	public static ClassQuaternion FromUnityQuaternion(Quaternion q)
	{
		return new ClassQuaternion
		{
			x = q.x,
			y = q.y,
			z = q.z,
			w = q.w
		};
	}

	// Token: 0x06002C65 RID: 11365 RVA: 0x001942E9 File Offset: 0x001924E9
	public static implicit operator Quaternion(ClassQuaternion q)
	{
		return q.ToUnityQuaternion();
	}

	// Token: 0x06002C66 RID: 11366 RVA: 0x001942F1 File Offset: 0x001924F1
	public static implicit operator ClassQuaternion(Quaternion q)
	{
		return new ClassQuaternion
		{
			x = q.x,
			y = q.y,
			z = q.z,
			w = q.w
		};
	}

	// Token: 0x0400235F RID: 9055
	public float x;

	// Token: 0x04002360 RID: 9056
	public float y;

	// Token: 0x04002361 RID: 9057
	public float z;

	// Token: 0x04002362 RID: 9058
	public float w;
}
