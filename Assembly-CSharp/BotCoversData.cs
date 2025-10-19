using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200027C RID: 636
public class BotCoversData : GClass429, ICoversData
{
	// Token: 0x170003F3 RID: 1011
	// (get) Token: 0x060010EE RID: 4334 RVA: 0x00180EE4 File Offset: 0x0017F0E4
	// (set) Token: 0x060010EF RID: 4335 RVA: 0x00180EEC File Offset: 0x0017F0EC
	public CoverSearchData LastSearchData { get; set; }

	// Token: 0x060010F0 RID: 4336 RVA: 0x00180EF5 File Offset: 0x0017F0F5
	public BotCoversData([NotNull] BotOwner owner) : base(owner)
	{
		this.CoverFinderAnalyzer = new GClass531(owner);
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x002AB62C File Offset: 0x002A982C
	public virtual HashSet<Vector3> CarePositions()
	{
		BotCoversData.Class182 @class = new BotCoversData.Class182();
		HashSet<Vector3> hashSet = new HashSet<Vector3>();
		foreach (BotSettingsClass botSettingsClass in this.BotOwner_0.BotsGroup.Enemies.Values)
		{
			if (botSettingsClass.IsHaveSeen && Time.time - botSettingsClass.EnemyLastSeenTimeReal < LocalBotSettingsProviderClass.Core.CARE_ENEMY_ONLY_TIME)
			{
				hashSet.Add(botSettingsClass.EnemyLastPosition);
			}
		}
		if (this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget() && this.BotOwner_0.Memory.GoalTarget.IsDanger)
		{
			hashSet.Add(this.BotOwner_0.Memory.GoalTarget.GoalTarget.BasePoint);
		}
		GClass581 grenadeDangerPoint = this.BotOwner_0.BewareGrenade.GrenadeDangerPoint;
		if (((grenadeDangerPoint != null) ? grenadeDangerPoint.Grenade : null) != null)
		{
			hashSet.Add(this.BotOwner_0.BewareGrenade.GrenadeDangerPoint.DangerPoint);
		}
		if (this.BotOwner_0.ArtilleryDangerPlace.IsActive)
		{
			foreach (KeyValuePair<string, List<CustomNavigationPoint>> keyValuePair in this.BotOwner_0.ArtilleryDangerPlace.ActiveZonesSpottedCovers)
			{
				GClass1875 gclass;
				if (this.BotOwner_0.BotsController.ArtilleryZonesController.TryGetZoneById(keyValuePair.Key, out gclass))
				{
					hashSet.Add(gclass.Position);
				}
			}
		}
		@class.botPos = this.BotOwner_0.Transform.position;
		hashSet.RemoveWhere(new Predicate<Vector3>(@class.method_0));
		return hashSet;
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x002AB804 File Offset: 0x002A9A04
	public CustomNavigationPoint GetFreeClosePoint(Vector3 pos, float minSDistToEnemy, bool printErrorLogsIfFail = false)
	{
		BotCoversData.Class178 @class = new BotCoversData.Class178();
		@class.botCoversData_0 = this;
		@class.minSDistToEnemy = minSDistToEnemy;
		Func<GroupPoint, bool> goodFunc = new Func<GroupPoint, bool>(@class.method_0);
		return this.Gclass380_0.GetClosestPoint(this.BotOwner_0, pos, false, goodFunc, printErrorLogsIfFail, 1000);
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x002AB84C File Offset: 0x002A9A4C
	public List<CustomNavigationPoint> GetClosePoints(Vector3 pos, float dist)
	{
		BotCoversData.Struct9 @struct;
		@struct.pos = pos;
		@struct.botCoversData_0 = this;
		@struct.sDist = dist * dist;
		@struct.list = new List<CustomNavigationPoint>();
		try
		{
			NavGraphVoxelSimple voxelSafe = this.BotOwner_0.VoxelesPersonalData.GetVoxelSafe(@struct.pos, false);
			float num = 10f;
			int num2 = (int)(dist / num) + 1;
			this.method_1(voxelSafe, ref @struct);
			for (int i = 1; i <= num2; i++)
			{
				foreach (NavGraphVoxelSimple voxel in this.GetVoxelesInRadius(i))
				{
					this.method_1(voxel, ref @struct);
				}
			}
		}
		catch (Exception)
		{
			string format = "GetClosePoints error:{0}";
			BotOwner botOwner_ = this.BotOwner_0;
			Debug.LogError(string.Format(format, (botOwner_ != null) ? new int?(botOwner_.Id) : null));
		}
		return @struct.list;
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x002AB958 File Offset: 0x002A9B58
	public CustomNavigationPoint ClosestGreenPoint(Vector3 pos, out float sDist, float minDistToTarget = 0f, Vector3? trg = null, int? placeId = null, CoverPointMaster.GStruct10? friendCover = null, CoverLevel coverLvl = CoverLevel.Stay, bool printErrorLogsIfFail = false)
	{
		BotCoversData.Class179 @class = new BotCoversData.Class179();
		@class.botCoversData_0 = this;
		@class.coverLvl = coverLvl;
		@class.placeId = placeId;
		@class.friendCover = friendCover;
		@class.trg = trg;
		@class.sDistMinToTarget = minDistToTarget * minDistToTarget;
		BotCoversData.Class179 class2 = @class;
		bool checkPlaceID;
		if (@class.placeId != null)
		{
			int? placeId2 = @class.placeId;
			checkPlaceID = (placeId2.GetValueOrDefault() > 0 & placeId2 != null);
		}
		else
		{
			checkPlaceID = false;
		}
		class2.checkPlaceID = checkPlaceID;
		@class.checksDistMinToTarget = (@class.sDistMinToTarget > 0f && @class.trg != null);
		Func<GroupPoint, bool> goodFunc = new Func<GroupPoint, bool>(@class.method_0);
		CustomNavigationPoint closestPoint = this.Gclass380_0.GetClosestPoint(this.BotOwner_0, pos, false, goodFunc, printErrorLogsIfFail, 1000);
		if (closestPoint != null)
		{
			sDist = (closestPoint.Position - pos).sqrMagnitude;
		}
		else
		{
			sDist = 0f;
		}
		return closestPoint;
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x002ABA38 File Offset: 0x002A9C38
	public CustomNavigationPoint GetClosestPoint(Vector3 pos, Func<GroupPoint, bool> goodFunc = null, bool printErrorLogsIfFail = false, int maxIterations = 1000)
	{
		bool noRestrictions = goodFunc == null;
		return this.Gclass380_0.GetClosestPoint(this.BotOwner_0, pos, noRestrictions, goodFunc, printErrorLogsIfFail, maxIterations);
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x002ABA64 File Offset: 0x002A9C64
	[CanBeNull]
	public CustomNavigationPoint FindHidePoint(Vector3 pos, float minLvl, CoverPointMaster.GStruct10? friednData = null, bool onlyWithInsideCover = false, int? placeId = null, bool printErrorLogsIfFail = false)
	{
		BotCoversData.Class180 @class = new BotCoversData.Class180();
		@class.placeId = placeId;
		@class.onlyWithInsideCover = onlyWithInsideCover;
		@class.minLvl = minLvl;
		@class.friednData = friednData;
		@class.botCoversData_0 = this;
		Func<GroupPoint, bool> goodFunc = new Func<GroupPoint, bool>(@class.method_0);
		return this.Gclass380_0.GetClosestPoint(this.BotOwner_0, pos, false, goodFunc, printErrorLogsIfFail, 1000);
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x002ABAC4 File Offset: 0x002A9CC4
	[CanBeNull]
	public CustomNavigationPoint FindClosestPoint(Vector3 pos, float minDistToTarget, Vector3 trg, bool noRestrictions = false, Func<GroupPoint, bool> isGood = null, bool printErrorLogsIfFail = false)
	{
		BotCoversData.Class181 @class = new BotCoversData.Class181();
		@class.botCoversData_0 = this;
		@class.trg = trg;
		@class.isGood = isGood;
		@class.sMinDist = minDistToTarget * minDistToTarget;
		NavGraphVoxelSimple curVoxel = this.BotOwner_0.VoxelesPersonalData.CurVoxel;
		Func<GroupPoint, bool> goodFunc = new Func<GroupPoint, bool>(@class.method_0);
		return this.Gclass380_0.GetClosestPoint(this.BotOwner_0, pos, noRestrictions, goodFunc, printErrorLogsIfFail, 1000);
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x002ABB30 File Offset: 0x002A9D30
	[CanBeNull]
	public List<NavGraphVoxelSimple> GetVoxelesInRadius(int step)
	{
		List<NavGraphVoxelSimple> list = new List<NavGraphVoxelSimple>();
		NavGraphVoxelSimple curVoxel = this.BotOwner_0.VoxelesPersonalData.CurVoxel;
		if (curVoxel == null)
		{
			this.BotOwner_0.AIData.SetPosToVoxel(this.BotOwner_0.Position);
			curVoxel = this.BotOwner_0.VoxelesPersonalData.CurVoxel;
		}
		int maxX = this.BotOwner_0.VoxelesPersonalData.MaxX;
		int maxY = this.BotOwner_0.VoxelesPersonalData.MaxY;
		int maxZ = this.BotOwner_0.VoxelesPersonalData.MaxZ;
		int num = Mathf.Clamp((int)curVoxel.IndexX + step, 0, maxX);
		ushort indexY = curVoxel.IndexY;
		int num2 = Mathf.Clamp((int)curVoxel.IndexZ + step, 0, maxZ);
		int num3 = Mathf.Clamp((int)curVoxel.IndexX - step, 0, maxX);
		int num4 = Mathf.Clamp((int)curVoxel.IndexZ - step, 0, maxZ);
		for (int i = num3; i < num; i++)
		{
			NavGraphVoxelSimple voxelSafeByIndex = this.BotOwner_0.VoxelesPersonalData.GetVoxelSafeByIndex(i, (int)indexY, num2);
			list.Add(voxelSafeByIndex);
		}
		for (int j = num2 - 1; j >= num4; j--)
		{
			NavGraphVoxelSimple voxelSafeByIndex2 = this.BotOwner_0.VoxelesPersonalData.GetVoxelSafeByIndex(num, (int)indexY, j);
			list.Add(voxelSafeByIndex2);
		}
		for (int k = num - 1; k >= num3; k--)
		{
			NavGraphVoxelSimple voxelSafeByIndex3 = this.BotOwner_0.VoxelesPersonalData.GetVoxelSafeByIndex(k, (int)indexY, num4);
			list.Add(voxelSafeByIndex3);
		}
		for (int l = num4; l < num2; l++)
		{
			NavGraphVoxelSimple voxelSafeByIndex4 = this.BotOwner_0.VoxelesPersonalData.GetVoxelSafeByIndex(num3, (int)indexY, l);
			list.Add(voxelSafeByIndex4);
		}
		return list;
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x002ABCD0 File Offset: 0x002A9ED0
	[CanBeNull]
	public BotOwner GetClosestFriend(out float sqrDist)
	{
		float num = float.MaxValue;
		BotOwner botOwner = null;
		sqrDist = 0f;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner2 = this.BotOwner_0.BotsGroup.Member(i);
			if (!(botOwner2 == this.BotOwner_0))
			{
				float sqrMagnitude = (this.BotOwner_0.Position - botOwner2.Transform.position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					botOwner = botOwner2;
					num = sqrMagnitude;
					sqrDist = num;
				}
			}
		}
		this.LastClosestFriend = botOwner;
		this.LastClosestFriendSDist = sqrDist;
		return botOwner;
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x002ABD6C File Offset: 0x002A9F6C
	public float DistToClosestFriend()
	{
		float f;
		this.GetClosestFriend(out f);
		return Mathf.Sqrt(f);
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x00180F15 File Offset: 0x0017F115
	public Vector3? ClosestFriendCoverPoint()
	{
		return this.ClosestFriendCoverPoint(this.BotOwner_0.Position);
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x002ABD88 File Offset: 0x002A9F88
	public Vector3? ClosestFriendCoverPoint(Vector3 closeToPoint)
	{
		float num = float.MaxValue;
		Vector3? result = null;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (!(botOwner == this.BotOwner_0))
			{
				Vector3 position;
				if (botOwner.Memory.CurCustomCoverPoint != null)
				{
					position = botOwner.Memory.CurCustomCoverPoint.Position;
				}
				else
				{
					position = botOwner.Position;
				}
				float sqrMagnitude = (closeToPoint - position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					result = new Vector3?(position);
					num = sqrMagnitude;
				}
			}
		}
		return result;
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x00180F28 File Offset: 0x0017F128
	public void SetClose()
	{
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x00180F2A File Offset: 0x0017F12A
	public void SetLong()
	{
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x00180F2C File Offset: 0x0017F12C
	public void SetLastCoverSearchInfo(CoverSearchData data)
	{
		this.LastSearchData = data;
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x00180F35 File Offset: 0x0017F135
	public bool method_0(GroupPoint point, CoverLevel minCoverLevel)
	{
		switch (minCoverLevel)
		{
		case CoverLevel.Stay:
			return true;
		case CoverLevel.Sit:
			return point.CoverLevel == CoverLevel.Lay || point.CoverLevel == CoverLevel.Sit;
		case CoverLevel.Lay:
			return point.CoverLevel == CoverLevel.Lay;
		default:
			return false;
		}
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x00180F6B File Offset: 0x0017F16B
	public CustomNavigationPoint FindClosestPoint_1(Vector3 pos, bool noRestrictions, Func<GroupPoint, bool> goodFunc)
	{
		return this.Gclass380_0.GetClosestPoint(this.BotOwner_0, pos, noRestrictions, goodFunc, false, 1000);
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x00180F87 File Offset: 0x0017F187
	public CustomNavigationPoint GetFreeClosePoint_1(Vector3 pos, float minSDistToEnemy)
	{
		return this.Gclass380_0.GetClosestPoint(this.BotOwner_0, pos, true, null, false, 1000);
	}

	// Token: 0x170003F4 RID: 1012
	// (get) Token: 0x06001103 RID: 4355 RVA: 0x00180FA3 File Offset: 0x0017F1A3
	public int ConnectionGroupId
	{
		get
		{
			return this.BotOwner_0.StartCorePoint.ConnectionGroupId;
		}
	}

	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x06001104 RID: 4356 RVA: 0x00180FB5 File Offset: 0x0017F1B5
	public CustomNavigationPoint LastCustomNavigationPoint
	{
		get
		{
			return this.BotOwner_0.Memory.BotCurrentCoverInfo.LastCover;
		}
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x00180FCC File Offset: 0x0017F1CC
	public GroupPoint GetClosest(Vector3 center, int connectionGroupId)
	{
		return this.BotOwner_0.BotsController.CoversData.GetClosest(center, connectionGroupId);
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x00180FE5 File Offset: 0x0017F1E5
	public GroupPoint GetClosestByClosestsVoxeles(Vector3 center)
	{
		return GClass380.FoundStartPointExtended(this.BotOwner_0.CoverSearchInfo, center);
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x00180FF8 File Offset: 0x0017F1F8
	public void Dispose()
	{
	}

	// Token: 0x06001108 RID: 4360 RVA: 0x00180FFA File Offset: 0x0017F1FA
	public void Init()
	{
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x002ABE30 File Offset: 0x002AA030
	[CompilerGenerated]
	public void method_1(NavGraphVoxelSimple voxel, ref BotCoversData.Struct9 struct9_0)
	{
		if (voxel != null && voxel.Points != null)
		{
			foreach (GroupPoint groupPoint in voxel.Points)
			{
				if ((groupPoint.Position - struct9_0.pos).sqrMagnitude < struct9_0.sDist)
				{
					struct9_0.list.Add(groupPoint.GetById(this.BotOwner_0.Id));
				}
			}
			return;
		}
	}

	// Token: 0x04000D6E RID: 3438
	public BotOwner LastClosestFriend;

	// Token: 0x04000D6F RID: 3439
	public float LastClosestFriendSDist;

	// Token: 0x04000D70 RID: 3440
	public GClass531 CoverFinderAnalyzer;

	// Token: 0x04000D71 RID: 3441
	[NonSerialized]
	public GClass380 Gclass380_0 = new GClass380();

	// Token: 0x02002265 RID: 8805
	[CompilerGenerated]
	public class Class178
	{
		// Token: 0x06010E33 RID: 69171 RVA: 0x00644F14 File Offset: 0x00643114
		public bool method_0(GroupPoint p)
		{
			if (p.IsSpotted)
			{
				return false;
			}
			EnemyInfo goalEnemy = this.botCoversData_0.BotOwner_0.Memory.GoalEnemy;
			return goalEnemy == null || (goalEnemy.CurrPosition - p.Position).sqrMagnitude >= this.minSDistToEnemy;
		}

		// Token: 0x0400D093 RID: 53395
		public BotCoversData botCoversData_0;

		// Token: 0x0400D094 RID: 53396
		public float minSDistToEnemy;
	}

	// Token: 0x02002266 RID: 8806
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct9
	{
		// Token: 0x0400D095 RID: 53397
		public Vector3 pos;

		// Token: 0x0400D096 RID: 53398
		public float sDist;

		// Token: 0x0400D097 RID: 53399
		public List<CustomNavigationPoint> list;

		// Token: 0x0400D098 RID: 53400
		public BotCoversData botCoversData_0;
	}

	// Token: 0x02002267 RID: 8807
	[CompilerGenerated]
	public class Class179
	{
		// Token: 0x06010E35 RID: 69173 RVA: 0x00644F68 File Offset: 0x00643168
		public bool method_0(GroupPoint p)
		{
			if (p.CoverType != CoverType.Foliage)
			{
				return false;
			}
			if (!this.botCoversData_0.method_0(p, this.coverLvl))
			{
				return false;
			}
			if (this.checkPlaceID)
			{
				int num = p.PlaceId;
				int? num2 = this.placeId;
				if (!(num == num2.GetValueOrDefault() & num2 != null))
				{
					return false;
				}
			}
			return (this.friendCover == null || (this.friendCover.Value.CoverPos - p.Position).sqrMagnitude >= this.friendCover.Value.MinDistToFriend) && (!this.checksDistMinToTarget || (this.trg.Value - p.Position).sqrMagnitude >= this.sDistMinToTarget);
		}

		// Token: 0x0400D099 RID: 53401
		public BotCoversData botCoversData_0;

		// Token: 0x0400D09A RID: 53402
		public CoverLevel coverLvl;

		// Token: 0x0400D09B RID: 53403
		public bool checkPlaceID;

		// Token: 0x0400D09C RID: 53404
		public int? placeId;

		// Token: 0x0400D09D RID: 53405
		public CoverPointMaster.GStruct10? friendCover;

		// Token: 0x0400D09E RID: 53406
		public bool checksDistMinToTarget;

		// Token: 0x0400D09F RID: 53407
		public Vector3? trg;

		// Token: 0x0400D0A0 RID: 53408
		public float sDistMinToTarget;
	}

	// Token: 0x02002268 RID: 8808
	[CompilerGenerated]
	public class Class180
	{
		// Token: 0x06010E37 RID: 69175 RVA: 0x00645038 File Offset: 0x00643238
		public bool method_0(GroupPoint point)
		{
			if (this.placeId != null)
			{
				if (point.PlaceId <= 0)
				{
					return false;
				}
				if (point.PlaceId != this.placeId.Value)
				{
					return false;
				}
			}
			if (this.onlyWithInsideCover && !point.IsGoodInsideBuilding)
			{
				return false;
			}
			if ((float)point.HideLevel > this.minLvl)
			{
				if (this.friednData != null && (this.friednData.Value.CoverPos - point.Position).sqrMagnitude < this.friednData.Value.MinDistToFriend)
				{
					return false;
				}
				if (!point.IsFreeById(this.botCoversData_0.BotOwner_0.Id) || point.IsSpotted)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0400D0A1 RID: 53409
		public int? placeId;

		// Token: 0x0400D0A2 RID: 53410
		public bool onlyWithInsideCover;

		// Token: 0x0400D0A3 RID: 53411
		public float minLvl;

		// Token: 0x0400D0A4 RID: 53412
		public CoverPointMaster.GStruct10? friednData;

		// Token: 0x0400D0A5 RID: 53413
		public BotCoversData botCoversData_0;
	}

	// Token: 0x02002269 RID: 8809
	[CompilerGenerated]
	public class Class181
	{
		// Token: 0x06010E39 RID: 69177 RVA: 0x006450FC File Offset: 0x006432FC
		public bool method_0(GroupPoint point)
		{
			return point.IsFreeById(this.botCoversData_0.BotOwner_0.Id) && !point.IsSpotted && (this.trg - point.Position).sqrMagnitude >= this.sMinDist && (this.isGood == null || this.isGood(point));
		}

		// Token: 0x0400D0A6 RID: 53414
		public BotCoversData botCoversData_0;

		// Token: 0x0400D0A7 RID: 53415
		public Vector3 trg;

		// Token: 0x0400D0A8 RID: 53416
		public float sMinDist;

		// Token: 0x0400D0A9 RID: 53417
		public Func<GroupPoint, bool> isGood;
	}

	// Token: 0x0200226A RID: 8810
	[CompilerGenerated]
	public class Class182
	{
		// Token: 0x06010E3B RID: 69179 RVA: 0x0022FA7D File Offset: 0x0022DC7D
		public bool method_0(Vector3 position)
		{
			return position.SqrDistance(this.botPos) > LocalBotSettingsProviderClass.Core.MAX_DANGER_CARE_DIST_SQRT;
		}

		// Token: 0x0400D0AA RID: 53418
		public Vector3 botPos;
	}
}
