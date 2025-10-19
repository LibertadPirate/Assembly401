using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020004DD RID: 1245
public abstract class GClass635
{
	// Token: 0x06002976 RID: 10614 RVA: 0x0031C8D8 File Offset: 0x0031AAD8
	public static bool ModifyZigZagPercentOffset(Vector3[] corners, float offsetLength, float chance, float maxStepDistToOffset, float percentToSideOffset, out List<Vector3> modifedWay)
	{
		if (corners.Length <= 2)
		{
			modifedWay = null;
			return false;
		}
		List<Vector3> list = GClass635.smethod_5(corners, offsetLength);
		GClass855.SideTurn turnSide = GClass856.IsTrue100(50f) ? GClass855.SideTurn.right : GClass855.SideTurn.left;
		List<Vector3> list2 = new List<Vector3>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (num3 + 2 < list.Count)
		{
			Vector3 vector = list[num3];
			Vector3 vector2 = list[num3 + 1];
			Vector3 p = list[num3 + 2];
			num2 = num3 + 2;
			if (!GClass635.smethod_0(maxStepDistToOffset, vector, vector2, p, chance, percentToSideOffset, turnSide, list2, ref num))
			{
				list2.Add(vector);
				list2.Add(vector2);
			}
			num3 += 2;
		}
		if (num2 < list.Count)
		{
			for (int i = num2; i < list.Count; i++)
			{
				Vector3 item = list[i];
				list2.Add(item);
			}
		}
		modifedWay = list2;
		return true;
	}

	// Token: 0x06002977 RID: 10615 RVA: 0x0031C9B0 File Offset: 0x0031ABB0
	public static bool ModifyZigZagAllSteps(Vector3[] corners, float offsetLength, float sideOffset, out List<Vector3> modifedWay)
	{
		List<Vector3> list = GClass635.smethod_5(corners, offsetLength);
		GClass855.SideTurn turnSide = GClass856.IsTrue100(50f) ? GClass855.SideTurn.right : GClass855.SideTurn.left;
		List<Vector3> list2 = new List<Vector3>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (num3 + 2 < list.Count)
		{
			Vector3 vector = list[num3];
			Vector3 vector2 = list[num3 + 1];
			Vector3 p = list[num3 + 2];
			num2 = num3 + 2;
			if (!GClass635.smethod_1(sideOffset, vector, vector2, p, turnSide, list2, ref num))
			{
				list2.Add(vector);
				list2.Add(vector2);
			}
			num3 += 2;
		}
		if (num2 < list.Count)
		{
			for (int i = num2; i < list.Count; i++)
			{
				Vector3 item = list[i];
				list2.Add(item);
			}
		}
		modifedWay = list2;
		return modifedWay.Count > 2;
	}

	// Token: 0x06002978 RID: 10616 RVA: 0x0031CA84 File Offset: 0x0031AC84
	public static bool smethod_0(float maxDist, Vector3 p1, Vector3 p2, Vector3 p3, float chance100, float percentToSideOffset, GClass855.SideTurn turnSide, List<Vector3> collectedPath, ref int debugIndex)
	{
		if (!GClass856.IsTrue100(chance100))
		{
			return false;
		}
		float magnitude = (p1 - p3).magnitude;
		if (magnitude < maxDist)
		{
			return false;
		}
		float num = percentToSideOffset * magnitude;
		Vector3 a = GClass855.Rotate90(GClass855.NormalizeFastSelf(p2 - p1), turnSide);
		NavMeshHit navMeshHit;
		return NavMesh.SamplePosition(p2 + a * num, out navMeshHit, num * 2f, -1) && GClass635.smethod_2(p1, p3, collectedPath, ref debugIndex, navMeshHit.position);
	}

	// Token: 0x06002979 RID: 10617 RVA: 0x0031CB00 File Offset: 0x0031AD00
	public static bool smethod_1(float sideOffset, Vector3 p1, Vector3 p2, Vector3 p3, GClass855.SideTurn turnSide, List<Vector3> collectedPath, ref int debugIndex)
	{
		if ((p1 - p3).magnitude < sideOffset * 2f)
		{
			return false;
		}
		Vector3 a = GClass855.Rotate90(GClass855.NormalizeFastSelf(p2 - p1), turnSide);
		NavMeshHit navMeshHit;
		return NavMesh.SamplePosition(p2 + a * sideOffset, out navMeshHit, sideOffset, -1) && GClass635.smethod_2(p1, p3, collectedPath, ref debugIndex, navMeshHit.position);
	}

