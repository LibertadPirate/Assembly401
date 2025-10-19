using System;
using RootMotion;
using UnityEngine;

// Token: 0x02000D96 RID: 3478
public class GClass1459
{
	// Token: 0x06006AD5 RID: 27349 RVA: 0x001BF3A4 File Offset: 0x001BD5A4
	public static Vector3 ToVector3(Axis axis)
	{
		if (axis == Axis.X)
		{
			return Vector3.right;
		}
		if (axis == Axis.Y)
		{
			return Vector3.up;
		}
		return Vector3.forward;
	}

	// Token: 0x06006AD6 RID: 27350 RVA: 0x0042EF90 File Offset: 0x0042D190
	public static Axis ToAxis(Vector3 v)
	{
		float num = Mathf.Abs(v.x);
		float num2 = Mathf.Abs(v.y);
		float num3 = Mathf.Abs(v.z);
		Axis result = Axis.X;
		if (num2 > num && num2 > num3)
		{
			result = Axis.Y;
		}
		if (num3 > num && num3 > num2)
		{
			result = Axis.Z;
		}
		return result;
	}

	// Token: 0x06006AD7 RID: 27351 RVA: 0x0042EFD8 File Offset: 0x0042D1D8
	public static Axis GetAxisToPoint(Transform t, Vector3 worldPosition)
	{
		Vector3 axisVectorToPoint = GClass1459.GetAxisVectorToPoint(t, worldPosition);
		if (axisVectorToPoint == Vector3.right)
		{
			return Axis.X;
		}
		if (axisVectorToPoint == Vector3.up)
		{
			return Axis.Y;
		}
		return Axis.Z;
	}

	// Token: 0x06006AD8 RID: 27352 RVA: 0x0042F00C File Offset: 0x0042D20C
	public static Axis GetAxisToDirection(Transform t, Vector3 direction)
	{
		Vector3 axisVectorToDirection = GClass1459.GetAxisVectorToDirection(t, direction);
		if (axisVectorToDirection == Vector3.right)
		{
			return Axis.X;
		}
		if (axisVectorToDirection == Vector3.up)
		{
			return Axis.Y;
		}
		return Axis.Z;
	}

	// Token: 0x06006AD9 RID: 27353 RVA: 0x001BF3BE File Offset: 0x001BD5BE
	public static Vector3 GetAxisVectorToPoint(Transform t, Vector3 worldPosition)
	{
		return GClass1459.GetAxisVectorToDirection(t, worldPosition - t.position);
	}

	// Token: 0x06006ADA RID: 27354 RVA: 0x0042F040 File Offset: 0x0042D240
	public static Vector3 GetAxisVectorToDirection(Transform t, Vector3 direction)
	{
		direction = direction.normalized;
		Vector3 result = Vector3.right;
		float num = Mathf.Abs(Vector3.Dot(Vector3.Normalize(t.right), direction));
		float num2 = Mathf.Abs(Vector3.Dot(Vector3.Normalize(t.up), direction));
		if (num2 > num)
		{
			result = Vector3.up;
		}
		float num3 = Mathf.Abs(Vector3.Dot(Vector3.Normalize(t.forward), direction));
		if (num3 > num && num3 > num2)
		{
			result = Vector3.forward;
		}
		return result;
	}
}
