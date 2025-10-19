using System;
using UnityEngine;

// Token: 0x020006BD RID: 1725
public abstract class GClass858
{
	// Token: 0x06003956 RID: 14678 RVA: 0x0019D397 File Offset: 0x0019B597
	public static bool AllAbsComponentsLessThen(this Vector3 vector3, float value)
	{
		return Mathf.Abs(vector3.x) < value && Mathf.Abs(vector3.y) < value && Mathf.Abs(vector3.z) < value;
	}

	// Token: 0x06003957 RID: 14679 RVA: 0x0019D3C5 File Offset: 0x0019B5C5
	public static bool AllAbsComponentsLessThen(this Vector2 vector2, float value)
	{
		return Mathf.Abs(vector2.x) < value && Mathf.Abs(vector2.y) < value;
	}

	// Token: 0x06003958 RID: 14680 RVA: 0x0019D3E5 File Offset: 0x0019B5E5
	public static bool IsAnyComponentNaN(this Vector3 vector3)
	{
		return float.IsNaN(vector3.x) || float.IsNaN(vector3.y) || float.IsNaN(vector3.z);
	}

	// Token: 0x06003959 RID: 14681 RVA: 0x0019D40E File Offset: 0x0019B60E
	public static bool IsAnyComponentNaN(this Vector2 vector2)
	{
		return float.IsNaN(vector2.x) || float.IsNaN(vector2.y);
	}

	// Token: 0x0600395A RID: 14682 RVA: 0x0019D42A File Offset: 0x0019B62A
	public static bool IsAnyComponentInfinity(this Vector3 vector3)
	{
		return float.IsInfinity(vector3.x) || float.IsInfinity(vector3.y) || float.IsInfinity(vector3.z);
	}

	// Token: 0x0600395B RID: 14683 RVA: 0x0019D453 File Offset: 0x0019B653
	public static bool IsAnyComponentInfinity(this Vector2 vector2)
	{
		return float.IsInfinity(vector2.x) || float.IsInfinity(vector2.y);
	}

	// Token: 0x0600395C RID: 14684 RVA: 0x0019D46F File Offset: 0x0019B66F
	public static bool IsAnyComponentNaN(this Quaternion quaternion)
	{
		return float.IsNaN(quaternion.x) || float.IsNaN(quaternion.y) || float.IsNaN(quaternion.z) || float.IsNaN(quaternion.w);
	}

	// Token: 0x0600395D RID: 14685 RVA: 0x0019D4A5 File Offset: 0x0019B6A5
	public static bool IsAnyComponentInfinity(this Quaternion quaternion)
	{
		return float.IsInfinity(quaternion.x) || float.IsInfinity(quaternion.y) || float.IsInfinity(quaternion.z) || float.IsInfinity(quaternion.w);
	}

	// Token: 0x0600395E RID: 14686 RVA: 0x0019D4DB File Offset: 0x0019B6DB
	public static bool Equals(Vector2 a, Vector2 b, float epsilon)
	{
		return Mathf.Abs(a.x - b.x) < epsilon && Mathf.Abs(a.y - b.y) < epsilon;
	}
}
