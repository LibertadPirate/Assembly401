using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000115 RID: 277
public class CoverPointMaster
{
	// Token: 0x06000759 RID: 1881 RVA: 0x0017A4B2 File Offset: 0x001786B2
	public static CoverPointMaster Create(BotZone zone)
	{
		return new CoverPointMaster(zone);
	}

	// Token: 0x0600075A RID: 1882 RVA: 0x002841BC File Offset: 0x002823BC
	public static CustomNavigationPoint GetNearPoint(CustomNavigationPoint[] coverPointGroups, Vector3 playerPos, out float sDist)
	{
		CustomNavigationPoint result = null;
		sDist = float.MaxValue;
		foreach (CustomNavigationPoint customNavigationPoint in coverPointGroups)
		{
			float sqrMagnitude = (playerPos - customNavigationPoint.Position).sqrMagnitude;
			if (sqrMagnitude < sDist)
			{
				sDist = sqrMagnitude;
				result = customNavigationPoint;
			}
		}
		return result;
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x0017A4BA File Offset: 0x001786BA
	public static HashSet<CustomNavigationPoint> smethod_0(CustomNavigationPoint[] coverPointGroups, CoverSearchData data, int recursionLevel)
	{
		return CoverPointMaster.NearCoverGroupsCache.GetNearGroups(coverPointGroups, data, recursionLevel);
	}

	// Token: 0x0600075C RID: 1884 RVA: 0x0017A4C9 File Offset: 0x001786C9
	public static Func<Tuple<float, float>> smethod_1(int recursionLevel)
	{
		CoverPointMaster.Class110 @class = new CoverPointMaster.Class110();
		@class.recursionLevel = recursionLevel;
		return new Func<Tuple<float, float>>(@class.method_0);
	}

	// Token: 0x170001F6 RID: 502
	// (get) Token: 0x0600075D RID: 1885 RVA: 0x0017A4E2 File Offset: 0x001786E2
	public BotZone BotZone { get; }

	// Token: 0x0600075E RID: 1886 RVA: 0x00284208 File Offset: 0x00282408
	public CoverPointMaster(BotZone zone)
	{
		this.BotZone = zone;
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x0017A4EA File Offset: 0x001786EA
	public CustomNavigationPoint GetFreeClosePoint(Vector3 pos, BotCoversData bot, float minSDistToEnemy)
	{
		return bot.GetFreeClosePoint(pos, minSDistToEnemy, false);
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x0017A4F5 File Offset: 0x001786F5
	[CanBeNull]
	public CustomNavigationPoint GetCoverPointMain(CoverSearchData data, bool checkCurrent)
	{
		if (data.UseSelfFindPoint)
		{
			return data.Bot.Brain.FindPoint(data, new Func<CoverSearchData, CustomNavigationPoint>(this.method_0), checkCurrent);
		}
		return this.method_0(data);
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x0028425C File Offset: 0x0028245C
	public bool IsCurrentPointGood(CoverSearchType searchType, CoverSearchData data, out CustomNavigationPoint point)
	{
		point = data.Bot.CurCustomCoverPoint;
		if (point == null)
		{
			return false;
		}
		if (point.CoverType == CoverType.Foliage)
		{
			WildSpawnType type = data.Bot.Type;
			if (type == WildSpawnType.assault || type == WildSpawnType.assaultGroup)
			{
				return false;
			}
		}
		if (point.IsSpotted)
		{
			return false;
		}
		if (!point.IsFreeById(data.Bot.Id))
		{
			return false;
		}
		if (data.PlaceInfo != null && data.PlaceInfo.Value != point.PlaceId)
		{
			return false;
		}
		HashSet<Vector3> carePositions = data.CarePositions;
		if (!point.CanIHide(carePositions, data.Bot.Settings.Cover.MIN_TO_ENEMY_TO_BE_NOT_SAFE_SQRT, data.UseLineCastToCover, data.UseAngCastToCover))
		{
			return false;
		}
		switch (searchType)
		{
		case CoverSearchType.shoot_toCover_toBot_Distances:
			if (GClass369.CanShootToTarget(data.Shoot2Point, point, data.Bot.LookSensorMask, false))
			{
				return true;
			}
			break;
		case CoverSearchType.distToBot:
			return true;
		case CoverSearchType.distToBotAndToCenter:
			return true;
		case CoverSearchType.distToToCenter:
			return data.Shoot2Point != null && GClass369.CanShootToTarget(data.Shoot2Point, point, data.Bot.LookSensorMask, false);
		case CoverSearchType.closerToSelectedPoint:
		{
			if (data.shootType == CoverShootType.shoot && data.Shoot2Point != null && !GClass369.CanShootToTarget(data.Shoot2Point, point, data.Bot.LookSensorMask, false))
			{
				return false;
			}
			float good_DIST_TO_POINT_COEF = data.Bot.Settings.Cover.GOOD_DIST_TO_POINT_COEF;
			float num = LocalBotSettingsProviderClass.Core.GOOD_DIST_TO_POINT * good_DIST_TO_POINT_COEF;
			float num2 = num * num;
			if (data.PointToBeClose != null)
			{
				Vector3 vector = point.Position - data.PointToBeClose.Value;
				if (Mathf.Abs(vector.y) < LocalBotSettingsProviderClass.Core.MAX_Y_DIFF_TO_PROTECT && vector.sqrMagnitude < num2)
				{
					if (data.shootType == CoverShootType.hide || data.Shoot2Point == null)
					{
						return true;
					}
					if (GClass369.CanShootToTarget(data.Shoot2Point, point, data.Bot.LookSensorMask, false))
					{
						return true;
					}
				}
			}
			break;
		}
		}
		return false;
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x0017A525 File Offset: 0x00178725
	public List<CustomNavigationPoint> GetClosePoints(Vector3 pos, BotOwner bot, float dist)
	{
		return bot.Covers.GetClosePoints(pos, dist);
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x0017A534 File Offset: 0x00178734
	[CanBeNull]
	public CustomNavigationPoint ClosestGreenPoint(Vector3 point, BotOwner bot, CoverPointMaster.GStruct10? friendCover, int? placeId, out float sDist)
	{
		return this.ClosestGreenPoint(point, bot, friendCover, placeId, CoverLevel.Lay, out sDist);
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x00284450 File Offset: 0x00282650
	[CanBeNull]
	public CustomNavigationPoint ClosestGreenPoint(Vector3 point, BotOwner bot, CoverPointMaster.GStruct10? friendCover, int? placeId, CoverLevel minCoverLevel, out float sDist)
	{
		return bot.Covers.ClosestGreenPoint(point, out sDist, 0f, null, placeId, friendCover, minCoverLevel, false);
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x00284480 File Offset: 0x00282680
	[CanBeNull]
	public CustomNavigationPoint ClosestGreenPoint(Vector3 point, BotOwner bot, float minDistToTarget, Vector3 trg, CoverPointMaster.GStruct10? friendCover, out float sDist)
	{
		return bot.Covers.ClosestGreenPoint(point, out sDist, minDistToTarget, new Vector3?(trg), null, friendCover, CoverLevel.Stay, false);
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x002844B0 File Offset: 0x002826B0
	[CanBeNull]
	public CustomNavigationPoint method_0(CoverSearchData data)
	{
		if (data.shootType != CoverShootType.hide && data.Shoot2Point == null)
		{
			data.shootType = CoverShootType.hide;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		CustomNavigationPoint customNavigationPoint = this.FinderByGraph.GetCover(data);
		if (customNavigationPoint == null)
		{
			customNavigationPoint = data.Bot.Covers.GetFreeClosePoint(data.CenterPos, 1f);
			if (customNavigationPoint != null)
			{
				customNavigationPoint.CanIShootToEnemy = false;
			}
		}
		if (customNavigationPoint == null)
		{
			customNavigationPoint = data.Bot.Covers.FindClosestPoint(data.CenterPos, false, null);
			if (customNavigationPoint != null)
			{
				customNavigationPoint.CanIShootToEnemy = false;
			}
		}
		if (customNavigationPoint == null)
		{
			NavGraphVoxelSimple voxelSafe = data.Bot.GetVoxelSafe(data.CenterPos);
			if (voxelSafe != null)
			{
				customNavigationPoint = voxelSafe.PointStartSearch.GetById(data.Bot.Id);
				customNavigationPoint.CanIShootToEnemy = false;
			}
		}
		stopwatch.Stop();
		if (data.PointToBeClose != null)
		{
			float sqrMagnitude = (customNavigationPoint.Position - data.PointToBeClose.Value).sqrMagnitude;
			float num = LocalBotSettingsProviderClass.Core.GOOD_DIST_TO_POINT * data.Bot.Settings.Cover.GOOD_DIST_TO_POINT_COEF;
			if (sqrMagnitude > num * num)
			{
				CustomNavigationPoint freeClosePoint = data.Bot.Covers.GetFreeClosePoint(data.PointToBeClose.Value, data.MinSDistToCarePos);
				GClass398.Instance.IsTraceEnable();
				return freeClosePoint;
			}
		}
		return customNavigationPoint;
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x002845F8 File Offset: 0x002827F8
	public void Dispose()
	{
		this.ListToDel.Clear();
		this.NearGroups.Clear();
		this.NearGroupByPlace.Clear();
		CoverPointMaster.NearCoverGroupsCache.Dispose();
		this.NearGroups.Clear();
		this.NearGroupByPlace.Clear();
	}

	// Token: 0x0400068D RID: 1677
	public const float LOWEST_ANG_COVER = 0.1736482f;

	// Token: 0x0400068E RID: 1678
	[NonSerialized]
	public static GClass391 NearCoverGroupsCache = new GClass391();

	// Token: 0x0400068F RID: 1679
	[NonSerialized]
	public GClass381 FinderByGraph = new GClass381();

	// Token: 0x04000690 RID: 1680
	[NonSerialized]
	public bool CanDraw = true;

	// Token: 0x04000691 RID: 1681
	[NonSerialized]
	public List<CustomNavigationPoint> ListToDel = new List<CustomNavigationPoint>(130);

	// Token: 0x04000692 RID: 1682
	[NonSerialized]
	public HashSet<CustomNavigationPoint> NearGroups = new HashSet<CustomNavigationPoint>();

	// Token: 0x04000693 RID: 1683
	[NonSerialized]
	public HashSet<CustomNavigationPoint> NearGroupByPlace = new HashSet<CustomNavigationPoint>();

	// Token: 0x02002217 RID: 8727
	public struct GStruct10
	{
		// Token: 0x0400CFF4 RID: 53236
		public Vector3 CoverPos;

		// Token: 0x0400CFF5 RID: 53237
		public float MinDistToFriend;
	}

	// Token: 0x02002218 RID: 8728
	[CompilerGenerated]
	public class Class110
	{
		// Token: 0x06010D70 RID: 68976 RVA: 0x0022F140 File Offset: 0x0022D340
		public Tuple<float, float> method_0()
		{
			return CoverPointMaster.NearCoverGroupsCache.GetSearchRadius(this.recursionLevel);
		}

		// Token: 0x0400CFF6 RID: 53238
		public int recursionLevel;
	}
}
