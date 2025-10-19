using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x0200022D RID: 557
public class GClass417
{
	// Token: 0x06000D5D RID: 3421 RVA: 0x0029D1D4 File Offset: 0x0029B3D4
	public static void CachePathesToVoxel(NavGraphVoxel navGraphVoxel, bool withDebug = false)
	{
		GClass417.Struct7 @struct;
		@struct.withDebug = withDebug;
		HashSet<int> usedPathes = new HashSet<int>();
		HashSet<NavGraphEditorPathValue> hashSet = new HashSet<NavGraphEditorPathValue>();
		GClass417.smethod_3(navGraphVoxel, usedPathes, hashSet, ref @struct);
		foreach (NavGraphVoxel voxel in navGraphVoxel.Neightbourhoods)
		{
			GClass417.smethod_3(voxel, usedPathes, hashSet, ref @struct);
		}
		List<NavGraphEditorPathValue> list = hashSet.ToList<NavGraphEditorPathValue>();
		GClass417.smethod_0(navGraphVoxel, list, @struct.withDebug);
		navGraphVoxel.Pathes = list;
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x0029D264 File Offset: 0x0029B464
	public static void smethod_0(NavGraphVoxel navGraphVoxel, List<NavGraphEditorPathValue> list, bool withDebug = false)
	{
		if (list.Count == 0)
		{
			return;
		}
		HashSet<NavGraphEditorPathValue> hashSet = new HashSet<NavGraphEditorPathValue>();
		list.Max(new Func<NavGraphEditorPathValue, float>(GClass417.Class157.class157_0.method_0));
		Vector3 vector = navGraphVoxel.GetSize() * 0.5f;
		Vector3 vector2 = navGraphVoxel.Position + vector;
		Vector3 p = new Vector3(vector2.x + vector.x, 0f, vector2.z + vector.z);
		Vector3 p2 = new Vector3(vector2.x + vector.x, 0f, vector2.z - vector.z);
		Vector3 p3 = new Vector3(vector2.x - vector.x, 0f, vector2.z - vector.z);
		Vector3 p4 = new Vector3(vector2.x - vector.x, 0f, vector2.z + vector.z);
		foreach (NavGraphEditorPathValue navGraphEditorPathValue in list)
		{
			NavGraphEditorPath path = navGraphEditorPathValue.Path;
			Vector3 position = path.From.Position;
			Vector3 position2 = path.To.Position;
			bool flag;
			if (flag = (GClass369.PointInOABB(position, vector2, vector * 2f) || GClass369.PointInOABB(position2, vector2, vector * 2f)))
			{
				Debug.DrawRay(position, Vector3.up * 4f, Color.cyan, 5f);
			}
			if (path.Dist > vector.x && !flag && GClass417.smethod_1(p, p2, p3, p4, position, position2))
			{
				flag = true;
			}
			if (flag)
			{
				hashSet.Add(navGraphEditorPathValue);
			}
		}
		foreach (NavGraphEditorPathValue navGraphEditorPathValue2 in list)
		{
			if (hashSet.Contains(navGraphEditorPathValue2))
			{
				navGraphEditorPathValue2.Coef = 100f;
			}
			else
			{
				navGraphEditorPathValue2.Coef = 50f;
			}
		}
	}

	// Token: 0x06000D5F RID: 3423 RVA: 0x0029D4A0 File Offset: 0x0029B6A0
	public static bool smethod_1(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 tmp1, Vector3 tmp2)
	{
		return GClass369.GetCrossPoint(p1, p2, tmp1, tmp2) != null || GClass369.GetCrossPoint(p2, p3, tmp1, tmp2) != null || GClass369.GetCrossPoint(p3, p4, tmp1, tmp2) != null || GClass369.GetCrossPoint(p4, p1, tmp1, tmp2) != null;
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x0029D50C File Offset: 0x0029B70C
	public static void smethod_2(NavGraphEditorPoint point, HashSet<int> usedPath, HashSet<NavGraphEditorPathValue> navGraphEditorPaths, float curDist, float maxDist, int iteration, bool withDebug = false)
	{
		iteration++;
		if (iteration > 10)
		{
			return;
		}
		foreach (NavGraphEditorPointWay navGraphEditorPointWay in point.ClosestPointsWaysArray)
		{
			if (!usedPath.Contains(navGraphEditorPointWay.Path.Id))
			{
				usedPath.Add(navGraphEditorPointWay.Path.Id);
				NavGraphEditorPathValue item = new NavGraphEditorPathValue(navGraphEditorPointWay.Path, iteration);
				navGraphEditorPaths.Add(item);
				float num = curDist + navGraphEditorPointWay.Path.Dist;
				if (num < maxDist)
				{
					GClass417.smethod_2(navGraphEditorPointWay.TargetPoint, usedPath, navGraphEditorPaths, num, maxDist, iteration, withDebug);
				}
			}
		}
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x0029D5CC File Offset: 0x0029B7CC
	[CompilerGenerated]
	public static void smethod_3(NavGraphVoxel voxel, HashSet<int> usedPathes, HashSet<NavGraphEditorPathValue> navGraphEditorPaths, ref GClass417.Struct7 struct7_0)
	{
		foreach (NavGraphEditorPoint point in voxel.Points)
		{
			GClass417.smethod_2(point, usedPathes, navGraphEditorPaths, 0f, 8f, 0, struct7_0.withDebug);
		}
	}

	// Token: 0x04000B92 RID: 2962
	public const int MAX_ITERATION = 10;

	// Token: 0x0200224E RID: 8782
	[CompilerGenerated]
	[Serializable]
	public class Class157
	{
		// Token: 0x06010DFE RID: 69118 RVA: 0x0022F7F1 File Offset: 0x0022D9F1
		public float method_0(NavGraphEditorPathValue x)
		{
			return x.Coef;
		}

		// Token: 0x0400D060 RID: 53344
		public static readonly GClass417.Class157 class157_0 = new GClass417.Class157();

		// Token: 0x0400D061 RID: 53345
		public static Func<NavGraphEditorPathValue, float> func_0;
	}

	// Token: 0x0200224F RID: 8783
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct7
	{
		// Token: 0x0400D062 RID: 53346
		public bool withDebug;
	}
}
