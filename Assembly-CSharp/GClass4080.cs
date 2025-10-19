using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020021DE RID: 8670
public abstract class GClass4080
{
	// Token: 0x06010C96 RID: 68758 RVA: 0x0022E876 File Offset: 0x0022CA76
	public static float Cross(this Vector2 O, Vector2 A, Vector2 B)
	{
		return (A.x - O.x) * (B.y - O.y) - (A.y - O.y) * (B.x - O.x);
	}

	// Token: 0x06010C97 RID: 68759 RVA: 0x00640260 File Offset: 0x0063E460
	public static float TriangleArea(this Vector2 O, Vector2 A, Vector2 B)
	{
		return Mathf.Abs((A.x - B.x) * (O.y - A.y) - (A.x - O.x) * (B.y - A.y)) * 0.5f;
	}

	// Token: 0x06010C98 RID: 68760 RVA: 0x006402B0 File Offset: 0x0063E4B0
	public static float TriangleArea(this Vector3 O, Vector3 A, Vector3 B)
	{
		return Mathf.Abs((A.x - B.x) * (O.y - A.y) - (A.x - O.x) * (B.y - A.y)) * 0.5f;
	}

	// Token: 0x06010C99 RID: 68761 RVA: 0x00640300 File Offset: 0x0063E500
	public static Vector2[] ConvexHull(Vector2[] P)
	{
		if (P.Length > 1)
		{
			int num = P.Length;
			int num2 = 0;
			Vector2[] array = new Vector2[2 * num];
			Comparison<Vector2> comparison = new Comparison<Vector2>(GClass4080.Class3643.class3643_0.method_0);
			Array.Sort<Vector2>(P, comparison);
			for (int i = 0; i < num; i++)
			{
				while (num2 >= 2 && P[i].Cross(array[num2 - 2], array[num2 - 1]) <= 0f)
				{
					num2--;
				}
				array[num2++] = P[i];
			}
			int j = num - 2;
			int num3 = num2 + 1;
			while (j >= 0)
			{
				while (num2 >= num3 && P[j].Cross(array[num2 - 2], array[num2 - 1]) <= 0f)
				{
					num2--;
				}
				array[num2++] = P[j];
				j--;
			}
			if (num2 > 1)
			{
				Array.Resize<Vector2>(ref array, num2 - 1);
			}
			return array;
		}
		if (P.Length <= 1)
		{
			return P;
		}
		return null;
	}

	// Token: 0x06010C9A RID: 68762 RVA: 0x00640410 File Offset: 0x0063E610
	public static Vector2[] ScaleAlongNormals(Vector2[] P, float scaleAmount)
	{
		Vector2[] array = new Vector2[P.Length];
		for (int i = 0; i < array.Length; i++)
		{
			int num = i - 1;
			int num2 = i + 1;
			if (i == 0)
			{
				num = P.Length - 1;
			}
			if (i == P.Length - 1)
			{
				num2 = 0;
			}
			Vector2 vector = P[i] - P[num];
			Vector2 vector2 = P[i] - P[num2];
			Vector2 normalized = (vector.normalized + vector2.normalized).normalized;
			array[i] = normalized;
		}
		for (int j = 0; j < array.Length; j++)
		{
			P[j] += array[j] * scaleAmount;
		}
		return P;
	}

	// Token: 0x06010C9B RID: 68763 RVA: 0x006404D8 File Offset: 0x0063E6D8
	public static Vector2[] smethod_0(Vector2[] P)
	{
		GClass4080.Class3644 @class = new GClass4080.Class3644();
		@class.P = P;
		float num = 0f;
		@class.smallestIndex = 0;
		int num2 = 0;
		Vector2 vector = Vector2.zero;
		for (int i = 0; i < @class.P.Length; i++)
		{
			int num3 = i + 1;
			int num4 = i + 2;
			int num5 = i + 3;
			if (num3 >= @class.P.Length)
			{
				num3 -= @class.P.Length;
			}
			if (num4 >= @class.P.Length)
			{
				num4 -= @class.P.Length;
			}
			if (num5 >= @class.P.Length)
			{
				num5 -= @class.P.Length;
			}
			Vector2 vector2 = GClass4080.smethod_1(@class.P[i], @class.P[num3], @class.P[num4], @class.P[num5]);
			if (i == 0)
			{
				num = vector2.TriangleArea(@class.P[num3], @class.P[num4]);
				if (GClass4080.smethod_2(vector2) > 0f)
				{
					num += GClass4080.smethod_2(vector2) * 1f;
				}
				@class.smallestIndex = num3;
				num2 = num4;
				vector = vector2;
			}
			else
			{
				float num6 = vector2.TriangleArea(@class.P[num3], @class.P[num4]);
				if (GClass4080.smethod_2(vector2) > 0f)
				{
					num6 += GClass4080.smethod_2(vector2) * 1f;
				}
				if (num6 < num && GClass4080.smethod_2(vector2) <= 0f)
				{
					num = num6;
					@class.smallestIndex = num3;
					num2 = num4;
					vector = vector2;
				}
			}
		}
		@class.P[num2] = vector;
		return Array.FindAll<Vector2>(@class.P, new Predicate<Vector2>(@class.method_0));
	}

