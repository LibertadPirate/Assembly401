using System;
using UnityEngine;

// Token: 0x02000941 RID: 2369
public abstract class GClass992
{
	// Token: 0x06004CB4 RID: 19636 RVA: 0x003B2810 File Offset: 0x003B0A10
	public static void RaycastHitSort(RaycastHit[] hits)
	{
		int num = hits.Length;
		for (int i = 1; i < num; i++)
		{
			RaycastHit raycastHit = hits[i];
			float distance = raycastHit.distance;
			int num2 = i;
			int num3 = num2 - 1;
			while (num2 > 0 && distance < hits[num3].distance)
			{
				hits[num2] = hits[num3];
				num2--;
				num3--;
			}
			hits[num2] = raycastHit;
		}
	}
}
