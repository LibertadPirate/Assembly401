using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000279 RID: 633
public class BotAttackManager
{
	// Token: 0x170003ED RID: 1005
	// (get) Token: 0x060010D6 RID: 4310 RVA: 0x00180E09 File Offset: 0x0017F009
	// (set) Token: 0x060010D7 RID: 4311 RVA: 0x00180E11 File Offset: 0x0017F011
	public float LastFailSearch { get; set; }

	// Token: 0x060010D8 RID: 4312 RVA: 0x00180E1A File Offset: 0x0017F01A
	public BotAttackManager(BotOwner owner)
	{
		this.Owner = owner;
	}

	// Token: 0x060010D9 RID: 4313 RVA: 0x002AAF20 File Offset: 0x002A9120
	public void TryPointGetting(bool withShoot, CoverSearchType searchType, ShootPointClass shoot2point, float deistStartSearchSqr, Action<CustomNavigationPoint> OnFind, Action OnFail = null, bool checkCurrent = true)
	{
		CoverShootType coverShootType = withShoot ? CoverShootType.shoot : CoverShootType.hide;
		this.TryPointGetting(this.Owner.Transform.position, coverShootType, deistStartSearchSqr, searchType, shoot2point, OnFind, OnFail, checkCurrent, false, true, null);
	}

	// Token: 0x060010DA RID: 4314 RVA: 0x002AAF64 File Offset: 0x002A9164
	public void TryPointGetting(CoverShootType coverShootType, CoverSearchType searchType, ShootPointClass shoot2point, float deistStartSearchSqr, Action<CustomNavigationPoint> OnFind, Action OnFail = null, bool checkCurrent = true, bool canChange = true)
	{
		this.TryPointGetting(this.Owner.Transform.position, coverShootType, deistStartSearchSqr, searchType, shoot2point, OnFind, OnFail, checkCurrent, false, canChange, null);
	}

	// Token: 0x060010DB RID: 4315 RVA: 0x002AAFA0 File Offset: 0x002A91A0
	public void TryPointGetting(Vector3 centerPos, bool withShoot, float distStart2SerachSqr, CoverSearchType searchType, ShootPointClass shoot2point, Action<CustomNavigationPoint> OnFind, Action OnFail = null, bool checkCurrent = true)
	{
		CoverShootType coverShootType = withShoot ? CoverShootType.shoot : CoverShootType.hide;
		this.TryPointGetting(centerPos, coverShootType, distStart2SerachSqr, searchType, shoot2point, OnFind, OnFail, checkCurrent, false, true, null);
	}

	// Token: 0x060010DC RID: 4316 RVA: 0x002AAFD4 File Offset: 0x002A91D4
	public void TryPointGetting(CoverSearchData searchData, Action<CustomNavigationPoint> OnFind, Action OnFail)
	{
		if (this.UpdatePointTimer < Time.time || !this.Owner.Memory.BotCurrentCoverInfo.HaveCover)
		{
			this.UpdatePointTimer = Time.time + 1f;
			CustomNavigationPoint coverPointMain = this.Owner.BotsGroup.CoverPointMaster.GetCoverPointMain(searchData, true);
			if (coverPointMain != null)
			{
				if (OnFind != null)
				{
					OnFind(coverPointMain);
					return;
				}
			}
			else if (OnFail != null)
			{
				OnFail();
			}
		}
	}

	// Token: 0x060010DD RID: 4317 RVA: 0x002AB048 File Offset: 0x002A9248
	public void TryPointGetting(Vector3 centerPos, CoverShootType coverShootType, float distStart2SerachSqr, CoverSearchType searchType, ShootPointClass shoot2point, Action<CustomNavigationPoint> OnFind, Action OnFail, bool checkCurrent = true, bool recalcNoTimer = false, bool useFightLogic = true, int? placeInfo = null)
	{
		if (this.UpdatePointTimer < Time.time || !this.Owner.Memory.BotCurrentCoverInfo.HaveCover || recalcNoTimer)
		{
			this.UpdatePointTimer = Time.time + 1f;
			Vector3? closeFriendCover = this.Owner.Covers.ClosestFriendCoverPoint();
			CoverSearchData data = new CoverSearchData(centerPos, this.Owner.CoverSearchInfo, coverShootType, distStart2SerachSqr, 0f, searchType, shoot2point, closeFriendCover, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.Owner.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, useFightLogic, placeInfo, null, "Default");
			CustomNavigationPoint coverPointMain = this.Owner.BotsGroup.CoverPointMaster.GetCoverPointMain(data, true);
			if (coverPointMain != null)
			{
				if (OnFind != null)
				{
					OnFind(coverPointMain);
					return;
				}
			}
			else
			{
				this.LastFailSearch = Time.time;
				if (OnFail != null)
				{
					OnFail();
				}
			}
		}
	}

