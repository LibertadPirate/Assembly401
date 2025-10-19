using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000233 RID: 563
[Serializable]
public class NavGraphEditorPoint : IPositionPoint
{
	// Token: 0x06000DA1 RID: 3489 RVA: 0x0029F288 File Offset: 0x0029D488
	public static NavGraphEditorPoint Create(Vector3 p, GroupPoint coverPoint, int id, NavGraphVoxel voxel, NavGraphContainer container, ReachableClass reachable)
	{
		NavGraphEditorPoint navGraphEditorPoint = new NavGraphEditorPoint(p, id, reachable);
		voxel.AddPoint(navGraphEditorPoint);
		container.Points.Add(navGraphEditorPoint);
		navGraphEditorPoint.SetCoverData(coverPoint);
		return navGraphEditorPoint;
	}

	// Token: 0x06000DA2 RID: 3490 RVA: 0x0029F2BC File Offset: 0x0029D4BC
	public static NavGraphEditorPoint Create(Vector3 p, PatrolPoint pointToAdd, int id, NavGraphVoxel voxel, NavGraphContainer container, ReachableClass reachable)
	{
		NavGraphEditorPoint navGraphEditorPoint = new NavGraphEditorPoint(p, id, reachable);
		voxel.AddPoint(navGraphEditorPoint);
		container.Points.Add(navGraphEditorPoint);
		navGraphEditorPoint.method_0(pointToAdd);
		return navGraphEditorPoint;
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x0029F2F0 File Offset: 0x0029D4F0
	public static NavGraphEditorPoint Create(Vector3 p, int id, NavGraphVoxel voxel, NavGraphContainer container, ReachableClass reachable)
	{
		NavGraphEditorPoint navGraphEditorPoint = new NavGraphEditorPoint(p, id, reachable);
		voxel.AddPoint(navGraphEditorPoint);
		container.Points.Add(navGraphEditorPoint);
		return navGraphEditorPoint;
	}

	// Token: 0x17000368 RID: 872
	// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x0017EA3C File Offset: 0x0017CC3C
	// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x0017EA44 File Offset: 0x0017CC44
	public GroupPoint CoverData { get; set; }

	// Token: 0x17000369 RID: 873
	// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x0017EA4D File Offset: 0x0017CC4D
	public int CoverDataId
	{
		get
		{
			return this._coverId;
		}
	}

	// Token: 0x1700036A RID: 874
	// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0017EA55 File Offset: 0x0017CC55
	// (set) Token: 0x06000DA8 RID: 3496 RVA: 0x0017EA5D File Offset: 0x0017CC5D
	public NavGraphEditorPoint nodeFrom { get; set; }

	// Token: 0x1700036B RID: 875
	// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x0017EA66 File Offset: 0x0017CC66
	public Vector3 Position
	{
		get
		{
			return this._position;
		}
	}

	// Token: 0x1700036C RID: 876
	// (get) Token: 0x06000DAA RID: 3498 RVA: 0x0017EA6E File Offset: 0x0017CC6E
	public bool HaveLinkedCover
	{
		get
		{
			return this.CoverData != null;
		}
	}

	// Token: 0x1700036D RID: 877
	// (get) Token: 0x06000DAB RID: 3499 RVA: 0x0017EA79 File Offset: 0x0017CC79
	public bool HaveCoverId
	{
		get
		{
			return this._coverId > 0;
		}
	}

	// Token: 0x1700036E RID: 878
	// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0017EA84 File Offset: 0x0017CC84
	public bool HavePatrol
	{
		get
		{
			return this.PatrolPoint_0 != null;
		}
	}

	// Token: 0x1700036F RID: 879
	// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0017EA92 File Offset: 0x0017CC92
	public bool HaveData
	{
		get
		{
			return this.HavePatrol || this.HaveLinkedCover;
		}
	}

	// Token: 0x17000370 RID: 880
	// (get) Token: 0x06000DAE RID: 3502 RVA: 0x0017EAA4 File Offset: 0x0017CCA4
	// (set) Token: 0x06000DAF RID: 3503 RVA: 0x0017EAAC File Offset: 0x0017CCAC
	public FloatContainer FloatContainer { get; set; }

	// Token: 0x17000371 RID: 881
	// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x0017EAB5 File Offset: 0x0017CCB5
	// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x0017EABD File Offset: 0x0017CCBD
	public NavGraphEditorPoint ParentPointSearchWay
	{
		get
		{
			return this._parentPointSearchWay;
		}
		set
		{
			this._parentPointSearchWay = value;
			this.ParentPointSearchWayId = ((value == null) ? -1 : this._parentPointSearchWay.Id);
		}
	}

	// Token: 0x06000DB2 RID: 3506 RVA: 0x0017EADD File Offset: 0x0017CCDD
	public bool CanReach(NavGraphEditorPoint navGraphEditor)
	{
		return this.Reachable.Id == navGraphEditor.Reachable.Id;
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x0029F31C File Offset: 0x0029D51C
	public static void ConnectPoints(NavGraphEditorPoint p1, NavGraphEditorPoint p2)
	{
		ReachableClass reachable;
		if (p1.Reachable.Count > p2.Reachable.Count)
		{
			reachable = p2.Reachable;
			using (HashSet<NavGraphEditorPoint>.Enumerator enumerator = p2.Reachable.Points.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					NavGraphEditorPoint p3 = enumerator.Current;
					p1.Reachable.Add(p3);
				}
				goto IL_A8;
			}
		}
		reachable = p1.Reachable;
		foreach (NavGraphEditorPoint p4 in p1.Reachable.Points)
		{
			p2.Reachable.Add(p4);
		}
		IL_A8:
		reachable.SetDeprecated();
	}

	// Token: 0x17000372 RID: 882
	// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0017EAF7 File Offset: 0x0017CCF7
	// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x0017EAFF File Offset: 0x0017CCFF
	public int ParentPointSearchWayId { get; set; } = -1;

	// Token: 0x06000DB6 RID: 3510 RVA: 0x0029F3F4 File Offset: 0x0029D5F4
	public NavGraphEditorPoint(Vector3 p, int id, ReachableClass reachable)
	{
		this.Reachable = reachable;
		this.Reachable.Add(this);
		this.Id = id;
		this._position = p;
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x0017EB08 File Offset: 0x0017CD08
	public void SetCoverData(GroupPoint point)
	{
		this.CoverData = point;
		this._coverId = point.Id;
		this.SearchWayId = 0;
		this.SearchCoverId = 0U;
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x0017EB2B File Offset: 0x0017CD2B
	public void AddWay(NavGraphEditorPointWay p1)
	{
		this.ClosestPointsWaysIds.Add(p1.Id);
		this.ClosestPointsWaysArray.Add(p1);
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x0029F450 File Offset: 0x0029D650
	public void Copy(NavGraphVoxel voxel, NavGraphContainer nContainer)
	{
		bool flag = this.CoverData != null;
		bool flag2 = this.PatrolPoint_0 != null;
		NavGraphEditorPoint navGraphEditorPoint = new NavGraphEditorPoint(this.Position, this.Id, this.Reachable);
		voxel.AddPoint(navGraphEditorPoint);
		nContainer.Points.Add(navGraphEditorPoint);
		if (flag2)
		{
			navGraphEditorPoint.method_0(this.PatrolPoint_0);
		}
		if (flag)
		{
			navGraphEditorPoint.SetCoverData(this.CoverData);
		}
	}

	// Token: 0x06000DBA RID: 3514 RVA: 0x0017EB4A File Offset: 0x0017CD4A
	public void method_0(PatrolPoint pointToAdd)
	{
		this.PatrolPoint_0 = pointToAdd;
	}

	// Token: 0x04000BBA RID: 3002
	[NonSerialized]
	public HashSet<NavGraphEditorPoint> ClosestPointsAsPoints = new HashSet<NavGraphEditorPoint>();

	// Token: 0x04000BBB RID: 3003
	public List<int> ClosestPointsWaysIds = new List<int>();

	// Token: 0x04000BBC RID: 3004
	[NonSerialized]
	public List<NavGraphEditorPointWay> ClosestPointsWaysArray = new List<NavGraphEditorPointWay>();

	// Token: 0x04000BBD RID: 3005
	[NonSerialized]
	public ReachableClass Reachable;

	// Token: 0x04000BBE RID: 3006
	public int Id;

	// Token: 0x04000BBF RID: 3007
	public Vector3 _position;

	// Token: 0x04000BC0 RID: 3008
	[NonSerialized]
	public bool IsInited;

	// Token: 0x04000BC1 RID: 3009
	[NonSerialized]
	public float pathLength;

	// Token: 0x04000BC2 RID: 3010
	public int _coverId;

	// Token: 0x04000BC3 RID: 3011
	public NavGraphEditorPoint _parentPointSearchWay;

	// Token: 0x04000BC4 RID: 3012
	[NonSerialized]
	public int SearchWayId;

	// Token: 0x04000BC5 RID: 3013
	[NonSerialized]
	public uint SearchCoverId;

	// Token: 0x04000BC6 RID: 3014
	[NonSerialized]
	public PatrolPoint PatrolPoint_0;

	// Token: 0x04000BC7 RID: 3015
	[CompilerGenerated]
	[NonSerialized]
	public GroupPoint GroupPoint_0;
}
