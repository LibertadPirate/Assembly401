using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020021E0 RID: 8672
public class GClass4082
{
	// Token: 0x17002C97 RID: 11415
	// (get) Token: 0x06010CA0 RID: 68768 RVA: 0x0022E8AF File Offset: 0x0022CAAF
	public List<Vector2> Points
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x06010CA1 RID: 68769 RVA: 0x0022E8B7 File Offset: 0x0022CAB7
	public GClass4082(Vector2[] points)
	{
		this.List_0 = new List<Vector2>(points);
	}

	// Token: 0x06010CA2 RID: 68770 RVA: 0x00640A3C File Offset: 0x0063EC3C
	public GClass4082(Vector2[] points, bool invertY = true)
	{
		if (invertY)
		{
			this.List_0 = new List<Vector2>();
			for (int i = 0; i < points.Length; i++)
			{
				this.List_0.Add(new Vector2(points[i].x, 1f - points[i].y));
			}
			return;
		}
		this.List_0 = new List<Vector2>(points);
	}

	// Token: 0x06010CA3 RID: 68771 RVA: 0x00640AB4 File Offset: 0x0063ECB4
	public int[] Triangulate()
	{
		List<int> list = new List<int>();
		int count = this.List_0.Count;
		if (count < 3)
		{
			return list.ToArray();
		}
		int[] array = new int[count];
		if (this.method_0() > 0f)
		{
			for (int i = 0; i < count; i++)
			{
				array[i] = i;
			}
		}
		else
		{
			for (int j = 0; j < count; j++)
			{
				array[j] = count - 1 - j;
			}
		}
		int k = count;
		int num = 2 * k;
		int num2 = 0;
		int num3 = k - 1;
		while (k > 2)
		{
			if (num-- <= 0)
			{
				return list.ToArray();
			}
			int num4 = num3;
			if (k <= num4)
			{
				num4 = 0;
			}
			num3 = num4 + 1;
			if (k <= num3)
			{
				num3 = 0;
			}
			int num5 = num3 + 1;
			if (k <= num5)
			{
				num5 = 0;
			}
			if (this.method_1(num4, num3, num5, k, array))
			{
				int item = array[num4];
				int item2 = array[num3];
				int item3 = array[num5];
				list.Add(item);
				list.Add(item2);
				list.Add(item3);
				num2++;
				int num6 = num3;
				for (int l = num3 + 1; l < k; l++)
				{
					array[num6] = array[l];
					num6++;
				}
				k--;
				num = 2 * k;
			}
		}
		list.Reverse();
		return list.ToArray();
	}

	// Token: 0x06010CA4 RID: 68772 RVA: 0x00640BF8 File Offset: 0x0063EDF8
	public float method_0()
	{
		int count = this.List_0.Count;
		float num = 0f;
		int index = count - 1;
		int i = 0;
		while (i < count)
		{
			Vector2 vector = this.List_0[index];
			Vector2 vector2 = this.List_0[i];
			num += vector.x * vector2.y - vector2.x * vector.y;
			index = i++;
		}
		return num * 0.5f;
	}

	// Token: 0x06010CA5 RID: 68773 RVA: 0x00640C70 File Offset: 0x0063EE70
	public bool method_1(int u, int v, int w, int n, int[] V)
	{
		Vector2 vector = this.List_0[V[u]];
		Vector2 vector2 = this.List_0[V[v]];
		Vector2 vector3 = this.List_0[V[w]];
		if (Mathf.Epsilon > (vector2.x - vector.x) * (vector3.y - vector.y) - (vector2.y - vector.y) * (vector3.x - vector.x))
		{
			return false;
		}
		for (int i = 0; i < n; i++)
		{
			if (i != u && i != v && i != w)
			{
				Vector2 pt = this.List_0[V[i]];
				if (this.method_2(pt, vector, vector2, vector3))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06010CA6 RID: 68774 RVA: 0x00640D28 File Offset: 0x0063EF28
	public bool method_2(Vector2 pt, Vector2 v1, Vector2 v2, Vector2 v3)
	{
		bool flag = pt.Cross(v1, v2) < 0f;
		bool flag2 = pt.Cross(v2, v3) < 0f;
		bool flag3 = pt.Cross(v3, v1) < 0f;
		return flag == flag2 && flag2 == flag3;
	}

	// Token: 0x0400CE99 RID: 52889
	[NonSerialized]
	public List<Vector2> List_0 = new List<Vector2>();
}
