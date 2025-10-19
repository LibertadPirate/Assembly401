using System;
using UnityEngine;

// Token: 0x020005F2 RID: 1522
public abstract class GClass753
{
	// Token: 0x0600317C RID: 12668 RVA: 0x00336A48 File Offset: 0x00334C48
	public static bool Intersects(GStruct32 a, GStruct32 b)
	{
		return !GClass753.smethod_0(a, b, a.Right) && !GClass753.smethod_0(a, b, a.Up) && !GClass753.smethod_0(a, b, a.Forward) && !GClass753.smethod_0(a, b, b.Right) && !GClass753.smethod_0(a, b, b.Up) && !GClass753.smethod_0(a, b, b.Forward) && !GClass753.smethod_0(a, b, Vector3.Cross(a.Right, b.Right)) && !GClass753.smethod_0(a, b, Vector3.Cross(a.Right, b.Up)) && !GClass753.smethod_0(a, b, Vector3.Cross(a.Right, b.Forward)) && !GClass753.smethod_0(a, b, Vector3.Cross(a.Up, b.Right)) && !GClass753.smethod_0(a, b, Vector3.Cross(a.Up, b.Up)) && !GClass753.smethod_0(a, b, Vector3.Cross(a.Up, b.Forward)) && !GClass753.smethod_0(a, b, Vector3.Cross(a.Forward, b.Right)) && !GClass753.smethod_0(a, b, Vector3.Cross(a.Forward, b.Up)) && !GClass753.smethod_0(a, b, Vector3.Cross(a.Forward, b.Forward));
	}

	// Token: 0x0600317D RID: 12669 RVA: 0x00336BB8 File Offset: 0x00334DB8
	public static bool smethod_0(GStruct32 a, GStruct32 b, Vector3 axis)
	{
		if (axis == Vector3.zero)
		{
			return false;
		}
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		for (int i = 0; i < 8; i++)
		{
			float num5 = Vector3.Dot(a.GetVertex(i), axis);
			num = ((num5 < num) ? num5 : num);
			num2 = ((num5 > num2) ? num5 : num2);
			float num6 = Vector3.Dot(b.GetVertex(i), axis);
			num3 = ((num6 < num3) ? num6 : num3);
			num4 = ((num6 > num4) ? num6 : num4);
		}
		float num7 = Mathf.Max(num2, num4) - Mathf.Min(num, num3);
		float num8 = num2 - num + num4 - num3;
		return num7 >= num8;
	}
}
