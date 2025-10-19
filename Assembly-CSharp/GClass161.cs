using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000361 RID: 865
public class GClass161 : GClass157
{
	// Token: 0x170004D1 RID: 1233
	// (get) Token: 0x06001C1A RID: 7194 RVA: 0x00189830 File Offset: 0x00187A30
	public BotGlobalsBossSettings BotGlobalsBossSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss;
		}
	}

	// Token: 0x06001C1B RID: 7195 RVA: 0x00189847 File Offset: 0x00187A47
	public GClass161(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass528_0 = new GClass528(bot);
	}

	// Token: 0x06001C1C RID: 7196 RVA: 0x00189885 File Offset: 0x00187A85
	public override string Name()
	{
		return "TagillaFollower";
	}

	// Token: 0x06001C1D RID: 7197 RVA: 0x002E3194 File Offset: 0x002E1394
	public void method_14()
	{
		if (this.BotOwner_0.BotFollower.HaveBoss && this.BotOwner_1 == null)
		{
			this.BotOwner_1 = this.BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner;
		}
	}

	// Token: 0x06001C1E RID: 7198 RVA: 0x002E31E8 File Offset: 0x002E13E8
	public override bool ShallUseNow()
	{
		this.method_14();
		if (this.BotOwner_1 == null || this.BotOwner_1.BotPersonalStats.IsDead)
		{
			return false;
		}
		bool flag = this.BotOwner_0.Memory.GoalEnemy != null;
		if (flag)
		{
			this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Default;
			return flag;
		}
		if (this.BotOwner_0.WeaponManager.IsMelee)
		{
			this.BotOwner_0.WeaponManager.Selector.ChangeToMain();
		}
		return flag;
	}

	// Token: 0x06001C1F RID: 7199 RVA: 0x002E3264 File Offset: 0x002E1464
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Default;
		if (this.BotOwner_0.CallForHelp.WantCallForSavages())
		{
			this.BotOwner_0.CallForHelp.CallForSavages();
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if ((goalEnemy == null || !goalEnemy.IsVisible) && this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "HealInCover", null);
			}
			this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Default;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "GoCoverHeal", null);
		}
		else
		{
			if (goalEnemy == null)
			{
				this.HoldFor(5f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "noEnemy", null);
			}
			if (this.BotOwner_0.Memory.GoalEnemy.IsVisible)
			{
				AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = this.InFightLogic();
				if (aicoreActionResultStruct != null)
				{
					return aicoreActionResultStruct.Value;
				}
			}
			if (this.Nullable_0 != null)
			{
				BotLogicDecision value = this.Nullable_0.Value;
				this.Nullable_0 = null;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(value, "NextLogic", null);
			}
			bool flag;
			int num = this.method_32(out flag, true);
			if (num < 3 && this.Gclass459_0.WantMeleeAssault(true))
			{
				this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.MeleeAssault;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.Gclass459_0.DoMeleeAssault(), "WantMeleeAs", null);
			}
			if (!goalEnemy.IsVisible)
			{
				if (this.BotOwner_0.SmokeGrenade.ShallShoot())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootToSmoke, "Smoke", null);
				}
				if (this.BotOwner_0.SmokeGrenade.IsInSmoke)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "IsInSmoke", null);
				}
			}
			if (this.Gclass459_0.PathToEnemyLengthByNavMesh() > 999f)
			{
				return this.Gclass459_0.AttackOrHoldOrShoot();
			}
			if (!flag && num >= this.BotOwner_0.Settings.FileSettings.Boss.KILLA_ENEMIES_TO_ATTACK)
			{
				return this.method_30();
			}
			return this.method_17();
		}
	}

	// Token: 0x06001C20 RID: 7200 RVA: 0x002E3448 File Offset: 0x002E1648
	public new AICoreActionResultStruct<BotLogicDecision, GClass26>? InFightLogic()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.MeleeAssault;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.Gclass459_0.DoMeleeAssault(), "InFightMele", null));
		}
		if (this.method_27())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "InFight1", null));
		}
		if (this.Gclass459_0.PathToEnemyLengthByNavMesh() > 999f)
		{
			this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Ambush;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(this.Gclass459_0.AttackOrHoldOrShoot());
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.IsVisible && !this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "InFight2", null));
		}
		this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Default;
		return base.InFightLogic();
	}

	// Token: 0x06001C21 RID: 7201 RVA: 0x002E3530 File Offset: 0x002E1730
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			data = new CoverSearchData(data.CenterPos, data.Bot, CoverShootType.hide, data.MaxDistSqr, 0f, CoverSearchType.distToBot, data.Shoot2Point, null, null, data.CheckShootHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
			return base.FindPoint(data, p, checkCurrent);
		}
		if (this.EtagillaBattleLogic_0 == GClass162.ETagillaBattleLogic.Default)
		{
			if (!this.Bool_6)
			{
				if (this.CustomNavigationPoint_0 != null)
				{
					return this.CustomNavigationPoint_0;
				}
			}
			else
			{
				this.Bool_6 = false;
			}
			return base.FindPoint(data, p, checkCurrent);
		}
		if (this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Ambush))
		{
			CustomNavigationPoint result;
			if (this.BotOwner_0.Ambush.TryGetAmbushPoint(out result))
			{
				return result;
			}
		}
		else
		{
			Vector3 vector = (this.BotOwner_0.Memory.GoalEnemy != null) ? this.BotOwner_0.Memory.GoalEnemy.CurrPosition : this.BotOwner_0.Position;
			data = new CoverSearchData((this.BotOwner_0.Position + vector) / 2f, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, data.MaxDistSqr, 0f, CoverSearchType.distToToCenter, data.Shoot2Point, null, new Vector3?(vector), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL, 999), PointsArrayType.byShootType, true, null, null, "Default");
			data.MinSDistToCarePos = 0f;
			BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
			if (lastDecision.GetValueOrDefault() == BotLogicDecision.attackMoving & lastDecision != null)
			{
				switch (this.EtagillaBattleLogic_0)
				{
				case GClass162.ETagillaBattleLogic.Ambush:
					data.searchLabel = "Retreat";
					break;
				case GClass162.ETagillaBattleLogic.Default:
					data.searchLabel = "GoToNextCover";
					data.CenterPos = (vector + this.BotOwner_0.Position) * 0.5f;
					break;
				case GClass162.ETagillaBattleLogic.MeleeAssault:
					data.searchLabel = "Attack";
					data.CenterPos = vector;
					data.shootType = CoverShootType.hide;
					break;
				}
			}
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001C22 RID: 7202 RVA: 0x002E37AC File Offset: 0x002E19AC
	public bool method_15(ThrowWeapType grenadeType, out AICoreActionResultStruct<BotLogicDecision, GClass26> decision)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(grenadeType) && this.BotOwner_0.BotRequestController.TryActivateThrowGrenadeRequestToPlace(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(goalEnemy.Person.ProfileId), null))
		{
			decision = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressGrenade, "AmbushGrenade", null);
			return true;
		}
		decision = default(AICoreActionResultStruct<BotLogicDecision, GClass26>);
		return false;
	}

	// Token: 0x06001C23 RID: 7203 RVA: 0x002E3828 File Offset: 0x002E1A28
	public bool method_16(int closeEnemies)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return closeEnemies > 0 && goalEnemy != null && this.BotOwner_0.Memory.IsInCover && goalEnemy.Person.AIData.PlaceInfo != null;
	}

	// Token: 0x06001C24 RID: 7204 RVA: 0x002E387C File Offset: 0x002E1A7C
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			this.Nullable_0 = new BotLogicDecision?(base.method_8(0f, null).Action);
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001C25 RID: 7205 RVA: 0x002E38E4 File Offset: 0x002E1AE4
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (this.BotOwner_0.Brain.LastDecision != null)
		{
			if (this.BotOwner_0.Brain.LastDecision.Value == BotLogicDecision.runToEnemy && this.method_34())
			{
				return new AICoreActionEndStruct("WantSuppres", true);
			}
			if (this.BotOwner_0.Brain.LastDecision.Value == BotLogicDecision.runToEnemyZigZag)
			{
				float sqrMagnitude = (this.Vector3_0 - this.BotOwner_0.Position).sqrMagnitude;
				this.Vector3_0 = this.BotOwner_0.Position;
				if (this.Gclass528_0.CheckIsBadVal(sqrMagnitude, 0.0001f))
				{
					return new AICoreActionEndStruct("ZigZagerror", true);
				}
			}
		}
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (this.method_33())
		{
			return new AICoreActionEndStruct("WantFinishP", true);
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return new AICoreActionEndStruct("isCome", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x06001C26 RID: 7206 RVA: 0x0018988C File Offset: 0x00187A8C
	public override AICoreActionEndStruct EndDogFight()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndDogFight();
	}

	// Token: 0x06001C27 RID: 7207 RVA: 0x002E3A18 File Offset: 0x002E1C18
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			this.Nullable_0 = new BotLogicDecision?(base.method_8(0f, null).Action);
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001C28 RID: 7208 RVA: 0x001898AE File Offset: 0x00187AAE
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		if (this.method_33())
		{
			return new AICoreActionEndStruct("WantFinishP", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x06001C29 RID: 7209 RVA: 0x002E3A68 File Offset: 0x002E1C68
	public override AICoreActionEndStruct EndAttackMoving()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = false;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemyisnull", true);
		}
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (!goalEnemy.IsVisible)
		{
			flag = (Time.time - goalEnemy.TimeLastSeen > 4f);
		}
		if (base.method_3() && goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (this.BotOwner_0.Memory.IsInCover || flag)
		{
			return new AICoreActionEndStruct("InCoverdelt", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001C2A RID: 7210 RVA: 0x002E3B18 File Offset: 0x002E1D18
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || (!goalEnemy.IsVisible && !goalEnemy.CanShoot))
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("!CanShoot", true);
		}
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHoldTime", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!IsInCover", true);
		}
		return base.EndHoldPosition();
	}

	// Token: 0x06001C2B RID: 7211 RVA: 0x001898CA File Offset: 0x00187ACA
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndShootFromPlace();
	}

	// Token: 0x06001C2C RID: 7212 RVA: 0x001898EC File Offset: 0x00187AEC
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x06001C2D RID: 7213 RVA: 0x002E3BB0 File Offset: 0x002E1DB0
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		bool flag;
		if (this.method_32(out flag, true) >= 3)
		{
			return new AICoreActionEndStruct("Enemies>", true);
		}
		return this.Gclass459_0.EndOneMeleeAttack();
	}

	// Token: 0x06001C2E RID: 7214 RVA: 0x002E3BE0 File Offset: 0x002E1DE0
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_17()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		float num = goalEnemy.Distance / 3f - 1f;
		if (num < 2f)
		{
			num = 2f;
		}
		if (this.BotOwner_0.WeaponManager.Stationary.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_WEAPON_MAX_DIST_TO_USE, false, -1f, false) != null)
		{
			BotLogicDecision? currentDecision = this.BotOwner_0.WeaponManager.Stationary.GetCurrentDecision();
			if (currentDecision != null)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(currentDecision.Value, "AssaultMode", null);
			}
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		shootPointClass.DistCoef = 0.7f;
		Vector3 centerPos = (this.BotOwner_0.Position + shootPointClass.Point) / 2f;
		float maxDistSqr = num * num;
		CoverSearchData data = new CoverSearchData(centerPos, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, maxDistSqr, 0f, CoverSearchType.distToToCenter, shootPointClass, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
		this.Bool_6 = true;
		float num2 = Time.time - goalEnemy.TimeLastSeenReal;
		if (!goalEnemy.IsVisible && num2 > this.BotOwner_0.Settings.FileSettings.Boss.KILLA_START_SEARCH_SEC)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.search, "AssaultMode", null);
		}
		this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "AssaultMode", null);
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST)
		{
			return this.method_18();
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST)
		{
			return this.method_19();
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_LARGE_ATTACK_DIST)
		{
			return this.method_21();
		}
		return this.method_26();
	}

	// Token: 0x06001C2F RID: 7215 RVA: 0x002E3E34 File Offset: 0x002E2034
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_18()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			this.Int_3++;
			return this.method_31();
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.goToEnemy), "CloseTryMov", null);
	}

	// Token: 0x06001C30 RID: 7216 RVA: 0x002E3E90 File Offset: 0x002E2090
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_19()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.method_31();
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			float num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
			float num2 = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_HOLD_DELAY - num;
			if (num2 > 0f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(num2), "MidDist1", null);
			}
		}
		if (this.Bool_2)
		{
			return base.method_8(0f, null);
		}
		if (!goalEnemy.IsVisible && this.Int_3 > this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSEATTACK_TIMES)
		{
			this.Int_3 = 0;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSEATTACK_DELAY), "MidDist2", null);
		}
		if (!goalEnemy.CanShoot && this.BotOwner_0.WeaponManager.Reload.BulletCount < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_BULLET_TO_RELOAD)
		{
			this.BotOwner_0.WeaponManager.Reload.Reload();
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "MidDist3", null);
		}
		if (!this.method_23() && goalEnemy.ShallISuppress())
		{
			return this.method_24(false, this.method_20());
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_20(), "MidDist4", null);
	}

	// Token: 0x06001C31 RID: 7217 RVA: 0x0018990E File Offset: 0x00187B0E
	public BotLogicDecision method_20()
	{
		return BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemyZigZag);
	}

	// Token: 0x06001C32 RID: 7218 RVA: 0x002E4024 File Offset: 0x002E2224
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_21()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.CustomNavigationPoint_0 != null)
		{
			if (goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "FarDist", null);
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				float num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
				float num2 = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_HOLD_DELAY - num;
				if (num2 > 0f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(num2), "FarDist", null);
				}
			}
			if (!this.method_23() && goalEnemy.ShallISuppress())
			{
				return this.method_24(false, BotLogicDecision.runToCover);
			}
			if (this.Bool_2)
			{
				return base.method_8(0f, null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_22(), "FarDist", null);
		}
		else
		{
			if (this.method_23() || !goalEnemy.ShallISuppress())
			{
				if (goalEnemy.IsVisible && goalEnemy.CanShoot)
				{
					return this.method_31();
				}
				if (this.Bool_2)
				{
					return base.method_8(0f, null);
				}
				if (!goalEnemy.CanShoot && this.BotOwner_0.WeaponManager.Reload.BulletCount < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_BULLET_TO_RELOAD)
				{
					this.BotOwner_0.WeaponManager.Reload.Reload();
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "FarDist", null);
				}
				if (this.BotOwner_0.Memory.IsInCover)
				{
					float num3 = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
					float num4 = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_HOLD_DELAY - num3;
					if (num4 > 0f)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(num4), "FarDist", null);
					}
				}
				BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy);
			}
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return this.method_31();
			}
			return this.method_24(true, BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy));
		}
	}

	// Token: 0x06001C33 RID: 7219 RVA: 0x0018991D File Offset: 0x00187B1D
	public BotLogicDecision method_22()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return BotLogicDecision.runToEnemy;
		}
		if (this.BotOwner_0.CanSprintPlayer)
		{
			return BotLogicDecision.runToCover;
		}
		return BotLogicDecision.attackMoving;
	}

	// Token: 0x06001C34 RID: 7220 RVA: 0x002E423C File Offset: 0x002E243C
	public bool method_23()
	{
		if (this.List_1.Count > 1)
		{
			using (List<EnemyInfo>.Enumerator enumerator = this.List_1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.IsSuppressed())
					{
						return false;
					}
				}
				goto IL_4A;
			}
			bool result;
			return result;
		}
		IL_4A:
		return this.BotOwner_0.Memory.GoalEnemy.IsSuppressed();
	}

	// Token: 0x06001C35 RID: 7221 RVA: 0x002E42B8 File Offset: 0x002E24B8
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_24(bool grenadePriority, BotLogicDecision doThisIfCant)
	{
		ThrowWeapType? grenadeType = null;
		EnemyInfo enemyInfo = this.BotOwner_0.Memory.GoalEnemy;
		if (this.List_1.Count > 1)
		{
			foreach (EnemyInfo enemyInfo2 in this.List_1)
			{
				if (enemyInfo2 != this.BotOwner_0.Memory.GoalEnemy && enemyInfo2.IsSuppressed())
				{
					enemyInfo = enemyInfo2;
					grenadeType = new ThrowWeapType?(ThrowWeapType.smoke_grenade);
					break;
				}
			}
		}
		if (grenadePriority)
		{
			if (grenadeType != null && this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(grenadeType.Value) && this.BotOwner_0.SuppressGrenade.Init(enemyInfo, grenadeType, null, AIGreandeAng.ang45))
			{
				this.HoldFor(this.BotOwner_0.Settings.FileSettings.Boss.KILLA_AFTER_GRENADE_SUPPRESS_DELAY);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressGrenade, "Suppress", null);
			}
			grenadeType = new ThrowWeapType?(ThrowWeapType.frag_grenade);
			if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(grenadeType.Value))
			{
				if (this.BotOwner_0.SuppressGrenade.Init(enemyInfo, grenadeType, null, AIGreandeAng.ang45))
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressGrenade, "Suppress", null);
				}
			}
			else
			{
				grenadeType = new ThrowWeapType?(ThrowWeapType.stun_grenade);
				if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(grenadeType.Value) && this.BotOwner_0.SuppressGrenade.Init(enemyInfo, grenadeType, null, AIGreandeAng.ang45))
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressGrenade, "Suppress", null);
				}
			}
		}
		ShootPointClass shootPointClass = new ShootPointClass(enemyInfo.EnemyLastPositionReal + BotOwner.STAY_HEIGHT, 0.7f);
		if (GClass369.CanShootToTarget(shootPointClass, this.BotOwner_0.WeaponRoot.position, this.BotOwner_0.LookSensor.Mask, false))
		{
			this.BotOwner_0.SuppressShoot.Init(enemyInfo, null);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "Suppress", null);
		}
		CustomNavigationPoint customNavigationPoint;
		if (this.method_25(shootPointClass, this.BotOwner_0.Settings.FileSettings.Boss.KILLA_DIST_TO_GO_TO_SUPPRESS, out customNavigationPoint) && customNavigationPoint != null)
		{
			this.BotOwner_0.SuppressShoot.Init(enemyInfo, customNavigationPoint);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "Suppress", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(doThisIfCant, "Suppress", null);
	}

	// Token: 0x06001C36 RID: 7222 RVA: 0x002E4518 File Offset: 0x002E2718
	public bool method_25(ShootPointClass shootPos, float dist, out CustomNavigationPoint pos)
	{
		GClass161.Class226 @class = new GClass161.Class226();
		@class.gclass161_0 = this;
		@class.d = dist * dist;
		@class.p = null;
		@class.v = false;
		this.BotOwner_0.BotAttackManager.TryPointGetting(true, CoverSearchType.shoot_toCover_toBot_Distances, shootPos, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, new Action<CustomNavigationPoint>(@class.method_0), null, true);
		if (@class.v)
		{
			pos = @class.p;
		}
		else
		{
			pos = null;
		}
		return @class.v;
	}

	// Token: 0x06001C37 RID: 7223 RVA: 0x002E4590 File Offset: 0x002E2790
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_26()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.method_31();
		}
		if (this.CustomNavigationPoint_0 == null)
		{
			if (!goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "FarestDist", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "FarestDist", null);
		}
		else
		{
			if ((this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude < 1f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "FarestDist", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "FarestDist", null);
		}
	}

	// Token: 0x06001C38 RID: 7224 RVA: 0x002E4654 File Offset: 0x002E2854
	public bool method_27()
	{
		BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
		return !(lastDecision.GetValueOrDefault() == BotLogicDecision.oneMeleeAttack & lastDecision != null) && (this.BotOwner_0.Memory.GoalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Boss.TAGILLA_SECOND_ASSAULT_RADIUS || this.method_28(this.BotOwner_0.Memory.GoalEnemy) || !this.BotOwner_0.Memory.GoalEnemy.CanShoot || !this.BotOwner_0.Memory.IsInCover) && this.BotOwner_0.Memory.LastEnemyTimeSeen + 10f > Time.time && !this.BotOwner_0.Memory.GoalEnemy.CanShoot;
	}

	// Token: 0x06001C39 RID: 7225 RVA: 0x00189944 File Offset: 0x00187B44
	public bool method_28(EnemyInfo enemy)
	{
		return enemy != null && (enemy.IsSuppressed() || this.Float_14 + 7f > Time.time);
	}

	// Token: 0x06001C3A RID: 7226 RVA: 0x002E4734 File Offset: 0x002E2934
	public bool method_29()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && !(this.BotOwner_0.Memory.GoalEnemy.Owner == null) && this.BotOwner_0.Memory.CurCustomCoverPoint != null && !this.BotOwner_0.Memory.CurCustomCoverPoint.CanIHide(this.BotOwner_0.Covers.CarePositions(), 1.5f * this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition), false, true);
	}

	// Token: 0x06001C3B RID: 7227 RVA: 0x002E47DC File Offset: 0x002E29DC
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_30()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		float killa_DEF_DIST_SQRT = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_DEF_DIST_SQRT;
		CoverSearchData data = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, killa_DEF_DIST_SQRT, 0f, CoverSearchType.distToBot, shoot2point, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
		this.Bool_6 = true;
		this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "DefenceMode", null);
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST)
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return this.method_31();
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "DefenceMode", null);
		}
		else
		{
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "DefenceMode", null);
			}
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return this.method_31();
			}
			return base.method_8(0f, null);
		}
	}

	// Token: 0x06001C3C RID: 7228 RVA: 0x002E4958 File Offset: 0x002E2B58
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_31()
	{
		GClass413 closest = this.Gclass412_0.GetClosest(this.BotOwner_0);
		if (closest != null && closest.Dist < 1f)
		{
			IPlayer another = closest.GetAnother(this.BotOwner_0);
			if (another.IsAI && another.AIData.BotOwner.Id > this.BotOwner_0.Id)
			{
				Vector3 a = GClass855.Rotate90(-GClass855.NormalizeFastSelf(this.BotOwner_0.Memory.GoalEnemy.Direction), GClass855.SideTurn.left);
				NavMeshHit navMeshHit;
				if (NavMesh.SamplePosition(this.BotOwner_0.Position + a * 2f, out navMeshHit, 5f, -1))
				{
					Vector3 position = navMeshHit.position;
					NavMeshPath path = new NavMeshPath();
					if (NavMesh.CalculatePath(position, this.BotOwner_0.Position, -1, path))
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "ShootFromPl", new GClass30(position));
					}
				}
			}
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ShootFromPl", null);
	}

	// Token: 0x06001C3D RID: 7229 RVA: 0x002E4A5C File Offset: 0x002E2C5C
	public int method_32(out bool anywayAttack, bool resetCache = false)
	{
		if (this.Float_15 + 3f > Time.time && !resetCache)
		{
			anywayAttack = this.Bool_10;
			return this.Int_4;
		}
		int num = 0;
		this.List_1.Clear();
		anywayAttack = false;
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if (Mathf.Abs(keyValuePair.Value.CurrPosition.y - this.BotOwner_0.Position.y) < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_Y_DELTA_TO_BE_ENEMY_BOSS)
			{
				bool flag = keyValuePair.Value.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_DITANCE_TO_BE_ENEMY_BOSS;
				if (keyValuePair.Value.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_ONE_IS_CLOSE)
				{
					anywayAttack = true;
				}
				if (flag)
				{
					num++;
					this.List_1.Add(keyValuePair.Value);
				}
			}
		}
		this.Float_15 = Time.time;
		this.Int_4 = num;
		this.Bool_10 = anywayAttack;
		return num;
	}

	// Token: 0x06001C3E RID: 7230 RVA: 0x00189968 File Offset: 0x00187B68
	public bool method_33()
	{
		if (Time.time - this.BotOwner_0.Memory.LastEnemyTimeSeen > 20f)
		{
			this.BotOwner_0.Memory.GoalEnemy = null;
			return true;
		}
		return false;
	}

	// Token: 0x06001C3F RID: 7231 RVA: 0x002E4BB8 File Offset: 0x002E2DB8
	public bool method_34()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && !goalEnemy.IsVisible && !goalEnemy.CanShoot && goalEnemy.Distance >= this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST && (!this.method_23() && goalEnemy.ShallISuppress());
	}

	// Token: 0x04001358 RID: 4952
	[NonSerialized]
	public BotOwner BotOwner_1;

	// Token: 0x04001359 RID: 4953
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x0400135A RID: 4954
	[NonSerialized]
	public const float Float_5 = 7f;

	// Token: 0x0400135B RID: 4955
	[NonSerialized]
	public const float Float_6 = 20f;

	// Token: 0x0400135C RID: 4956
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400135D RID: 4957
	[NonSerialized]
	public GClass162.ETagillaBattleLogic EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Default;

	// Token: 0x0400135E RID: 4958
	[NonSerialized]
	public int Int_3;

	// Token: 0x0400135F RID: 4959
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001360 RID: 4960
	[NonSerialized]
	public List<EnemyInfo> List_1 = new List<EnemyInfo>();

	// Token: 0x04001361 RID: 4961
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04001362 RID: 4962
	[NonSerialized]
	public float Float_7;

	// Token: 0x04001363 RID: 4963
	[NonSerialized]
	public GClass528 Gclass528_0;

	// Token: 0x04001364 RID: 4964
	[NonSerialized]
	public GClass412 Gclass412_0;

	// Token: 0x04001365 RID: 4965
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001366 RID: 4966
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001367 RID: 4967
	[NonSerialized]
	public float Float_9 = 999f;

	// Token: 0x04001368 RID: 4968
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x04001369 RID: 4969
	[NonSerialized]
	public float Float_10 = -1f;

	// Token: 0x0400136A RID: 4970
	[NonSerialized]
	public float Float_11;

	// Token: 0x0400136B RID: 4971
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x0400136C RID: 4972
	[NonSerialized]
	public float Float_12;

	// Token: 0x0400136D RID: 4973
	[NonSerialized]
	public float Float_13;

	// Token: 0x0400136E RID: 4974
	[NonSerialized]
	public bool Bool_9;

	// Token: 0x0400136F RID: 4975
	[NonSerialized]
	public float Float_14;

	// Token: 0x04001370 RID: 4976
	[NonSerialized]
	public int Int_4;

	// Token: 0x04001371 RID: 4977
	[NonSerialized]
	public float Float_15;

	// Token: 0x04001372 RID: 4978
	[NonSerialized]
	public const float Float_16 = 3f;

	// Token: 0x04001373 RID: 4979
	[NonSerialized]
	public bool Bool_10;

	// Token: 0x020022A1 RID: 8865
	[CompilerGenerated]
	public class Class226
	{
		// Token: 0x06010EB5 RID: 69301 RVA: 0x00645BB0 File Offset: 0x00643DB0
		public void method_0(CustomNavigationPoint point)
		{
			if ((this.gclass161_0.BotOwner_0.Position - point.Position).sqrMagnitude < this.d)
			{
				this.p = point;
				this.v = true;
			}
		}

		// Token: 0x0400D13B RID: 53563
		public GClass161 gclass161_0;

		// Token: 0x0400D13C RID: 53564
		public float d;

		// Token: 0x0400D13D RID: 53565
		public CustomNavigationPoint p;

		// Token: 0x0400D13E RID: 53566
		public bool v;
	}
}
