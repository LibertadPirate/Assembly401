using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000362 RID: 866
public class GClass162 : GClass157
{
	// Token: 0x170004D2 RID: 1234
	// (get) Token: 0x06001C40 RID: 7232 RVA: 0x0018999B File Offset: 0x00187B9B
	public BotGlobalsBossSettings BotGlobalsBossSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss;
		}
	}

	// Token: 0x06001C41 RID: 7233 RVA: 0x001899B2 File Offset: 0x00187BB2
	public GClass162(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass528_0 = new GClass528(this.BotOwner_0);
	}

	// Token: 0x06001C42 RID: 7234 RVA: 0x002E4C48 File Offset: 0x002E2E48
	public override bool ShallUseNow()
	{
		bool haveEnemy = this.BotOwner_0.Memory.HaveEnemy;
		if (haveEnemy)
		{
			this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Ambush;
		}
		else if (this.BotOwner_0.WeaponManager.IsMelee)
		{
			this.BotOwner_0.WeaponManager.Selector.ChangeToMain();
		}
		int result;
		if (haveEnemy)
		{
			if ((result = ((!this.BotOwner_0.BotFollower.HaveBoss) ? 1 : 0)) != 0 && this.BotOwner_0.CallForHelp.WantCallForSavages())
			{
				this.BotOwner_0.CallForHelp.CallForSavages();
			}
		}
		else
		{
			result = 0;
		}
		return result != 0;
	}

	// Token: 0x06001C43 RID: 7235 RVA: 0x001899EA File Offset: 0x00187BEA
	public override string Name()
	{
		return "TagillaMain";
	}

	// Token: 0x06001C44 RID: 7236 RVA: 0x002E4CD8 File Offset: 0x002E2ED8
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
			int num = base.method_13(out flag, true);
			if (this.method_15(num))
			{
				ThrowWeapType grenadeType = ThrowWeapType.frag_grenade;
				AICoreActionResultStruct<BotLogicDecision, GClass26> result;
				if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(ThrowWeapType.frag_grenade) && this.method_14(grenadeType, out result))
				{
					return result;
				}
			}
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
				this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Ambush;
				return this.Gclass459_0.AttackOrHoldOrShoot();
			}
			if (this.EtagillaBattleLogic_0 == GClass162.ETagillaBattleLogic.Ambush && !goalEnemy.IsVisible)
			{
				if (this.BotOwner_0.Memory.IsInCover)
				{
					return base.method_8(3f, "Amb");
				}
				if (this.BotOwner_0.Brain.LastDecision != null)
				{
					BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
					if (!(lastDecision.GetValueOrDefault() == BotLogicDecision.runToCover & lastDecision != null))
					{
						lastDecision = this.BotOwner_0.Brain.LastDecision;
						if (!(lastDecision.GetValueOrDefault() == BotLogicDecision.goToCoverPoint & lastDecision != null))
						{
							goto IL_2AA;
						}
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.BotOwner_0.Brain.LastDecision.Value, "RepeatPrev", null);
				}
			}
			IL_2AA:
			if (!flag && num >= this.BotOwner_0.Settings.FileSettings.Boss.KILLA_ENEMIES_TO_ATTACK)
			{
				return this.method_29();
			}
			return this.method_16();
		}
	}

	// Token: 0x06001C45 RID: 7237 RVA: 0x002E4FBC File Offset: 0x002E31BC
	public new AICoreActionResultStruct<BotLogicDecision, GClass26>? InFightLogic()
	{
		bool flag;
		if (this.Gclass459_0.WantMeleeAssault(true) && base.method_13(out flag, true) < 3)
		{
			this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.MeleeAssault;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.Gclass459_0.DoMeleeAssault(), "InFightMele", null));
		}
		if (this.method_26())
		{
			if (BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0) == BotLogicDecision.holdPosition)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(3f), "InFight1", null));
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "InFight1", null));
		}
		else
		{
			if (this.Gclass459_0.PathToEnemyLengthByNavMesh() > 999f)
			{
				this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Ambush;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(this.Gclass459_0.AttackOrHoldOrShoot());
			}
			this.EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Default;
			return base.InFightLogic();
		}
	}

	// Token: 0x06001C46 RID: 7238 RVA: 0x002E5084 File Offset: 0x002E3284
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
				if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.IsSpotted && this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id))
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
			data = new CoverSearchData((this.BotOwner_0.Position + vector) / 2f, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, data.MaxDistSqr, 0f, CoverSearchType.distToToCenter, data.Shoot2Point, null, new Vector3?(vector), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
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

	// Token: 0x06001C47 RID: 7239 RVA: 0x002E530C File Offset: 0x002E350C
	public bool method_14(ThrowWeapType grenadeType, out AICoreActionResultStruct<BotLogicDecision, GClass26> decision)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(grenadeType) && this.BotOwner_0.BotRequestController.TryActivateThrowGrenadeRequestToPlace(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(goalEnemy.Person.ProfileId), null))
		{
			this.Float_21 = Time.time + 120f;
			decision = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressGrenade, "AmbushGrenade", null);
			return true;
		}
		decision = default(AICoreActionResultStruct<BotLogicDecision, GClass26>);
		return false;
	}

	// Token: 0x06001C48 RID: 7240 RVA: 0x002E5398 File Offset: 0x002E3598
	public bool method_15(int closeEnemies)
	{
		if (this.Float_21 < Time.time)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return closeEnemies > 0 && goalEnemy != null && this.BotOwner_0.Memory.IsInCover && goalEnemy.Person.AIData.PlaceInfo != null;
	}

	// Token: 0x06001C49 RID: 7241 RVA: 0x001899F1 File Offset: 0x00187BF1
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001C4A RID: 7242 RVA: 0x002E53FC File Offset: 0x002E35FC
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (this.BotOwner_0.Brain.LastDecision != null)
		{
			if (this.BotOwner_0.Brain.LastDecision.Value == BotLogicDecision.runToEnemy && this.method_32())
			{
				return new AICoreActionEndStruct("WantSuppres", true);
			}
			if (this.BotOwner_0.Brain.LastDecision.Value == BotLogicDecision.runToEnemyZigZag)
			{
				float sqrMagnitude = (this.Vector3_0 - this.BotOwner_0.Position).sqrMagnitude;
				this.Vector3_0 = this.BotOwner_0.Position;
				if (this.Gclass528_0.CheckIsBadVal(sqrMagnitude, 0.0001f))
				{
					this.Float_20 = Time.time + 45f;
					return new AICoreActionEndStruct("ZigZagerror", true);
				}
			}
		}
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (this.method_31())
		{
			return new AICoreActionEndStruct("WantFinishP", true);
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return new AICoreActionEndStruct("isCome", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x06001C4B RID: 7243 RVA: 0x00189A31 File Offset: 0x00187C31
	public override AICoreActionEndStruct EndDogFight()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndDogFight();
	}

	// Token: 0x06001C4C RID: 7244 RVA: 0x00189A53 File Offset: 0x00187C53
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001C4D RID: 7245 RVA: 0x00189A79 File Offset: 0x00187C79
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		if (this.method_31())
		{
			return new AICoreActionEndStruct("WantFinishP", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x06001C4E RID: 7246 RVA: 0x002E5540 File Offset: 0x002E3740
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

	// Token: 0x06001C4F RID: 7247 RVA: 0x002E55F0 File Offset: 0x002E37F0
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("enemyNull", true);
		}
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHoldTime", true);
		}
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001C50 RID: 7248 RVA: 0x00189A95 File Offset: 0x00187C95
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		return base.EndSuppressGrenade();
	}

	// Token: 0x06001C51 RID: 7249 RVA: 0x00189A9D File Offset: 0x00187C9D
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndShootFromPlace();
	}

	// Token: 0x06001C52 RID: 7250 RVA: 0x00189ABF File Offset: 0x00187CBF
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x06001C53 RID: 7251 RVA: 0x002E569C File Offset: 0x002E389C
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		bool flag;
		if (base.method_13(out flag, true) >= 3)
		{
			return new AICoreActionEndStruct("Enemies>", true);
		}
		return this.Gclass459_0.EndOneMeleeAttack();
	}

	// Token: 0x06001C54 RID: 7252 RVA: 0x002E56CC File Offset: 0x002E38CC
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_16()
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
		if (shootPointClass == null)
		{
			return this.method_17();
		}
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
		if (this.Float_11 < Time.time)
		{
			this.Float_11 = Time.time + 1f;
			this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "AssaultMode", null);
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST)
		{
			return this.method_17();
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST)
		{
			return this.method_18();
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_LARGE_ATTACK_DIST)
		{
			return this.method_20();
		}
		return this.method_25();
	}

	// Token: 0x06001C55 RID: 7253 RVA: 0x002E5948 File Offset: 0x002E3B48
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_17()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			this.Int_3++;
			return this.method_30();
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.goToEnemy), "CloseTryMov", null);
	}

	// Token: 0x06001C56 RID: 7254 RVA: 0x002E59A4 File Offset: 0x002E3BA4
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_18()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.method_30();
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
			return base.method_8(3f, "Mid");
		}
		if (!goalEnemy.IsVisible && this.Int_3 > this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSEATTACK_TIMES)
		{
			this.Int_3 = 0;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSEATTACK_DELAY), "MidDist2", null);
		}
		if (!goalEnemy.CanShoot && this.BotOwner_0.WeaponManager.Reload.BulletCount < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_BULLET_TO_RELOAD)
		{
			this.BotOwner_0.WeaponManager.Reload.Reload();
			this.HoldFor(1f);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "MidDist3", null);
		}
		if (!this.method_22() && goalEnemy.ShallISuppress())
		{
			return this.method_23(false, this.method_19());
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_19(), "MidDist4", null);
	}

	// Token: 0x06001C57 RID: 7255 RVA: 0x002E5B50 File Offset: 0x002E3D50
	public BotLogicDecision method_19()
	{
		BotLogicDecision runDecision = (this.Float_20 < Time.time) ? BotLogicDecision.runToEnemyZigZag : BotLogicDecision.runToEnemy;
		return BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, runDecision);
	}

	// Token: 0x06001C58 RID: 7256 RVA: 0x002E5B80 File Offset: 0x002E3D80
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_20()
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
			if (!this.method_22() && goalEnemy.ShallISuppress())
			{
				return this.method_23(false, BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0));
			}
			if (this.Bool_2)
			{
				return base.method_8(3f, "Sup1");
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_21(), "FarDist", null);
		}
		else if (!this.method_22() && goalEnemy.ShallISuppress())
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return this.method_30();
			}
			return this.method_23(true, BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy));
		}
		else
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return this.method_30();
			}
			if (this.Bool_2)
			{
				return base.method_8(3f, "Sup2");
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
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "tryMoveEn", null);
		}
	}

	// Token: 0x06001C59 RID: 7257 RVA: 0x00189AE1 File Offset: 0x00187CE1
	public BotLogicDecision method_21()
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

	// Token: 0x06001C5A RID: 7258 RVA: 0x002E5DB0 File Offset: 0x002E3FB0
	public bool method_22()
	{
		if (this.List_0.Count > 1)
		{
			using (List<EnemyInfo>.Enumerator enumerator = this.List_0.GetEnumerator())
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

	// Token: 0x06001C5B RID: 7259 RVA: 0x002E5E2C File Offset: 0x002E402C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_23(bool grenadePriority, BotLogicDecision doThisIfCant)
	{
		ThrowWeapType? grenadeType = null;
		EnemyInfo enemyInfo = this.BotOwner_0.Memory.GoalEnemy;
		if (this.List_0.Count > 1)
		{
			foreach (EnemyInfo enemyInfo2 in this.List_0)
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
		if (this.method_24(shootPointClass, this.BotOwner_0.Settings.FileSettings.Boss.KILLA_DIST_TO_GO_TO_SUPPRESS, out customNavigationPoint) && customNavigationPoint != null)
		{
			this.BotOwner_0.SuppressShoot.Init(enemyInfo, customNavigationPoint);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "Suppress", null);
		}
		if (doThisIfCant == BotLogicDecision.holdPosition)
		{
			this.HoldFor(1f);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(doThisIfCant, "Suppress", null);
	}

	// Token: 0x06001C5C RID: 7260 RVA: 0x002E609C File Offset: 0x002E429C
	public bool method_24(ShootPointClass shootPos, float dist, out CustomNavigationPoint pos)
	{
		GClass162.Class227 @class = new GClass162.Class227();
		@class.gclass162_0 = this;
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

	// Token: 0x06001C5D RID: 7261 RVA: 0x002E6114 File Offset: 0x002E4314
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_25()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.method_30();
		}
		if (this.CustomNavigationPoint_0 == null)
		{
			if (!goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "FarestDist1", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "FarestDist4", null);
		}
		else
		{
			if ((this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude < 1f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "FarestDist2", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "FarestDist3", null);
		}
	}

	// Token: 0x06001C5E RID: 7262 RVA: 0x002E61E4 File Offset: 0x002E43E4
	public bool method_26()
	{
		BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
		return !(lastDecision.GetValueOrDefault() == BotLogicDecision.oneMeleeAttack & lastDecision != null) && (this.BotOwner_0.Memory.GoalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Boss.TAGILLA_SECOND_ASSAULT_RADIUS || this.method_27(this.BotOwner_0.Memory.GoalEnemy) || !this.BotOwner_0.Memory.GoalEnemy.CanShoot || !this.BotOwner_0.Memory.IsInCover) && this.BotOwner_0.Memory.LastEnemyTimeSeen + 10f > Time.time && !this.BotOwner_0.Memory.GoalEnemy.CanShoot;
	}

	// Token: 0x06001C5F RID: 7263 RVA: 0x00189B08 File Offset: 0x00187D08
	public bool method_27(EnemyInfo enemy)
	{
		return enemy != null && (enemy.IsSuppressed() || this.Float_19 + 7f > Time.time);
	}

	// Token: 0x06001C60 RID: 7264 RVA: 0x002E62C4 File Offset: 0x002E44C4
	public bool method_28()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && !(this.BotOwner_0.Memory.GoalEnemy.Owner == null) && this.BotOwner_0.Memory.CurCustomCoverPoint != null && !this.BotOwner_0.Memory.CurCustomCoverPoint.CanIHide(this.BotOwner_0.Covers.CarePositions(), 1.5f * this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition), false, true);
	}

	// Token: 0x06001C61 RID: 7265 RVA: 0x002E636C File Offset: 0x002E456C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_29()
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
				return this.method_30();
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
				return this.method_30();
			}
			return base.method_8(3f, "Def");
		}
	}

	// Token: 0x06001C62 RID: 7266 RVA: 0x002E64EC File Offset: 0x002E46EC
	public override AICoreActionEndStruct EndSearch()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return this.AICoreActionEndStruct_1;
		}
		if (!goalEnemy.IsVisible && !goalEnemy.CanShoot && goalEnemy.CanISearch)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("find enemy", true);
	}

	// Token: 0x06001C63 RID: 7267 RVA: 0x002E6540 File Offset: 0x002E4740
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_30()
	{
		GClass412 gclass412_ = this.Gclass412_0;
		GClass413 gclass = (gclass412_ != null) ? gclass412_.GetClosest(this.BotOwner_0) : null;
		if (gclass != null && gclass.Dist < 1f)
		{
			IPlayer another = gclass.GetAnother(this.BotOwner_0);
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

	// Token: 0x06001C64 RID: 7268 RVA: 0x00189B2C File Offset: 0x00187D2C
	public bool method_31()
	{
		if (Time.time - this.BotOwner_0.Memory.LastEnemyTimeSeen > 20f)
		{
			this.BotOwner_0.Memory.GoalEnemy = null;
			return true;
		}
		return false;
	}

	// Token: 0x06001C65 RID: 7269 RVA: 0x002E664C File Offset: 0x002E484C
	public bool method_32()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && !goalEnemy.IsVisible && !goalEnemy.CanShoot && goalEnemy.Distance >= this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST && (!this.method_22() && goalEnemy.ShallISuppress());
	}

	// Token: 0x04001374 RID: 4980
	[NonSerialized]
	public const float Float_5 = 0.35f;

	// Token: 0x04001375 RID: 4981
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001376 RID: 4982
	[NonSerialized]
	public const float Float_6 = 20f;

	// Token: 0x04001377 RID: 4983
	[NonSerialized]
	public const float Float_7 = 0.1f;

	// Token: 0x04001378 RID: 4984
	[NonSerialized]
	public const float Float_8 = 5f;

	// Token: 0x04001379 RID: 4985
	[NonSerialized]
	public const float Float_9 = 10f;

	// Token: 0x0400137A RID: 4986
	[NonSerialized]
	public const float Float_10 = 7f;

	// Token: 0x0400137B RID: 4987
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400137C RID: 4988
	[NonSerialized]
	public GClass162.ETagillaBattleLogic EtagillaBattleLogic_0 = GClass162.ETagillaBattleLogic.Ambush;

	// Token: 0x0400137D RID: 4989
	[NonSerialized]
	public int Int_3;

	// Token: 0x0400137E RID: 4990
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400137F RID: 4991
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04001380 RID: 4992
	[NonSerialized]
	public float Float_11;

	// Token: 0x04001381 RID: 4993
	[NonSerialized]
	public float Float_12;

	// Token: 0x04001382 RID: 4994
	[NonSerialized]
	public GClass528 Gclass528_0;

	// Token: 0x04001383 RID: 4995
	[NonSerialized]
	public GClass412 Gclass412_0;

	// Token: 0x04001384 RID: 4996
	[NonSerialized]
	public float Float_13;

	// Token: 0x04001385 RID: 4997
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001386 RID: 4998
	[NonSerialized]
	public float Float_14 = 999f;

	// Token: 0x04001387 RID: 4999
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x04001388 RID: 5000
	[NonSerialized]
	public float Float_15 = -1f;

	// Token: 0x04001389 RID: 5001
	[NonSerialized]
	public float Float_16;

	// Token: 0x0400138A RID: 5002
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x0400138B RID: 5003
	[NonSerialized]
	public float Float_17;

	// Token: 0x0400138C RID: 5004
	[NonSerialized]
	public float Float_18;

	// Token: 0x0400138D RID: 5005
	[NonSerialized]
	public bool Bool_9;

	// Token: 0x0400138E RID: 5006
	[NonSerialized]
	public float Float_19;

	// Token: 0x0400138F RID: 5007
	[NonSerialized]
	public float Float_20;

	// Token: 0x04001390 RID: 5008
	[NonSerialized]
	public float Float_21;

	// Token: 0x020022A2 RID: 8866
	public enum ETagillaBattleLogic
	{
		// Token: 0x0400D140 RID: 53568
		Ambush = 1,
		// Token: 0x0400D141 RID: 53569
		Default,
		// Token: 0x0400D142 RID: 53570
		MeleeAssault
	}

	// Token: 0x020022A3 RID: 8867
	[CompilerGenerated]
	public class Class227
	{
		// Token: 0x06010EB7 RID: 69303 RVA: 0x00645BF8 File Offset: 0x00643DF8
		public void method_0(CustomNavigationPoint point)
		{
			if ((this.gclass162_0.BotOwner_0.Position - point.Position).sqrMagnitude < this.d)
			{
				this.p = point;
				this.v = true;
			}
		}

		// Token: 0x0400D143 RID: 53571
		public GClass162 gclass162_0;

		// Token: 0x0400D144 RID: 53572
		public float d;

		// Token: 0x0400D145 RID: 53573
		public CustomNavigationPoint p;

		// Token: 0x0400D146 RID: 53574
		public bool v;
	}
}
