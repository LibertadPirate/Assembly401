using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001CE4 RID: 7396
public abstract class GClass3712
{
	// Token: 0x0600E255 RID: 57941 RVA: 0x0059DE74 File Offset: 0x0059C074
	public static Bounds GetTotalBounds(this IEnumerable<Collider> colliders)
	{
		Bounds result = default(Bounds);
		bool flag = true;
		foreach (Collider collider in colliders)
		{
			Bounds bounds = collider.bounds;
			if (flag)
			{
				result = bounds;
				flag = false;
			}
			else
			{
				result.Encapsulate(bounds);
			}
		}
		return result;
	}
}
