using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using UnityEngine;

// Token: 0x020000F5 RID: 245
public abstract class GClass369
{
	// Token: 0x06000682 RID: 1666 RVA: 0x0027FFC8 File Offset: 0x0027E1C8
	public static void ExceptWith<T>(this List<T> thisList, List<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (other.Count == 0)
		{
			return;
		}
		if (other == thisList)
		{
			thisList.Clear();
			return;
		}
		foreach (T item in other)
		{
			thisList.Remove(item);
		}
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x0028003C File Offset: 0x0027E23C
	public static string ParentsLog(GameObject go)
	{
		Transform transform = go.transform;
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		while (flag && num < 10)
		{
			num++;
			if (flag = (transform.parent != null))
			{
				transform = transform.transform.parent;
				stringBuilder.Append(" -> " + transform.name);
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x00179CEA File Offset: 0x00177EEA
	public static bool IsDisabledAtLocalGame(this WildSpawnType t)
	{
		return t.IsSectant() || t - WildSpawnType.bossZryachiy <= 1 || t - WildSpawnType.pmcBEAR <= 1;
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x002800A4 File Offset: 0x0027E2A4
	public static string WideLog(this Vector3 v)
	{
		return string.Concat(new string[]
		{
			v.x.ToString("0.000"),
			" ",
			v.y.ToString("0.000"),
			" ",
			v.z.ToString("0.000")
		});
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x00280108 File Offset: 0x0027E308
	public static bool CanShootToTarget(ShootPointClass shootToPoint, CustomNavigationPoint point, LayerMask mask, bool doubleSide = false)
	{
		bool flag = GClass369.CanShootToTarget(shootToPoint, point.FirePosition, mask, doubleSide);
		point.CanIShootToEnemy = flag;
		return flag;
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x0028012C File Offset: 0x0027E32C
	public static bool CanShootToTarget(ShootPointClass shootToPoint, GroupPointSearchData point, LayerMask mask, bool doubleSide = false)
	{
		bool flag = GClass369.CanShootToTarget(shootToPoint, point.Point.FirePosition, mask, doubleSide);
		point.CanIShootToEnemy = flag;
		return flag;
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x00179D07 File Offset: 0x00177F07
	public static void DebugDrawWay(Vector3[] way, Vector3 offset, Color c, float duration = 10f)
	{
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x00179D09 File Offset: 0x00177F09
	public static void DebugDrawWay<T>(T[] way, Vector3 offset, Color c, float duration = 10f) where T : IPositionPoint
	{
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x00280158 File Offset: 0x0027E358
	public static bool IsPointInsideDangerZone(BotOwner bot, Vector3 point)
	{
		BotZoneDangerAreas zoneDangerAreas = bot.BotsGroup.BotZone.ZoneDangerAreas;
		if (zoneDangerAreas.ActiveAreas.Count == 0)
		{
			return false;
		}
		using (HashSet<AIDangerArea>.Enumerator enumerator = zoneDangerAreas.ActiveAreas.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsPointInside(point))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x002801D4 File Offset: 0x0027E3D4
	public static bool CanShootToTarget(ShootPointClass shootToPoint, Vector3 firePos, LayerMask mask, bool doubleSide = false)
	{
		if (shootToPoint == null)
		{
			return false;
		}
		bool result = false;
		Vector3 vector = shootToPoint.Point - firePos;
		Ray ray = new Ray(firePos, vector);
		float magnitude = vector.magnitude;
		RaycastHit raycastHit;
		if (!Physics.Raycast(ray, out raycastHit, magnitude * shootToPoint.DistCoef, mask))
		{
			if (doubleSide)
			{
				if (!Physics.Raycast(new Ray(shootToPoint.Point, -vector), out raycastHit, magnitude, mask))
				{
					result = true;
				}
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x0600068C RID: 1676 RVA: 0x00179D0B File Offset: 0x00177F0B
	public static bool CanShoot(BotOwner bot, EnemyInfo enemyInfo)
	{
		return GClass369.CanShoot(bot.Fireport.position, enemyInfo);
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x00280248 File Offset: 0x0027E448
	public static bool CanShoot(Vector3 from, EnemyInfo enemyInfo)
	{
		from += Vector3.up;
		Vector3 direction = enemyInfo.GetBodyPartPosition() - from;
		float magnitude = direction.magnitude;
		RaycastHit raycastHit;
		return !Physics.Raycast(from, direction, out raycastHit, magnitude, LayerMaskClass.HighPolyWithTerrainMask);
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x00280294 File Offset: 0x0027E494
	public static int GetNearEntity(int count, Func<int, Vector3> getSegment)
	{
		float num = float.MaxValue;
		int result = -1;
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = getSegment(i);
			float num2 = vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
			if (num2 <= num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x002802F4 File Offset: 0x0027E4F4
	public static int GetNearEntity(Vector3 susPoint, IPositionPoint[] points)
	{
		float num = float.MaxValue;
		int result = -1;
		for (int i = 0; i < points.Length; i++)
		{
			Vector3 vector = susPoint - points[i].Position;
			float num2 = vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
			if (num2 <= num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x0028035C File Offset: 0x0027E55C
	public static int GetNearEntity<T>(Vector3 susPoint, List<T> points) where T : IPositionPoint
	{
		float num = float.MaxValue;
		int result = -1;
		for (int i = 0; i < points.Count; i++)
		{
			T t = points[i];
			Vector3 vector = susPoint - t.Position;
			float num2 = vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
			if (num2 <= num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x002803D8 File Offset: 0x0027E5D8
	public static int GetNearEntity(Vector3 susPoint, List<Vector3> points)
	{
		float num = float.MaxValue;
		int result = -1;
		for (int i = 0; i < points.Count; i++)
		{
			Vector3 vector = susPoint - points[i];
			float num2 = vector.x * vector.x + vector.y * vector.y + vector.z * vector.z;
			if (num2 <= num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x00179D1E File Offset: 0x00177F1E
	public static bool PointInOABB(Vector3 point, BoxCollider box)
	{
		return GClass369.PointInOABB(point, box.transform, box.size, box.center);
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x00280444 File Offset: 0x0027E644
	public static bool PointInOABB(Vector3 point, Transform boxPos, Vector3 boxSize, Vector3 centerOffset)
	{
		point = boxPos.transform.InverseTransformPoint(point) - centerOffset;
		float num = boxSize.x * 0.5f;
		float num2 = boxSize.y * 0.5f;
		float num3 = boxSize.z * 0.5f;
		return point.x < num && point.x > -num && point.y < num2 && point.y > -num2 && point.z < num3 && point.z > -num3;
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x002804CC File Offset: 0x0027E6CC
	public static bool PointInOABB(Vector3 point, Vector3 boxPos, Vector3 boxSize)
	{
		float num = boxSize.x * 0.5f;
		float num2 = boxSize.y * 0.5f;
		float num3 = boxSize.z * 0.5f;
		return point.x < boxPos.x + num && point.x > boxPos.x - num && point.y < boxPos.y + num2 && point.y > boxPos.y - num2 && point.z < boxPos.z + num3 && point.z > boxPos.z - num3;
	}

	// Token: 0x06000695 RID: 1685 RVA: 0x00280564 File Offset: 0x0027E764
	public static bool IsPointInside(Vector3 point, Vector3 s, Vector3 e)
	{
		return point.x < e.x && point.x > s.x && point.y < e.y && point.y > s.y && point.z < e.z && point.z > s.z;
	}

	// Token: 0x06000696 RID: 1686 RVA: 0x002805C8 File Offset: 0x0027E7C8
	public static List<GClass367> CovnertToSave(List<CustomNavigationPoint> points)
	{
		List<GClass367> list = new List<GClass367>();
		foreach (CustomNavigationPoint customNavigationPoint in points)
		{
			GClass367 item = new GClass367(customNavigationPoint.Position, customNavigationPoint.CoveringWeight, customNavigationPoint.Id);
			list.Add(item);
		}
		return list;
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x00179D38 File Offset: 0x00177F38
	public static void DrawGroups(List<CustomNavigationPoint> nearGroups, Vector3 CenterPos, CustomNavigationPoint betterPoint)
	{
	}

	// Token: 0x06000698 RID: 1688 RVA: 0x00179D3A File Offset: 0x00177F3A
	public static void DrawGroups(List<GClass367> nearGroups, Vector3 CenterPos, GClass367 betterPoint, HashSet<GClass367> cantHide = null)
	{
	}

	// Token: 0x06000699 RID: 1689 RVA: 0x00280638 File Offset: 0x0027E838
	public static bool HaveWall(Vector3 from, Vector3 to, float dist = 4f)
	{
		Vector3 direction = to - from;
		RaycastHit raycastHit;
		return Physics.Raycast(new Ray(from, direction), out raycastHit, dist, LayerMaskClass.HighPolyWithTerrainMask);
	}

	// Token: 0x0600069A RID: 1690 RVA: 0x0028066C File Offset: 0x0027E86C
	public static void Init()
	{
		if (GClass369.Bool_0)
		{
			return;
		}
		int[] array = new int[8];
		int num = 45;
		int num2 = 4;
		int num3 = 1;
		for (int i = 0; i < num2; i++)
		{
			if (i == 0)
			{
				array[0] = 0;
				array[7] = 180;
			}
			else
			{
				int num4 = i * num;
				int num5 = 360 - num4;
				array[num3] = num4;
				array[num3 + 1] = num5;
				num3 += 2;
			}
		}
		GClass369.smethod_0(Vector3.forward, array);
		GClass369.smethod_0(Vector3.left, array);
		GClass369.smethod_0(Vector3.right, array);
		GClass369.smethod_0(Vector3.back, array);
		GClass369.Bool_0 = true;
	}

	// Token: 0x0600069B RID: 1691 RVA: 0x00280710 File Offset: 0x0027E910
	public static Vector3 GetProjectionPoint(Vector3 p, Vector3 p1, Vector3 p2)
	{
		float num = p1.z - p2.z;
		if (num == 0f)
		{
			return new Vector3(p.x, p1.y, p1.z);
		}
		float num2 = p2.x - p1.x;
		if (num2 == 0f)
		{
			return new Vector3(p1.x, p1.y, p.z);
		}
		float num3 = p1.x * p2.z - p2.x * p1.z;
		float num4 = num2 * p.x - num * p.z;
		float num5 = -(num2 * num3 + num * num4) / (num2 * num2 + num * num);
		return new Vector3(-(num3 + num2 * num5) / num, p1.y, num5);
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x002807D0 File Offset: 0x0027E9D0
	public static Vector3 Test4Sides(Vector3 dir, Vector3 headPos)
	{
		dir.y = 0f;
		Vector3[] array = GClass369.smethod_1(dir);
		if (array == null)
		{
			Debug.LogError("can' find posible dirs");
			return dir;
		}
		foreach (Vector3 vector in array)
		{
			if (GClass369.TestDir(headPos, vector, LocalBotSettingsProviderClass.Core.PATROL_MIN_LIGHT_DIST))
			{
				return vector;
			}
		}
		return Vector3.one;
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x00280830 File Offset: 0x0027EA30
	public static float MaxRayDist8HorizontalSides(Vector3 startPos, out RaycastHit rayMax, float maxDist = 200f)
	{
		float num = float.MinValue;
		rayMax = default(RaycastHit);
		for (int i = 0; i < GClass369.AllBaseSides.Count; i++)
		{
			Vector3 direction = GClass369.AllBaseSides[i];
			RaycastHit raycastHit;
			if (!Physics.Raycast(new Ray(startPos, direction), out raycastHit, maxDist, LayerMaskClass.HighPolyWithTerrainMask))
			{
				return float.MaxValue;
			}
			if (raycastHit.distance > num)
			{
				rayMax = raycastHit;
				num = raycastHit.distance;
			}
		}
		return num;
	}

	// Token: 0x0600069E RID: 1694 RVA: 0x002808AC File Offset: 0x0027EAAC
	public static bool TestDir(Vector3 headPos, Vector3 dir, float dist, out Vector3? outPos)
	{
		outPos = null;
		RaycastHit raycastHit;
		bool flag = Physics.Raycast(new Ray(headPos, dir), out raycastHit, dist, LayerMaskClass.HighPolyWithTerrainMask);
		bool result = !flag;
		if (flag)
		{
			outPos = new Vector3?(raycastHit.point);
		}
		return result;
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x002808F8 File Offset: 0x0027EAF8
	public static bool TestDir(Vector3 headPos, Vector3 dir, float dist)
	{
		Vector3? vector;
		return GClass369.TestDir(headPos, dir, dist, out vector);
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x00179D3C File Offset: 0x00177F3C
	public static Vector3? GetCrossPoint(GClass365 p1, GClass365 p2)
	{
		return GClass369.GetCrossPoint(p1.a, p1.b, p2.a, p2.b);
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x00280910 File Offset: 0x0027EB10
	public static Vector3? GetCrossPoint(Vector3 a1, Vector3 b1, Vector3 a2, Vector3 b2)
	{
		GClass366 gclass = GClass369.smethod_2(new GClass366(a1), new GClass366(b1), new GClass366(a2), new GClass366(b2));
		if (gclass != null)
		{
			return new Vector3?(new Vector3(gclass.x, a1.y, gclass.y));
		}
		return null;
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x00280964 File Offset: 0x0027EB64
	public static Vector3 LerpPointWithControl(Vector3 start, Vector3 trg, Vector3 control, float time)
	{
		float num = 1f - time;
		float num2 = num * num;
		float num3 = time * time;
		float x = num2 * start.x + 2f * time * num * control.x + num3 * trg.x;
		float y = num2 * start.y + 2f * time * num * control.y + num3 * trg.y;
		float z = num2 * start.z + 2f * time * num * control.z + num3 * trg.z;
		return new Vector3(x, y, z);
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x002809F4 File Offset: 0x0027EBF4
	public static GClass612[] DebugBotScatterings()
	{
		return new List<GClass612>
		{
			new GClass612("smg", 0.3f, 0.15f, 0.04f),
			new GClass612("pistol", 0.3f, 0.15f, 0.04f),
			new GClass612("sniperRifle", 0.3f, 0.15f, 0.04f),
			new GClass612("shotgun", 0.3f, 0.15f, 0.04f),
			new GClass612("assaultRifle", 0.3f, 0.15f, 0.04f),
			new GClass612("assaultCarbine", 0.3f, 0.15f, 0.04f)
		}.ToArray();
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x00280AC8 File Offset: 0x0027ECC8
	public static void smethod_0(Vector3 startDir, int[] indexOfDirs)
	{
		Vector3[] array = new Vector3[8];
		for (int i = 0; i < 8; i++)
		{
			int num = indexOfDirs[i];
			Vector3 vector = GClass855.RotateOnAngUp(startDir, GClass856.GreateRandom((float)num, 0.1f));
			array[i] = vector;
		}
		GClass369.Dictionary_0.Add(startDir, array);
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x00280B14 File Offset: 0x0027ED14
	public static Vector3[] smethod_1(Vector3 dir)
	{
		float num = float.MaxValue;
		Vector3[] result = null;
		foreach (KeyValuePair<Vector3, Vector3[]> keyValuePair in GClass369.Dictionary_0)
		{
			float num2 = Vector3.Angle(dir, keyValuePair.Key);
			if (num2 < num)
			{
				num = num2;
				result = keyValuePair.Value;
			}
		}
		return result;
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x00280B88 File Offset: 0x0027ED88
	public static GClass366 smethod_2(GClass366 p1, GClass366 p2, GClass366 p3, GClass366 p4)
	{
		float num = (p1.x - p2.x) * (p4.y - p3.y) - (p1.y - p2.y) * (p4.x - p3.x);
		float num2 = (p1.x - p3.x) * (p4.y - p3.y) - (p1.y - p3.y) * (p4.x - p3.x);
		float num3 = (p1.x - p2.x) * (p1.y - p3.y) - (p1.y - p2.y) * (p1.x - p3.x);
		if (num == 0f)
		{
			return null;
		}
		float num4 = num2 / num;
		float num5 = num3 / num;
		if (num4 >= 0f && num4 <= 1f && num5 >= 0f && num5 <= 1f)
		{
			float dx = p1.x + num4 * (p2.x - p1.x);
			float dy = p1.y + num4 * (p2.y - p1.y);
			return new GClass366(dx, dy);
		}
		return null;
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x00179D5B File Offset: 0x00177F5B
	public static float SDistHorizontal(Vector3 v)
	{
		return v.x * v.x + v.z * v.z;
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x00280CAC File Offset: 0x0027EEAC
	static GClass369()
	{
		GClass369.BaseDirections.Add(new Vector3(1f, 0f, 0f));
		GClass369.BaseDirections.Add(new Vector3(0f, 0f, -1f));
		GClass369.BaseDirections.Add(new Vector3(0f, 0f, 1f));
		GClass369.BaseDirections.Add(new Vector3(-1f, 0f, 0f));
		GClass369.BaseDirections8.Add(new Vector3(1f, 0f, 0f));
		GClass369.BaseDirections8.Add(new Vector3(0f, 0f, -1f));
		GClass369.BaseDirections8.Add(new Vector3(0f, 0f, 1f));
		GClass369.BaseDirections8.Add(new Vector3(-1f, 0f, 0f));
		GClass369.BaseDirections8.Add(GClass855.NormalizeFastSelf(new Vector3(1f, 0f, 1f)));
		GClass369.BaseDirections8.Add(GClass855.NormalizeFastSelf(new Vector3(1f, 0f, -1f)));
		GClass369.BaseDirections8.Add(GClass855.NormalizeFastSelf(new Vector3(-1f, 0f, 1f)));
		GClass369.BaseDirections8.Add(GClass855.NormalizeFastSelf(new Vector3(-1f, 0f, -1f)));
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x00280F50 File Offset: 0x0027F150
	public static void DebugDrawArc(Vector3 p1, Vector3 p2, float height, float duration, Color color)
	{
		Vector3 b = Vector3.up * height;
		Debug.DrawLine(p1, p1 + b, color, duration);
		Debug.DrawLine(p2, p2 + b, color, duration);
		Debug.DrawLine(p1 + b, p2 + b, color, duration);
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x00280FA0 File Offset: 0x0027F1A0
	public static bool IsPointOnWay(Vector3[] path, Vector3 p, float distToBeClose, int startIndex, int maxPointToCheck = 5)
	{
		int num = Mathf.Min(path.Length, maxPointToCheck + startIndex);
		for (int i = 1 + startIndex; i < num; i++)
		{
			Vector3 p2 = path[i - 1];
			Vector3 p3 = path[i];
			if ((GClass369.GetProjectionPoint(p, p2, p3) - p).magnitude < distToBeClose)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04000601 RID: 1537
	public const int DIRS_COUNT = 8;

	// Token: 0x04000602 RID: 1538
	public static List<Vector3> BaseDirections = new List<Vector3>();

	// Token: 0x04000603 RID: 1539
	public static List<Vector3> BaseDirections8 = new List<Vector3>();

	// Token: 0x04000604 RID: 1540
	public static readonly List<Vector3> AllBaseSides = new List<Vector3>(8)
	{
		new Vector3(0f, 0f, 1f),
		new Vector3(1f, 0f, 0f),
		new Vector3(0f, 0f, -1f),
		new Vector3(-1f, 0f, 0f),
		new Vector3(1f, 0f, 1f).normalized,
		new Vector3(1f, 0f, -1f).normalized,
		new Vector3(-1f, 0f, 1f).normalized,
		new Vector3(-1f, 0f, -1f).normalized
	};

	// Token: 0x04000605 RID: 1541
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x04000606 RID: 1542
	[NonSerialized]
	public static Dictionary<Vector3, Vector3[]> Dictionary_0 = new Dictionary<Vector3, Vector3[]>();
}
