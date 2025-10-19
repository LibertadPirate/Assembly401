using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200035E RID: 862
public class GClass158 : GClass157
{
	// Token: 0x170004CD RID: 1229
	// (get) Token: 0x06001BC7 RID: 7111 RVA: 0x00189462 File Offset: 0x00187662
	public BotGlobalsBossSettings BotGlobalsBossSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss;
		}
	}

	// Token: 0x06001BC8 RID: 7112 RVA: 0x00189479 File Offset: 0x00187679
	public GClass158(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass528_0 = new GClass528(this.BotOwner_0);
	}

	// Token: 0x06001BC9 RID: 7113 RVA: 0x001894B5 File Offset: 0x001876B5
	public override bool ShallUseNow()
	{
		bool haveEnemy = this.BotOwner_0.Memory.HaveEnemy;
		if (haveEnemy && this.BotOwner_0.CallForHelp.WantCallForSavages())
		{
			this.BotOwner_0.CallForHelp.CallForSavages();
		}
		return haveEnemy;
	}

	// Token: 0x06001BCA RID: 7114 RVA: 0x001894EC File Offset: 0x001876EC
	public override string Name()
	{
		return "TagillaAgro";
	}

	// Token: 0x06001BCB RID: 7115 RVA: 0x002E05D4 File Offset: 0x002DE7D4
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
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
				AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = this.InFightLogicTagilla();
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
			int num = this.method_31(out flag, true);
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
				return this.method_29();
			}
			return this.method_16();
		}
	}

	// Token: 0x06001BCC RID: 7116 RVA: 0x002E07D8 File Offset: 0x002DE9D8
	public AICoreActionResultStruct<BotLogicDecision, GClass26>? InFightLogicTagilla()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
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
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>?(this.Gclass459_0.AttackOrHoldOrShoot());
			}
			return base.InFightLogic();
		}
	}

	// Token: 0x06001BCD RID: 7117 RVA: 0x002E087C File Offset: 0x002DEA7C
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			data = new CoverSearchData(data.CenterPos, data.Bot, CoverShootType.hide, data.MaxDistSqr, 0f, CoverSearchType.distToBot, data.Shoot2Point, null, null, data.CheckShootHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
			return base.FindPoint(data, p, checkCurrent);
		}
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

	// Token: 0x170004CE RID: 1230
	// (get) Token: 0x06001BCE RID: 7118 RVA: 0x001894F3 File Offset: 0x001876F3
	public float Single_0
	{
		get
		{
			return 14f;
		}
	}

	// Token: 0x06001BCF RID: 7119 RVA: 0x002E0974 File Offset: 0x002DEB74
	public bool method_14(ThrowWeapType grenadeType, out AICoreActionResultStruct<BotLogicDecision, GClass26> decision)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(grenadeType) && this.BotOwner_0.BotRequestController.TryActivateThrowGrenadeRequestToPlace(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(goalEnemy.Person.ProfileId), null))
		{
			this.Float_23 = Time.time + 120f;
			decision = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressGrenade, "AmbushGrenade", null);
			return true;
		}
		decision = default(AICoreActionResultStruct<BotLogicDecision, GClass26>);
		return false;
	}

	// Token: 0x06001BD0 RID: 7120 RVA: 0x002E0A00 File Offset: 0x002DEC00
	public bool method_15(int closeEnemies)
	{
		if (this.Float_23 < Time.time)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return closeEnemies > 0 && goalEnemy != null && this.BotOwner_0.Memory.IsInCover && goalEnemy.Person.AIData.PlaceInfo != null;
	}

	// Token: 0x06001BD1 RID: 7121 RVA: 0x001894FA File Offset: 0x001876FA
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

	// Token: 0x06001BD2 RID: 7122 RVA: 0x002E0A64 File Offset: 0x002DEC64
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (this.BotOwner_0.Brain.LastDecision != null)
		{
			if (this.BotOwner_0.Brain.LastDecision.Value == BotLogicDecision.runToEnemy && this.method_33())
			{
				return new AICoreActionEndStruct("WantSuppres", true);
			}
			if (this.BotOwner_0.Brain.LastDecision.Value == BotLogicDecision.runToEnemyZigZag)
			{
				float sqrMagnitude = (this.Vector3_0 - this.BotOwner_0.Position).sqrMagnitude;
				this.Vector3_0 = this.BotOwner_0.Position;
				if (this.Gclass528_0.CheckIsBadVal(sqrMagnitude, 0.0001f))
				{
					this.Float_22 = Time.time + 45f;
					return new AICoreActionEndStruct("ZigZagerror", true);
				}
			}
		}
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (this.method_32())
		{
			return new AICoreActionEndStruct("WantFinishP", true);
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return new AICoreActionEndStruct("isCome", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x06001BD3 RID: 7123 RVA: 0x0018953A File Offset: 0x0018773A
	public override AICoreActionEndStruct EndDogFight()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndDogFight();
	}

	// Token: 0x06001BD4 RID: 7124 RVA: 0x0018955C File Offset: 0x0018775C
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001BD5 RID: 7125 RVA: 0x00189582 File Offset: 0x00187782
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		if (this.method_32())
		{
			return new AICoreActionEndStruct("WantFinishP", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x06001BD6 RID: 7126 RVA: 0x002E0BA8 File Offset: 0x002DEDA8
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

	// Token: 0x06001BD7 RID: 7127 RVA: 0x002E0C58 File Offset: 0x002DEE58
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

	// Token: 0x06001BD8 RID: 7128 RVA: 0x0018959E File Offset: 0x0018779E
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		return base.EndSuppressGrenade();
	}

	// Token: 0x06001BD9 RID: 7129 RVA: 0x001895A6 File Offset: 0x001877A6
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndShootFromPlace();
	}

	// Token: 0x06001BDA RID: 7130 RVA: 0x001895C8 File Offset: 0x001877C8
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.Gclass459_0.WantMeleeAssault(true))
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x06001BDB RID: 7131 RVA: 0x002E0D04 File Offset: 0x002DEF04
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		bool flag;
		if (this.method_31(out flag, true) >= 3)
		{
			return new AICoreActionEndStruct("Enemies>", true);
		}
		return this.Gclass459_0.EndOneMeleeAttack();
	}

	// Token: 0x06001BDC RID: 7132 RVA: 0x002E0D34 File Offset: 0x002DEF34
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
		if (this.Float_12 < Time.time)
		{
			this.Float_12 = Time.time + 1f;
			this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "AssaultMode", null);
		}
		if (goalEnemy.Distance < this.Single_0)
		{
			return this.method_17();
		}
		if (goalEnemy.Distance < this.MIDDLE_ATTACK_DIST)
		{
			return this.method_18();
		}
		return this.method_20();
	}

	// Token: 0x170004CF RID: 1231
	// (get) Token: 0x06001BDD RID: 7133 RVA: 0x001895EA File Offset: 0x001877EA
	public float MIDDLE_ATTACK_DIST
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST;
		}
	}

	// Token: 0x06001BDE RID: 7134 RVA: 0x002E0F60 File Offset: 0x002DF160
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

	// Token: 0x06001BDF RID: 7135 RVA: 0x002E0FBC File Offset: 0x002DF1BC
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

	// Token: 0x06001BE0 RID: 7136 RVA: 0x002E1168 File Offset: 0x002DF368
	public BotLogicDecision method_19()
	{
		BotLogicDecision runDecision = (this.Float_22 < Time.time) ? BotLogicDecision.runToEnemyZigZag : BotLogicDecision.runToEnemy;
		return BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, runDecision);
	}

	// Token: 0x06001BE1 RID: 7137 RVA: 0x002E1198 File Offset: 0x002DF398
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_20()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.CustomNavigationPoint_0 != null)
		{
			if (goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "FarDist", null);
			}
			float num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
			if (this.BotOwner_0.Memory.IsInCover)
			{
				float num2 = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_HOLD_DELAY - num;
				if (num2 > 0f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(num2), "FarDist", null);
				}
			}
			if (!this.method_22() && goalEnemy.ShallISuppress())
			{
				if (num > 20f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "fd_delta15", null);
				}
				return this.method_23(false, BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0));
			}
			else
			{
				if (this.Bool_2)
				{
					return base.method_8(3f, "Sup1");
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_21(), "FarDist", null);
			}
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

	// Token: 0x06001BE2 RID: 7138 RVA: 0x00189606 File Offset: 0x00187806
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

	// Token: 0x06001BE3 RID: 7139 RVA: 0x002E13EC File Offset: 0x002DF5EC
	public bool method_22()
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

	// Token: 0x06001BE4 RID: 7140 RVA: 0x002E1468 File Offset: 0x002DF668
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_23(bool grenadePriority, BotLogicDecision doThisIfCant)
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

	// Token: 0x06001BE5 RID: 7141 RVA: 0x002E16D8 File Offset: 0x002DF8D8
	public bool method_24(ShootPointClass shootPos, float dist, out CustomNavigationPoint pos)
	{
		GClass158.Class225 @class = new GClass158.Class225();
		@class.gclass158_0 = this;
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

	// Token: 0x06001BE6 RID: 7142 RVA: 0x002E1750 File Offset: 0x002DF950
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

	// Token: 0x06001BE7 RID: 7143 RVA: 0x002E1820 File Offset: 0x002DFA20
	public bool method_26()
	{
		BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
		return !(lastDecision.GetValueOrDefault() == BotLogicDecision.oneMeleeAttack & lastDecision != null) && (this.BotOwner_0.Memory.GoalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Boss.TAGILLA_SECOND_ASSAULT_RADIUS || this.method_27(this.BotOwner_0.Memory.GoalEnemy) || !this.BotOwner_0.Memory.GoalEnemy.CanShoot || !this.BotOwner_0.Memory.IsInCover) && this.BotOwner_0.Memory.LastEnemyTimeSeen + 10f > Time.time && !this.BotOwner_0.Memory.GoalEnemy.CanShoot;
	}

	// Token: 0x06001BE8 RID: 7144 RVA: 0x0018962D File Offset: 0x0018782D
	public bool method_27(EnemyInfo enemy)
	{
		return enemy != null && (enemy.IsSuppressed() || this.Float_20 + 7f > Time.time);
	}

	// Token: 0x06001BE9 RID: 7145 RVA: 0x002E1900 File Offset: 0x002DFB00
	public bool method_28()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && !(this.BotOwner_0.Memory.GoalEnemy.Owner == null) && this.BotOwner_0.Memory.CurCustomCoverPoint != null && !this.BotOwner_0.Memory.CurCustomCoverPoint.CanIHide(this.BotOwner_0.Covers.CarePositions(), 1.5f * this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition), false, true);
	}

	// Token: 0x06001BEA RID: 7146 RVA: 0x002E19A8 File Offset: 0x002DFBA8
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

	// Token: 0x06001BEB RID: 7147 RVA: 0x002E1B28 File Offset: 0x002DFD28
	public override AICoreActionEndStruct EndSearch()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001BEC RID: 7148 RVA: 0x002E1B3C File Offset: 0x002DFD3C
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
						this.BotOwner_0.GoToSomePointData.SetPoint(position);
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "ShootFromPl", null);
					}
				}
			}
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ShootFromPl", null);
	}

	// Token: 0x06001BED RID: 7149 RVA: 0x002E1C54 File Offset: 0x002DFE54
	public int method_31(out bool anywayAttack, bool resetCache = false)
	{
		if (this.Float_21 + 3f > Time.time && !resetCache)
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
		this.Float_21 = Time.time;
		this.Int_4 = num;
		this.Bool_10 = anywayAttack;
		return num;
	}

	// Token: 0x06001BEE RID: 7150 RVA: 0x00189651 File Offset: 0x00187851
	public bool method_32()
	{
		if (Time.time - this.BotOwner_0.Memory.LastEnemyTimeSeen > 20f)
		{
			this.BotOwner_0.Memory.GoalEnemy = null;
			return true;
		}
		return false;
	}

	// Token: 0x06001BEF RID: 7151 RVA: 0x002E1DB0 File Offset: 0x002DFFB0
	public bool method_33()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && !goalEnemy.IsVisible && !goalEnemy.CanShoot && goalEnemy.Distance >= this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST && (!this.method_22() && goalEnemy.ShallISuppress());
	}

	// Token: 0x04001324 RID: 4900
	[NonSerialized]
	public const float Float_5 = 3f;

	// Token: 0x04001325 RID: 4901
	[NonSerialized]
	public const float Float_6 = 0.35f;

	// Token: 0x04001326 RID: 4902
	[NonSerialized]
	public const int Int_2 = 3;

	// Token: 0x04001327 RID: 4903
	[NonSerialized]
	public const float Float_7 = 20f;

	// Token: 0x04001328 RID: 4904
	[NonSerialized]
	public const float Float_8 = 0.1f;

	// Token: 0x04001329 RID: 4905
	[NonSerialized]
	public const float Float_9 = 5f;

	// Token: 0x0400132A RID: 4906
	[NonSerialized]
	public const float Float_10 = 10f;

	// Token: 0x0400132B RID: 4907
	[NonSerialized]
	public const float Float_11 = 7f;

	// Token: 0x0400132C RID: 4908
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400132D RID: 4909
	[NonSerialized]
	public int Int_3;

	// Token: 0x0400132E RID: 4910
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400132F RID: 4911
	[NonSerialized]
	public List<EnemyInfo> List_1 = new List<EnemyInfo>();

	// Token: 0x04001330 RID: 4912
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04001331 RID: 4913
	[NonSerialized]
	public float Float_12;

	// Token: 0x04001332 RID: 4914
	[NonSerialized]
	public float Float_13;

	// Token: 0x04001333 RID: 4915
	[NonSerialized]
	public GClass528 Gclass528_0;

	// Token: 0x04001334 RID: 4916
	[NonSerialized]
	public GClass412 Gclass412_0;

	// Token: 0x04001335 RID: 4917
	[NonSerialized]
	public float Float_14;

	// Token: 0x04001336 RID: 4918
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001337 RID: 4919
	[NonSerialized]
	public float Float_15 = 999f;

	// Token: 0x04001338 RID: 4920
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x04001339 RID: 4921
	[NonSerialized]
	public float Float_16 = -1f;

	// Token: 0x0400133A RID: 4922
	[NonSerialized]
	public float Float_17;

	// Token: 0x0400133B RID: 4923
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x0400133C RID: 4924
	[NonSerialized]
	public float Float_18;

	// Token: 0x0400133D RID: 4925
	[NonSerialized]
	public float Float_19;

	// Token: 0x0400133E RID: 4926
	[NonSerialized]
	public bool Bool_9;

	// Token: 0x0400133F RID: 4927
	[NonSerialized]
	public float Float_20;

	// Token: 0x04001340 RID: 4928
	[NonSerialized]
	public int Int_4;

	// Token: 0x04001341 RID: 4929
	[NonSerialized]
	public float Float_21;

	// Token: 0x04001342 RID: 4930
	[NonSerialized]
	public float Float_22;

	// Token: 0x04001343 RID: 4931
	[NonSerialized]
	public bool Bool_10;

	// Token: 0x04001344 RID: 4932
	[NonSerialized]
	public float Float_23;

	// Token: 0x0200229F RID: 8863
	public enum ETagillaBattleLogic
	{
		// Token: 0x0400D134 RID: 53556
		Ambush = 1,
		// Token: 0x0400D135 RID: 53557
		Default,
		// Token: 0x0400D136 RID: 53558
		MeleeAssault
	}

	// Token: 0x020022A0 RID: 8864
	[CompilerGenerated]
	public class Class225
	{
		// Token: 0x06010EB3 RID: 69299 RVA: 0x00645B68 File Offset: 0x00643D68
		public void method_0(CustomNavigationPoint point)
		{
			if ((this.gclass158_0.BotOwner_0.Position - point.Position).sqrMagnitude < this.d)
			{
				this.p = point;
				this.v = true;
			}
		}

		// Token: 0x0400D137 RID: 53559
		public GClass158 gclass158_0;

		// Token: 0x0400D138 RID: 53560
		public float d;

		// Token: 0x0400D139 RID: 53561
		public CustomNavigationPoint p;

		// Token: 0x0400D13A RID: 53562
		public bool v;
	}
}
