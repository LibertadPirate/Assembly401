using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000104 RID: 260
public abstract class GClass379
{
	// Token: 0x060006FD RID: 1789 RVA: 0x00282E48 File Offset: 0x00281048
	public bool method_0(IBot bot, CoverShootType withShoot, GroupPointSearchData point, ShootPointClass shootToPoint, HashSet<Vector3> carePositions, EditorsCoverPointDebugDataClass dataDebug, CoverSearchData data)
	{
		bool flag = false;
		if (GClass394.IsDangerPositionFarEnough(point.Point.Position, carePositions, data.MinSDistToCarePos))
		{
			point.Cause = ECoverCheckCause.TooClose;
			return false;
		}
		if (withShoot != CoverShootType.shoot)
		{
			if (withShoot == CoverShootType.grenade)
			{
				flag = GClass577.CanThrowGrenade2(point.FirePosition, shootToPoint.Point, bot.BotGrenadeController, AIGreandeAng.ang45, bot.Settings.Grenade.MIN_THROW_GRENADE_DIST_SQRT).CanThrow;
			}
		}
		else
		{
			flag = GClass369.CanShootToTarget(shootToPoint, point, data.Bot.LookSensorMask, false);
			data.AddPointCheckRay();
		}
		point.CanIShootToEnemy = flag;
		if (!flag)
		{
			point.Cause = ECoverCheckCause.CantShoot;
			return false;
		}
		return true;
	}

	// Token: 0x060006FE RID: 1790 RVA: 0x00282EE8 File Offset: 0x002810E8
	public bool method_1(IBot bot, CoverShootType withShoot, GroupPointSearchData point, ShootPointClass shootToPoint, HashSet<Vector3> carePositions, EditorsCoverPointDebugDataClass dataDebug, CoverSearchData data)
	{
		bool flag = data.Bot.Type == WildSpawnType.marksman;
		WildSpawnType type = data.Bot.Type;
		if ((type == WildSpawnType.assault || type == WildSpawnType.assaultGroup) && point.Point.CoverType == CoverType.Foliage)
		{
			return false;
		}
		if (!point.Point.AlwaysGood)
		{
			if (!GClass394.CanIHide(point.Point.Position, point.Point.WallDirection, carePositions, data.MinSDistToCarePos, data.UseLineCastToCover, data.UseAngCastToCover))
			{
				point.Cause = ECoverCheckCause.CantHide;
				point.CanIShootToEnemy = false;
				return false;
			}
			bool flag2 = false;
			switch (withShoot)
			{
			case CoverShootType.shoot:
				flag2 = GClass369.CanShootToTarget(shootToPoint, point, data.Bot.LookSensorMask, false);
				data.AddPointCheckRay();
				break;
			case CoverShootType.grenade:
				flag2 = GClass577.CanThrowGrenade2(point.Point.FirePosition, shootToPoint.Point, bot.BotGrenadeController, AIGreandeAng.ang45, bot.Settings.Grenade.MIN_THROW_GRENADE_DIST_SQRT).CanThrow;
				break;
			case CoverShootType.hide:
				point.CanIShootToEnemy = false;
				return true;
			}
			if (flag2)
			{
				point.CanIShootToEnemy = true;
				return true;
			}
			point.Cause = ECoverCheckCause.CantShoot;
			return false;
		}
		else
		{
			if (!flag && !GClass394.IsDangerPositionFarEnough(point.Point.Position, carePositions, data.MinSDistToCarePos))
			{
				point.Cause = ECoverCheckCause.CantHide;
				return false;
			}
			if (bot.GoalEnemy != null)
			{
				bool flag3 = false;
				Vector3 a = bot.GoalEnemy.CurrPosition + BotOwner.STAY_HEIGHT;
				Vector3 firePosition = point.Point.FirePosition;
				Vector3 direction = a - firePosition;
				RaycastHit raycastHit;
				if (!Physics.Raycast(new Ray(firePosition, direction), out raycastHit, direction.magnitude, LayerMaskClass.HighPolyWithTerrainMask))
				{
					flag3 = true;
				}
				if (!flag3)
				{
					point.Cause = ECoverCheckCause.CantShoot;
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x002830A8 File Offset: 0x002812A8
	public bool method_2(Vector3 centerPos, HashSet<Vector3> carePositions, GroupPoint point, EditorsCoverPointDebugDataClass editorsCoverPointDebugData, CoverSearchData searchData)
	{
		this.List_0.Clear();
		searchData.IncreasePointCheckCounter();
		foreach (Vector3 b in carePositions)
		{
			if ((centerPos - b).sqrMagnitude > 0.001f)
			{
				Vector3 rhs = centerPos - b;
				Vector3 lhs = point.Position - b;
				float y = 0f;
				float y2 = 0f;
				lhs.y = y;
				rhs.y = y2;
				if (Vector3.Dot(lhs, rhs) < 0f)
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x00283164 File Offset: 0x00281364
	public CustomNavigationPoint method_3(IEnumerable<CustomNavigationPoint> list)
	{
		CustomNavigationPoint result = null;
		float num = float.MinValue;
		foreach (CustomNavigationPoint customNavigationPoint in list)
		{
			if (customNavigationPoint.CoveringWeight > num)
			{
				num = customNavigationPoint.CoveringWeight;
				result = customNavigationPoint;
			}
		}
		return result;
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x002831C4 File Offset: 0x002813C4
	public bool method_4(GroupPointSearchData point, IEnumerable<Vector3> carePositions, EditorsCoverPointDebugDataClass dataDebug, CoverSearchData data)
	{
		if (!point.AlwaysGood)
		{
			if (!GClass394.CanIHide(point.Point.Position, point.Point.WallDirection, carePositions, data.MinSDistToCarePos, data.UseLineCastToCover, data.UseAngCastToCover))
			{
				point.CanIShootToEnemy = false;
				point.Cause = ECoverCheckCause.CantHide;
				return false;
			}
		}
		else if (!GClass394.IsDangerPositionFarEnough(point.Point.Position, carePositions, data.MinSDistToCarePos))
		{
			point.Cause = ECoverCheckCause.CantHide;
			point.CanIShootToEnemy = false;
			return false;
		}
		return true;
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x0017A170 File Offset: 0x00178370
	public GClass379()
	{
	}

	// Token: 0x0400063C RID: 1596
	[NonSerialized]
	public List<CustomNavigationPoint> List_0 = new List<CustomNavigationPoint>(130);
}
