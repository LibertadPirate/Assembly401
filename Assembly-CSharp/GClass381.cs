using System;
using System.Collections.Generic;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000102 RID: 258
public class GClass381 : GClass379
{
	// Token: 0x060006F1 RID: 1777 RVA: 0x002829C8 File Offset: 0x00280BC8
	[CanBeNull]
	public CustomNavigationPoint GetCover(CoverSearchData data)
	{
		this.HashSet_0.Clear();
		this.HashSet_1.Clear();
		this.Gclass368_0.Clear();
		Vector3 centerPos = data.CenterPos;
		NavGraphVoxelSimple voxelSafe = data.Bot.GetVoxelSafe(centerPos);
		string text;
		GroupPoint startPoint = GClass380.GetStartPoint(data.Bot, centerPos, out text);
		GroupPointSearchData pointToCheck = this.method_5(startPoint, data);
		DebugCoverFindGraphSearchData debugCoverFindGraphSearchData = new DebugCoverFindGraphSearchData(data, voxelSafe);
		CustomNavigationPoint result;
		if (this.method_6(data, pointToCheck, debugCoverFindGraphSearchData, out result))
		{
			data.Bot.SetLastSearchDebug(debugCoverFindGraphSearchData);
			debugCoverFindGraphSearchData.TryPrintLogs(result);
			return result;
		}
		data.Bot.SetLastSearchDebug(debugCoverFindGraphSearchData);
		debugCoverFindGraphSearchData.TryPrintLogs(null);
		return null;
	}

	// Token: 0x060006F2 RID: 1778 RVA: 0x00282A6C File Offset: 0x00280C6C
	public GroupPointSearchData method_5(GroupPoint e, CoverSearchData data)
	{
		if (!this.HashSet_1.Contains(e.Id) && !this.HashSet_0.Contains(e.Id))
		{
			float power = data.GetPower(e);
			GroupPointSearchData groupPointSearchData = new GroupPointSearchData(e, power);
			if (data.shootType != CoverShootType.hide && data.Bot.GoalEnemy != null && (data.Bot.GoalEnemy.CurrPosition - data.Bot.Position).magnitude > data.Bot.MaxShootDist())
			{
				groupPointSearchData.CanIShootToEnemy = false;
			}
			this.HashSet_0.Add(groupPointSearchData.Point.Id);
			this.Gclass368_0.Add(groupPointSearchData);
			return groupPointSearchData;
		}
		return null;
	}

	// Token: 0x060006F3 RID: 1779 RVA: 0x00282B30 File Offset: 0x00280D30
	public bool method_6(CoverSearchData data, GroupPointSearchData pointToCheck, DebugCoverFindGraphSearchData debug, out CustomNavigationPoint customNavigationPoint)
	{
		data.IncreasePointCheckCounter();
		if (data.PointsCheckedTotal > LocalBotSettingsProviderClass.Core.MAX_POINS_CHECK_TOTAL || data.PointsCheckedRay > LocalBotSettingsProviderClass.Core.MAX_POINS_CHECK_RAY)
		{
			data.DebugCoverPointsDataCollector.LeaveRecursive("MAX_POINS_CHECK_TOTAL || MAX_POINS_CHECK_RAY");
			customNavigationPoint = null;
			return false;
		}
		if (pointToCheck == null)
		{
			customNavigationPoint = null;
			return false;
		}
		bool flag = this.method_7(data, pointToCheck);
		debug.AddStep(pointToCheck, this.Gclass368_0);
		data.TryDropExtraPlacements(this.Gclass368_0.Count);
		if (flag)
		{
			customNavigationPoint = pointToCheck.Point.GetById(data.Bot.Id);
			customNavigationPoint.CanIShootToEnemy = pointToCheck.CanIShootToEnemy;
			return true;
		}
		foreach (GroupPointWay groupPointWay in pointToCheck.Point.NeighbourhoodsWays)
		{
			this.method_5(groupPointWay.Target, data);
		}
		if (this.Gclass368_0.Count == 0)
		{
			customNavigationPoint = null;
			return false;
		}
		GroupPointSearchData groupPointSearchData = this.Gclass368_0.TakeFirstAndRemove();
		this.HashSet_1.Add(groupPointSearchData.Point.Id);
		return this.method_6(data, groupPointSearchData, debug, out customNavigationPoint);
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x00282C74 File Offset: 0x00280E74
	public bool method_7(CoverSearchData data, GroupPointSearchData check)
	{
		WildSpawnType type = data.Bot.Type;
		if ((type == WildSpawnType.assault || type == WildSpawnType.assaultGroup) && check.Point.CoverType == CoverType.Foliage)
		{
			return false;
		}
		if (data.Special > (ECoverPointSpecial)0 && !check.Point.Special.HasFlag(data.Special))
		{
			return false;
		}
		if (data.EnvironmentId != null)
		{
			int idEnvironment = check.Point.IdEnvironment;
			int? num = data.EnvironmentId;
			if (!(idEnvironment == num.GetValueOrDefault() & num != null))
			{
				return false;
			}
		}
		else if (data.PlaceInfo != null)
		{
			int placeId = check.Point.PlaceId;
			int? num = data.PlaceInfo;
			if (!(placeId == num.GetValueOrDefault() & num != null))
			{
				return false;
			}
		}
		if (data.Bot.Settings.Cover.DELETE_POINTS_BEHIND_ENEMIES && !base.method_2(data.Bot.Position, data.CarePositions, check.Point, data.EditorsCoverPointDebugData, data))
		{
			check.Cause = ECoverCheckCause.Behind;
			return false;
		}
		if (check.Point.IsSpotted)
		{
			check.Cause = ECoverCheckCause.IsSpotted;
			return false;
		}
		if (!check.Point.IsFreeById(data.Bot.Id))
		{
			check.Cause = ECoverCheckCause.NotFree;
			return false;
		}
		switch (data.CheckShootHide)
		{
		case ECheckSHootHide.shootAndHide:
			return base.method_1(data.Bot, data.shootType, check, data.Shoot2Point, data.CarePositions, data.EditorsCoverPointDebugData, data);
		case ECheckSHootHide.shoot:
			return base.method_0(data.Bot, data.shootType, check, data.Shoot2Point, data.CarePositions, data.EditorsCoverPointDebugData, data);
		case ECheckSHootHide.hide:
			return base.method_4(check, data.CarePositions, data.EditorsCoverPointDebugData, data);
		}
		return true;
	}

	// Token: 0x04000635 RID: 1589
	[NonSerialized]
	public HashSet<int> HashSet_0 = new HashSet<int>();

	// Token: 0x04000636 RID: 1590
	[NonSerialized]
	public HashSet<int> HashSet_1 = new HashSet<int>();

	// Token: 0x04000637 RID: 1591
	[NonSerialized]
	public GClass368<GroupPointSearchData> Gclass368_0 = new GClass368<GroupPointSearchData>();
}