	// Token: 0x060010DE RID: 4318 RVA: 0x00180E29 File Offset: 0x0017F029
	public void PointAndPathDetecting()
	{
		this.Owner.GoToPoint(this.Owner.Memory.CurCustomCoverPoint);
	}

	// Token: 0x060010DF RID: 4319 RVA: 0x00180E46 File Offset: 0x0017F046
	public void UpdateNextTick()
	{
		this.UpdatePointTimer = Time.time - 1f;
	}

	// Token: 0x060010E0 RID: 4320 RVA: 0x002AB140 File Offset: 0x002A9340
	[CanBeNull]
	public CustomNavigationPoint PointToGo()
	{
		bool flag = this.Owner.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Attack);
		bool flag2 = this.Owner.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Protect);
		ShootPointClass shootPointClass = null;
		bool flag3 = flag || flag2;
		CoverShootType coverShootType = flag3 ? CoverShootType.shoot : CoverShootType.hide;
		if (flag3)
		{
			if (this.Owner.Memory.GoalEnemy == null)
			{
				coverShootType = CoverShootType.hide;
			}
			else if (Time.time - this.Owner.BotsGroup.EnemyLastSeenTimeReal > this.Owner.Settings.FileSettings.Mind.FIND_COVER_TO_GET_POSITION_WITH_SHOOT)
			{
				coverShootType = CoverShootType.hide;
			}
		}
		if (coverShootType == CoverShootType.shoot)
		{
			shootPointClass = this.Owner.CurrentEnemyTargetPosition(flag2);
			if (shootPointClass == null)
			{
				coverShootType = CoverShootType.hide;
			}
		}
		CoverSearchType searchType = this.Owner.Tactic.SubTactic.SearchTypeForCover(coverShootType);
		if (this.Owner.Medecine.FirstAid.Have2Do)
		{
			searchType = CoverSearchType.distToBot;
		}
		Vector3? closeFriendCover = this.Owner.Covers.ClosestFriendCoverPoint();
		float start_DIST_TO_COV = LocalBotSettingsProviderClass.Core.START_DIST_TO_COV;
		if (this.Owner.Memory.GoalEnemy != null)
		{
			Vector3 position = this.Owner.Transform.position;
			Vector3 enemyLastPosition = this.Owner.Memory.GoalEnemy.EnemyLastPosition;
			CoverSearchData data = new CoverSearchData((coverShootType != CoverShootType.hide) ? ((position + enemyLastPosition) / 2f) : position, this.Owner.CoverSearchInfo, coverShootType, start_DIST_TO_COV, 0f, searchType, shootPointClass, closeFriendCover, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.Owner.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
			return this.Owner.BotsGroup.CoverPointMaster.GetCoverPointMain(data, true);
		}
		Vector3 centerPos = this.Owner.Position;
		if (this.Owner.BotFollower.NeedToProtectBoss && this.Owner.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Protect))
		{
			centerPos = this.Owner.BotFollower.BossToFollow.PositionOrTargetCover;
		}
		CoverSearchData data2 = new CoverSearchData(centerPos, this.Owner.CoverSearchInfo, coverShootType, start_DIST_TO_COV, 0f, searchType, shootPointClass, closeFriendCover, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.Owner.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
		return this.Owner.BotsGroup.CoverPointMaster.GetCoverPointMain(data2, true);
	}

	// Token: 0x060010E1 RID: 4321 RVA: 0x002AB3C8 File Offset: 0x002A95C8
	[CanBeNull]
	public CustomNavigationPoint CheckDestinations()
	{
		bool flag = this.Owner.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Attack);
		CoverShootType shootType = CoverShootType.hide;
		ShootPointClass shootPointClass = this.Owner.CurrentEnemyTargetPosition(true);
		if (flag)
		{
			shootType = ((shootPointClass != null) ? CoverShootType.shoot : CoverShootType.hide);
		}
		Vector3? closeFriendCover = this.Owner.Covers.ClosestFriendCoverPoint();
		CoverSearchData data = new CoverSearchData(this.Owner.Position, this.Owner.CoverSearchInfo, shootType, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, 0f, CoverSearchType.shoot_toCover_toBot_Distances, shootPointClass, closeFriendCover, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.Owner.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
		return this.Owner.BotsGroup.CoverPointMaster.GetCoverPointMain(data, true);
	}

	// Token: 0x04000D6A RID: 3434
	[NonSerialized]
	public const float UPDATE_TIME = 1f;

	// Token: 0x04000D6B RID: 3435
	[NonSerialized]
	public BotOwner Owner;

	// Token: 0x04000D6C RID: 3436
	[NonSerialized]
	public float UpdatePointTimer;
}
