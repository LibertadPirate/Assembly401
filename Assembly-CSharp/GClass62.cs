using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020002F3 RID: 755
public class GClass62 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x0600169B RID: 5787 RVA: 0x00184F58 File Offset: 0x00183158
	public GClass62([NotNull] BotOwner owner, int priority) : base(owner, priority)
	{
		this.Gclass528_0 = new GClass528(owner);
		this.Gclass412_0 = this.BotOwner_0.BotsController.Bots.GetConnector();
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x002C46E4 File Offset: 0x002C28E4
	public void method_13()
	{
		float killa_AFTER_GRENADE_SUPPRESS_DELAY = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_AFTER_GRENADE_SUPPRESS_DELAY;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (killa_AFTER_GRENADE_SUPPRESS_DELAY > 0f && goalEnemy != null && !goalEnemy.CanShoot)
		{
			this.Nullable_0 = new BotLogicDecision?(BotLogicDecision.holdPosition);
			this.HoldFor(killa_AFTER_GRENADE_SUPPRESS_DELAY);
		}
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x002C4744 File Offset: 0x002C2944
	public override void OnActivate()
	{
		this.BotOwner_0.GetPlayer.GetPlayer.BeingHitAction += this.method_15;
		if (this.BotOwner_0.WeaponManager.Grenades != null)
		{
			this.BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowStart += this.method_13;
		}
		if (this.BotOwner_0.SuppressGrenade != null)
		{
			this.BotOwner_0.SuppressGrenade.OnSupressComplete += this.method_14;
		}
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x002C47D0 File Offset: 0x002C29D0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (this.Nullable_0 != null)
		{
			BotLogicDecision value = this.Nullable_0.Value;
			this.Nullable_0 = null;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(value, "Next logic", null);
		}
		int num = 0;
		this.List_0.Clear();
		bool flag = false;
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if (Mathf.Abs(keyValuePair.Value.CurrPosition.y - this.BotOwner_0.Position.y) < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_Y_DELTA_TO_BE_ENEMY_BOSS)
			{
				bool flag2 = keyValuePair.Value.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_DITANCE_TO_BE_ENEMY_BOSS;
				if (keyValuePair.Value.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_ONE_IS_CLOSE)
				{
					flag = true;
				}
				if (flag2)
				{
					num++;
					this.List_0.Add(keyValuePair.Value);
				}
			}
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && !goalEnemy.IsVisible)
		{
			if (this.BotOwner_0.SmokeGrenade.ShallShoot())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootToSmoke, "StM", null);
			}
			if (this.BotOwner_0.SmokeGrenade.IsInSmoke)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "IsInSmoke", null);
			}
		}
		if (!flag && num >= this.BotOwner_0.Settings.FileSettings.Boss.KILLA_ENEMIES_TO_ATTACK)
		{
			return this.method_18();
		}
		return this.method_21();
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x00184F94 File Offset: 0x00183194
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null;
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x00184FA9 File Offset: 0x001831A9
	public override string Name()
	{
		return "Kill logic";
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x00184FB0 File Offset: 0x001831B0
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.method_17())
		{
			return new AICoreActionEndStruct("Contusion", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x002C49BC File Offset: 0x002C2BBC
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (this.BotOwner_0.Brain.LastDecision != null)
		{
			BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
			if ((lastDecision.GetValueOrDefault() == BotLogicDecision.runToEnemy & lastDecision != null) && this.method_16())
			{
				return new AICoreActionEndStruct("WandSupress", true);
			}
			lastDecision = this.BotOwner_0.Brain.LastDecision;
			if (lastDecision.GetValueOrDefault() == BotLogicDecision.runToEnemyZigZag & lastDecision != null)
			{
				float sqrMagnitude = (this.Vector3_0 - this.BotOwner_0.Position).sqrMagnitude;
				this.Vector3_0 = this.BotOwner_0.Position;
				if (this.Gclass528_0.CheckIsBadVal(sqrMagnitude, 0.0001f))
				{
					return new AICoreActionEndStruct("CheckBadVal", true);
				}
			}
		}
		if (this.method_17())
		{
			return new AICoreActionEndStruct("Contusion", true);
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return new AICoreActionEndStruct("IsCome", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x00184FCC File Offset: 0x001831CC
	public override AICoreActionEndStruct EndDogFight()
	{
		if (this.method_17())
		{
			return this.AICoreActionEndStruct_1;
		}
		return base.EndDogFight();
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x002C4AEC File Offset: 0x002C2CEC
	public override AICoreActionEndStruct EndAttackMoving()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = false;
		if (!goalEnemy.IsVisible)
		{
			flag = (Time.time - goalEnemy.TimeLastSeen > 4f);
		}
		if (base.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (flag)
		{
			return new AICoreActionEndStruct("deltaEndAtt", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x002C4B70 File Offset: 0x002C2D70
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || (goalEnemy.IsVisible && goalEnemy.CanShoot))
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("VisibleCanS", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("CauseTime", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!InCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x00184FE3 File Offset: 0x001831E3
	public void method_14(BotSuppressGrenade obj)
	{
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x00184FE5 File Offset: 0x001831E5
	public void method_15(DamageInfoStruct damageInfo, EBodyPart bodyPart, float damageReducedByArmor)
	{
		if (bodyPart == EBodyPart.Head)
		{
			this.Float_3 = Time.time;
		}
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x002C4BEC File Offset: 0x002C2DEC
	public bool method_16()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && !goalEnemy.IsVisible && !goalEnemy.CanShoot && goalEnemy.Distance >= this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST && (!this.method_31() && goalEnemy.ShallISuppress());
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x00184FF5 File Offset: 0x001831F5
	public bool method_17()
	{
		return Time.time - this.Float_3 < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CONTUTION_TIME;
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x002C4C7C File Offset: 0x002C2E7C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_18()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		float killa_DEF_DIST_SQRT = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_DEF_DIST_SQRT;
		CoverSearchData data = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, killa_DEF_DIST_SQRT, 0f, CoverSearchType.distToBot, shoot2point, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
		this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "BotLogicDec", null);
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST)
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return this.method_19();
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "DefenceMode", null);
		}
		else
		{
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "Lastoptiond", null);
			}
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return this.method_19();
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "DefenceMode", null);
		}
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x002C4DF4 File Offset: 0x002C2FF4
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_19()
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
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "Wannashoot", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ShootFromPl", null);
	}

	// Token: 0x060016AC RID: 5804 RVA: 0x002C4F28 File Offset: 0x002C3128
	public CoverSearchData method_20()
	{
		float num = this.BotOwner_0.Memory.GoalEnemy.Distance / 3f - 1f;
		if (num < 2f)
		{
			num = 2f;
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		Vector3 centerPos = (this.BotOwner_0.Position + shootPointClass.Point) / 2f;
		float maxDistSqr = num * num;
		return new CoverSearchData(centerPos, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, maxDistSqr, 0f, CoverSearchType.distToToCenter, shootPointClass, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
	}

	// Token: 0x060016AD RID: 5805 RVA: 0x002C4FFC File Offset: 0x002C31FC
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null && (data.Bot.Position - this.CustomNavigationPoint_0.Position).sqrMagnitude > 2f)
		{
			return this.CustomNavigationPoint_0;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x060016AE RID: 5806 RVA: 0x002C504C File Offset: 0x002C324C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_21()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.BotOwner_0.WeaponManager.Stationary.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_WEAPON_MAX_DIST_TO_USE, false, -1f, false) != null)
		{
			BotLogicDecision? currentDecision = this.BotOwner_0.WeaponManager.Stationary.GetCurrentDecision();
			if (currentDecision != null)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(currentDecision.Value, "stationaryW", null);
			}
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		if (shootPointClass == null)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "noTrgHold", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "noTrgCover", null);
		}
		else
		{
			shootPointClass.DistCoef = 0.7f;
			CoverSearchData coverData = this.method_20();
			float num = Time.time - goalEnemy.TimeLastSeenReal;
			if (!goalEnemy.IsVisible && num > this.BotOwner_0.Settings.FileSettings.Boss.KILLA_START_SEARCH_SEC)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.search, "KILLASTARTS", null);
			}
			this.method_22(coverData, shootPointClass);
			if (base.method_3() || this.method_17())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "StartD", null);
			}
			if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST)
			{
				return this.method_23();
			}
			if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST)
			{
				return this.method_24();
			}
			if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_LARGE_ATTACK_DIST)
			{
				return this.method_27();
			}
			return this.method_28();
		}
	}

	// Token: 0x060016AF RID: 5807 RVA: 0x002C5218 File Offset: 0x002C3418
	public void method_22(CoverSearchData coverData, ShootPointClass posibleTarget)
	{
		if (this.Float_5 < Time.time)
		{
			this.Float_5 = 1f + Time.time;
			this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverData, false);
			if (this.CustomNavigationPoint_0 != null)
			{
				float magnitude = (this.CustomNavigationPoint_0.Position - posibleTarget.Point).magnitude;
				if ((this.BotOwner_0.Position - posibleTarget.Point).magnitude - 1f < magnitude)
				{
					coverData.shootType = CoverShootType.hide;
					this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverData, false);
					if (this.CustomNavigationPoint_0 != null)
					{
						magnitude = (this.CustomNavigationPoint_0.Position - posibleTarget.Point).magnitude;
						if ((this.BotOwner_0.Position - posibleTarget.Point).magnitude < magnitude)
						{
							this.CustomNavigationPoint_0 = null;
						}
					}
				}
			}
		}
	}

	// Token: 0x060016B0 RID: 5808 RVA: 0x002C5328 File Offset: 0x002C3528
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_23()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			this.Int_1++;
			return this.method_19();
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "CloseDist", null);
	}

	// Token: 0x060016B1 RID: 5809 RVA: 0x002C5378 File Offset: 0x002C3578
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_24()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.method_19();
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			float num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
			float num2 = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_HOLD_DELAY - num;
			if (num2 > 0f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(num2), "bossKillaHo", null);
			}
		}
		if (this.Bool_2)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "MidDistendH", null);
		}
		if (!goalEnemy.IsVisible && this.Int_1 > this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSEATTACK_TIMES)
		{
			this.Int_1 = 0;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSEATTACK_DELAY), "KILLA_CLOSEATTACK_TIMES", null);
		}
		if (!goalEnemy.CanShoot && !goalEnemy.IsVisible && base.method_9())
		{
			this.BotOwner_0.WeaponManager.Reload.Reload();
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.HoldFor(2f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "waitReload", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "KILLABULLET", null);
		}
		else
		{
			if (!this.method_31() && goalEnemy.ShallISuppress())
			{
				return this.method_30(false, this.method_25());
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_25(), "EnemiesSupp", null);
		}
	}

	// Token: 0x060016B2 RID: 5810 RVA: 0x0018501F File Offset: 0x0018321F
	public BotLogicDecision method_25()
	{
		return BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemyZigZag);
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x0018502E File Offset: 0x0018322E
	public BotLogicDecision method_26()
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

	// Token: 0x060016B4 RID: 5812 RVA: 0x002C5514 File Offset: 0x002C3714
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_27()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.CustomNavigationPoint_0 != null)
		{
			if (goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "coverInMidd", null);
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
			if (!this.method_31() && goalEnemy.ShallISuppress())
			{
				return this.method_30(false, BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0));
			}
			if (this.Bool_2)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "endHoldEnab", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_26(), "RunIfCan()1", null);
		}
		else if (!this.method_31() && goalEnemy.ShallISuppress())
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return this.method_19();
			}
			return this.method_30(true, BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy));
		}
		else
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return this.method_19();
			}
			if (this.Bool_2)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "endHoldEnab", null);
			}
			if (!goalEnemy.CanShoot && base.method_9())
			{
				this.BotOwner_0.WeaponManager.Reload.Reload();
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "KILLABULLET", null);
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				float num3 = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
				float num4 = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_HOLD_DELAY - num3;
				if (num4 > 0f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(num4), "bossKillaHo", null);
				}
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "tryMoveEn", null);
		}
	}

	// Token: 0x060016B5 RID: 5813 RVA: 0x002C5714 File Offset: 0x002C3914
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_28()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.method_19();
		}
		if (this.CustomNavigationPoint_0 == null)
		{
			if (!goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "FarestDistc", null);
			}
		}
		else
		{
			if ((this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude < 1f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "FarestDists", null);
			}
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "FarestDist2", null);
			}
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "FarestDist4", null);
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x002C57EC File Offset: 0x002C39EC
	public bool method_29(ShootPointClass shootPos, float dist, out CustomNavigationPoint pos)
	{
		GClass62.Class213 @class = new GClass62.Class213();
		@class.gclass62_0 = this;
		if (this.Float_6 > Time.time)
		{
			pos = null;
			return false;
		}
		this.Float_6 = Time.time + 1f;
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

	// Token: 0x060016B7 RID: 5815 RVA: 0x002C5888 File Offset: 0x002C3A88
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_30(bool grenadePriority, BotLogicDecision doThisIfCant)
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
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressGrenade, "SupGrenade", null);
			}
			grenadeType = new ThrowWeapType?(ThrowWeapType.frag_grenade);
			if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(grenadeType.Value))
			{
				if (this.BotOwner_0.SuppressGrenade.Init(enemyInfo, grenadeType, null, AIGreandeAng.ang45))
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressGrenade, "SupGrenade2", null);
				}
			}
			else
			{
				grenadeType = new ThrowWeapType?(ThrowWeapType.stun_grenade);
				if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(grenadeType.Value) && this.BotOwner_0.SuppressGrenade.Init(enemyInfo, grenadeType, null, AIGreandeAng.ang45))
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressGrenade, "SupGrenade3", null);
				}
			}
		}
		ShootPointClass shootPointClass = new ShootPointClass(enemyInfo.EnemyLastPositionReal + BotOwner.STAY_HEIGHT, 0.7f);
		if (GClass369.CanShootToTarget(shootPointClass, this.BotOwner_0.WeaponRoot.position, this.BotOwner_0.LookSensor.Mask, false))
		{
			this.BotOwner_0.SuppressShoot.Init(enemyInfo, null);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "SupFire", null);
		}
		CustomNavigationPoint customNavigationPoint;
		if (!this.method_29(shootPointClass, this.BotOwner_0.Settings.FileSettings.Boss.KILLA_DIST_TO_GO_TO_SUPPRESS, out customNavigationPoint) && customNavigationPoint != null)
		{
			this.BotOwner_0.SuppressShoot.Init(enemyInfo, customNavigationPoint);
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "SupFire2", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(doThisIfCant, "No Sup", null);
	}

	// Token: 0x060016B8 RID: 5816 RVA: 0x002C5AE8 File Offset: 0x002C3CE8
	public bool method_31()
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

	// Token: 0x060016B9 RID: 5817 RVA: 0x002C5B64 File Offset: 0x002C3D64
	public override void Dispose()
	{
		this.BotOwner_0.GetPlayer.GetPlayer.BeingHitAction -= this.method_15;
		this.BotOwner_0.SuppressGrenade.OnSupressComplete -= this.method_14;
		this.BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowStart -= this.method_13;
	}

	// Token: 0x0400106B RID: 4203
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400106C RID: 4204
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400106D RID: 4205
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400106E RID: 4206
	[NonSerialized]
	public List<EnemyInfo> List_0 = new List<EnemyInfo>();

	// Token: 0x0400106F RID: 4207
	[NonSerialized]
	public float Float_4;

	// Token: 0x04001070 RID: 4208
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001071 RID: 4209
	[NonSerialized]
	public GClass528 Gclass528_0;

	// Token: 0x04001072 RID: 4210
	[NonSerialized]
	public GClass412 Gclass412_0;

	// Token: 0x04001073 RID: 4211
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001074 RID: 4212
	[NonSerialized]
	public float Float_6;

	// Token: 0x02002292 RID: 8850
	[CompilerGenerated]
	public class Class213
	{
		// Token: 0x06010E93 RID: 69267 RVA: 0x006458C4 File Offset: 0x00643AC4
		public void method_0(CustomNavigationPoint point)
		{
			if ((this.gclass62_0.BotOwner_0.Position - point.Position).sqrMagnitude < this.d)
			{
				this.p = point;
				this.v = true;
			}
		}

		// Token: 0x0400D116 RID: 53526
		public GClass62 gclass62_0;

		// Token: 0x0400D117 RID: 53527
		public float d;

		// Token: 0x0400D118 RID: 53528
		public CustomNavigationPoint p;

		// Token: 0x0400D119 RID: 53529
		public bool v;
	}
}