	// Token: 0x06010C9C RID: 68764 RVA: 0x0064069C File Offset: 0x0063E89C
	public static Vector2[] ReduceVertices(Vector2[] P, int maxVertices)
	{
		if (maxVertices == 4)
		{
			Rect rect = new Rect(P[0].x, P[0].y, 0f, 0f);
			for (int i = 0; i < P.Length; i++)
			{
				rect.xMin = Mathf.Min(rect.xMin, P[i].x);
				rect.xMax = Mathf.Max(rect.xMax, P[i].x);
				rect.yMin = Mathf.Min(rect.yMin, P[i].y);
				rect.yMax = Mathf.Max(rect.yMax, P[i].y);
			}
			P = new Vector2[]
			{
				new Vector2(rect.xMin, rect.yMin),
				new Vector2(rect.xMax, rect.yMin),
				new Vector2(rect.xMax, rect.yMax),
				new Vector2(rect.xMin, rect.yMax)
			};
		}
		else
		{
			int num = Math.Max(0, P.Length - maxVertices);
			for (int j = 0; j < num; j++)
			{
				P = GClass4080.smethod_0(P);
			}
		}
		return P;
	}

	// Token: 0x06010C9D RID: 68765 RVA: 0x00640800 File Offset: 0x0063EA00
	public static Vector2 smethod_1(Vector2 A1, Vector2 A2, Vector2 B1, Vector2 B2)
	{
		float num = (B2.x - B1.x) * (A2.y - A1.y) - (B2.y - B1.y) * (A2.x - A1.x);
		if (num == 0f)
		{
			return (Vector2.Lerp(A2, B1, 0.5f) - Vector2.one * 0.5f) * 1000f + Vector2.one * 500f;
		}
		float num2 = ((A1.x - B1.x) * (A2.y - A1.y) - (A1.y - B1.y) * (A2.x - A1.x)) / num;
		return new Vector2(B1.x + (B2.x - B1.x) * num2, B1.y + (B2.y - B1.y) * num2);
	}

	// Token: 0x06010C9E RID: 68766 RVA: 0x006408F8 File Offset: 0x0063EAF8
	public static float smethod_2(Vector2 P)
	{
		P -= Vector2.one * 0.5f;
		float num = Mathf.Clamp01(Mathf.Abs(P.y) - 0.5f);
		return Mathf.Clamp01(Mathf.Abs(P.x) - 0.5f) + num;
	}

	// Token: 0x0200390A RID: 14602
	[CompilerGenerated]
	[Serializable]
	public class Class3643
	{
		// Token: 0x060159D6 RID: 88534 RVA: 0x00263661 File Offset: 0x00261861
		public int method_0(Vector2 a, Vector2 b)
		{
			if (a.x == b.x)
			{
				return a.y.CompareTo(b.y);
			}
			return a.x.CompareTo(b.x);
		}

		// Token: 0x04012663 RID: 75363
		public static readonly GClass4080.Class3643 class3643_0 = new GClass4080.Class3643();

		// Token: 0x04012664 RID: 75364
		public static Comparison<Vector2> comparison_0;
	}

	// Token: 0x0200390B RID: 14603
	[CompilerGenerated]
	public class Class3644
	{
		// Token: 0x060159D8 RID: 88536 RVA: 0x0026369E File Offset: 0x0026189E
		public bool method_0(Vector2 x)
		{
			return Array.IndexOf<Vector2>(this.P, x) != this.smallestIndex;
		}

		// Token: 0x04012665 RID: 75365
		public Vector2[] P;

		// Token: 0x04012666 RID: 75366
		public int smallestIndex;
	}
}