	// Token: 0x0600297A RID: 10618 RVA: 0x0031CB68 File Offset: 0x0031AD68
	public static bool smethod_2(Vector3 p1, Vector3 p3, List<Vector3> collectedPath, ref int debugIndex, Vector3 possibleTestPoint)
	{
		Vector3[] array;
		Vector3[] array2;
		if (GClass635.smethod_4(p1, possibleTestPoint, out array) && GClass635.smethod_4(possibleTestPoint, p3, out array2) && !GClass635.smethod_3(array, array2))
		{
			for (int i = 0; i < array.Length; i++)
			{
				collectedPath.Add(array[i]);
			}
			for (int j = 1; j < array2.Length - 1; j++)
			{
				collectedPath.Add(array2[j]);
			}
			debugIndex++;
			return true;
		}
		return false;
	}

	// Token: 0x0600297B RID: 10619 RVA: 0x0031CBD8 File Offset: 0x0031ADD8
	public static bool smethod_3(Vector3[] path1, Vector3[] path2)
	{
		for (int i = 1; i < path1.Length - 1; i++)
		{
			Vector3 a = path1[i];
			for (int j = 1; j < path2.Length - 1; j++)
			{
				Vector3 b = path2[j];
				if ((a - b).sqrMagnitude < 0.01f)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600297C RID: 10620 RVA: 0x0031CC30 File Offset: 0x0031AE30
	public static bool smethod_4(Vector3 from, Vector3 to, out Vector3[] path)
	{
		if (NavMesh.CalculatePath(from, to, -1, GClass635.NavMeshPath_0) && GClass635.NavMeshPath_0.status == NavMeshPathStatus.PathComplete)
		{
			float magnitude = (from - to).magnitude;
			if (GClass635.NavMeshPath_0.CalculatePathLength() < magnitude * 1.35f)
			{
				path = GClass635.NavMeshPath_0.corners;
				return true;
			}
		}
		path = null;
		return false;
	}

	// Token: 0x0600297D RID: 10621 RVA: 0x0031CC90 File Offset: 0x0031AE90
	public static List<Vector3> smethod_5(Vector3[] corners, float stepLength)
	{
		List<Vector3> list = new List<Vector3>();
		int num = 0;
		for (int i = 0; i < corners.Length - 1; i++)
		{
			Vector3 vector = corners[i];
			Vector3 a = corners[i + 1];
			num = i + 1;
			Vector3 v = a - vector;
			Vector3 a2 = GClass855.NormalizeFastSelf(v);
			float num2 = v.magnitude;
			list.Add(vector);
			Vector3 vector2 = vector;
			if (num2 >= stepLength)
			{
				int num3 = 10;
				while (num2 > stepLength && num3 > 0)
				{
					num3--;
					if (num2 <= stepLength * 2f)
					{
						float d = num2 * 0.5f;
						vector2 += a2 * d;
						list.Add(vector2);
						break;
					}
					num2 -= stepLength;
					vector2 += a2 * stepLength;
					list.Add(vector2);
				}
			}
		}
		if (num < corners.Length)
		{
			for (int j = num; j < corners.Length; j++)
			{
				Vector3 item = corners[j];
				list.Add(item);
			}
		}
		return list;
	}

	// Token: 0x0600297E RID: 10622 RVA: 0x0031CD94 File Offset: 0x0031AF94
	public static bool smethod_6(List<Vector3> allModifWay, Vector3 c1)
	{
		if (allModifWay.Count == 0)
		{
			allModifWay.Add(c1);
			return true;
		}
		if (NavMesh.CalculatePath(allModifWay[allModifWay.Count - 1], c1, -1, GClass635.NavMeshPath_0) && GClass635.NavMeshPath_0.status == NavMeshPathStatus.PathComplete && GClass635.NavMeshPath_0.corners.Length != 0)
		{
			for (int i = 0; i < GClass635.NavMeshPath_0.corners.Length; i++)
			{
				Vector3 b = allModifWay[allModifWay.Count - 1];
				if ((GClass635.NavMeshPath_0.corners[i] - b).sqrMagnitude > 0.001f)
				{
					allModifWay.Add(GClass635.NavMeshPath_0.corners[i]);
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x040020FB RID: 8443
	[NonSerialized]
	public const float Float_0 = 0.001f;

	// Token: 0x040020FC RID: 8444
	[NonSerialized]
	public static NavMeshPath NavMeshPath_0 = new NavMeshPath();
}
