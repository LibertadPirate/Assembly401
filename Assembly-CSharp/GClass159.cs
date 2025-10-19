using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200035F RID: 863
public class GClass159 : GClass157
{
	// Token: 0x170004D0 RID: 1232
	// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x00189684 File Offset: 0x00187884
	public BotGlobalsBossSettings BotGlobalsBossSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss;
		}
	}

	// Token: 0x06001BF1 RID: 7153 RVA: 0x0018969B File Offset: 0x0018789B
	public GClass159(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001BF2 RID: 7154 RVA: 0x001896D1 File Offset: 0x001878D1
	public override AICoreActionEndStruct EndHeal()
	{
		AICoreActionEndStruct aicoreActionEndStruct = base.EndHeal();
		if (aicoreActionEndStruct.Value)
		{
			this.Float_12 = Time.time + 20f;
		}
		return aicoreActionEndStruct;
	}

	// Token: 0x06001BF3 RID: 7155 RVA: 0x001896F2 File Offset: 0x001878F2
	public override AICoreActionEndStruct EndRunToCoverZigZag()
	{
		return base.EndRunToCoverZigZag();
	}

	// Token: 0x06001BF4 RID: 7156 RVA: 0x001896FA File Offset: 0x001878FA
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001BF5 RID: 7157 RVA: 0x0018970C File Offset: 0x0018790C
	public override string Name()
	{
		return "TagillaAgro";
	}

	// Token: 0x06001BF6 RID: 7158 RVA: 0x002E1E40 File Offset: 0x002E0040
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.CallForHelp.WantCallForSavages())
		{
			this.BotOwner_0.CallForHelp.CallForSavages();
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if ((goalEnemy == null || !goalEnemy.IsVisible) && this.BotOwner_0.Medecine.FirstAid.Have2Do && this.Float_12 < Time.time)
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
			bool flag;
			if (base.method_13(out flag, true) >= 2)
			{
				if (goalEnemy.IsVisible && goalEnemy.CanShoot)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "ghj57", null);
				}
				if (this.BotOwner_0.Memory.IsInCover)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "sdgj56", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "mtc89", null);
			}
			else
			{
				this.method_17();
				if (goalEnemy.Distance <= this.Float_9 && this.method_18())
				{
					if (goalEnemy.Distance < this.Float_9)
					{
						if (goalEnemy.Distance < this.Float_8 && this.method_18())
						{
							this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnSwitchToMeleeWeapon, true, null);
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.oneMeleeAttack, "matk", null);
						}
						if (this.CustomNavigationPoint_0 == null)
						{
							if (this.method_15() && !this.BotOwner_0.WeaponManager.Reload.Reloading)
							{
								if (goalEnemy.IsVisible && goalEnemy.CanShoot)
								{
									return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "dgh8", null);
								}
								return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "gte5", null);
							}
							else if (goalEnemy.Distance < this.Float_8 && this.method_18())
							{
								this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnSwitchToMeleeWeapon, true, null);
								return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.oneMeleeAttack, "m7atk", null);
							}
						}
						else
						{
							if (this.CustomNavigationPoint_0 != null && this.BotOwner_0.Memory.CurCustomCoverPoint != this.CustomNavigationPoint_0)
							{
								this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
								return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCoverZigZag, "getCls", null);
							}
							if (goalEnemy.Distance < this.Float_8 && this.method_18())
							{
								this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnSwitchToMeleeWeapon, true, null);
								return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.oneMeleeAttack, "m7atk", null);
							}
							this.HoldFor(5f);
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "wait5", null);
						}
					}
					if (goalEnemy.IsVisible && goalEnemy.CanShoot)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfp56", null);
					}
					if (this.CustomNavigationPoint_0 != null)
					{
						this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "getCls", null);
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "gt78", null);
				}
				else
				{
					if (goalEnemy.IsVisible && goalEnemy.CanShoot)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "vbhj67", null);
					}
					if (this.BotOwner_0.BotsController.EventsController.BotsMinotaurLabirint.IsHelpersSeen(goalEnemy.Person.Id, 2f))
					{
						this.BotOwner_0.BotTalk.Say(EPhraseTrigger.OnSwitchToMeleeWeapon, true, null);
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "helpSn", null);
					}
					if (this.method_14(this.BotOwner_0.Memory.CurCustomCoverPoint))
					{
						this.HoldFor(5f);
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "waitEne", null);
					}
					if (this.method_14(this.CustomNavigationPoint_0))
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "GoTGC", new GClass31(this.CustomNavigationPoint_0));
					}
					this.HoldFor(4f);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "anyTen", null);
				}
			}
		}
	}

	// Token: 0x06001BF7 RID: 7159 RVA: 0x002E223C File Offset: 0x002E043C
	public bool method_14(CustomNavigationPoint point)
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || (point != null && Vector3.Dot(point.ToWallVector, goalEnemy.Direction) > 0f);
	}

	// Token: 0x06001BF8 RID: 7160 RVA: 0x00189713 File Offset: 0x00187913
	public bool method_15()
	{
		return false;
	}

	// Token: 0x06001BF9 RID: 7161 RVA: 0x002E2290 File Offset: 0x002E0490
	public CoverSearchData method_16()
	{
		float num = this.BotOwner_0.Memory.GoalEnemy.Distance / 3f - 1f;
		if (num < 2f)
		{
			num = 2f;
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		Vector3 centerPos = (this.BotOwner_0.Position + shootPointClass.Point) / 2f;
		float maxDistSqr = num * num;
		return new CoverSearchData(centerPos, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, maxDistSqr, 0f, CoverSearchType.distToToCenter, shootPointClass, null, null, ECheckSHootHide.hide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default");
	}

	// Token: 0x06001BFA RID: 7162 RVA: 0x002E2350 File Offset: 0x002E0550
	public void method_17()
	{
		if (this.Float_11 < Time.time)
		{
			if (this.CustomNavigationPoint_0 != null)
			{
				this.CustomNavigationPoint_0.Spotted(10f);
			}
			CoverSearchData data = this.method_16();
			this.Float_11 = 1f + Time.time;
			this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		}
	}

	// Token: 0x06001BFB RID: 7163 RVA: 0x002E23B8 File Offset: 0x002E05B8
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			data = new CoverSearchData(data.CenterPos, data.Bot, CoverShootType.hide, data.MaxDistSqr, 0f, CoverSearchType.distToBot, data.Shoot2Point, null, null, data.CheckShootHide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default");
			return base.FindPoint(data, p, checkCurrent);
		}
		if (!this.Bool_5)
		{
			if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.IsSpotted && this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id))
			{
				return this.CustomNavigationPoint_0;
			}
		}
		else
		{
			this.Bool_5 = false;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001BFC RID: 7164 RVA: 0x002E2498 File Offset: 0x002E0698
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.GoalEnemy.Distance < this.Float_8 && this.method_18())
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001BFD RID: 7165 RVA: 0x002E24FC File Offset: 0x002E06FC
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (this.method_18())
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return new AICoreActionEndStruct("isCome", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x06001BFE RID: 7166 RVA: 0x002E2560 File Offset: 0x002E0760
	public override AICoreActionEndStruct EndDogFight()
	{
		if (this.method_18())
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("nEnm", true);
		}
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			return new AICoreActionEndStruct("rld23", true);
		}
		if (!goalEnemy.IsVisible && Time.time - goalEnemy.PersonalLastSeenTime > 4f)
		{
			return new AICoreActionEndStruct("dfpste5", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001BFF RID: 7167 RVA: 0x002E25F4 File Offset: 0x002E07F4
	public bool method_18()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy.Distance <= this.Float_9 && (Time.time - goalEnemy.PersonalLastSeenTime < this.Float_10 || this.BotOwner_0.BotsGroup.BotGame.BotsController.EventsController.BotsMinotaurLabirint.IsHelpersSeen(goalEnemy.Person.Id, this.Float_10)) && this.Gclass459_0.WantMeleeAssault(true);
	}

	// Token: 0x06001C00 RID: 7168 RVA: 0x00189716 File Offset: 0x00187916
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001C01 RID: 7169 RVA: 0x0018973C File Offset: 0x0018793C
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		if (this.method_18())
		{
			return new AICoreActionEndStruct("WMA5", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x06001C02 RID: 7170 RVA: 0x002E2680 File Offset: 0x002E0880
	public override AICoreActionEndStruct EndAttackMoving()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = false;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemyisnull", true);
		}
		if (this.method_18())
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

	// Token: 0x06001C03 RID: 7171 RVA: 0x002E272C File Offset: 0x002E092C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("enemyNull", true);
		}
		if (goalEnemy.Distance < this.Float_8 && this.method_18())
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (this.Bool_2)
		{
			if (this.Float_2 < Time.time)
			{
				this.Bool_2 = false;
				return new AICoreActionEndStruct("EndHoldTime", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionEndStruct("!IsInCover", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x06001C04 RID: 7172 RVA: 0x00189758 File Offset: 0x00187958
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		return base.EndSuppressGrenade();
	}

	// Token: 0x06001C05 RID: 7173 RVA: 0x00189760 File Offset: 0x00187960
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (this.method_18())
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndShootFromPlace();
	}

	// Token: 0x06001C06 RID: 7174 RVA: 0x0018977C File Offset: 0x0018797C
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.method_18())
		{
			return new AICoreActionEndStruct("WantMeleeAs", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x06001C07 RID: 7175 RVA: 0x002E27F8 File Offset: 0x002E09F8
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		bool flag;
		if (base.method_13(out flag, true) >= 2)
		{
			return new AICoreActionEndStruct("Ene>", true);
		}
		return this.Gclass459_0.EndOneMeleeAttack();
	}

	// Token: 0x06001C08 RID: 7176 RVA: 0x002E2828 File Offset: 0x002E0A28
	public bool method_19()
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

	// Token: 0x06001C09 RID: 7177 RVA: 0x002E28A4 File Offset: 0x002E0AA4
	public bool method_20()
	{
		BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
		return !(lastDecision.GetValueOrDefault() == BotLogicDecision.oneMeleeAttack & lastDecision != null) && (this.BotOwner_0.Memory.GoalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Boss.TAGILLA_SECOND_ASSAULT_RADIUS || this.method_21(this.BotOwner_0.Memory.GoalEnemy) || !this.BotOwner_0.Memory.GoalEnemy.CanShoot || !this.BotOwner_0.Memory.IsInCover) && this.BotOwner_0.Memory.LastEnemyTimeSeen + 10f > Time.time && !this.BotOwner_0.Memory.GoalEnemy.CanShoot;
	}

	// Token: 0x06001C0A RID: 7178 RVA: 0x00189798 File Offset: 0x00187998
	public bool method_21(EnemyInfo enemy)
	{
		return enemy != null && (enemy.IsSuppressed() || this.Float_7 + 7f > Time.time);
	}

	// Token: 0x06001C0B RID: 7179 RVA: 0x002E2984 File Offset: 0x002E0B84
	public bool method_22()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && !(this.BotOwner_0.Memory.GoalEnemy.Owner == null) && this.BotOwner_0.Memory.CurCustomCoverPoint != null && !this.BotOwner_0.Memory.CurCustomCoverPoint.CanIHide(this.BotOwner_0.Covers.CarePositions(), 1.5f * this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition), false, true);
	}

	// Token: 0x06001C0C RID: 7180 RVA: 0x002E2A2C File Offset: 0x002E0C2C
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

	// Token: 0x06001C0D RID: 7181 RVA: 0x002E2A80 File Offset: 0x002E0C80
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_23()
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

	// Token: 0x06001C0E RID: 7182 RVA: 0x001897BC File Offset: 0x001879BC
	public bool method_24()
	{
		if (Time.time - this.BotOwner_0.Memory.LastEnemyTimeSeen > 20f)
		{
			this.BotOwner_0.Memory.GoalEnemy = null;
			return true;
		}
		return false;
	}

	// Token: 0x06001C0F RID: 7183 RVA: 0x002E2B98 File Offset: 0x002E0D98
	public bool method_25()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && !goalEnemy.IsVisible && !goalEnemy.CanShoot && goalEnemy.Distance >= this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST && (!this.method_19() && goalEnemy.ShallISuppress());
	}

	// Token: 0x04001345 RID: 4933
	[NonSerialized]
	public const int Int_2 = 2;

	// Token: 0x04001346 RID: 4934
	[NonSerialized]
	public const float Float_5 = 20f;

	// Token: 0x04001347 RID: 4935
	[NonSerialized]
	public const float Float_6 = 7f;

	// Token: 0x04001348 RID: 4936
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001349 RID: 4937
	[NonSerialized]
	public List<EnemyInfo> List_1 = new List<EnemyInfo>();

	// Token: 0x0400134A RID: 4938
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400134B RID: 4939
	[NonSerialized]
	public GClass412 Gclass412_0;

	// Token: 0x0400134C RID: 4940
	[NonSerialized]
	public float Float_7;

	// Token: 0x0400134D RID: 4941
	[NonSerialized]
	public float Float_8 = 20f;

	// Token: 0x0400134E RID: 4942
	[NonSerialized]
	public float Float_9 = 28f;

	// Token: 0x0400134F RID: 4943
	[NonSerialized]
	public float Float_10 = 10f;

	// Token: 0x04001350 RID: 4944
	[NonSerialized]
	public float Float_11;

	// Token: 0x04001351 RID: 4945
	[NonSerialized]
	public float Float_12;
}
