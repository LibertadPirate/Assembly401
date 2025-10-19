using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000239 RID: 569
[Serializable]
public class NavGraphVoxelSimple : NavGraphVoxelBase
{
	// Token: 0x17000377 RID: 887
	// (get) Token: 0x06000DDC RID: 3548 RVA: 0x0017ED68 File Offset: 0x0017CF68
	public bool HaveStartPointId
	{
		get
		{
			return this._closetsPointId > 0;
		}
	}

	// Token: 0x17000378 RID: 888
	// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0017ED73 File Offset: 0x0017CF73
	// (set) Token: 0x06000DDE RID: 3550 RVA: 0x0017ED7B File Offset: 0x0017CF7B
	public GroupPoint PointStartSearch { get; set; }

	// Token: 0x06000DDF RID: 3551 RVA: 0x0029F8A8 File Offset: 0x0029DAA8
	public NavGraphVoxelSimple(Vector3 pos, int indexX, int indexY, int indexZ, int id) : base(pos, indexX, indexY, indexZ, id)
	{
	}

	// Token: 0x06000DE0 RID: 3552 RVA: 0x0017ED84 File Offset: 0x0017CF84
	public void AddCover(GroupPoint cover)
	{
		this.Points.Add(cover);
		this.PointsIds.Add(cover.Id);
	}

	// Token: 0x06000DE1 RID: 3553 RVA: 0x0017EDA3 File Offset: 0x0017CFA3
	public void AddMine(PlantedMineAIInfo mine)
	{
		this.Mines.Add(mine);
	}

