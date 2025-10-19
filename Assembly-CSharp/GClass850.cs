using System;
using UnityEngine;

// Token: 0x020006B0 RID: 1712
public abstract class GClass850
{
	// Token: 0x0600389D RID: 14493 RVA: 0x0019C766 File Offset: 0x0019A966
	public static void DrawCube(Vector3 position, Quaternion rotation, Vector3 scale)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(position, rotation, scale);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
		Gizmos.matrix = matrix;
	}

	// Token: 0x0600389E RID: 14494 RVA: 0x0019C798 File Offset: 0x0019A998
	public static void DrawWireCube(Vector3 position, Quaternion rotation, Vector3 scale)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(position, rotation, scale);
		Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		Gizmos.matrix = matrix;
	}

	// Token: 0x0600389F RID: 14495 RVA: 0x0034E7C8 File Offset: 0x0034C9C8
	public static void DrawArrow(Vector3 origin, Vector3 direction)
	{
		Vector3 vector = origin + direction;
		Vector3 vector2 = GClass850.Quaternion_0 * vector * 0.1f;
		vector2 = Vector3.ClampMagnitude(vector2, 0.03f);
		Gizmos.DrawLine(origin, vector);
		Gizmos.DrawLine(vector, origin + vector2 + direction * 0.7f);
		Gizmos.DrawLine(vector, origin - vector2 + direction * 0.7f);
	}

	// Token: 0x04002C75 RID: 11381
	[NonSerialized]
	public static Quaternion Quaternion_0 = Quaternion.Euler(0f, 90f, 0f);
}
