using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200011F RID: 287
public class CoverSearchData
{
	// Token: 0x17000205 RID: 517
	// (get) Token: 0x06000789 RID: 1929 RVA: 0x0017A5A9 File Offset: 0x001787A9
	// (set) Token: 0x0600078A RID: 1930 RVA: 0x0017A5B1 File Offset: 0x001787B1
	public int PointsCheckedTotal { get; set; }

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x0600078B RID: 1931 RVA: 0x0017A5BA File Offset: 0x001787BA
	// (set) Token: 0x0600078C RID: 1932 RVA: 0x0017A5C2 File Offset: 0x001787C2
	public int PointsCheckedRay { get; set; }

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x0600078D RID: 1933 RVA: 0x0017A5CB File Offset: 0x001787CB
	// (set) Token: 0x0600078E RID: 1934 RVA: 0x0017A5D3 File Offset: 0x001787D3
	public int MaxIterations { get; set; }

	// Token: 0x0600078F RID: 1935 RVA: 0x00284BC8 File Offset: 0x00282DC8
	public CoverSearchData(Vector3 centerPos, IBot bot, CoverShootType shootType, float maxDistSqr, float minDistSqr, CoverSearchType searchType, ShootPointClass shoot2point, Vector3? closeFriendCover, Vector3? pointToBeClose, ECheckSHootHide shootHide, CoverSearchDefenceDataClass coverSearchDefenceData, PointsArrayType arrayType = PointsArrayType.byShootType, bool useSelfFindPoint = true, int? placeInfo = null, int? maxIterations = null, string label = "Default")
	{
		this.PlaceInfo = placeInfo;
		this.CarePositions = bot.CarePositions();
		this.CenterPos = centerPos;
		this.coverSearchDefenceData = coverSearchDefenceData;
		this.Bot = bot;
		this.shootType = shootType;
		this.ArrayType = arrayType;
		this.MaxDistSqr = maxDistSqr;
		this.MinDistSqr = minDistSqr;
		this.SearchType = searchType;
		this.Shoot2Point = shoot2point;
		this.CloseFriendCover = closeFriendCover;
		this.PointToBeClose = pointToBeClose;
		this.CheckShootHide = shootHide;
		this.UseSelfFindPoint = useSelfFindPoint;
		this.MinSDistToCarePos = bot.Settings.Cover.MIN_TO_ENEMY_TO_BE_NOT_SAFE_SQRT;
		this.MaxIterations = ((maxIterations != null) ? maxIterations.Value : this.Bot.Settings.Cover.MAX_ITERATIONS);
		this.searchLabel = label;
		this.RefreshCollectionInfo();
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x00284CB4 File Offset: 0x00282EB4
	public CoverSearchData(Vector3 centerPos, IBot bot, CoverShootType shootType, float maxDistSqr, float minDistSqr, CoverSearchType searchType, ShootPointClass shoot2point, Vector3? closeFriendCover, Vector3? pointToBeClose, HashSet<Vector3> carePositions, ECheckSHootHide CheckShootHide, bool useLineCastToCover, CoverSearchDefenceDataClass coverSearchDefenceData, float minSDistToCarePos, int? placeInfo, EditorsCoverPointDebugDataClass editorsCoverPointDebugData, int maxIterations, string label)
	{
		this.PlaceInfo = placeInfo;
		this.coverSearchDefenceData = coverSearchDefenceData;
		this.CarePositions = carePositions;
		this.CenterPos = centerPos;
		this.MinSDistToCarePos = minSDistToCarePos;
		this.Bot = bot;
		this.shootType = shootType;
		this.MaxDistSqr = maxDistSqr;
		this.MinDistSqr = minDistSqr;
		this.SearchType = searchType;
		this.Shoot2Point = shoot2point;
		this.CloseFriendCover = closeFriendCover;
		this.PointToBeClose = pointToBeClose;
		this.CheckShootHide = CheckShootHide;
		this.MaxIterations = maxIterations;
		this.EditorsCoverPointDebugData = editorsCoverPointDebugData;
		this.ArrayType = PointsArrayType.byShootType;
		this.UseLineCastToCover = useLineCastToCover;
		this.searchLabel = label;
		this.RefreshCollectionInfo();
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x0017A5DC File Offset: 0x001787DC
	public void RefreshCollectionInfo()
	{
		this.DebugCoverPointsDataCollector = new GClass388(this.Bot, this.CenterPos);
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x0017A5F5 File Offset: 0x001787F5
	public void SetStepToDropsExtraPlacements(int count)
	{
		this.StepToDropExtraPlacements = count;
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x00284D70 File Offset: 0x00282F70
	public void IncreasePointCheckCounter()
	{
		int pointsCheckedTotal = this.PointsCheckedTotal;
		this.PointsCheckedTotal = pointsCheckedTotal + 1;
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x00284D90 File Offset: 0x00282F90
	public void AddPointCheckRay()
	{
		int pointsCheckedRay = this.PointsCheckedRay;
		this.PointsCheckedRay = pointsCheckedRay + 1;
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x00284DB0 File Offset: 0x00282FB0
	public float CalcPowerPoint(GroupPoint point)
	{
		float distToPoint = this.DistToBot(point);
		float num = 1f;
		return this.method_3(distToPoint) * num + this.method_1(point);
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x00284DDC File Offset: 0x00282FDC
	public float PowerDistToCenter(IPositionPoint point, Vector3 p)
	{
		float sqrMagnitude = (point.Position - this.CenterPos).sqrMagnitude;
		return 1f / sqrMagnitude + this.method_1(point);
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x00284E14 File Offset: 0x00283014
	public float PowerDistToBot(GroupPoint point)
	{
		bool flag = this.shootType == CoverShootType.hide;
		float distToPos = this.DistToBot(point);
		float defenceLevel = flag ? point.DefenceInfo.DefenceLevel : 1f;
		return this.method_2(distToPos, defenceLevel) + this.method_1(point);
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x00284E58 File Offset: 0x00283058
	public float PowerDistToBotAndToTarget(GroupPoint point)
	{
		float num = this.DistToBot(point);
		float magnitude = (point.Position - this.CenterPos).magnitude;
		return 50.3f / magnitude + 10f / num + this.method_1(point);
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x00284EA0 File Offset: 0x002830A0
	public float PowerDistToPoint(GroupPoint point)
	{
		float num = 0f;
		float num2 = 0f;
		if (this.PointToBeClose != null)
		{
			Vector3 vector = this.PointToBeClose.Value - point.Position;
			if (Mathf.Abs(vector.y) > LocalBotSettingsProviderClass.Core.MAX_Y_DIFF_TO_PROTECT)
			{
				num2 = -55150f;
			}
			vector.y = 0f;
			num = vector.magnitude;
		}
		return num2 + 350f / Mathf.Abs(num - LocalBotSettingsProviderClass.Core.GOOD_DIST_TO_POINT);
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x00284F28 File Offset: 0x00283128
	public virtual float CalcPowerOnlyDistToBot(GroupPoint point)
	{
		float preferedDist = this.DistToBot(point);
		return this.CalcDist(point, preferedDist);
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x00284F48 File Offset: 0x00283148
	public float GetPower(GroupPoint point)
	{
		switch (this.SearchType)
		{
		case CoverSearchType.shoot_toCover_toBot_Distances:
			return this.CalcPowerPoint(point);
		case CoverSearchType.distToBot:
			return this.CalcPowerOnlyDistToBot(point);
		case CoverSearchType.distToBotAndToCenter:
			return this.PowerDistToBotAndToTarget(point);
		case CoverSearchType.distToToCenter:
			return this.PowerDistToCenter(point, this.CenterPos);
		case CoverSearchType.closerToSelectedPoint:
			return this.PowerDistToPoint(point);
		default:
			return this.CalcPowerOnlyDistToBot(point);
		}
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x00284FAC File Offset: 0x002831AC
	public float CalcDist(GroupPoint point, float preferedDist)
	{
		float num = 1f;
		float defenceLevel = (this.shootType == CoverShootType.hide) ? point.DefenceLevel : 1f;
		float num2 = this.method_2(preferedDist, defenceLevel) * num;
		if (this.Bot.Settings.Cover.DEPENDS_Y_DIST_TO_BOT && Mathf.Abs(point.Position.y - this.Bot.Position.y) > 1f)
		{
			num2 *= 0.1f;
		}
		return num2 + this.method_1(point);
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x00285038 File Offset: 0x00283238
	public void TryDropExtraPlacements(int currentPointChecksCount)
	{
		if (this.ExtraPlacementsDropped)
		{
			return;
		}
		if (currentPointChecksCount > this.StepToDropExtraPlacements && this.StepToDropExtraPlacements > 0)
		{
			this.EnvironmentId = null;
			this.PlaceInfo = null;
			this.Special = (ECoverPointSpecial)0;
			this.ExtraPlacementsDropped = true;
		}
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x0017A5FE File Offset: 0x001787FE
	public float DistToBot(GroupPoint point)
	{
		return this.method_0(point);
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x00285088 File Offset: 0x00283288
	public float method_0(IPositionPoint point)
	{
		return (point.Position - this.Bot.Position).magnitude;
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x002850B4 File Offset: 0x002832B4
	public float method_1(IPositionPoint point)
	{
		float result = 0f;
		if (this.Bot.Settings.Cover.CHECK_CLOSEST_FRIEND && this.CloseFriendCover != null && (point.Position - this.CloseFriendCover.Value).magnitude < this.Bot.Settings.Cover.CHECK_CLOSEST_FRIEND_DIST)
		{
			result = -550f;
		}
		return result;
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x00285128 File Offset: 0x00283328
	public float method_2(float distToPos, float defenceLevel)
	{
		EnemyInfo goalEnemy = this.Bot.GoalEnemy;
		if (goalEnemy != null && Time.time - goalEnemy.TimeLastSeen < 6f)
		{
			return 1f / distToPos;
		}
		float num = defenceLevel - LocalBotSettingsProviderClass.Core.DEFENCE_LEVEL_SHIFT;
		if (num <= 1f)
		{
			num = 1f;
		}
		return num / distToPos;
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x0017A607 File Offset: 0x00178807
	public float method_3(float distToPoint)
	{
		return 1f / distToPoint;
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x00285180 File Offset: 0x00283380
	public float method_4(float distToPoint, float deltaShoot, float preferedDist, float coefLevel, float closeFriendCover)
	{
		float num = preferedDist / 2f - deltaShoot * deltaShoot / preferedDist;
		float num2 = 100f - distToPoint * distToPoint / preferedDist;
		float num3 = 0f;
		if (closeFriendCover > 0f)
		{
			if (closeFriendCover < 10f)
			{
				num3 = -100f;
			}
			else
			{
				num3 = closeFriendCover * 50f / LocalBotSettingsProviderClass.Core.FORMUL_COEF_DELTA_FRIEND_COVER;
				num3 = ((num3 < 0f) ? 0f : num3);
			}
		}
		num2 = ((num2 < 0f) ? 0f : num2);
		return (num * LocalBotSettingsProviderClass.Core.FORMUL_COEF_DELTA_SHOOT + num2 * LocalBotSettingsProviderClass.Core.FORMUL_COEF_DELTA_DIST + num3) * coefLevel;
	}

	// Token: 0x040006BB RID: 1723
	public readonly IBot Bot;

	// Token: 0x040006BC RID: 1724
	public float MinDistSqr;

	// Token: 0x040006BD RID: 1725
	public float MaxDistSqr;

	// Token: 0x040006BE RID: 1726
	public float MinSDistToCarePos;

	// Token: 0x040006BF RID: 1727
	public CoverSearchType SearchType;

	// Token: 0x040006C0 RID: 1728
	public ShootPointClass Shoot2Point;

	// Token: 0x040006C1 RID: 1729
	public HashSet<Vector3> CarePositions;

	// Token: 0x040006C2 RID: 1730
	public Vector3 CenterPos;

	// Token: 0x040006C3 RID: 1731
	public ECheckSHootHide CheckShootHide;

	// Token: 0x040006C4 RID: 1732
	public Vector3? PointToBeClose;

	// Token: 0x040006C5 RID: 1733
	public bool UseLineCastToCover;

	// Token: 0x040006C6 RID: 1734
	public bool UseAngCastToCover = true;

	// Token: 0x040006C7 RID: 1735
	public CoverShootType shootType;

	// Token: 0x040006C8 RID: 1736
	public PointsArrayType ArrayType;

	// Token: 0x040006C9 RID: 1737
	public bool UseSelfFindPoint;

	// Token: 0x040006CA RID: 1738
	public EditorsCoverPointDebugDataClass EditorsCoverPointDebugData;

	// Token: 0x040006CB RID: 1739
	public GClass388 DebugCoverPointsDataCollector;

	// Token: 0x040006CC RID: 1740
	[CanBeNull]
	public int? PlaceInfo;

	// Token: 0x040006CD RID: 1741
	[CanBeNull]
	public int? EnvironmentId;

	// Token: 0x040006CE RID: 1742
	public ECoverPointSpecial Special;

	// Token: 0x040006CF RID: 1743
	public Vector3? CloseFriendCover;

	// Token: 0x040006D0 RID: 1744
	[Obsolete]
	public CoverSearchDefenceDataClass coverSearchDefenceData;

	// Token: 0x040006D1 RID: 1745
	public string searchLabel;

	// Token: 0x040006D2 RID: 1746
	[NonSerialized]
	public bool ExtraPlacementsDropped;

	// Token: 0x040006D6 RID: 1750
	[NonSerialized]
	public int StepToDropExtraPlacements = 50;
}
