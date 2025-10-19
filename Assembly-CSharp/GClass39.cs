using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020002E2 RID: 738
public class GClass39 : GClass38
{
	// Token: 0x060015C2 RID: 5570 RVA: 0x00184597 File Offset: 0x00182797
	public GClass39(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x001845A8 File Offset: 0x001827A8
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null;
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x001845BD File Offset: 0x001827BD
	public override string Name()
	{
		return "AssaultHaveEnemy";
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x002C0BA0 File Offset: 0x002BEDA0
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (!this.BotOwner_0.BewareGrenade.ShallRunAway() && this.BotOwner_0.AssaultDangerArea.HaveTarget && this.BotOwner_0.AssaultDangerArea.ShallAssault == EBotAssaultAreaStatus.shallGoClose)
		{
			return this.BotOwner_0.AssaultDangerArea.GetCloseCover();
		}
		if (data.Shoot2Point != null && BaseLogicLayerSimpleAbstractClass.IsPointInsideDangerZone(this.BotOwner_0, data.Shoot2Point.Point))
		{
			data.shootType = CoverShootType.hide;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x002C0C28 File Offset: 0x002BEE28
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		this.Gclass25_0.Update();
		if (this.Bool_4)
		{
			if (this.method_14(out this.Gstruct8_1))
			{
				return this.Gstruct8_1;
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "toofar", null);
		}
		else
		{
			AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
			if (aicoreActionResultStruct != null)
			{
				return aicoreActionResultStruct.Value;
			}
			if (base.method_3())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "kgba54", null);
			}
			if (this.Bool_5 && this.Nullable_2 != null && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 5f)
			{
				GClass29 paramsData = new GClass29(this.Nullable_2.Value);
				this.Nullable_2 = null;
				if (this.BotOwner_0.Memory.IsInCover)
				{
					this.BotOwner_0.Memory.Spotted(false, null, null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMovingFlank, "kj8y3", paramsData);
			}
			if (this.Nullable_1 != null)
			{
				BotLogicDecision value = this.Nullable_1.Value;
				this.Nullable_1 = null;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(value, "_nextLogic", null);
			}
			if (this.method_14(out this.Gstruct8_1))
			{
				return this.Gstruct8_1;
			}
			if (this.BotOwner_0.CanSprintPlayer && this.BotOwner_0.WeaponManager.Stationary.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_WEAPON_MAX_DIST_TO_USE, false, -1f, false) != null)
			{
				BotLogicDecision? currentDecision = this.BotOwner_0.WeaponManager.Stationary.GetCurrentDecision();
				if (currentDecision != null)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(currentDecision.Value, "stationaryw", null);
				}
			}
			if (this.CanSearchEnemy())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.search, "CanSearchEn", null);
			}
			if (this.BotOwner_0.Memory.IsInCover && !goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "InCover&Attack", null);
			}
			if (this.BotOwner_0.Memory.ShallRunIfNoAmmo && this.BotOwner_0.WeaponManager.Reload.BulletCount == 0 && (this.BotOwner_0.Memory.GoalEnemy == null || this.BotOwner_0.Memory.GoalEnemy.Distance > LocalBotSettingsProviderClass.Core.MIN_DIST_TO_STOP_RUN) && this.BotOwner_0.CanSprintPlayer && !this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "ShallRunIfNoAmmo", null);
			}
			bool flag = false;
			bool flag2 = false;
			if (goalEnemy.IsVisible)
			{
				if (this.BotOwner_0.BotLay.IsLay)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "enemy.Visib", null);
				}
				if (this.BotOwner_0.DogFight.DogFightState != BotDogFightStatus.none)
				{
					BotDogFightStatus dogFightState = this.BotOwner_0.DogFight.DogFightState;
					if (dogFightState == BotDogFightStatus.dogFight)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "DogFight", null);
					}
					if (dogFightState == BotDogFightStatus.shootFromPlace)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "DogFromPlace", null);
					}
				}
				this.BotOwner_0.BotRun.CheckRunByShoots();
				bool flag3;
				Vector3 centerPos;
				if (this.BotOwner_0.Memory.IsInCover && !this.BotOwner_0.LookSensor.EnoughDistToShoot(out flag3))
				{
					centerPos = (this.BotOwner_0.Position + goalEnemy.EnemyLastPosition) / 2f;
				}
				else
				{
					centerPos = this.BotOwner_0.Transform.position;
				}
				CoverShootType coverShootType = (this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Attack) || this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Protect)) ? CoverShootType.shoot : CoverShootType.hide;
				CoverSearchType searchType = this.BotOwner_0.Tactic.SubTactic.SearchTypeAttack(coverShootType);
				ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
				if (this.Float_4 < Time.time)
				{
					this.BotOwner_0.BotAttackManager.TryPointGetting(centerPos, coverShootType, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, searchType, shoot2point, new Action<CustomNavigationPoint>(this.method_16), null, false, false, true, null);
					this.Float_4 = Time.time + 1f;
				}
				if (this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint != null)
				{
					float sqrMagnitude = (this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Position - this.BotOwner_0.Position).sqrMagnitude;
					flag = (sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Cover.RUN_IF_FAR_SQRT && sqrMagnitude > 0.7f);
					flag2 = (sqrMagnitude > this.BotOwner_0.Settings.FileSettings.Cover.STAY_IF_FAR_SQRT);
				}
				if (this.BotOwner_0.CanSprintPlayer && (flag || (this.BotOwner_0.Settings.FileSettings.Move.RUN_IF_CANT_SHOOT && this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Ambush) && (this.BotOwner_0.Memory.GoalEnemy == null || !this.BotOwner_0.Memory.GoalEnemy.CanShoot))) && this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Move.RUN_IF_GAOL_FAR_THEN && this.BotOwner_0.Memory.LastDamageDataActive)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "runIfCoverF", null);
				}
				if (flag2 && goalEnemy.CanShoot)
				{
					if (this.BotOwner_0.WeaponManager.Reload.Reloading)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "ReloaddogFight", null);
					}
					if (this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Ambush))
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "Ambush", null);
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "shootFromPlace8", null);
				}
				else
				{
					if (!goalEnemy.CanShoot && !goalEnemy.IsVisible && this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Ambush))
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "Ambush 2", null);
					}
					if (goalEnemy.CanShoot && goalEnemy.Distance < 7f && this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint != null)
					{
						NavMeshPath navMeshPath = new NavMeshPath();
						if (NavMesh.CalculatePath(this.BotOwner_0.Position, this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Position, -1, navMeshPath) && GClass369.IsPointOnWay(navMeshPath.corners, goalEnemy.CurrPosition, 4f, 0, 5))
						{
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "DOG_FIGHT_IN", null);
						}
					}
					if (this.BotOwner_0.Memory.IsInCover)
					{
						this.HoldFor(2f);
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "attackHld", null);
					}
					if (goalEnemy.Distance > 15f && GClass856.IsTrue100(50f))
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "runToNtg", null);
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "attackNtg", null);
				}
			}
			else
			{
				Vector3 position = this.BotOwner_0.Transform.position;
				CoverShootType coverShootType2 = (this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Attack) || this.BotOwner_0.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Protect)) ? CoverShootType.shoot : CoverShootType.hide;
				CoverSearchType searchType2 = this.BotOwner_0.Tactic.SubTactic.SearchTypeAttack(coverShootType2);
				ShootPointClass shoot2point2 = this.BotOwner_0.CurrentEnemyTargetPosition(true);
				this.BotOwner_0.BotAttackManager.TryPointGetting(position, coverShootType2, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, searchType2, shoot2point2, new Action<CustomNavigationPoint>(this.method_17), null, false, false, true, null);
				float num = (Time.time - goalEnemy.TimeLastSeen < this.BotOwner_0.Settings.FileSettings.Mind.SEC_TO_MORE_DIST_TO_RUN) ? 1.5f : 1f;
				if (this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint != null)
				{
					float sqrMagnitude2 = (this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Position - this.BotOwner_0.Position).sqrMagnitude;
					flag = (sqrMagnitude2 < this.BotOwner_0.Settings.FileSettings.Cover.STAY_IF_FAR_SQRT * num && sqrMagnitude2 > 0.7f);
				}
				if (this.BotOwner_0.CanSprintPlayer && flag && this.BotOwner_0.Memory.LastDamageDataActive)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "LastDamageDataActive", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_15(), "Last", null);
			}
		}
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x002C14F0 File Offset: 0x002BF6F0
	public bool method_14(out AICoreActionResultStruct<BotLogicDecision, GClass26> aiCoreActionResult)
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			if (!this.BotOwner_0.Memory.HaveEnemy)
			{
				aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal2", null);
				return true;
			}
			if (!BaseLogicLayerSimpleAbstractClass.CheckMedsToStop(this.BotOwner_0))
			{
				aiCoreActionResult = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal1", null);
				return true;
			}
		}
		aiCoreActionResult = default(AICoreActionResultStruct<BotLogicDecision, GClass26>);
		return false;
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x002C157C File Offset: 0x002BF77C
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.Bool_5 && (Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 5f && Time.time - this.BotOwner_0.ShootData.LastTriggerPressd < 4f) && this.BotOwner_0.Memory.IsInCover)
		{
			CustomNavigationPoint curCustomCoverPoint = this.BotOwner_0.Memory.CurCustomCoverPoint;
			Vector3 v = curCustomCoverPoint.FirePosition - curCustomCoverPoint.Position;
			v.y = 0f;
			Vector3 vector = this.BotOwner_0.Position - GClass855.NormalizeFastSelf(v) * 8f;
			if (this.BotOwner_0.Memory.GoalEnemy != null)
			{
				Vector3 a = GClass855.NormalizeFastSelf(this.BotOwner_0.Position - this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
				a.y = 0f;
				vector += a * 3f;
			}
			this.Nullable_2 = new Vector3?(vector);
			GClass369.DebugDrawArc(curCustomCoverPoint.FirePosition, curCustomCoverPoint.Position, 2.5f, 5f, Color.magenta);
			GClass369.DebugDrawArc(this.BotOwner_0.Position, this.Nullable_2.Value, 3f, 5f, Color.magenta);
			this.BotOwner_0.Memory.Spotted(false, null, null);
			return new AICoreActionEndStruct("ghyFlank", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x001845C4 File Offset: 0x001827C4
	public override AICoreActionEndStruct EndAttackMovingFlank()
	{
		if (base.method_3())
		{
			return new AICoreActionEndStruct("96jk", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("jh7", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x001845FE File Offset: 0x001827FE
	public override AICoreActionEndStruct EndSearch()
	{
		if (this.CanSearchEnemy())
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("CanSearch", true);
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x0018461A File Offset: 0x0018281A
	public override AICoreActionEndStruct EndAttackMoving()
	{
		return base.EndAttackMoving();
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x002C1724 File Offset: 0x002BF924
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork)
		{
			if (!this.BotOwner_0.Memory.HaveEnemy)
			{
				return new AICoreActionEndStruct("FirstAid", true);
			}
			if (!BaseLogicLayerSimpleAbstractClass.CheckMedsToStop(this.BotOwner_0))
			{
				return new AICoreActionEndStruct("FirstAid", true);
			}
		}
		this.Gclass25_0.Update();
		if (this.Bool_4)
		{
			return this.AICoreActionEndStruct_1;
		}
		return base.EndHoldPosition();
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x00184622 File Offset: 0x00182822
	public BotLogicDecision method_15()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return BotLogicDecision.holdPosition;
		}
		return BotLogicDecision.attackMoving;
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x002C17B8 File Offset: 0x002BF9B8
	public override AICoreActionEndStruct EndHeal()
	{
		if (!this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			return new AICoreActionEndStruct("EndHeal", true);
		}
		if (BaseLogicLayerSimpleAbstractClass.CheckMedsToStop(this.BotOwner_0))
		{
			this.BotOwner_0.Medecine.FirstAid.CancelCurrent();
			return new AICoreActionEndStruct("CancelHeal", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060015CF RID: 5583 RVA: 0x00184639 File Offset: 0x00182839
	public override AICoreActionEndStruct EndRunToStationary()
	{
		if (!this.BotOwner_0.CanSprintPlayer)
		{
			return new AICoreActionEndStruct("can't run", true);
		}
		return base.EndRunToStationary();
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x0018465A File Offset: 0x0018285A
	[CompilerGenerated]
	public void method_16(CustomNavigationPoint point)
	{
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(point, true);
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x00184673 File Offset: 0x00182873
	[CompilerGenerated]
	public void method_17(CustomNavigationPoint point)
	{
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(point, true);
	}

	// Token: 0x0400103C RID: 4156
	[NonSerialized]
	public BotLogicDecision? Nullable_1;

	// Token: 0x0400103D RID: 4157
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400103E RID: 4158
	[NonSerialized]
	public bool Bool_5 = true;

	// Token: 0x0400103F RID: 4159
	[NonSerialized]
	public Vector3? Nullable_2;

	// Token: 0x04001040 RID: 4160
	[NonSerialized]
	public const float Float_5 = 5f;

	// Token: 0x04001041 RID: 4161
	[NonSerialized]
	public AICoreActionResultStruct<BotLogicDecision, GClass26> Gstruct8_1;
}
