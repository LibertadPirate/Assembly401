using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000118 RID: 280
public abstract class GClass383
{
	// Token: 0x06000769 RID: 1897 RVA: 0x00284648 File Offset: 0x00282848
	public static void CheckCanShotHideAtGroup(HashSet<CustomNavigationPoint> nearGroups, EditorsCoverPointDebugDataClass dataDebug, CoverSearchData data)
	{
		GClass383.List_0.Clear();
		bool isMarksman = data.Bot.Type == WildSpawnType.marksman;
		foreach (CustomNavigationPoint customNavigationPoint in nearGroups)
		{
			if (!GClass383.CheckPointOnShootHide(data, customNavigationPoint, isMarksman))
			{
				GClass383.List_0.Add(customNavigationPoint);
			}
		}
		nearGroups.ExceptWith(GClass383.List_0);
	}

	// Token: 0x0600076A RID: 1898 RVA: 0x002846CC File Offset: 0x002828CC
	public static bool CheckPointOnShootHide(CoverSearchData data, CustomNavigationPoint testedPoint, bool isMarksman)
	{
		testedPoint.CanIShootToEnemy = false;
		IBot bot = data.Bot;
		HashSet<Vector3> carePositions = data.CarePositions;
		if (testedPoint.IsSpotted)
		{
			return false;
		}
		testedPoint.SetWeight(float.MaxValue, false);
		if (!testedPoint.AlwaysGood)
		{
			return GClass383.smethod_0(data, testedPoint);
		}
		if (isMarksman || testedPoint.IsDangerPositionFarEnough(carePositions, data.MinSDistToCarePos))
		{
			if (bot.GoalEnemy != null)
			{
				bool flag = false;
				Vector3 a = bot.GoalEnemy.CurrPosition + BotOwner.STAY_HEIGHT;
				Vector3 firePosition = testedPoint.FirePosition;
				Vector3 direction = a - firePosition;
				RaycastHit raycastHit;
				if (!Physics.Raycast(new Ray(firePosition, direction), out raycastHit, direction.magnitude, LayerMaskClass.HighPolyWithTerrainMask))
				{
					testedPoint.CanIShootToEnemy = true;
					flag = true;
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600076B RID: 1899 RVA: 0x00284790 File Offset: 0x00282990
	public static bool smethod_0(CoverSearchData data, CustomNavigationPoint point)
	{
		IBot bot = data.Bot;
		CoverShootType shootType = data.shootType;
		ShootPointClass shoot2Point = data.Shoot2Point;
		HashSet<Vector3> carePositions = data.CarePositions;
		if (point.CanIHide(carePositions, data.MinSDistToCarePos, data.UseLineCastToCover, data.UseAngCastToCover))
		{
			bool flag = false;
			if (shootType != CoverShootType.shoot)
			{
				if (shootType == CoverShootType.grenade)
				{
					flag = GClass577.CanThrowGrenade2(point.FirePosition, shoot2Point.Point, bot.BotGrenadeController, AIGreandeAng.ang45, bot.Settings.Grenade.MIN_THROW_GRENADE_DIST_SQRT).CanThrow;
				}
			}
			else
			{
				flag = GClass369.CanShootToTarget(shoot2Point, point, data.Bot.LookSensorMask, false);
				data.AddPointCheckRay();
			}
			if (shootType != CoverShootType.hide)
			{
				if (!flag)
				{
					point.CanIShootToEnemy = false;
					return false;
				}
				point.CanIShootToEnemy = true;
			}
			return true;
		}
		point.CanIShootToEnemy = false;
		return false;
	}

	// Token: 0x0400069D RID: 1693
	[NonSerialized]
	public static List<CustomNavigationPoint> List_0 = new List<CustomNavigationPoint>(130);
}
