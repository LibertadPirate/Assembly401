using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020001DD RID: 477
public class StartCoverFinderTester : MonoBehaviour
{
	// Token: 0x06000B0D RID: 2829 RVA: 0x0017D001 File Offset: 0x0017B201
	public void DoFind(AICoversData data)
	{
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x0017D003 File Offset: 0x0017B203
	public void DropLastPoint()
	{
		this.LastPoint = null;
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x0017D00C File Offset: 0x0017B20C
	public void ManualUpdate()
	{
		if (!this.WorkOnUpdate)
		{
			return;
		}
		this.DoSearch();
	}

	// Token: 0x06000B10 RID: 2832 RVA: 0x00292670 File Offset: 0x00290870
	public void DoSearch()
	{
		if (this.CoversData == null)
		{
			this.CoversData = AICoversData.CreateOrFind(false);
			this.CoversData.RestoreData();
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		this.LastSearched = this.GetStartPoint2(this.CoversData, base.transform.position);
		stopwatch.Stop();
		UnityEngine.Debug.LogError(string.Format("period big inner:{0}", stopwatch.ElapsedTicks));
		Stopwatch stopwatch2 = new Stopwatch();
		stopwatch2.Start();
		this.LastSearched = this.GetStartPoint(this.CoversData, base.transform.position);
		stopwatch2.Stop();
		UnityEngine.Debug.LogError(string.Format("period big outher:{0}", stopwatch2.ElapsedTicks));
		Stopwatch stopwatch3 = new Stopwatch();
		stopwatch3.Start();
		this.LastSearched = this.GetStartPointSingle(this.CoversData, base.transform.position);
		stopwatch3.Stop();
		UnityEngine.Debug.LogError(string.Format("period single:{0}", stopwatch3.ElapsedTicks));
	}

	// Token: 0x06000B11 RID: 2833 RVA: 0x00292780 File Offset: 0x00290980
	public void OnDrawGizmos()
	{
		if (this.LastVoxel != null)
		{
			List<NavGraphVoxelSimple> voxelesExtended = this.CoversData.GetVoxelesExtended((int)this.LastVoxel.IndexX, (int)this.LastVoxel.IndexY, (int)this.LastVoxel.IndexZ, 1, false);
			List<NavGraphVoxelSimple> list = voxelesExtended.Where(new Func<NavGraphVoxelSimple, bool>(StartCoverFinderTester.Class126.class126_0.method_0)).ToList<NavGraphVoxelSimple>();
			List<NavGraphVoxelSimple> list2 = voxelesExtended.Where(new Func<NavGraphVoxelSimple, bool>(StartCoverFinderTester.Class126.class126_0.method_1)).ToList<NavGraphVoxelSimple>();
			Color color = Color.cyan;
			Gizmos.color = color;
			foreach (NavGraphVoxelSimple navGraphVoxelSimple in list2)
			{
				navGraphVoxelSimple.DrawGizmos(false, false, -1f, true, new Color?(color));
			}
			color = Color.blue;
			color.a = 0.5f;
			foreach (NavGraphVoxelSimple navGraphVoxelSimple2 in list)
			{
				Gizmos.color = color;
				navGraphVoxelSimple2.DrawGizmos(false, false, -1f, true, new Color?(color));
			}
		}
		if (this.LastSearched != null)
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawSphere(this.LastSearched.Position, 0.3f);
			Gizmos.DrawWireSphere(this.LastSearched.Position, 0.4f);
			Gizmos.color = Color.white;
			Gizmos.DrawLine(this.LastSearched.Position, base.transform.position);
			return;
		}
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(base.transform.position, 0.3f);
		Gizmos.DrawWireSphere(base.transform.position, 0.4f);
	}

	// Token: 0x06000B12 RID: 2834 RVA: 0x0029296C File Offset: 0x00290B6C
	public GroupPoint GetStartPointSingle(AICoversData data, Vector3 pos)
	{
		StartCoverFinderTester.Class127 @class = new StartCoverFinderTester.Class127();
		@class.startCoverFinderTester_0 = this;
		@class.pos = pos;
		this.LastVoxel = data.GetVoxelSafe(@class.pos, false);
		if (this.LastVoxel.Points != null && this.LastVoxel.Points.Count > 0)
		{
			int nearEntity = GClass369.GetNearEntity(this.LastVoxel.Points.Count, new Func<int, Vector3>(@class.method_0));
			return this.LastVoxel.Points[nearEntity];
		}
		return this.LastVoxel.PointStartSearch;
	}

	// Token: 0x06000B13 RID: 2835 RVA: 0x00292A00 File Offset: 0x00290C00
	public GroupPoint GetStartPoint2(AICoversData data, Vector3 pos)
	{
		this.LastVoxel = data.GetVoxelSafe(pos, false);
		if (this.LastPoint != null)
		{
			Vector3 vector = this.LastPoint.Position - pos;
			if (Mathf.Abs(vector.y) < 1f && vector.sqrMagnitude < 16f)
			{
				return this.LastPoint;
			}
		}
		if (this.LastVoxel == null)
		{
			return null;
		}
		GroupPoint pointStartSearch = this.LastVoxel.PointStartSearch;
		GroupPoint closestsPointInVoxelesExtended = data.GetClosestsPointInVoxelesExtended((int)this.LastVoxel.IndexX, (int)this.LastVoxel.IndexY, (int)this.LastVoxel.IndexZ, 1, pos, null, true);
		if (closestsPointInVoxelesExtended != null)
		{
			return closestsPointInVoxelesExtended;
		}
		if (pointStartSearch == null)
		{
			using (List<GroupPoint>.Enumerator enumerator = this.LastVoxel.Points.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return null;
		}
		return pointStartSearch;
	}

	// Token: 0x06000B14 RID: 2836 RVA: 0x00292AFC File Offset: 0x00290CFC
	public GroupPoint GetStartPoint(AICoversData data, Vector3 pos)
	{
		this.LastVoxel = data.GetVoxelSafe(pos, false);
		if (this.LastPoint != null)
		{
			Vector3 vector = this.LastPoint.Position - pos;
			if (Mathf.Abs(vector.y) < 1f && vector.sqrMagnitude < 16f)
			{
				return this.LastPoint;
			}
		}
		if (this.LastVoxel == null)
		{
			return null;
		}
		GroupPoint pointStartSearch = this.LastVoxel.PointStartSearch;
		List<NavGraphVoxelSimple> voxelesExtended = data.GetVoxelesExtended((int)this.LastVoxel.IndexX, (int)this.LastVoxel.IndexY, (int)this.LastVoxel.IndexZ, 1, true);
		if (voxelesExtended.Count > 0)
		{
			GroupPoint result = null;
			float num = float.MaxValue;
			int num2 = 0;
			foreach (NavGraphVoxelSimple navGraphVoxelSimple in voxelesExtended)
			{
				for (int i = 0; i < navGraphVoxelSimple.Points.Count; i++)
				{
					num2++;
					GroupPoint groupPoint = navGraphVoxelSimple.Points[i];
					float sqrMagnitude = (groupPoint.Position - pos).sqrMagnitude;
					if (sqrMagnitude < num)
					{
						num = sqrMagnitude;
						result = groupPoint;
					}
				}
			}
			return result;
		}
		if (pointStartSearch == null)
		{
			using (List<GroupPoint>.Enumerator enumerator2 = this.LastVoxel.Points.GetEnumerator())
			{
				if (enumerator2.MoveNext())
				{
					return enumerator2.Current;
				}
			}
			return null;
		}
		return pointStartSearch;
	}

	// Token: 0x0400090D RID: 2317
	public GroupPoint LastPoint;

	// Token: 0x0400090E RID: 2318
	public bool WorkOnUpdate = true;

	// Token: 0x0400090F RID: 2319
	public AICoversData CoversData;

	// Token: 0x04000910 RID: 2320
	public GroupPoint LastSearched;

	// Token: 0x04000911 RID: 2321
	public NavGraphVoxelSimple LastVoxel;

	// Token: 0x0200222E RID: 8750
	[CompilerGenerated]
	[Serializable]
	public class Class126
	{
		// Token: 0x06010DA0 RID: 69024 RVA: 0x0022F345 File Offset: 0x0022D545
		public bool method_0(NavGraphVoxelSimple x)
		{
			return x.Points != null && x.Points.Count > 0;
		}

		// Token: 0x06010DA1 RID: 69025 RVA: 0x0022F35F File Offset: 0x0022D55F
		public bool method_1(NavGraphVoxelSimple x)
		{
			return x.Points == null || x.Points.Count <= 0;
		}

		// Token: 0x0400D011 RID: 53265
		public static readonly StartCoverFinderTester.Class126 class126_0 = new StartCoverFinderTester.Class126();

		// Token: 0x0400D012 RID: 53266
		public static Func<NavGraphVoxelSimple, bool> func_0;

		// Token: 0x0400D013 RID: 53267
		public static Func<NavGraphVoxelSimple, bool> func_1;
	}

	// Token: 0x0200222F RID: 8751
	[CompilerGenerated]
	public class Class127
	{
		// Token: 0x06010DA3 RID: 69027 RVA: 0x0022F384 File Offset: 0x0022D584
		public Vector3 method_0(int i)
		{
			return this.startCoverFinderTester_0.LastVoxel.Points[i].Position - this.pos;
		}

		// Token: 0x0400D014 RID: 53268
		public StartCoverFinderTester startCoverFinderTester_0;

		// Token: 0x0400D015 RID: 53269
		public Vector3 pos;
	}
}
