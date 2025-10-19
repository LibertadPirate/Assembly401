using System;
using UnityEngine;

// Token: 0x020000F8 RID: 248
public abstract class GClass372
{
	// Token: 0x060006AF RID: 1711 RVA: 0x00281114 File Offset: 0x0027F314
	public static Vector3[] CreateVectorPartition(this Vector3 fromPos, Vector3 toPos, Vector3 upOffset, float step, bool includeOriginAndEnd, bool evenly, bool forceInsert = false)
	{
		toPos += upOffset;
		fromPos += upOffset;
		Vector3 vector = toPos - fromPos;
		float magnitude = vector.magnitude;
		if (magnitude >= step && step >= 0.0001f)
		{
			int num = (int)(magnitude / step);
			if (evenly)
			{
				step = magnitude / (float)(num + 1);
			}
			if (includeOriginAndEnd)
			{
				num += 2;
			}
			Vector3[] array = new Vector3[num];
			if (includeOriginAndEnd)
			{
				array[0] = fromPos;
				array[array.Length - 1] = toPos;
			}
			int num2 = includeOriginAndEnd ? 1 : 0;
			int num3 = includeOriginAndEnd ? (array.Length - 1) : array.Length;
			Vector3 a = fromPos;
			for (int i = num2; i < num3; i++)
			{
				a = (array[i] = a + vector.normalized * step);
			}
			return array;
		}
		GClass666.AILog("Distance between points too small", null);
		if (!includeOriginAndEnd)
		{
			return new Vector3[0];
		}
		if (!forceInsert)
		{
			return new Vector3[]
			{
				fromPos,
				toPos
			};
		}
		Vector3 vector2 = fromPos + (toPos - fromPos) / 2f;
		return new Vector3[]
		{
			fromPos,
			vector2,
			toPos
		};
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x00179D85 File Offset: 0x00177F85
	public static float Distance(float xdiff, float ydiff, float zdif)
	{
		return (float)Math.Sqrt((double)(xdiff * xdiff + ydiff * ydiff + zdif * zdif));
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x00179D99 File Offset: 0x00177F99
	public static float Magnitude(Vector3 a)
	{
		return (float)Math.Sqrt((double)(a.x * a.x + a.y * a.y + a.z * a.z));
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x00179DCB File Offset: 0x00177FCB
	public static string ToStringVerbose(this Vector3 vector)
	{
		return vector.ToString("F3");
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x00179DD9 File Offset: 0x00177FD9
	public static string ToStringHighResolution(this Vector3 vector)
	{
		return vector.ToString("F8");
	}

	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x060006B4 RID: 1716 RVA: 0x00179DE7 File Offset: 0x00177FE7
	public static Vector2 ScreenCenter
	{
		get
		{
			return new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		}
	}
}
