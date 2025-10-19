using System;
using UnityEngine;

// Token: 0x02000B8A RID: 2954
public abstract class Class823
{
	// Token: 0x06005CB1 RID: 23729 RVA: 0x003F3DD0 File Offset: 0x003F1FD0
	public static Vector3 smethod_0(Vector3 listenerPos, Vector3 preLineStart, Vector3 preLineEnd, float calculationRadius, out double spread)
	{
		Vector3 vector;
		Vector3 a;
		if (!Class823.smethod_1(listenerPos, preLineStart, preLineEnd, calculationRadius, out vector, out a))
		{
			spread = 0.0;
			return Vector3.zero;
		}
		double num = 1.0 / (double)calculationRadius;
		Vector3 vector2 = (float)num * (vector - listenerPos);
		Vector3 vector3 = (float)num * (a - vector);
		double num2 = (double)vector3.sqrMagnitude;
		double num3 = (double)vector2.sqrMagnitude;
		double num4 = (double)(2f * Vector3.Dot(vector2, vector3));
		double num5 = Math.Sqrt(num2 + num4 + num3);
		double num6 = Math.Sqrt(num3);
		double num7 = Math.Sqrt(num2);
		double num8 = Math.Log(2.0 * num7 * num5 + 2.0 * num2 + num4) / num7;
		double num9 = Math.Log(2.0 * num7 * num6 + num4) / num7;
		double num10 = num5 / num2 - num4 * num8 / (2.0 * num2);
		double num11 = num6 / num2 - num4 * num9 / (2.0 * num2);
		double num12 = 4.0 * num2 * num3 - num4 * num4;
		double num13 = 1.0 - (2.0 * num2 + num4) * num5 / (4.0 * num2) - num12 * num8 / (8.0 * num2);
		double num14 = -(num4 * num6) / (4.0 * num2) - num12 * num9 / (8.0 * num2);
		spread = num7 * (num13 - num14);
		if (spread <= 0.0)
		{
			spread = 0.0;
			return Vector3.zero;
		}
		double num15 = num8 - num9;
		double num16 = num10 - num11;
		double num17 = (double)vector2.x * num15 + (double)vector3.x * num16 - (double)vector2.x - (double)(vector3.x / 2f);
		double num18 = (double)vector2.y * num15 + (double)vector3.y * num16 - (double)vector2.y - (double)(vector3.y / 2f);
		double num19 = (double)vector2.z * num15 + (double)vector3.z * num16 - (double)vector2.z - (double)(vector3.z / 2f);
		Vector3 a2 = new Vector3((float)num17, (float)num18, (float)num19);
		return (float)num7 * a2;
	}

	// Token: 0x06005CB2 RID: 23730 RVA: 0x003F4040 File Offset: 0x003F2240
	public static bool smethod_1(Vector3 listenerPos, Vector3 lineStart, Vector3 lineEnd, float calculationRadius, out Vector3 newLineStart, out Vector3 newLineEnd)
	{
		newLineStart = lineStart;
		newLineEnd = lineEnd;
		Vector3 a = Class823.smethod_2(listenerPos, lineStart, lineEnd);
		double num = (double)Vector3.SqrMagnitude(a - listenerPos);
		double num2 = (double)calculationRadius * (double)calculationRadius;
		if (num + 5E-324 >= num2)
		{
			return false;
		}
		Vector3 a2 = lineEnd - lineStart;
		double num3 = (double)a2.sqrMagnitude;
		Vector3 b = (float)Math.Sqrt((num2 - num) / num3) * a2;
		if ((double)Vector3.SqrMagnitude(lineStart - listenerPos) > num2)
		{
			newLineStart = a - b;
		}
		if ((double)Vector3.SqrMagnitude(lineEnd - listenerPos) > num2)
		{
			newLineEnd = a + b;
		}
		return true;
	}

	// Token: 0x06005CB3 RID: 23731 RVA: 0x003F40F0 File Offset: 0x003F22F0
	public static Vector3 smethod_2(Vector3 point, Vector3 lineStart, Vector3 lineEnd)
	{
		Vector3 lhs = point - lineStart;
		Vector3 vector = lineEnd - lineStart;
		double num = (double)Vector3.Dot(lhs, vector);
		if (num <= 0.0)
		{
			return lineStart;
		}
		double num2 = (double)vector.sqrMagnitude;
		if (num >= num2)
		{
			return lineEnd;
		}
		return (float)(num / num2) * vector + lineStart;
	}
}
