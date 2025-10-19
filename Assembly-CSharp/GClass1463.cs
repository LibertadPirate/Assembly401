using System;
using UnityEngine;

// Token: 0x02000DA0 RID: 3488
public abstract class GClass1463
{
	// Token: 0x06006B3E RID: 27454 RVA: 0x001BF82A File Offset: 0x001BDA2A
	public static Quaternion LinearBlend(Quaternion q, float weight)
	{
		if (weight <= 0f)
		{
			return Quaternion.identity;
		}
		if (weight >= 1f)
		{
			return q;
		}
		return Quaternion.Lerp(Quaternion.identity, q, weight);
	}

	// Token: 0x06006B3F RID: 27455 RVA: 0x001BF850 File Offset: 0x001BDA50
	public static Quaternion SphericalBlend(Quaternion q, float weight)
	{
		if (weight <= 0f)
		{
			return Quaternion.identity;
		}
		if (weight >= 1f)
		{
			return q;
		}
		return Quaternion.Slerp(Quaternion.identity, q, weight);
	}

	// Token: 0x06006B40 RID: 27456 RVA: 0x004312D0 File Offset: 0x0042F4D0
	public static Quaternion FromToAroundAxis(Vector3 fromDirection, Vector3 toDirection, Vector3 axis)
	{
		Quaternion quaternion = Quaternion.FromToRotation(fromDirection, toDirection);
		float num = 0f;
		Vector3 zero = Vector3.zero;
		quaternion.ToAngleAxis(out num, out zero);
		if (Vector3.Dot(zero, axis) < 0f)
		{
			num = -num;
		}
		return Quaternion.AngleAxis(num, axis);
	}

	// Token: 0x06006B41 RID: 27457 RVA: 0x001BF876 File Offset: 0x001BDA76
	public static Quaternion RotationToLocalSpace(Quaternion space, Quaternion rotation)
	{
		return Quaternion.Inverse(Quaternion.Inverse(space) * rotation);
	}

	// Token: 0x06006B42 RID: 27458 RVA: 0x001BF889 File Offset: 0x001BDA89
	public static Quaternion FromToRotation(Quaternion from, Quaternion to)
	{
		if (to == from)
		{
			return Quaternion.identity;
		}
		return to * Quaternion.Inverse(from);
	}

	// Token: 0x06006B43 RID: 27459 RVA: 0x00431314 File Offset: 0x0042F514
	public static Vector3 GetAxis(Vector3 v)
	{
		Vector3 vector = Vector3.right;
		bool flag = false;
		float num = Vector3.Dot(v, Vector3.right);
		float num2 = Mathf.Abs(num);
		if (num < 0f)
		{
			flag = true;
		}
		float num3 = Vector3.Dot(v, Vector3.up);
		float num4 = Mathf.Abs(num3);
		if (num4 > num2)
		{
			num2 = num4;
			vector = Vector3.up;
			flag = (num3 < 0f);
		}
		float num5 = Vector3.Dot(v, Vector3.forward);
		num4 = Mathf.Abs(num5);
		if (num4 > num2)
		{
			vector = Vector3.forward;
			flag = (num5 < 0f);
		}
		if (flag)
		{
			vector = -vector;
		}
		return vector;
	}

	// Token: 0x06006B44 RID: 27460 RVA: 0x004313A8 File Offset: 0x0042F5A8
	public static Quaternion ClampRotation(Quaternion rotation, float clampWeight, int clampSmoothing)
	{
		if (clampWeight >= 1f)
		{
			return Quaternion.identity;
		}
		if (clampWeight <= 0f)
		{
			return rotation;
		}
		float num = Quaternion.Angle(Quaternion.identity, rotation);
		float num2 = 1f - num / 180f;
		float num3 = Mathf.Clamp(1f - (clampWeight - num2) / (1f - num2), 0f, 1f);
		float num4 = Mathf.Clamp(num2 / clampWeight, 0f, 1f);
		for (int i = 0; i < clampSmoothing; i++)
		{
			num4 = Mathf.Sin(num4 * 3.1415927f * 0.5f);
		}
		return Quaternion.Slerp(Quaternion.identity, rotation, num4 * num3);
	}

	// Token: 0x06006B45 RID: 27461 RVA: 0x0043144C File Offset: 0x0042F64C
	public static float ClampAngle(float angle, float clampWeight, int clampSmoothing)
	{
		if (clampWeight >= 1f)
		{
			return 0f;
		}
		if (clampWeight <= 0f)
		{
			return angle;
		}
		float num = 1f - Mathf.Abs(angle) / 180f;
		float num2 = Mathf.Clamp(1f - (clampWeight - num) / (1f - num), 0f, 1f);
		float num3 = Mathf.Clamp(num / clampWeight, 0f, 1f);
		for (int i = 0; i < clampSmoothing; i++)
		{
			num3 = Mathf.Sin(num3 * 3.1415927f * 0.5f);
		}
		return Mathf.Lerp(0f, angle, num3 * num2);
	}
}