	// Token: 0x06000DE2 RID: 3554 RVA: 0x0017EDB1 File Offset: 0x0017CFB1
	public void RemoveMine(PlantedMineAIInfo mine)
	{
		this.Mines.Remove(mine);
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x0017EDC0 File Offset: 0x0017CFC0
	public void AddPlaceToAvoid(IPositionPoint mine)
	{
		if (this.PlacesToAvoid == null)
		{
			this.PlacesToAvoid = new List<IPositionPoint>();
		}
		this.PlacesToAvoid.Add(mine);
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x0017EDE1 File Offset: 0x0017CFE1
	public void RemovePlaceToAvoid(IPositionPoint mine)
	{
		this.PlacesToAvoid.Remove(mine);
	}

	// Token: 0x06000DE5 RID: 3557 RVA: 0x0017EDF0 File Offset: 0x0017CFF0
	public void AddNeightbourhood(NavGraphVoxelSimple voxel)
	{
	}

	// Token: 0x06000DE6 RID: 3558 RVA: 0x0017EDF2 File Offset: 0x0017CFF2
	public void SetClosestsPoint(GroupPoint closetsPoint)
	{
		this._closetsPointId = closetsPoint.Id;
		this.PointStartSearch = closetsPoint;
	}

	// Token: 0x06000DE7 RID: 3559 RVA: 0x0017EE07 File Offset: 0x0017D007
	public Vector3 GetSize()
	{
		return new Vector3(10f, 5f, 10f);
	}

	// Token: 0x06000DE8 RID: 3560 RVA: 0x0029F93C File Offset: 0x0029DB3C
	public GroupPoint FindClosest(int botId, Vector3 pos, bool noRestrictions)
	{
		float num = float.MaxValue;
		GroupPoint result = null;
		if (this.Points == null)
		{
			return null;
		}
		for (int i = 0; i < this.Points.Count; i++)
		{
			GroupPoint groupPoint = this.Points[i];
			if (noRestrictions || (groupPoint.IsFreeById(botId) && !groupPoint.IsSpotted))
			{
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

	// Token: 0x06000DE9 RID: 3561 RVA: 0x0029F9B4 File Offset: 0x0029DBB4
	[CanBeNull]
	public GroupPoint FindClosestPoint(int botId, Vector3 pos, bool noRestrictions = false, Func<GroupPoint, bool> isGood = null)
	{
		if (this.Points == null)
		{
			return null;
		}
		float num = float.MaxValue;
		GroupPoint result = null;
		for (int i = 0; i < this.Points.Count; i++)
		{
			GroupPoint groupPoint = this.Points[i];
			if ((noRestrictions || (groupPoint.IsFreeById(botId) && !groupPoint.IsSpotted)) && (isGood == null || isGood(groupPoint)))
			{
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

	// Token: 0x06000DEA RID: 3562 RVA: 0x0017EE1D File Offset: 0x0017D01D
	public GroupPoint GetClosestPoint(Vector3 crn, out float sDist)
	{
		return this.GetClosestPoint(crn, out sDist, -1);
	}

	// Token: 0x06000DEB RID: 3563 RVA: 0x0029FA3C File Offset: 0x0029DC3C
	public GroupPoint GetClosestPoint(Vector3 crn, out float sDist, int excludedPoint)
	{
		sDist = float.MaxValue;
		if (this.Points.Count == 0)
		{
			return null;
		}
		GroupPoint result = null;
		foreach (GroupPoint groupPoint in this.Points)
		{
			if (excludedPoint <= 0 || groupPoint.Id != excludedPoint)
			{
				float sqrMagnitude = (groupPoint.Position - crn).sqrMagnitude;
				if (sqrMagnitude < sDist)
				{
					sDist = sqrMagnitude;
					result = groupPoint;
				}
			}
		}
		return result;
	}

	// Token: 0x06000DEC RID: 3564 RVA: 0x0017EE28 File Offset: 0x0017D028
	public void AddDoor(NavMeshDoorLink link)
	{
		this.DoorLinks.Add(link);
		this.DoorLinksIds.Add(link.Id);
	}

	// Token: 0x06000DED RID: 3565 RVA: 0x0029FAD0 File Offset: 0x0029DCD0
	public void DrawGizmos(bool drawClosestPoint, bool drawDoorsLinks, float sizeCoef = 1f, bool drawPointsInside = false, Color? color = null)
	{
		Vector3 size = this.GetSize();
		if (color != null)
		{
			Gizmos.color = color.Value;
		}
		else
		{
			Color cyan = Color.cyan;
			cyan.a = 0.4f;
			Gizmos.color = cyan;
		}
		Gizmos.DrawWireCube(this.Position + size * 0.5f, size * sizeCoef);
		Gizmos.DrawWireCube(this.Position, Vector3.one * 0.01f);
		if (drawPointsInside && this.Points != null)
		{
			foreach (GroupPoint groupPoint in this.Points)
			{
				groupPoint.DrawGizmos(true, false, -1f);
			}
		}
		if (drawClosestPoint)
		{
			if (this.HaveNavMesh)
			{
				if (this.PointStartSearch != null)
				{
					if ((this.Position - this.PointStartSearch.Position).magnitude > 20f)
					{
						Gizmos.color = Color.yellow;
					}
					Gizmos.DrawLine(this.Position, this.PointStartSearch.Position);
				}
				else
				{
					Gizmos.color = Color.red;
				}
				Gizmos.DrawWireCube(this.Position + size * 0.5f, size * sizeCoef);
				Gizmos.DrawWireCube(this.Position, Vector3.one * 0.01f);
			}
			return;
		}
		if (drawDoorsLinks)
		{
			if (this.DoorLinksIds != null && this.DoorLinksIds.Count > 0)
			{
				if (this.DoorLinks != null)
				{
					foreach (NavMeshDoorLink navMeshDoorLink in this.DoorLinks)
					{
						Vector3 position = navMeshDoorLink.transform.position;
						Gizmos.DrawWireCube(position, new Vector3(0.1f, 2f, 0.1f));
						Gizmos.DrawLine(position, this.Position);
					}
				}
				Gizmos.DrawWireCube(this.Position + size * 0.5f, size * sizeCoef);
				Gizmos.DrawWireCube(this.Position, Vector3.one * 0.01f);
			}
			return;
		}
	}

	// Token: 0x06000DEE RID: 3566 RVA: 0x0029FD20 File Offset: 0x0029DF20
	public void DrawDebug(Color color, float sizeCoef = 1f)
	{
		Vector3 size = this.GetSize();
		GClass810.DebugCube(this.Position + size * 0.5f, Quaternion.identity, size * sizeCoef, color, 0f);
	}

	// Token: 0x06000DEF RID: 3567 RVA: 0x0029FD64 File Offset: 0x0029DF64
	public void Restore(Dictionary<int, GroupPoint> data)
	{
		if (this._closetsPointId > 0)
		{
			this.PointStartSearch = data[this._closetsPointId];
		}
		this.BotsInside = new List<BotOwner>();
		if (this.Mines == null)
		{
			this.Mines = new List<PlantedMineAIInfo>();
		}
		if (this.LootPoints == null)
		{
			this.LootPoints = new List<AILootPoint>();
		}
	}

	// Token: 0x06000DF0 RID: 3568 RVA: 0x0017EE47 File Offset: 0x0017D047
	public void ClearEntrances()
	{
		this.EntrancesIds = new List<int>();
	}

	// Token: 0x06000DF1 RID: 3569 RVA: 0x0017EE54 File Offset: 0x0017D054
	public void ClearDoors()
	{
		this.DoorLinks = new List<NavMeshDoorLink>();
		this.DoorLinksIds = new List<int>();
	}

	// Token: 0x06000DF2 RID: 3570 RVA: 0x0017EE6C File Offset: 0x0017D06C
	public void ClearLootPoints()
	{
		this.LootPoints = new List<AILootPoint>();
		this.LootPointsIds = new List<int>();
	}

	// Token: 0x06000DF3 RID: 3571 RVA: 0x0017EE84 File Offset: 0x0017D084
	public void AddLootPoint(AILootPoint logic)
	{
		this.LootPointsIds.Add(logic.Id);
		this.LootPoints.Add(logic);
	}

	// Token: 0x06000DF4 RID: 3572 RVA: 0x0017EEA3 File Offset: 0x0017D0A3
	public void AddExfiltrationPoint(AIExfiltrationPoint logic)
	{
		this.ExfiltrationPointsIds.Add(logic.Id);
		this.ExfiltrationPoints.Add(logic);
	}

	// Token: 0x06000DF5 RID: 3573 RVA: 0x0029FDC0 File Offset: 0x0029DFC0
	public void RemovePoint(GroupPoint point)
	{
		List<GroupPoint> points = this.Points;
		if (points != null)
		{
			points.Remove(point);
		}
		List<int> pointsIds = this.PointsIds;
		if (pointsIds != null)
		{
			pointsIds.Remove(point.Id);
		}
		if (point.Id == this._closetsPointId && this._closetsPointId > 0)
		{
			AICalculationsInfo.UnSuccess(EAICalcSystem.FindClosestPointsToVoxeles);
			Debug.LogError("BLOCKER! removed closest point! NEED TO RECALCULATE CLOSESTS POINTS TO VOXELES");
		}
	}

	// Token: 0x06000DF6 RID: 3574 RVA: 0x0017EEC2 File Offset: 0x0017D0C2
	public List<PlantedMineAIInfo> GetNearestMines()
	{
		return this.Mines;
	}

	// Token: 0x06000DF7 RID: 3575 RVA: 0x0017EECA File Offset: 0x0017D0CA
	public List<IPositionPoint> GetNearestPlacesToAvoid()
	{
		return this.PlacesToAvoid;
	}

	// Token: 0x04000BEB RID: 3051
	[SerializeField]
	public int _closetsPointId;

	// Token: 0x04000BEC RID: 3052
	[NonSerialized]
	public List<AILootPoint> LootPoints = new List<AILootPoint>();

	// Token: 0x04000BED RID: 3053
	[NonSerialized]
	public List<AIExfiltrationPoint> ExfiltrationPoints = new List<AIExfiltrationPoint>();

	// Token: 0x04000BEE RID: 3054
	[NonSerialized]
	public List<GroupPoint> Points = new List<GroupPoint>();

	// Token: 0x04000BEF RID: 3055
	[NonSerialized]
	public List<NavMeshDoorLink> DoorLinks;

	// Token: 0x04000BF0 RID: 3056
	[NonSerialized]
	public List<BotOwner> BotsInside = new List<BotOwner>();

	// Token: 0x04000BF1 RID: 3057
	public List<PlantedMineAIInfo> Mines = new List<PlantedMineAIInfo>();

	// Token: 0x04000BF2 RID: 3058
	[NonSerialized]
	public List<IPositionPoint> PlacesToAvoid = new List<IPositionPoint>();

	// Token: 0x04000BF3 RID: 3059
	public bool HaveNavMesh;

	// Token: 0x04000BF4 RID: 3060
	public List<int> PointsIds = new List<int>();

	// Token: 0x04000BF5 RID: 3061
	public List<int> EntrancesIds = new List<int>();

	// Token: 0x04000BF6 RID: 3062
	public List<int> DoorLinksIds = new List<int>();

	// Token: 0x04000BF7 RID: 3063
	public List<int> LootPointsIds = new List<int>();

	// Token: 0x04000BF8 RID: 3064
	public List<int> ExfiltrationPointsIds = new List<int>();

	// Token: 0x04000BF9 RID: 3065
	[CompilerGenerated]
	[NonSerialized]
	public GroupPoint GroupPoint_0;
}
