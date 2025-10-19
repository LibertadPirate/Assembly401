using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000357 RID: 855
public class GClass153 : GClass150
{
	// Token: 0x170004C6 RID: 1222
	// (get) Token: 0x06001B66 RID: 7014 RVA: 0x00189049 File Offset: 0x00187249
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.SECTANT_INDOOR_DIST_NOT_TO_ATTACK;
		}
	}

	// Token: 0x06001B67 RID: 7015 RVA: 0x002DE824 File Offset: 0x002DCA24
	public GClass153(BotOwner bot, int priority, GClass360 warrior) : base(bot, priority)
	{
		this.Gclass360_0 = warrior;
		this.Gclass25_0 = new GClass25(3f, new Action(this.method_13), false);
	}

	// Token: 0x06001B68 RID: 7016 RVA: 0x00189065 File Offset: 0x00187265
	public void method_13()
	{
		this.BotOwner_0.WeaponManager.Selector.ChangeToMelee();
	}

	// Token: 0x06001B69 RID: 7017 RVA: 0x002DE88C File Offset: 0x002DCA8C
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		if (!this.BotOwner_0.WeaponManager.Melee.HaveMelee)
		{
			return false;
		}
		if (this.BotOwner_0.WeaponManager.IsMelee && this.BotOwner_0.WeaponManager.Selector.IsWeaponReady)
		{
			return true;
		}
		if (this.BotOwner_0.WeaponManager.Selector.CanChangeToMeleeWeapons)
		{
			this.Gclass25_0.Update();
			return true;
		}
		return false;
	}

	// Token: 0x06001B6A RID: 7018 RVA: 0x0018907C File Offset: 0x0018727C
	public override string Name()
	{
		return this.String_0;
	}

	// Token: 0x06001B6B RID: 7019 RVA: 0x002DE918 File Offset: 0x002DCB18
	public override void OnActivate()
	{
		base.OnActivate();
		this.BotOwner_0.Memory.OnBulletNear += this.method_16;
		this.BotOwner_0.WeaponManager.Melee.OnEnemyHitted += this.method_14;
	}

	// Token: 0x06001B6C RID: 7020 RVA: 0x002DE968 File Offset: 0x002DCB68
	public void SetInside(bool isIndoorZone)
	{
		this.Bool_6 = isIndoorZone;
		this.String_0 = (this.Bool_6 ? "MeleeS_IN" : "MeleeS_OUT");
		this.Float_29 = (this.Bool_6 ? 15f : 9f);
		this.Float_11 = (this.Bool_6 ? 7f : 8f);
		if (this.Bool_6)
		{
			this.Float_26 = 0f;
			return;
		}
		this.Float_26 = 50f;
	}

	// Token: 0x06001B6D RID: 7021 RVA: 0x00189084 File Offset: 0x00187284
	public void SetRavangeMode()
	{
		this.Float_25 = Time.time + 20f;
	}

	// Token: 0x06001B6E RID: 7022 RVA: 0x002DE9EC File Offset: 0x002DCBEC
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool bool_ = this.Bool_5;
		this.Bool_5 = false;
		if (goalEnemy == null)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "enemynull", null);
		}
		if (Time.time - this.BotOwner_0.WeaponManager.Melee.LastTimeEnemyHit < 2f)
		{
			this.Gclass448_0.StartRunAway();
		}
		if (this.Float_25 > Time.time && goalEnemy.Distance < 40f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_21(false), "REVANGEMELE", null);
		}
		if (Time.time - this.Float_20 < 10f && goalEnemy.Distance < 15f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_21(false), "BULLETDISTA", null);
		}
		if (!bool_)
		{
			if (goalEnemy.Distance < 15f)
			{
				if (Vector3.Dot(goalEnemy.Direction, goalEnemy.Person.LookDirection) > 0f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_21(false), "dot", null);
				}
				if (goalEnemy.Distance < 8f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_21(false), "TRULYDISTAT", null);
				}
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "HoldOrCover", null);
		}
		if (!GClass856.IsTrue100(50f))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_21(true), "endMinorPer", null);
		}
		this.BotOwner_0.Memory.Spotted(false, null, new float?(10f));
		if (GClass856.IsTrue100(this.Float_26))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCoverZigZag, "zigZag shallRun", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "minorCover", null);
	}

	// Token: 0x06001B6F RID: 7023 RVA: 0x00189097 File Offset: 0x00187297
	public void SetBoss(GClass448 sectantPriest)
	{
		this.Gclass448_0 = sectantPriest;
	}

	// Token: 0x06001B70 RID: 7024 RVA: 0x002DEBA4 File Offset: 0x002DCDA4
	public void SetCorePosition(Vector3 corePoint)
	{
		Debug.DrawRay(corePoint, Vector3.up * 15f, Color.cyan, 3f);
		Debug.DrawLine(corePoint, this.BotOwner_0.Position + Vector3.up, Color.cyan, 3f);
		this.Vector3_0 = corePoint;
	}

	// Token: 0x06001B71 RID: 7025 RVA: 0x002DEBFC File Offset: 0x002DCDFC
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		GClass150.UpdatePlaceInfo(this.BotOwner_0, data);
		bool flag = Time.time < this.Float_24;
		float num = Time.time - this.BotOwner_0.Memory.UnderFireTime;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		float num2 = flag ? (this.Bool_6 ? 10f : 25f) : 4f;
		Vector3? closeFriendCover = this.BotOwner_0.Covers.ClosestFriendCoverPoint(this.Vector3_0);
		float minDistToFriend = this.Bool_6 ? 9f : (data.Bot.Settings.Cover.CHECK_CLOSEST_FRIEND_DIST * data.Bot.Settings.Cover.CHECK_CLOSEST_FRIEND_DIST);
		CoverPointMaster.GStruct10? gstruct = null;
		if (closeFriendCover != null)
		{
			gstruct = new CoverPointMaster.GStruct10?(new CoverPointMaster.GStruct10
			{
				MinDistToFriend = minDistToFriend,
				CoverPos = closeFriendCover.Value
			});
		}
		int? placeId = GClass150.GetPlaceId(this.BotOwner_0);
		if (num > 30f && !this.Bool_6)
		{
			float num3;
			CustomNavigationPoint customNavigationPoint = (goalEnemy == null) ? this.BotOwner_0.BotsGroup.CoverPointMaster.ClosestGreenPoint(this.Vector3_0, this.BotOwner_0, gstruct, placeId, out num3) : this.BotOwner_0.BotsGroup.CoverPointMaster.ClosestGreenPoint(this.Vector3_0, this.BotOwner_0, num2, goalEnemy.CurrPosition, gstruct, out num3);
			if (customNavigationPoint != null && num3 < (flag ? 2025f : 900f))
			{
				return customNavigationPoint;
			}
		}
		if (goalEnemy == null)
		{
			CustomNavigationPoint curCustomCoverPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
			if (curCustomCoverPoint != null && curCustomCoverPoint.IsGoodInsideBuilding && (placeId == null || curCustomCoverPoint.PlaceId == placeId.Value))
			{
				return curCustomCoverPoint;
			}
			CustomNavigationPoint customNavigationPoint2 = this.BotOwner_0.Covers.FindHidePoint(this.Vector3_0, 0f, gstruct, true, placeId, false);
			if (customNavigationPoint2 != null)
			{
				return customNavigationPoint2;
			}
			customNavigationPoint2 = this.BotOwner_0.Covers.FindHidePoint(this.Vector3_0, 0f, gstruct, false, placeId, false);
			if (customNavigationPoint2 != null)
			{
				return customNavigationPoint2;
			}
		}
		Vector3 vector = (goalEnemy == null) ? this.Vector3_0 : this.BotOwner_0.Position;
		CoverSearchType searchType = (goalEnemy == null) ? CoverSearchType.closerToSelectedPoint : CoverSearchType.distToBot;
		CoverSearchData coverSearchData = new CoverSearchData(vector, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 16f, 0f, searchType, null, closeFriendCover, new Vector3?(vector), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
		coverSearchData.CenterPos = vector;
		if (this.Bool_6)
		{
			coverSearchData.UseAngCastToCover = true;
			coverSearchData.UseLineCastToCover = true;
		}
		coverSearchData.MinSDistToCarePos = num2 * num2;
		return base.FindPoint(coverSearchData, p, checkCurrent);
	}

	// Token: 0x06001B72 RID: 7026 RVA: 0x002DEEC0 File Offset: 0x002DD0C0
	public bool CanRunToEnemyWithShortPath()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return false;
		}
		if (this.Float_23 < Time.time)
		{
			this.Float_23 = Time.time + 1f;
			NavMeshPath navMeshPath = new NavMeshPath();
			NavMesh.CalculatePath(this.BotOwner_0.Position, goalEnemy.CurrPosition, -1, navMeshPath);
			if (navMeshPath.status == NavMeshPathStatus.PathComplete)
			{
				float num = navMeshPath.CalculatePathLength();
				this.Bool_4 = (num < this.Float_11 * 1.5f);
				if (this.Bool_6 && !goalEnemy.IsVisible && num > this.Single_0)
				{
					return false;
				}
			}
			else
			{
				this.Bool_4 = false;
			}
		}
		return this.Bool_4;
	}

	// Token: 0x06001B73 RID: 7027 RVA: 0x002DEF6C File Offset: 0x002DD16C
	public bool IsCoverGoodForRun(CustomNavigationPoint targetCustomNavigPoint)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || (targetCustomNavigPoint.Position - goalEnemy.CurrPosition).sqrMagnitude > 900f || !goalEnemy.IsVisible;
	}

	// Token: 0x06001B74 RID: 7028 RVA: 0x002DEFBC File Offset: 0x002DD1BC
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			this.BotOwner_0.BotRun.EndMove();
			return new AICoreActionEndStruct("in cover", true);
		}
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			this.BotOwner_0.BotRun.EndMove();
			return new AICoreActionEndStruct("can'tsprint", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			this.BotOwner_0.BotRun.EndMove();
			return new AICoreActionEndStruct("coverspotte", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B75 RID: 7029 RVA: 0x002DF06C File Offset: 0x002DD26C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.method_20())
		{
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionEndStruct("!IsInCover", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null)
			{
				if (this.Float_25 > Time.time && goalEnemy.Distance < 40f)
				{
					return new AICoreActionEndStruct("REVANGEMELE", true);
				}
				if (Time.time - this.Float_20 < 10f)
				{
					return new AICoreActionEndStruct("bulletNearD", true);
				}
				this.BotOwner_0.EnemyLookData.DoCheck();
				if (this.BotOwner_0.EnemyLookData.IsEnemyLookAtMeForPeriod(2f))
				{
					this.Gclass448_0.AllFollowersDoAttack();
					return new AICoreActionEndStruct("LOOKTOSECTA", true);
				}
				if (goalEnemy.Distance < 15f && this.method_17())
				{
					if (Vector3.Dot(goalEnemy.Direction, goalEnemy.Person.LookDirection) > 0f)
					{
						if (this.CanRunToEnemyWithShortPath())
						{
							return new AICoreActionEndStruct("RunEnemyPat", true);
						}
						return this.AICoreActionEndStruct_1;
					}
					else if (goalEnemy.Distance < 8f)
					{
						if (this.CanRunToEnemyWithShortPath())
						{
							return new AICoreActionEndStruct("EnemyShortP", true);
						}
						return this.AICoreActionEndStruct_1;
					}
				}
			}
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionEndStruct("!IsInCover", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x06001B76 RID: 7030 RVA: 0x001890A0 File Offset: 0x001872A0
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001B77 RID: 7031 RVA: 0x001890A8 File Offset: 0x001872A8
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		if (Time.time - this.Float_22 > 9f)
		{
			this.Gclass360_0.SetAttackWithDelay(0f);
			return new AICoreActionEndStruct("MAXKNIFEATT", true);
		}
		return base.EndOneMeleeAttack();
	}

	// Token: 0x06001B78 RID: 7032 RVA: 0x001890DF File Offset: 0x001872DF
	public void method_14(BotOwner arg1, Player trg)
	{
	}

	// Token: 0x06001B79 RID: 7033 RVA: 0x001890E1 File Offset: 0x001872E1
	public void method_15()
	{
		this.Float_24 = Time.time + 5f;
		this.Bool_5 = true;
	}

	// Token: 0x06001B7A RID: 7034 RVA: 0x001890FB File Offset: 0x001872FB
	public void method_16(BotOwner bot, IPlayer source)
	{
		this.Float_20 = Time.time;
	}

	// Token: 0x06001B7B RID: 7035 RVA: 0x002DF1E0 File Offset: 0x002DD3E0
	public bool method_17()
	{
		float num = Time.time - this.BotOwner_0.WeaponManager.Melee.LastTimeEnemyHit;
		return (this.BotOwner_0.Memory.GoalEnemy.Distance < 3f && num > 0.5f) || (num >= 10f && ((this.method_18() && this.BotOwner_0.Memory.GoalEnemy.Distance < 15f) || this.Gclass448_0.CanHit(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.BotOwner_0.Memory.GoalEnemy.Person.ProfileId))));
	}

	// Token: 0x06001B7C RID: 7036 RVA: 0x002DF290 File Offset: 0x002DD490
	public bool method_18()
	{
		CustomNavigationPoint covPoint = this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint;
		return covPoint == null || (covPoint.CoverType != CoverType.Foliage && !this.method_19(covPoint));
	}

	// Token: 0x06001B7D RID: 7037 RVA: 0x002DF2D0 File Offset: 0x002DD4D0
	public bool method_19(CustomNavigationPoint pointOfSearch)
	{
		bool useAng = !this.Bool_6;
		HashSet<Vector3> positionsIMustCare = this.BotOwner_0.Covers.CarePositions();
		return pointOfSearch.CanIHide(positionsIMustCare, 0f, true, useAng);
	}

	// Token: 0x06001B7E RID: 7038 RVA: 0x00189108 File Offset: 0x00187308
	public bool method_20()
	{
		return this.BotOwner_0.Memory.GoalEnemy.Person.AIData.IsInside && !this.BotOwner_0.AIData.IsInside;
	}

	// Token: 0x06001B7F RID: 7039 RVA: 0x002DF308 File Offset: 0x002DD508
	public BotLogicDecision method_21(bool anyway = false)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!anyway && !this.method_17())
		{
			if (this.BotOwner_0.Memory.IsInCover && this.IsCoverGoodForRun(this.BotOwner_0.Memory.CurCustomCoverPoint))
			{
				return BotLogicDecision.holdPosition;
			}
			if (goalEnemy != null && goalEnemy.Distance < 10f && GClass856.IsTrue100(50f))
			{
				return BotLogicDecision.runToCoverZigZag;
			}
			return BotLogicDecision.runToCover;
		}
		else
		{
			if (!this.method_20())
			{
				this.Float_22 = Time.time;
				if (this.BotOwner_0.Memory.IsInCover)
				{
					this.BotOwner_0.Memory.Spotted(false, null, new float?(10f));
				}
				this.method_15();
				if (this.Gclass448_0 != null)
				{
					this.Gclass448_0.StartAttackWithKnife(this.BotOwner_0, this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
					this.Gclass448_0.StartHitPLayer(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.BotOwner_0.Memory.GoalEnemy.Person.ProfileId));
				}
				return BotLogicDecision.oneMeleeAttack;
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return BotLogicDecision.holdPosition;
			}
			return BotLogicDecision.runToCover;
		}
	}

	// Token: 0x06001B80 RID: 7040 RVA: 0x002DF444 File Offset: 0x002DD644
	public override void Dispose()
	{
		this.BotOwner_0.WeaponManager.Melee.OnEnemyHitted -= this.method_14;
		this.BotOwner_0.Memory.OnBulletNear -= this.method_16;
		base.Dispose();
	}

	// Token: 0x040012D3 RID: 4819
	public const float SDIST_TREE_CLOSE = 900f;

	// Token: 0x040012D4 RID: 4820
	public const float SDIST_TREE_CLOSE_LONG = 2025f;

	// Token: 0x040012D5 RID: 4821
	public const float UNDER_FIRE_DELTA = 30f;

	// Token: 0x040012D6 RID: 4822
	[NonSerialized]
	public const float Float_3 = 15f;

	// Token: 0x040012D7 RID: 4823
	[NonSerialized]
	public const float Float_4 = 10f;

	// Token: 0x040012D8 RID: 4824
	[NonSerialized]
	public const float Float_5 = 50f;

	// Token: 0x040012D9 RID: 4825
	[NonSerialized]
	public const float Float_6 = 50f;

	// Token: 0x040012DA RID: 4826
	public const float COVER_MIN_MAX_DIST_ENEMY_OUT = 25f;

	// Token: 0x040012DB RID: 4827
	public const float COVER_MIN_MAX_DIST_ENEMY_IN = 10f;

	// Token: 0x040012DC RID: 4828
	[NonSerialized]
	public const float Float_7 = 10f;

	// Token: 0x040012DD RID: 4829
	[NonSerialized]
	public const float Float_8 = 4f;

	// Token: 0x040012DE RID: 4830
	[NonSerialized]
	public const float Float_9 = 7f;

	// Token: 0x040012DF RID: 4831
	[NonSerialized]
	public const float Float_10 = 8f;

	// Token: 0x040012E0 RID: 4832
	[NonSerialized]
	public float Float_11 = 8f;

	// Token: 0x040012E1 RID: 4833
	[NonSerialized]
	public const float Float_12 = 25f;

	// Token: 0x040012E2 RID: 4834
	[NonSerialized]
	public const float Float_13 = 3f;

	// Token: 0x040012E3 RID: 4835
	[NonSerialized]
	public const float Float_14 = 10f;

	// Token: 0x040012E4 RID: 4836
	[NonSerialized]
	public const float Float_15 = 2f;

	// Token: 0x040012E5 RID: 4837
	[NonSerialized]
	public const float Float_16 = 9f;

	// Token: 0x040012E6 RID: 4838
	[NonSerialized]
	public const float Float_17 = 40f;

	// Token: 0x040012E7 RID: 4839
	[NonSerialized]
	public const float Float_18 = 8f;

	// Token: 0x040012E8 RID: 4840
	[NonSerialized]
	public const float Float_19 = 15f;

	// Token: 0x040012E9 RID: 4841
	[NonSerialized]
	public float Float_20;

	// Token: 0x040012EA RID: 4842
	[NonSerialized]
	public GClass448 Gclass448_0;

	// Token: 0x040012EB RID: 4843
	[NonSerialized]
	public float Float_21;

	// Token: 0x040012EC RID: 4844
	[NonSerialized]
	public float Float_22;

	// Token: 0x040012ED RID: 4845
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040012EE RID: 4846
	[NonSerialized]
	public GClass360 Gclass360_0;

	// Token: 0x040012EF RID: 4847
	[NonSerialized]
	public float Float_23;

	// Token: 0x040012F0 RID: 4848
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040012F1 RID: 4849
	[NonSerialized]
	public float Float_24;

	// Token: 0x040012F2 RID: 4850
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040012F3 RID: 4851
	[NonSerialized]
	public float Float_25;

	// Token: 0x040012F4 RID: 4852
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x040012F5 RID: 4853
	[NonSerialized]
	public float Float_26 = 50f;

	// Token: 0x040012F6 RID: 4854
	[NonSerialized]
	public string String_0 = "MeleeS_IN";

	// Token: 0x040012F7 RID: 4855
	[NonSerialized]
	public const float Float_27 = 9f;

	// Token: 0x040012F8 RID: 4856
	[NonSerialized]
	public const float Float_28 = 15f;

	// Token: 0x040012F9 RID: 4857
	[NonSerialized]
	public float Float_29 = 9f;

	// Token: 0x040012FA RID: 4858
	[NonSerialized]
	public GClass25 Gclass25_0;
}
