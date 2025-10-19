using System;
using UnityEngine;

// Token: 0x0200078A RID: 1930
public class GClass916
{
	// Token: 0x06004008 RID: 16392 RVA: 0x001A24D8 File Offset: 0x001A06D8
	public static GClass916 smethod_0(Vector2[] points)
	{
		if (points == null || points.Length < 3)
		{
			throw new ArgumentException("points");
		}
		return new GClass916(points);
	}

	// Token: 0x06004009 RID: 16393 RVA: 0x001A24F4 File Offset: 0x001A06F4
	public GClass916(Vector2[] points)
	{
		this.Vector2_0 = points;
	}

	// Token: 0x0600400A RID: 16394 RVA: 0x0036C1A8 File Offset: 0x0036A3A8
	public bool Contains(float x, float z)
	{
		bool flag = false;
		int num = this.Vector2_0.Length - 1;
		for (int i = 0; i < this.Vector2_0.Length; i++)
		{
			Vector2 vector = this.Vector2_0[i];
			Vector2 vector2 = this.Vector2_0[num];
			if (((vector.y < z && vector2.y >= z) || (vector2.y < z && vector.y >= z)) && vector.x + (z - vector.y) / (vector2.y - vector.y) * (vector2.x - vector.x) < x)
			{
				flag = !flag;
			}
			num = i;
		}
		return flag;
	}

	// Token: 0x0600400B RID: 16395 RVA: 0x0036C260 File Offset: 0x0036A460
	public bool Intersects(Bounds bounds)
	{
		Vector2 vector = new Vector2(bounds.min.x, bounds.min.z);
		Vector2 vector2 = new Vector2(bounds.min.x, bounds.max.z);
		Vector2 vector3 = new Vector2(bounds.max.x, bounds.min.z);
		Vector2 vector4 = new Vector2(bounds.max.x, bounds.max.z);
		if (this.Contains(vector.x, vector.y))
		{
			return true;
		}
		if (this.Contains(vector2.x, vector2.y))
		{
			return true;
		}
		if (this.Contains(vector3.x, vector3.y))
		{
			return true;
		}
		if (this.Contains(vector4.x, vector4.y))
		{
			return true;
		}
		int num = this.Vector2_0.Length - 1;
		for (int i = 0; i < this.Vector2_0.Length; i++)
		{
			Vector2 vector5 = this.Vector2_0[num];
			Vector2 vector6 = this.Vector2_0[i];
			if (bounds.Contains(new Vector3(vector5.x, bounds.center.y, vector5.y)) || bounds.Contains(new Vector3(vector6.x, bounds.center.y, vector6.y)) || GClass916.smethod_1(vector5, vector6, vector, vector2) || GClass916.smethod_1(vector5, vector6, vector2, vector4) || GClass916.smethod_1(vector5, vector6, vector4, vector3) || GClass916.smethod_1(vector5, vector6, vector3, vector))
			{
				return true;
			}
			num = i;
		}
		return false;
	}

	// Token: 0x0600400C RID: 16396 RVA: 0x0036C418 File Offset: 0x0036A618
	public static bool smethod_1(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
	{
		Vector2 vector = p2 - p1;
		Vector2 vector2 = p3 - p4;
		Vector2 vector3 = p1 - p3;
		float num = vector2.y * vector3.x - vector2.x * vector3.y;
		float num2 = vector.y * vector2.x - vector.x * vector2.y;
		float num3 = vector.x * vector3.y - vector.y * vector3.x;
		float num4 = vector.y * vector2.x - vector.x * vector2.y;
		bool flag = true;
		if (num2 != 0f)
		{
			if (num4 != 0f)
			{
				if (num2 > 0f)
				{
					if (num < 0f || num > num2)
					{
						flag = false;
					}
				}
				else if (num > 0f || num < num2)
				{
					flag = false;
				}
				if (flag && num4 > 0f)
				{
					if (num3 < 0f || num3 > num4)
					{
						return false;
					}
					return flag;
				}
				else
				{
					if (num3 > 0f || num3 < num4)
					{
						return false;
					}
					return flag;
				}
			}
		}
		flag = false;
		return flag;
	}

	// Token: 0x04003425 RID: 13349
	[NonSerialized]
	public Vector2[] Vector2_0;
}
