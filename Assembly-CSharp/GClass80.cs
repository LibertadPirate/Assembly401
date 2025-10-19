using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000305 RID: 773
public class GClass80 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004AF RID: 1199
	// (get) Token: 0x0600175F RID: 5983 RVA: 0x00185991 File Offset: 0x00183B91
	public bool Boolean_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.SANITAR_TWO_COVER_TACTIC;
		}
	}

	// Token: 0x06001760 RID: 5984 RVA: 0x002C88D8 File Offset: 0x002C6AD8
	public GClass80(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001761 RID: 5985 RVA: 0x001859AD File Offset: 0x00183BAD
	public override string Name()
	{
		return "KnightFight";
	}

	// Token: 0x06001762 RID: 5986 RVA: 0x002C8964 File Offset: 0x002C6B64
	public override void OnActivate()
	{
		GClass440 gclass = this.BotOwner_0.Boss.BossLogic as GClass440;
		if (gclass != null)
		{
			this.SetBossData(gclass);
		}
		this.BotOwner_0.HealAnotherTarget.OnHealAsked += this.method_16;
		this.BotOwner_0.GetPlayer.ActiveHealthController.DoPainKiller();
		this.Bool_7 = this.HashSet_0.Contains(this.BotOwner_0.BotsGroup.BotZone.NameZone);
		this.Float_48 = (this.Bool_7 ? 3f : 8f);
		this.BotOwner_0.Medecine.FirstAid.OnStartApply += this.method_15;
		this.BotOwner_0.Medecine.FirstAid.OnEndApply += this.method_27;
		this.BotOwner_0.GetPlayer.BeingHitAction += this.method_26;
	}

	// Token: 0x06001763 RID: 5987 RVA: 0x002C8A60 File Offset: 0x002C6C60
	public override bool ShallUseNow()
	{
		int num;
		if (this.Gclass440_0 != null)
		{
			if ((num = (this.BotOwner_0.Memory.HaveEnemy ? 1 : 0)) != 0)
			{
				this.Float_51 = Time.time;
			}
		}
		else
		{
			num = 0;
		}
		int result;
		if (num == 0)
		{
			if ((result = ((this.Float_51 + 8f > Time.time) ? 1 : 0)) == 0)
			{
				return result != 0;
			}
		}
		else
		{
			result = 1;
		}
		if (!this.Bool_14)
		{
			this.Bool_14 = true;
			this.BotOwner_0.Brain.BaseBrain.OnLayerChangedTo += this.OnLayerChanged;
		}
		return result != 0;
	}

	// Token: 0x06001764 RID: 5988 RVA: 0x002C8AE4 File Offset: 0x002C6CE4
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.method_24() && this.BotOwner_0.Brain.LastDecision != null)
		{
			BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
			if (!(lastDecision.GetValueOrDefault() == BotLogicDecision.attackMoving & lastDecision != null))
			{
				if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "enemyNear", null);
				}
				this.CustomNavigationPoint_0 = this.FindPointForFight(false);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "enemyNear", null);
			}
		}
		this.Bool_8 = false;
		this.Bool_10 = false;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.Float_44 + 10f < Time.time && this.BotOwner_0.Memory.GoalEnemy != null && !this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			if (goalEnemy != null)
			{
				if (goalEnemy.IsVisible)
				{
					goto IL_1A0;
				}
				BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
				if (lastDecision.GetValueOrDefault() == BotLogicDecision.heal & lastDecision != null)
				{
					goto IL_1A0;
				}
			}
			if (this.BotOwner_0.Medecine.FirstAid.Have2Do && this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.LastEnemyTimeSeen + 6f < Time.time)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "HealInCover", null);
			}
			IL_1A0:
			return this.method_23("runToEnemy");
		}
		int num = (this.BotOwner_0.BotsGroup.MembersCount > 1) ? 1 : 2;
		if (this.Int_16 >= num)
		{
			this.Int_16 = 0;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(10f), "bad covers", null);
		}
		this.Float_53 = Time.time;
		if (this.method_14())
		{
			if (this.method_17(true))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "loseTarget", null);
			}
			if (this.BotOwner_0.WeaponManager.Grenades.HaveGrenadeOfType(ThrowWeapType.smoke_grenade))
			{
				AIGreanageThrowData aigreanageThrowData = new AIGreanageThrowData();
				aigreanageThrowData.Direction = this.BotOwner_0.LookDirection;
				aigreanageThrowData.Ang = 30f;
				aigreanageThrowData.Force = 6f;
				aigreanageThrowData.GrenadeType = new ThrowWeapType?(ThrowWeapType.smoke_grenade);
				this.BotOwner_0.WeaponManager.Grenades.SetThrowData(aigreanageThrowData);
				this.BotOwner_0.WeaponManager.Grenades.DoThrow();
				this.Float_30 = Time.time;
				this.Float_33 = Time.time;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.suppressFire, "suppress1", null);
			}
		}
		if (this.method_22())
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				BotMemoryClass memory = this.BotOwner_0.Memory;
				bool byHit = false;
				float? secToBeSpotted = new float?(32f);
				memory.Spotted(byHit, null, secToBeSpotted);
				this.Int_16++;
			}
			CustomNavigationPoint customNavigationPoint_ = this.FindPointForAssault(false);
			this.CustomNavigationPoint_0 = customNavigationPoint_;
			if (this.CustomNavigationPoint_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition) >= 100f)
			{
				this.Float_8 = Time.time;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "assault2", null);
			}
			if (this.method_13() && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfps1", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "assault1", null);
		}
		else
		{
			if (this.Bool_5)
			{
				this.Bool_5 = false;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "Lay", null);
			}
			if (this.Boolean_0 && !this.Gclass440_0.EnoughtHaveGoodCovers && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "use2covers", null);
			}
			string text;
			bool bool_ = base.method_6(out text) && this.method_30();
			this.Bool_11 = bool_;
			if (this.Bool_11)
			{
				if (this.BotOwner_0.Medecine.Using)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.healStimulators, "lastCheckCa", null);
				}
				this.Float_31 = this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "standart", null);
			}
			else
			{
				float num2 = Time.time - this.Float_45;
				this.Float_45 = Time.time;
				EnemyInfo goalEnemy2 = this.BotOwner_0.Memory.GoalEnemy;
				if (goalEnemy2 == null)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "loseEnemy", null);
				}
				if (num2 > 1f)
				{
					this.method_39(true);
					if (this.Bool_5)
					{
						this.Bool_5 = false;
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "Lay2", null);
					}
				}
				if (goalEnemy2.CanShoot && goalEnemy2.IsVisible)
				{
					if (this.Boolean_0 && !this.Gclass440_0.EnoughtHaveGoodCovers && Time.time - goalEnemy2.LastChangeVisionTime < 3f)
					{
						this.Float_37 = 3f;
						this.Float_40 = Time.time;
						this.Gclass440_0.SetFightPosition(true, this.BotOwner_0);
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "SetFightPos", null);
					}
					if (Time.time - this.Float_52 < 5f)
					{
						this.Float_37 = 3f;
						this.Float_40 = Time.time;
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "isUnderHeal", null);
					}
					if (Time.time - goalEnemy2.FirstTimeSeen < 2f)
					{
						this.Float_37 = 3f;
						this.Float_40 = Time.time;
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "FIRSTTIMESH", null);
					}
					if (Time.time - this.BotOwner_0.Memory.LeaveCoverTime < 3f && Time.time - this.BotOwner_0.Medecine.FirstAid.LastEndTime < 5f && goalEnemy2.Distance < 20f)
					{
						this.Float_40 = Time.time;
						this.Float_37 = 8f;
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "shootFromPl", null);
					}
				}
				float num3 = Time.time - this.Float_38;
				Vector3 p;
				if (this.Bool_10 && !this.BotOwner_0.Boss.IamBoss && this.method_33(out p))
				{
					this.Float_46 = Time.time;
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "TryGoBoss", new GClass30(p));
				}
				if (this.BotOwner_0.Memory.IsInCover)
				{
					if (this.Bool_9 && this.BotOwner_0.Memory.GoalEnemy != null && !this.BotOwner_0.Memory.GoalEnemy.CanShoot)
					{
						this.Bool_9 = false;
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "shallUseFir", null);
					}
					if (this.Bool_8)
					{
						this.Bool_8 = false;
						this.Gclass440_0.SomebodyUseStimulator();
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.healStimulators, "shallUseSti", null);
					}
					if (this.Bool_7 && !this.BotOwner_0.Boss.IamBoss && this.method_25())
					{
						Vector3 b = this.method_20();
						if ((this.BotOwner_0.Memory.CurCustomCoverPoint.Position - b).sqrMagnitude <= this.Float_35)
						{
							this.Float_31 = this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "sDistCloseB", null);
						}
						if ((this.CustomNavigationPoint_0 != null && (this.CustomNavigationPoint_0.Position - b).sqrMagnitude <= this.Float_35) || this.Float_34 + 2.5f >= Time.time)
						{
							this.Float_8 = Time.time;
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "nextPosible", null);
						}
						this.method_39(false);
						this.Float_34 = Time.time;
						this.HoldFor(1f);
						this.Float_36 = Time.time + 3f;
						if (this.Bool_5)
						{
							this.Bool_5 = false;
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "Lay3", null);
						}
						this.Float_31 = this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "nextPosible", null);
					}
					else if (this.method_41(this.BotOwner_0.Memory.CurCustomCoverPoint))
					{
						if (num3 > 3f && this.BotOwner_0.Medecine.FirstAid.Damaged && this.BotOwner_0.Medecine.FirstAid.HaveSmth2Use)
						{
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "CheckGoodFo", null);
						}
					}
					else
					{
						if (this.method_29(this.Float_42))
						{
							return this.method_37();
						}
						if ((!this.method_21() || !this.method_22()) && !this.method_24() && this.BotOwner_0.Memory.IsInCover)
						{
							this.Float_31 = this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition);
							this.FindPointForFight(false);
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "WannaKill", null);
						}
					}
				}
				else if (this.method_35())
				{
					BotMemoryClass memory2 = this.BotOwner_0.Memory;
					bool byHit2 = true;
					float? secToBeSpotted = new float?(32f);
					memory2.Spotted(byHit2, null, secToBeSpotted);
					this.FindPointForFight(false);
					if (this.method_13() && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfps2", null);
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "IsDamaged", null);
				}
				else if (this.method_29(this.Float_42))
				{
					return this.method_37();
				}
				if (goalEnemy2 == null || (!goalEnemy2.CanShoot && this.Float_34 + 2.5f < Time.time))
				{
					this.Float_34 = Time.time;
					this.HoldFor(1f);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "HoldFor", null);
				}
				if (this.Boolean_0 && !this.Gclass440_0.EnoughtHaveGoodCovers)
				{
					this.Float_8 = Time.time;
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "EnoughtHave", null);
				}
				float num4 = 5f;
				this.BotOwner_0.BotLay.DelayPosibleLayFor(num4);
				this.Float_40 = Time.time;
				this.Float_37 = num4;
				if (this.BotOwner_0.Memory.IsInCover)
				{
					BotMemoryClass memory3 = this.BotOwner_0.Memory;
					bool byHit3 = false;
					float? secToBeSpotted = new float?(32f);
					memory3.Spotted(byHit3, null, secToBeSpotted);
					this.Int_16++;
				}
				this.FindPointForFight(false);
				Vector3 currPosition = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
				if (currPosition.SqrDistance(this.CustomNavigationPoint_0.Position) > currPosition.SqrDistance(this.BotOwner_0.Position) - -49f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "am", null);
				}
				if (this.BotOwner_0.BotsGroup.MembersCount > 1 && this.method_17(false))
				{
					return this.method_23("assaultGroup");
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "periodWait", null);
			}
		}
	}

	// Token: 0x06001765 RID: 5989 RVA: 0x002C96B0 File Offset: 0x002C78B0
	public bool method_13()
	{
		if (this.BotOwner_0.Brain.LastDecision == null)
		{
			return false;
		}
		BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
		if (!(lastDecision.GetValueOrDefault() == BotLogicDecision.goToEnemy & lastDecision != null))
		{
			lastDecision = this.BotOwner_0.Brain.LastDecision;
			return lastDecision.GetValueOrDefault() == BotLogicDecision.runToEnemy & lastDecision != null;
		}
		return true;
	}

	// Token: 0x06001766 RID: 5990 RVA: 0x002C9724 File Offset: 0x002C7924
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.method_24())
		{
			return new AICoreActionEndStruct("enemy near", true);
		}
		bool flag = this.BotOwner_0.Memory.IsInCover || base.method_3();
		if (this.Float_8 + 7f < Time.time)
		{
			return new AICoreActionEndStruct("outOfTime", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			this.method_39(false);
		}
		if (this.method_14())
		{
			return new AICoreActionEndStruct("ShootToSmoke", true);
		}
		if (flag)
		{
			this.BotOwner_0.BotRun.EndMove();
			return new AICoreActionEndStruct("shallEnd", true);
		}
		if (this.method_14() && !this.method_17(true))
		{
			return new AICoreActionEndStruct("wantSmoke", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001767 RID: 5991 RVA: 0x001859B4 File Offset: 0x00183BB4
	public void SetBossData(GClass440 bossData)
	{
		this.Gclass440_0 = bossData;
	}

	// Token: 0x06001768 RID: 5992 RVA: 0x002C980C File Offset: 0x002C7A0C
	public bool method_14()
	{
		return !this.BotOwner_0.Memory.HaveEnemy && this.BotOwner_0.Memory.LastEnemy != null && (!this.BotOwner_0.Memory.HaveEnemy && this.Float_51 + 22f > Time.time && this.Float_33 + 120f < Time.time && this.Float_44 + 20f < Time.time) && Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.BotOwner_0.Memory.LastEnemy.Person.ProfileId).ActiveHealthController.IsAlive;
	}

	// Token: 0x06001769 RID: 5993 RVA: 0x002C98C0 File Offset: 0x002C7AC0
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null && this.BotOwner_0.Memory.GoalEnemy != null)
		{
			float num = this.BotOwner_0.Position.SqrDistance(this.CustomNavigationPoint_0.Position);
			float num2 = this.BotOwner_0.Memory.GoalEnemy.CurrPosition.SqrDistance(this.CustomNavigationPoint_0.Position);
			if (num > num2 * 0.8f)
			{
				this.CustomNavigationPoint_0 = null;
			}
		}
		if (this.CustomNavigationPoint_0 != null)
		{
			return this.CustomNavigationPoint_0;
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			data.CenterPos = this.BotOwner_0.Position + this.BotOwner_0.Memory.GoalEnemy.CurrPosition * 0.5f;
		}
		else
		{
			data.CenterPos = this.BotOwner_0.Position;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x0600176A RID: 5994 RVA: 0x001859BD File Offset: 0x00183BBD
	public void OnLayerChanged(AICoreLayerClass<BotLogicDecision> layer)
	{
		this.Int_16 = 0;
		if (layer == this)
		{
			this.Float_44 = Time.time;
			return;
		}
		this.Float_44 = -1000f;
	}

	// Token: 0x0600176B RID: 5995 RVA: 0x001859E1 File Offset: 0x00183BE1
	public void method_15(BotOwner obj)
	{
		this.Bool_13 = true;
	}

	// Token: 0x0600176C RID: 5996 RVA: 0x001859EA File Offset: 0x00183BEA
	public void method_16(IPlayer obj)
	{
		this.Bool_4 = true;
	}

	// Token: 0x0600176D RID: 5997 RVA: 0x002C99AC File Offset: 0x002C7BAC
	public bool method_17(bool includeSelf = true)
	{
		bool flag = false;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (includeSelf || !(botOwner == this.BotOwner_0))
			{
				flag = (flag || botOwner.Memory.HaveEnemy);
			}
		}
		return flag;
	}

	// Token: 0x0600176E RID: 5998 RVA: 0x002C9A0C File Offset: 0x002C7C0C
	public void ForceRecalcShootPos()
	{
		CustomNavigationPoint customNavigationPoint = this.FindPointForFight(false);
		bool flag = this.method_41(customNavigationPoint);
		this.Gclass440_0.SetFightPosition(flag, this.BotOwner_0);
		if (flag)
		{
			this.CustomNavigationPoint_0 = customNavigationPoint;
		}
	}

	// Token: 0x0600176F RID: 5999 RVA: 0x002C9A48 File Offset: 0x002C7C48
	public CustomNavigationPoint FindPointForStay()
	{
		ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		Vector3 currPosition = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		int value = this.Bool_7 ? 6 : 20;
		CoverSearchData coverSearchData = new CoverSearchData(currPosition, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 4f, 0f, CoverSearchType.distToToCenter, shoot2point, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, new int?(value), "Default");
		coverSearchData.SearchType = CoverSearchType.distToToCenter;
		coverSearchData.CenterPos = currPosition;
		coverSearchData.UseSelfFindPoint = false;
		coverSearchData.ArrayType = PointsArrayType.both;
		coverSearchData.PointToBeClose = null;
		coverSearchData.shootType = CoverShootType.hide;
		coverSearchData.MinSDistToCarePos = 100f;
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, true);
		if (coverPointMain != null)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
		}
		this.Bool_6 = false;
		return coverPointMain;
	}

	// Token: 0x06001770 RID: 6000 RVA: 0x002C9B54 File Offset: 0x002C7D54
	public CustomNavigationPoint FindPointForHeal()
	{
		ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		int value = this.Bool_7 ? 8 : 15;
		PointsArrayType arrayType = this.method_18() ? PointsArrayType.covers : PointsArrayType.both;
		CoverSearchData coverSearchData = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, this.Bool_7 ? 256f : 1600f, 0f, CoverSearchType.distToBot, shoot2point, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.both, true, null, new int?(value), "Default");
		coverSearchData.SearchType = CoverSearchType.distToBot;
		coverSearchData.CenterPos = this.BotOwner_0.Position;
		coverSearchData.UseSelfFindPoint = false;
		coverSearchData.ArrayType = arrayType;
		coverSearchData.UseLineCastToCover = true;
		coverSearchData.PointToBeClose = null;
		coverSearchData.shootType = CoverShootType.hide;
		coverSearchData.MinSDistToCarePos = (this.Bool_7 ? 100f : 144f);
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, true);
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
		this.Bool_6 = false;
		return coverPointMain;
	}

	// Token: 0x06001771 RID: 6001 RVA: 0x001859F3 File Offset: 0x00183BF3
	public CustomNavigationPoint FindPointForFight()
	{
		return this.FindPointForFight(false);
	}

	// Token: 0x06001772 RID: 6002 RVA: 0x002C9C8C File Offset: 0x002C7E8C
	public CustomNavigationPoint FindPointForFight(bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			checkCurrent = false;
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		CoverShootType shootType = CoverShootType.shoot;
		if (shootPointClass == null)
		{
			shootType = CoverShootType.hide;
		}
		PointsArrayType arrayType = this.method_18() ? PointsArrayType.covers : PointsArrayType.both;
		float maxDistSqr = this.Bool_7 ? 256f : 1600f;
		int value = this.Bool_7 ? 6 : 20;
		CoverSearchData coverSearchData = new CoverSearchData(this.BotOwner_0.Position + (this.BotOwner_0.Memory.GoalEnemy.CurrPosition - this.BotOwner_0.Position) * 0.35f, this.BotOwner_0.CoverSearchInfo, shootType, maxDistSqr, 0f, CoverSearchType.closerToSelectedPoint, shootPointClass, null, new Vector3?(this.BotOwner_0.Position), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.both, false, null, new int?(value), "Default");
		coverSearchData.UseSelfFindPoint = checkCurrent;
		coverSearchData.ArrayType = arrayType;
		coverSearchData.UseLineCastToCover = true;
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, checkCurrent);
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
		this.Bool_6 = true;
		this.CustomNavigationPoint_0 = coverPointMain;
		return coverPointMain;
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x002C9DE0 File Offset: 0x002C7FE0
	public CustomNavigationPoint FindPointForAssault(bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 == null)
		{
			checkCurrent = false;
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		CoverShootType shootType = CoverShootType.shoot;
		if (shootPointClass == null)
		{
			shootType = CoverShootType.hide;
		}
		PointsArrayType arrayType = this.method_18() ? PointsArrayType.covers : PointsArrayType.both;
		float maxDistSqr = this.Bool_7 ? 256f : 1600f;
		int value = this.Bool_7 ? 6 : 20;
		CoverSearchData coverSearchData = new CoverSearchData((this.BotOwner_0.Position + this.BotOwner_0.Memory.GoalEnemy.CurrPosition) * 0.5f, this.BotOwner_0.CoverSearchInfo, shootType, maxDistSqr, 0f, CoverSearchType.distToToCenter, shootPointClass, null, new Vector3?(this.BotOwner_0.Position), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.covers, false, null, new int?(value), "Default");
		coverSearchData.UseSelfFindPoint = checkCurrent;
		coverSearchData.ArrayType = arrayType;
		coverSearchData.UseLineCastToCover = true;
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, checkCurrent);
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
		this.CustomNavigationPoint_0 = coverPointMain;
		this.Bool_6 = true;
		return coverPointMain;
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x002C9F24 File Offset: 0x002C8124
	public virtual HashSet<Vector3> CarePositions()
	{
		List<BotSettingsClass> list = new List<BotSettingsClass>();
		foreach (BotSettingsClass botSettingsClass in this.BotOwner_0.BotsGroup.Enemies.Values)
		{
			if (botSettingsClass.IsHaveSeen && Time.time - botSettingsClass.EnemyLastSeenTimeReal < LocalBotSettingsProviderClass.Core.CARE_ENEMY_ONLY_TIME)
			{
				list.Add(botSettingsClass);
			}
		}
		bool flag;
		int num = (flag = (this.BotOwner_0.BewareGrenade.GrenadeDangerPoint != null && this.BotOwner_0.BewareGrenade.GrenadeDangerPoint.Grenade != null)) ? 1 : 0;
		Vector3[] array;
		if (this.BotOwner_0.Memory.GoalTarget.HavePlaceTarget() && this.BotOwner_0.Memory.GoalTarget.IsDanger)
		{
			array = new Vector3[list.Count + 1 + num];
			for (int i = 0; i < list.Count; i++)
			{
				array[i] = list[i].EnemyLastPosition;
			}
			array[list.Count] = this.BotOwner_0.Memory.GoalTarget.GoalTarget.BasePoint;
		}
		else
		{
			array = new Vector3[list.Count + num];
			for (int j = 0; j < list.Count; j++)
			{
				array[j] = list[j].EnemyLastPosition;
			}
		}
		if (flag)
		{
			array[array.Length - 1] = this.BotOwner_0.BewareGrenade.GrenadeDangerPoint.DangerPoint;
		}
		Vector3 position = this.BotOwner_0.Transform.position;
		HashSet<Vector3> hashSet = new HashSet<Vector3>();
		foreach (Vector3 vector in array)
		{
			if ((vector - position).sqrMagnitude <= LocalBotSettingsProviderClass.Core.MAX_DANGER_CARE_DIST_SQRT)
			{
				hashSet.Add(vector);
			}
		}
		return hashSet;
	}

	// Token: 0x06001775 RID: 6005 RVA: 0x001859FC File Offset: 0x00183BFC
	public bool method_18()
	{
		return this.BotOwner_0.Settings.FileSettings.Boss.SANITAR_ONLY_FIGHT_COVERS;
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x002CA138 File Offset: 0x002C8338
	public CustomNavigationPoint FindPointNearBoss()
	{
		Vector3 vector = this.method_20();
		CoverSearchData coverSearchData = new CoverSearchData(vector, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 4f, 0f, CoverSearchType.distToToCenter, null, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.both, true, null, null, "Default");
		coverSearchData.SearchType = CoverSearchType.distToToCenter;
		coverSearchData.UseSelfFindPoint = false;
		coverSearchData.ArrayType = PointsArrayType.both;
		coverSearchData.UseLineCastToCover = false;
		coverSearchData.PointToBeClose = null;
		coverSearchData.shootType = CoverShootType.hide;
		coverSearchData.MinSDistToCarePos = (this.Bool_7 ? 256f : 1600f);
		CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, true);
		if (customNavigationPoint != null)
		{
			float sqrMagnitude = (vector - customNavigationPoint.Position).sqrMagnitude;
			if (sqrMagnitude > this.Float_35)
			{
				CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(vector, null, false, 1000);
				if (closestPoint != null)
				{
					sqrMagnitude = (vector - closestPoint.BasePosition).sqrMagnitude;
					if (sqrMagnitude > this.Float_35)
					{
						this.Float_36 = Time.time + 3f;
					}
					else
					{
						customNavigationPoint = closestPoint;
					}
				}
				else
				{
					this.Float_36 = Time.time + 3f;
					Debug.LogError(string.Format("Wrong dist to boss: {0}", Mathf.Sqrt(sqrMagnitude)));
				}
			}
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
		this.Bool_6 = false;
		return customNavigationPoint;
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x00185A18 File Offset: 0x00183C18
	public bool method_19()
	{
		return this.Float_36 < Time.time;
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x00185A27 File Offset: 0x00183C27
	public Vector3 method_20()
	{
		if (this.BotOwner_0.BotFollower.BossToFollow != null)
		{
			return this.BotOwner_0.BotFollower.BossToFollow.Position;
		}
		return this.BotOwner_0.Position;
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x002CA2D4 File Offset: 0x002C84D4
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return new AICoreActionEndStruct("LostEnemy", true);
		}
		if (this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (this.method_14())
		{
			return new AICoreActionEndStruct("ShootToSmoke", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x0600177A RID: 6010 RVA: 0x002CA354 File Offset: 0x002C8554
	public override AICoreActionEndStruct EndRunToEnemyZigZag()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return new AICoreActionEndStruct("LostEnemy", true);
		}
		if (this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x0600177B RID: 6011 RVA: 0x002CA3C0 File Offset: 0x002C85C0
	public bool method_21()
	{
		return this.BotOwner_0.BotsGroup.MembersCount > 1 && this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.CurrPosition.SqrDistance(this.BotOwner_0.Position) > 625f;
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x00185A5C File Offset: 0x00183C5C
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (this.method_14())
		{
			return new AICoreActionEndStruct("ShootToSmoke", true);
		}
		return new AICoreActionEndStruct("inFight", true);
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x002CA420 File Offset: 0x002C8620
	public bool method_22()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.TimeLastSeenReal + 8f < Time.time && this.Float_53 + 10f < Time.time;
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x002CA478 File Offset: 0x002C8678
	public override AICoreActionEndStruct EndAttackMoving()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("inCover", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			return new AICoreActionEndStruct("Spotted", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x002CA4E0 File Offset: 0x002C86E0
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.method_21() && this.method_22())
		{
			this.Float_32 = Time.time;
			return new AICoreActionEndStruct("need help", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			this.Float_32 = Time.time;
			return new AICoreActionEndStruct("!IsInCover", true);
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			this.Float_32 = Time.time;
			return new AICoreActionEndStruct("spotted", true);
		}
		if (this.method_30())
		{
			return this.AICoreActionEndStruct_1;
		}
		bool flag;
		if (!this.BotOwner_0.LookSensor.EnoughDistToShoot(out flag))
		{
			this.Float_32 = Time.time;
			BotMemoryClass memory = this.BotOwner_0.Memory;
			bool byHit = false;
			float? secToBeSpotted = new float?(32f);
			memory.Spotted(byHit, null, secToBeSpotted);
			this.Int_16++;
			return new AICoreActionEndStruct("EToShoot3", true);
		}
		if (!this.BotOwner_0.Memory.CurCustomCoverPoint.CanShootToTargetCast(this.BotOwner_0, this.BotOwner_0.Settings.FileSettings.Cover.DELTA_SEEN_FROM_COVE_LAST_POS))
		{
			this.Float_32 = Time.time;
			BotMemoryClass memory2 = this.BotOwner_0.Memory;
			bool byHit2 = false;
			float? secToBeSpotted = new float?(32f);
			memory2.Spotted(byHit2, null, secToBeSpotted);
			this.Int_16++;
			return new AICoreActionEndStruct("TargetCast2", true);
		}
		if (this.BotOwner_0.WeaponManager.Stationary.ShallEndShootFromCurrent())
		{
			this.Float_32 = Time.time;
			BotMemoryClass memory3 = this.BotOwner_0.Memory;
			bool byHit3 = false;
			float? secToBeSpotted = new float?(32f);
			memory3.Spotted(byHit3, null, secToBeSpotted);
			this.Int_16++;
			return new AICoreActionEndStruct("EndShoot1", true);
		}
		this.Int_16 = 0;
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x002CA6D0 File Offset: 0x002C88D0
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_23(string label)
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition) < 100f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, label, null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, label, null);
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x002CA730 File Offset: 0x002C8930
	public bool method_24()
	{
		return this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition) < 16f;
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x002CA780 File Offset: 0x002C8980
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return new AICoreActionEndStruct("LostEnemy", true);
		}
		if (this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (this.method_14())
		{
			return new AICoreActionEndStruct("ShootToSmoke", true);
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Position.SqrDistance(this.BotOwner_0.Memory.GoalEnemy.CurrPosition) < 100f)
		{
			return new AICoreActionEndStruct("enemyNear", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x00185A7D File Offset: 0x00183C7D
	public override AICoreActionEndStruct EndHeal()
	{
		return base.EndHeal();
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x002CA84C File Offset: 0x002C8A4C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.method_14())
		{
			return new AICoreActionEndStruct("ShootToSmoke", true);
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHoldTime", true);
		}
		if (this.method_21() && this.method_22())
		{
			return new AICoreActionEndStruct("need help", true);
		}
		if (!this.Bool_2 && this.method_29(this.Float_42))
		{
			return new AICoreActionEndStruct("WannaKill", true);
		}
		if (this.method_32())
		{
			this.Bool_8 = true;
			return new AICoreActionEndStruct("WUseStim", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || (goalEnemy.IsVisible && goalEnemy.CanShoot) || !this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("enemy", true);
		}
		if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
		{
			return new AICoreActionEndStruct("Distance", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001785 RID: 6021 RVA: 0x00185A85 File Offset: 0x00183C85
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("IsCome", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x002CA958 File Offset: 0x002C8B58
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		this.method_39(false);
		if (Time.time - this.Float_40 > this.Float_37)
		{
			if (goalEnemy != null)
			{
				bool flag = Time.time - goalEnemy.PersonalLastSeenTime > 3f;
			}
			if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace() || goalEnemy == null || !goalEnemy.CanShoot || goalEnemy.Distance < 1f || this.BotOwner_0.WeaponManager.Stationary.ShallEndShootFromCurrent())
			{
				return new AICoreActionEndStruct("DogFight", true);
			}
		}
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return new AICoreActionEndStruct("LoseTarget", true);
		}
		if (!this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("!IsVisible", true);
		}
		if (!this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!CanShoot", true);
		}
		if (this.BotOwner_0.Memory.LastDamageData != null && this.BotOwner_0.Memory.LastDamageData.TimeDamage + 0.1f > Time.time)
		{
			return new AICoreActionEndStruct("Damaged", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x002CAAA4 File Offset: 0x002C8CA4
	public bool method_25()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || Time.time - goalEnemy.TimeLastSeen > 8f;
	}

	// Token: 0x06001788 RID: 6024 RVA: 0x00185AAB File Offset: 0x00183CAB
	public void method_26(DamageInfoStruct arg1, EBodyPart arg2, float arg3)
	{
		if (this.Bool_13)
		{
			this.Float_52 = Time.time;
		}
	}

	// Token: 0x06001789 RID: 6025 RVA: 0x00185AC0 File Offset: 0x00183CC0
	public void method_27(BotOwner obj)
	{
		this.Bool_13 = false;
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x00185AC9 File Offset: 0x00183CC9
	public bool method_28()
	{
		return this.method_42(this.CustomNavigationPoint_0);
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x002CAADC File Offset: 0x002C8CDC
	public bool method_29(float period)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && Time.time - goalEnemy.TimeLastSeenReal < period;
	}

	// Token: 0x0600178C RID: 6028 RVA: 0x002CAB10 File Offset: 0x002C8D10
	public bool method_30()
	{
		if (this.Float_49 < Time.time)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null && !this.Bool_6 && goalEnemy.VisibleType != EEnemyPartVisibleType.Visible && Time.time - this.BotOwner_0.Memory.BotCurrentCoverInfo.ComeToCoverTime > 1f)
			{
				this.method_31();
				this.Bool_12 = false;
				return this.Bool_12;
			}
			this.Float_49 = Time.time + 0.5f;
			if (!this.method_41(this.BotOwner_0.Memory.CurCustomCoverPoint))
			{
				this.Int_14++;
				if (this.Int_14 >= this.Int_13)
				{
					this.method_31();
					this.Bool_12 = false;
				}
			}
			else
			{
				this.method_31();
				this.Bool_12 = true;
			}
		}
		return this.Bool_12;
	}

	// Token: 0x0600178D RID: 6029 RVA: 0x00185AD7 File Offset: 0x00183CD7
	public void method_31()
	{
		this.Int_13 = (this.Bool_7 ? GClass856.RandomInclude(4, 7) : GClass856.RandomInclude(8, 30));
		this.Int_14 = 0;
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x002CABF4 File Offset: 0x002C8DF4
	public bool method_32()
	{
		float num = Time.time - this.BotOwner_0.Medecine.Stimulators.LastEndUseTime;
		return this.Gclass440_0.CanStartUseStimulator() && (num > 3f && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 10f && this.BotOwner_0.Medecine.Stimulators.HaveSmt);
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x002CAC70 File Offset: 0x002C8E70
	public bool method_33(out Vector3 posToGo)
	{
		if (!this.BotOwner_0.BotFollower.HaveBoss || this.Gclass440_0.PointForBoss == null)
		{
			posToGo = Vector3.zero;
			return false;
		}
		Vector3 value = this.Gclass440_0.PointForBoss.Value;
		float y = 1f;
		Vector3 position = this.BotOwner_0.BotFollower.BossToFollow.Position;
		Vector3 vector = position + new Vector3(1f, y, 1f);
		Vector3 vector2 = position + new Vector3(-1f, y, 1f);
		Vector3 vector3 = position + new Vector3(-1f, y, -1f);
		Vector3 vector4 = position + new Vector3(1f, y, -1f);
		Vector3? vector5 = null;
		float num = float.MaxValue;
		Vector3[] array = new Vector3[]
		{
			vector,
			vector2,
			vector3,
			vector4
		};
		for (int i = 0; i < array.Length; i++)
		{
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(array[i], out navMeshHit, 2f, -1))
			{
				float magnitude = (navMeshHit.position - value).magnitude;
				if (magnitude < num)
				{
					vector5 = new Vector3?(navMeshHit.position);
					num = magnitude;
				}
			}
		}
		if (vector5 != null)
		{
			posToGo = vector5.Value;
			return true;
		}
		posToGo = Vector3.zero;
		return false;
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x002CAE00 File Offset: 0x002C9000
	public bool method_34()
	{
		if (this.Gclass440_0 == null)
		{
			return false;
		}
		Vector3? pointForBoss = this.Gclass440_0.PointForBoss;
		return pointForBoss != null && (pointForBoss.Value - this.BotOwner_0.Position).sqrMagnitude < 4f;
	}

	// Token: 0x06001791 RID: 6033 RVA: 0x00185AFF File Offset: 0x00183CFF
	public bool method_35()
	{
		return this.BotOwner_0.Medecine.FirstAid.Damaged;
	}

	// Token: 0x06001792 RID: 6034 RVA: 0x002CAE58 File Offset: 0x002C9058
	public bool method_36(out bool healByAnother, out bool isAmNearBoss)
	{
		if (this.Float_39 < Time.time)
		{
			this.Float_39 = Time.time + 5f;
			this.BotOwner_0.Medecine.FirstAid.CheckParts();
		}
		float num = Time.time - this.Float_38;
		isAmNearBoss = this.method_34();
		if (num > 3f && this.BotOwner_0.Medecine.FirstAid.Damaged)
		{
			float hpPercent = this.BotOwner_0.Medecine.FirstAid.GetHpPercent(EBodyPart.Chest);
			healByAnother = (hpPercent < 0.52f);
			if (this.DEBUG_ALWAYS_BAD_HEALTH)
			{
				healByAnother = true;
			}
			if (this.DEBUG_ALWAYS_NOASK_HEAL)
			{
				healByAnother = false;
			}
			float num2 = Time.time - this.Float_46;
			bool flag = !isAmNearBoss || num2 < 22f;
			if (this.BotOwner_0.Medecine.FirstAid.HaveSmth2Use)
			{
				if (!flag)
				{
					healByAnother = false;
				}
				return true;
			}
			if (healByAnother && flag)
			{
				return true;
			}
		}
		healByAnother = false;
		return false;
	}

	// Token: 0x06001793 RID: 6035 RVA: 0x002CAF4C File Offset: 0x002C914C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_37()
	{
		if (this.Boolean_0 && this.Gclass440_0 != null && !this.Gclass440_0.EnoughtHaveGoodCovers && this.method_42(this.CustomNavigationPoint_0))
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.HoldFor(1f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hold3", null);
			}
			if (this.BotOwner_0.Memory.GoalEnemy != null)
			{
				Vector3 currPosition = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
				this.FindPointForFight(true);
				if (this.CustomNavigationPoint_0 != null && currPosition.SqrDistance(this.CustomNavigationPoint_0.Position) > currPosition.SqrDistance(this.BotOwner_0.Position) - -49f)
				{
					if (this.method_13() && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfps3", null);
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "am", null);
				}
			}
			this.Float_8 = Time.time;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run3", null);
		}
		else
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (this.method_41(this.CustomNavigationPoint_0))
			{
				if (this.BotOwner_0.Memory.GoalEnemy != null)
				{
					Vector3 currPosition2 = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
					if (currPosition2.SqrDistance(this.CustomNavigationPoint_0.Position) > currPosition2.SqrDistance(this.BotOwner_0.Position) - -49f)
					{
						if (this.method_13() && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
						{
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfps4", null);
						}
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "am2", null);
					}
				}
				this.Float_8 = Time.time;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "CheckGoodFo", null);
			}
			if (goalEnemy.CanShoot && goalEnemy.IsVisible)
			{
				this.Float_40 = Time.time;
				this.Float_37 = 3f;
				this.BotOwner_0.BotLay.DelayPosibleLayFor(5f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "DelayPosibl", null);
			}
			this.method_38();
			if (this.Bool_5)
			{
				this.Bool_5 = false;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.lay, "Lay", null);
			}
			if (this.method_41(this.CustomNavigationPoint_0))
			{
				if (this.BotOwner_0.Memory.GoalEnemy != null)
				{
					Vector3 currPosition3 = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
					if (currPosition3.SqrDistance(this.CustomNavigationPoint_0.Position) > currPosition3.SqrDistance(this.BotOwner_0.Position) - -49f)
					{
						if (this.method_13() && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
						{
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfps5", null);
						}
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "am4", null);
					}
				}
				this.Float_8 = Time.time;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "CheckGoodFo", null);
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.HoldFor(2f);
			}
			if (this.BotOwner_0.Memory.GoalEnemy != null)
			{
				Vector3 currPosition4 = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
				if (currPosition4.SqrDistance(this.CustomNavigationPoint_0.Position) > currPosition4.SqrDistance(this.BotOwner_0.Position) - -49f)
				{
					if (this.method_13() && this.BotOwner_0.Memory.GoalEnemy.CanShoot && this.BotOwner_0.Memory.GoalEnemy.IsVisible)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "sfps6", null);
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "am4", null);
				}
			}
			this.Float_8 = Time.time;
			return this.method_23("!IsInCover");
		}
	}

	// Token: 0x06001794 RID: 6036 RVA: 0x00185B16 File Offset: 0x00183D16
	public void method_38()
	{
		if (this.Float_50 < Time.time)
		{
			this.Float_50 = Time.time + 0.5f;
			this.method_43();
		}
	}

	// Token: 0x06001795 RID: 6037 RVA: 0x002CB398 File Offset: 0x002C9598
	public void method_39(bool anyway = false)
	{
		if (this.Float_43 < Time.time || anyway)
		{
			this.Float_43 = Time.time + 3f;
			if (this.CustomNavigationPoint_0 == null || this.CustomNavigationPoint_0.IsSpotted)
			{
				this.method_43();
				return;
			}
			bool flag;
			if (this.method_35())
			{
				flag = this.method_42(this.CustomNavigationPoint_0);
			}
			else if (this.Bool_7 && !this.BotOwner_0.Boss.IamBoss)
			{
				flag = this.method_40();
			}
			else if (this.Boolean_0 && !this.Gclass440_0.EnoughtHaveGoodCovers)
			{
				flag = this.method_42(this.CustomNavigationPoint_0);
			}
			else
			{
				flag = this.method_41(this.CustomNavigationPoint_0);
			}
			if (!flag)
			{
				this.method_43();
			}
		}
	}

	// Token: 0x06001796 RID: 6038 RVA: 0x002CB460 File Offset: 0x002C9660
	public bool method_40()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || Time.time - goalEnemy.TimeLastSeen > 8f)
		{
			Vector3 b = this.method_20();
			return (this.BotOwner_0.Position - b).sqrMagnitude < this.Float_35;
		}
		return this.method_41(this.CustomNavigationPoint_0);
	}

	// Token: 0x06001797 RID: 6039 RVA: 0x002CB4D0 File Offset: 0x002C96D0
	public bool method_41(CustomNavigationPoint checkPoint)
	{
		if (checkPoint == null)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.Bool_6 = true;
			return true;
		}
		if (Time.time - goalEnemy.TimeLastSeen > this.Float_48)
		{
			return false;
		}
		bool flag = GClass369.CanShootToTarget(new ShootPointClass(goalEnemy.EnemyLastPositionReal + BotOwner.STAY_HEIGHT, 1f), checkPoint, this.BotOwner_0.LookSensor.Mask, false);
		if (flag)
		{
			this.Bool_6 = true;
		}
		return flag;
	}

	// Token: 0x06001798 RID: 6040 RVA: 0x002CB554 File Offset: 0x002C9754
	public bool method_42(CustomNavigationPoint pointOfSearch)
	{
		HashSet<Vector3> positionsIMustCare = this.CarePositions();
		return pointOfSearch.CanIHide(positionsIMustCare, 0f, true, true);
	}

	// Token: 0x06001799 RID: 6041 RVA: 0x002CB578 File Offset: 0x002C9778
	public void method_43()
	{
		this.Bool_5 = false;
		CustomNavigationPoint customNavigationPoint;
		if (this.method_35())
		{
			customNavigationPoint = this.FindPointForHeal();
		}
		else
		{
			customNavigationPoint = this.method_44();
		}
		if (customNavigationPoint != null && customNavigationPoint.Position.SqrDistance(this.BotOwner_0.Position) > 2500f)
		{
			this.Bool_5 = true;
		}
		this.CustomNavigationPoint_0 = customNavigationPoint;
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
	}

	// Token: 0x0600179A RID: 6042 RVA: 0x002CB5F0 File Offset: 0x002C97F0
	public override AICoreActionEndStruct EndSuppressFire()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			if (this.Float_51 + 8f > Time.time)
			{
				return this.AICoreActionEndStruct_1;
			}
			return new AICoreActionEndStruct("endSmokeShot", true);
		}
		else
		{
			if (this.Float_30 + 10f < Time.time)
			{
				return new AICoreActionEndStruct("endSuppress", true);
			}
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null && goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("CanShoot", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x0600179B RID: 6043 RVA: 0x002CB684 File Offset: 0x002C9884
	public CustomNavigationPoint method_44()
	{
		return this.FindPointForFight(false);
	}

	// Token: 0x0600179C RID: 6044 RVA: 0x002CB69C File Offset: 0x002C989C
	public override void Dispose()
	{
		this.BotOwner_0.HealAnotherTarget.OnHealAsked -= this.method_16;
		this.BotOwner_0.GetPlayer.BeingHitAction -= this.method_26;
		this.BotOwner_0.Medecine.FirstAid.OnStartApply -= this.method_15;
		this.BotOwner_0.Medecine.FirstAid.OnEndApply -= this.method_27;
		base.Dispose();
	}

	// Token: 0x040010E0 RID: 4320
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040010E1 RID: 4321
	[NonSerialized]
	public const float Float_3 = -1000f;

	// Token: 0x040010E2 RID: 4322
	[NonSerialized]
	public const float Float_4 = -1000f;

	// Token: 0x040010E3 RID: 4323
	[NonSerialized]
	public const float Float_5 = 32f;

	// Token: 0x040010E4 RID: 4324
	[NonSerialized]
	public const float Float_6 = 10f;

	// Token: 0x040010E5 RID: 4325
	[NonSerialized]
	public const float Float_7 = 2500f;

	// Token: 0x040010E6 RID: 4326
	[NonSerialized]
	public float Float_8;

	// Token: 0x040010E7 RID: 4327
	[NonSerialized]
	public const float Float_9 = 8f;

	// Token: 0x040010E8 RID: 4328
	[NonSerialized]
	public const int Int_1 = 20;

	// Token: 0x040010E9 RID: 4329
	[NonSerialized]
	public const int Int_2 = 6;

	// Token: 0x040010EA RID: 4330
	[NonSerialized]
	public const int Int_3 = 15;

	// Token: 0x040010EB RID: 4331
	[NonSerialized]
	public const int Int_4 = 8;

	// Token: 0x040010EC RID: 4332
	[NonSerialized]
	public const float Float_10 = 1600f;

	// Token: 0x040010ED RID: 4333
	[NonSerialized]
	public const float Float_11 = 256f;

	// Token: 0x040010EE RID: 4334
	[NonSerialized]
	public const float Float_12 = 1600f;

	// Token: 0x040010EF RID: 4335
	[NonSerialized]
	public const float Float_13 = 144f;

	// Token: 0x040010F0 RID: 4336
	[NonSerialized]
	public const float Float_14 = 100f;

	// Token: 0x040010F1 RID: 4337
	[NonSerialized]
	public const float Float_15 = 8f;

	// Token: 0x040010F2 RID: 4338
	[NonSerialized]
	public const float Float_16 = 3f;

	// Token: 0x040010F3 RID: 4339
	[NonSerialized]
	public const int Int_5 = 8;

	// Token: 0x040010F4 RID: 4340
	[NonSerialized]
	public const int Int_6 = 3;

	// Token: 0x040010F5 RID: 4341
	[NonSerialized]
	public const int Int_7 = 30;

	// Token: 0x040010F6 RID: 4342
	[NonSerialized]
	public const int Int_8 = 7;

	// Token: 0x040010F7 RID: 4343
	[NonSerialized]
	public const int Int_9 = 8;

	// Token: 0x040010F8 RID: 4344
	[NonSerialized]
	public const int Int_10 = 4;

	// Token: 0x040010F9 RID: 4345
	[NonSerialized]
	public const float Float_17 = 0.52f;

	// Token: 0x040010FA RID: 4346
	[NonSerialized]
	public const float Float_18 = 15f;

	// Token: 0x040010FB RID: 4347
	[NonSerialized]
	public const float Float_19 = 2f;

	// Token: 0x040010FC RID: 4348
	[NonSerialized]
	public const float Float_20 = 3f;

	// Token: 0x040010FD RID: 4349
	[NonSerialized]
	public const float Float_21 = 5f;

	// Token: 0x040010FE RID: 4350
	[NonSerialized]
	public const float Float_22 = 2f;

	// Token: 0x040010FF RID: 4351
	[NonSerialized]
	public const int Int_11 = 20;

	// Token: 0x04001100 RID: 4352
	[NonSerialized]
	public const float Float_23 = 0.5f;

	// Token: 0x04001101 RID: 4353
	[NonSerialized]
	public const float Float_24 = 5f;

	// Token: 0x04001102 RID: 4354
	[NonSerialized]
	public const float Float_25 = 3f;

	// Token: 0x04001103 RID: 4355
	[NonSerialized]
	public const float Float_26 = 22f;

	// Token: 0x04001104 RID: 4356
	[NonSerialized]
	public const float Float_27 = 3f;

	// Token: 0x04001105 RID: 4357
	[NonSerialized]
	public const float Float_28 = 10f;

	// Token: 0x04001106 RID: 4358
	[NonSerialized]
	public const float Float_29 = 4f;

	// Token: 0x04001107 RID: 4359
	[NonSerialized]
	public const int Int_12 = 2;

	// Token: 0x04001108 RID: 4360
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04001109 RID: 4361
	[NonSerialized]
	public float Float_30;

	// Token: 0x0400110A RID: 4362
	[NonSerialized]
	public float Float_31;

	// Token: 0x0400110B RID: 4363
	[NonSerialized]
	public float Float_32 = float.MaxValue;

	// Token: 0x0400110C RID: 4364
	[NonSerialized]
	public float Float_33 = -120f;

	// Token: 0x0400110D RID: 4365
	[NonSerialized]
	public float Float_34;

	// Token: 0x0400110E RID: 4366
	public bool DEBUG_ALWAYS_BAD_HEALTH;

	// Token: 0x0400110F RID: 4367
	public bool DEBUG_ALWAYS_NOASK_HEAL = true;

	// Token: 0x04001110 RID: 4368
	[NonSerialized]
	public float Float_35 = 100f;

	// Token: 0x04001111 RID: 4369
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001112 RID: 4370
	[NonSerialized]
	public GClass440 Gclass440_0;

	// Token: 0x04001113 RID: 4371
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04001114 RID: 4372
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x04001115 RID: 4373
	[NonSerialized]
	public float Float_36;

	// Token: 0x04001116 RID: 4374
	[NonSerialized]
	public float Float_37;

	// Token: 0x04001117 RID: 4375
	[NonSerialized]
	public int Int_13 = 10;

	// Token: 0x04001118 RID: 4376
	[NonSerialized]
	public float Float_38;

	// Token: 0x04001119 RID: 4377
	[NonSerialized]
	public float Float_39;

	// Token: 0x0400111A RID: 4378
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x0400111B RID: 4379
	[NonSerialized]
	public bool Bool_9;

	// Token: 0x0400111C RID: 4380
	[NonSerialized]
	public bool Bool_10;

	// Token: 0x0400111D RID: 4381
	[NonSerialized]
	public bool Bool_11;

	// Token: 0x0400111E RID: 4382
	[NonSerialized]
	public float Float_40;

	// Token: 0x0400111F RID: 4383
	[NonSerialized]
	public float Float_41;

	// Token: 0x04001120 RID: 4384
	[NonSerialized]
	public float Float_42 = 1.5f;

	// Token: 0x04001121 RID: 4385
	[NonSerialized]
	public float Float_43;

	// Token: 0x04001122 RID: 4386
	[NonSerialized]
	public float Float_44 = -1000f;

	// Token: 0x04001123 RID: 4387
	[NonSerialized]
	public float Float_45;

	// Token: 0x04001124 RID: 4388
	[NonSerialized]
	public float Float_46;

	// Token: 0x04001125 RID: 4389
	[NonSerialized]
	public float Float_47;

	// Token: 0x04001126 RID: 4390
	[NonSerialized]
	public float Float_48;

	// Token: 0x04001127 RID: 4391
	[NonSerialized]
	public bool Bool_12;

	// Token: 0x04001128 RID: 4392
	[NonSerialized]
	public float Float_49;

	// Token: 0x04001129 RID: 4393
	[NonSerialized]
	public int Int_14;

	// Token: 0x0400112A RID: 4394
	[NonSerialized]
	public float Float_50;

	// Token: 0x0400112B RID: 4395
	[NonSerialized]
	public int Int_15;

	// Token: 0x0400112C RID: 4396
	[NonSerialized]
	public float Float_51 = -100f;

	// Token: 0x0400112D RID: 4397
	[NonSerialized]
	public int Int_16;

	// Token: 0x0400112E RID: 4398
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>
	{
		"ZoneSanatorium1",
		"ZoneSanatorium2"
	};

	// Token: 0x0400112F RID: 4399
	[NonSerialized]
	public bool Bool_13;

	// Token: 0x04001130 RID: 4400
	[NonSerialized]
	public float Float_52;

	// Token: 0x04001131 RID: 4401
	[NonSerialized]
	public bool Bool_14;

	// Token: 0x04001132 RID: 4402
	[NonSerialized]
	public float Float_53;

	// Token: 0x04001133 RID: 4403
	[NonSerialized]
	public const float Float_54 = -49f;
}
