using System;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020000F7 RID: 247
public abstract class GClass371
{
	// Token: 0x060006AB RID: 1707 RVA: 0x00280FFC File Offset: 0x0027F1FC
	public static void DrawPathGizmo(this NavMeshPath path, Color color)
	{
		Gizmos.color = color;
		Vector3[] corners = path.corners;
		for (int i = 0; i < corners.Length - 1; i++)
		{
			Gizmos.DrawLine(corners[i], corners[i + 1]);
		}
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0028103C File Offset: 0x0027F23C
	public static void DrawPathDebug(Vector3[] path, Color color, float time, float offsetUp = 0.1f)
	{
		Vector3 b = Vector3.up * offsetUp;
		for (int i = 0; i < path.Length - 1; i++)
		{
			Debug.DrawLine(path[i] + b, path[i + 1] + b, color, time);
		}
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x00179D78 File Offset: 0x00177F78
	public static float CalculatePathLength(this NavMeshPath path)
	{
		return path.corners.CalculatePathLength();
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x00281088 File Offset: 0x0027F288
	public static float CalculatePathLength(this Vector3[] corners)
	{
		if (corners == null)
		{
			return float.MaxValue;
		}
		if (corners.Length < 2)
		{
			return 0f;
		}
		Vector3 a = corners[0];
		float num = 0f;
		for (int i = 1; i < corners.Length; i++)
		{
			Vector3 vector = corners[i];
			Vector3 vector2 = a - vector;
			num += Mathf.Sqrt(vector2.x * vector2.x + vector2.y * vector2.y + vector2.z * vector2.z);
			a = vector;
		}
		return num;
	}
}
