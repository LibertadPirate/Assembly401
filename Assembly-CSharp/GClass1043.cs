using System;
using UnityEngine;

// Token: 0x020009EC RID: 2540
public abstract class GClass1043
{
	// Token: 0x060052DD RID: 21213 RVA: 0x003D6654 File Offset: 0x003D4854
	public static Vector3 Limit(Vector3 vec, float limit)
	{
		if (vec.x > limit)
		{
			vec.x = limit;
		}
		else if (vec.x < -limit)
		{
			vec.x = -limit;
		}
		if (vec.y > limit)
		{
			vec.y = limit;
		}
		else if (vec.y < -limit)
		{
			vec.y = -limit;
		}
		if (vec.z > limit)
		{
			vec.z = limit;
		}
		else if (vec.z < -limit)
		{
			vec.z = -limit;
		}
		return vec;
	}
}
