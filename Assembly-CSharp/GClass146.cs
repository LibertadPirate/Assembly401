using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000350 RID: 848
public abstract class GClass146 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004C5 RID: 1221
	// (get) Token: 0x06001B06 RID: 6918 RVA: 0x00188BD4 File Offset: 0x00186DD4
	public bool Boolean_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss.SANITAR_TWO_COVER_TACTIC;
		}
	}

	// Token: 0x06001B07 RID: 6919 RVA: 0x002DBFD8 File Offset: 0x002DA1D8
	public GClass146(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001B08 RID: 6920 RVA: 0x00188BF0 File Offset: 0x00186DF0
	public void method_13(BotOwner obj)
	{
		this.Bool_11 = true;
	}

	// Token: 0x06001B09 RID: 6921 RVA: 0x002DC038 File Offset: 0x002DA238
	public override void OnActivate()
	{
		this.BotOwner_0.GetPlayer.ActiveHealthController.DoPainKiller();
		this.Bool_5 = this.HashSet_0.Contains(this.BotOwner_0.BotsGroup.BotZone.NameZone);
		this.Float_37 = (this.Bool_5 ? 3f : 8f);
		this.BotOwner_0.Medecine.FirstAid.OnStartApply += this.method_13;
		this.BotOwner_0.Medecine.FirstAid.OnEndApply += this.method_19;
		this.BotOwner_0.GetPlayer.BeingHitAction += this.method_18;
	}

	// Token: 0x06001B0A RID: 6922 RVA: 0x00188BF9 File Offset: 0x00186DF9
	public void SetBossData(GInterface7 bossData)
	{
		this.Ginterface7_0 = bossData;
	}

	// Token: 0x06001B0B RID: 6923 RVA: 0x002DC0F8 File Offset: 0x002DA2F8
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		this.Bool_8 = false;
		if (this.Boolean_0 && !this.Ginterface7_0.EnoughtHaveGoodCovers && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "use2covers", null);
		}
		string text;
		bool bool_ = base.method_6(out text) && this.method_22();
		this.Bool_9 = bool_;
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "dog", null);
		}
		if (this.Bool_6 && this.method_24())
		{
			this.Bool_6 = false;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.healStimulators, "shallUseSti", null);
		}
		if (this.Bool_9)
		{
			if (this.BotOwner_0.Medecine.Using)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.healStimulators, "lastCheckCa", null);
			}
			bool flag;
			bool flag2;
			if (!this.method_28(out flag, out flag2))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "standart", null);
			}
			if (flag)
			{
				this.Bool_8 = true;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "healByAnoth", null);
			}
			this.Bool_7 = true;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "shallUseFir", null);
		}
		else
		{
			float num = Time.time - this.Float_34;
			this.Float_34 = Time.time;
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (num > 1f)
			{
				this.method_32(true);
			}
			if (goalEnemy.CanShoot && goalEnemy.IsVisible)
			{
				if (this.Boolean_0 && !this.Ginterface7_0.EnoughtHaveGoodCovers && Time.time - goalEnemy.LastChangeVisionTime < 3f)
				{
					this.Float_26 = 3f;
					this.Float_30 = Time.time;
					this.Ginterface7_0.SetFightPosition(true, this.BotOwner_0);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "SetFightPos", null);
				}
				if (Time.time - this.Float_40 < 5f)
				{
					this.Float_26 = 3f;
					this.Float_30 = Time.time;
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "isUnderHeal", null);
				}
				if (Time.time - goalEnemy.FirstTimeSeen < 2f)
				{
					this.Float_26 = 3f;
					this.Float_30 = Time.time;
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "FIRSTTIMESH", null);
				}
				if (Time.time - this.BotOwner_0.Memory.LeaveCoverTime < 3f && Time.time - this.BotOwner_0.Medecine.FirstAid.LastEndTime < 5f && goalEnemy.Distance < 20f)
				{
					this.Float_30 = Time.time;
					this.Float_26 = 8f;
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "shootFromPl", null);
				}
			}
			float num2 = Time.time - this.Float_27;
			bool flag3 = false;
			bool flag4;
			bool flag5;
			if (!this.BotOwner_0.Boss.IamBoss && this.method_28(out flag4, out flag5) && flag4)
			{
				if (flag5)
				{
					this.Ginterface7_0.WantAskHeal(this.BotOwner_0);
					this.BotOwner_0.HealingBySomebody.StartWait();
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "isAmNearBos", null);
				}
				flag3 = true;
			}
			Vector3 p;
			if ((this.Bool_8 || flag3) && !this.BotOwner_0.Boss.IamBoss && this.method_25(out p))
			{
				this.Float_35 = Time.time;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "TryGoBoss", new GClass30(p));
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				if (this.Bool_7)
				{
					this.Bool_7 = false;
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "shallUseFir", null);
				}
				if (this.Bool_6)
				{
					this.Bool_6 = false;
					this.Ginterface7_0.SomebodyUseStimulator();
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.healStimulators, "shallUseSti", null);
				}
				if (this.Bool_5 && !this.BotOwner_0.Boss.IamBoss && this.method_17())
				{
					Vector3 b = this.method_16();
					if ((this.BotOwner_0.Memory.CurCustomCoverPoint.Position - b).sqrMagnitude <= this.Float_24)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "sDistCloseB", null);
					}
					if (this.CustomNavigationPoint_0 != null && (this.CustomNavigationPoint_0.Position - b).sqrMagnitude <= this.Float_24)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "nextPosible", null);
					}
					this.method_32(false);
					this.HoldFor(1f);
					this.Float_25 = Time.time + 3f;
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "nextPosible", null);
				}
				else if (this.method_34(this.BotOwner_0.Memory.CurCustomCoverPoint))
				{
					if (num2 > 3f && this.BotOwner_0.Medecine.FirstAid.Damaged && this.BotOwner_0.Medecine.FirstAid.HaveSmth2Use)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "CheckGoodFo", null);
					}
					if (goalEnemy == null || !goalEnemy.CanShoot)
					{
						this.HoldFor(1f);
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "HoldFor", null);
					}
					if (this.Boolean_0 && !this.Ginterface7_0.EnoughtHaveGoodCovers)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "EnoughtHave", null);
					}
					float num3 = 5f;
					this.BotOwner_0.BotLay.DelayPosibleLayFor(num3);
					this.Float_30 = Time.time;
					this.Float_26 = num3;
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "periodWait", null);
				}
				else if (this.BotOwner_0.Medecine.FirstAid.Damaged && this.BotOwner_0.Medecine.FirstAid.HaveSmth2Use)
				{
					if (num2 > 3f)
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "HEALPERIODS", null);
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "HEALPERIODS", null);
				}
				else
				{
					if (this.method_21(this.Float_32))
					{
						return this.method_29(true);
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "WannaKill", null);
				}
			}
			else
			{
				if (this.method_27())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "IsDamaged", null);
				}
				if (this.method_21(this.Float_32))
				{
					return this.method_29(true);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "NDamaged", null);
			}
		}
	}

	// Token: 0x06001B0C RID: 6924 RVA: 0x002DC6FC File Offset: 0x002DA8FC
	public void ForceRecalcShootPos()
	{
		CustomNavigationPoint customNavigationPoint = this.FindPointForFight(false);
		bool flag = this.method_34(customNavigationPoint);
		this.Ginterface7_0.SetFightPosition(flag, this.BotOwner_0);
		if (flag)
		{
			this.CustomNavigationPoint_0 = customNavigationPoint;
		}
	}

	// Token: 0x06001B0D RID: 6925 RVA: 0x002DC738 File Offset: 0x002DA938
	public CustomNavigationPoint FindPointForStay()
	{
		ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		Vector3 currPosition = this.BotOwner_0.Memory.GoalEnemy.CurrPosition;
		int value = this.Bool_5 ? 6 : 14;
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
		this.Bool_4 = false;
		return coverPointMain;
	}

	// Token: 0x06001B0E RID: 6926 RVA: 0x002DC844 File Offset: 0x002DAA44
	public CustomNavigationPoint FindPointForHeal()
	{
		ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		int value = this.Bool_5 ? 8 : 15;
		PointsArrayType arrayType = this.method_14() ? PointsArrayType.covers : PointsArrayType.both;
		CoverSearchData coverSearchData = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, this.Bool_5 ? 256f : 1600f, 0f, CoverSearchType.distToBot, shoot2point, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.both, true, null, new int?(value), "Default");
		coverSearchData.SearchType = CoverSearchType.distToBot;
		coverSearchData.CenterPos = this.BotOwner_0.Position;
		coverSearchData.UseSelfFindPoint = false;
		coverSearchData.ArrayType = arrayType;
		coverSearchData.UseLineCastToCover = true;
		coverSearchData.PointToBeClose = null;
		coverSearchData.shootType = CoverShootType.hide;
		coverSearchData.MinSDistToCarePos = (this.Bool_5 ? 100f : 144f);
		CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, true);
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(coverPointMain, true);
		this.Bool_4 = false;
		return coverPointMain;
	}

	// Token: 0x06001B0F RID: 6927 RVA: 0x002DC97C File Offset: 0x002DAB7C
	public CustomNavigationPoint FindPointNearBoss()
	{
		Vector3 vector = this.method_16();
		CoverSearchData coverSearchData = new CoverSearchData(vector, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, 4f, 0f, CoverSearchType.distToToCenter, null, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.both, true, null, null, "Default");
		coverSearchData.SearchType = CoverSearchType.distToToCenter;
		coverSearchData.UseSelfFindPoint = false;
		coverSearchData.ArrayType = PointsArrayType.both;
		coverSearchData.UseLineCastToCover = false;
		coverSearchData.PointToBeClose = null;
		coverSearchData.shootType = CoverShootType.hide;
		coverSearchData.MinSDistToCarePos = (this.Bool_5 ? 256f : 900f);
		CustomNavigationPoint customNavigationPoint = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, true);
		if (customNavigationPoint != null)
		{
			float sqrMagnitude = (vector - customNavigationPoint.Position).sqrMagnitude;
			if (sqrMagnitude > this.Float_24)
			{
				CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(vector, null, false, 1000);
				if (closestPoint != null)
				{
					sqrMagnitude = (vector - closestPoint.BasePosition).sqrMagnitude;
					if (sqrMagnitude > this.Float_24)
					{
						this.Float_25 = Time.time + 3f;
					}
					else
					{
						customNavigationPoint = closestPoint;
					}
				}
				else
				{
					this.Float_25 = Time.time + 3f;
					Debug.LogError(string.Format("Wrong dist to boss: {0}", Mathf.Sqrt(sqrMagnitude)));
				}
			}
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(customNavigationPoint, true);
		this.Bool_4 = false;
		return customNavigationPoint;
	}

	// Token: 0x06001B10 RID: 6928
	public abstract CustomNavigationPoint FindPointForFight(bool checkCurrent);

	// Token: 0x06001B11 RID: 6929 RVA: 0x002DCB18 File Offset: 0x002DAD18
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

	// Token: 0x06001B12 RID: 6930 RVA: 0x00188C02 File Offset: 0x00186E02
	public bool method_14()
	{
		return this.BotOwner_0.Settings.FileSettings.Boss.SANITAR_ONLY_FIGHT_COVERS;
	}

	// Token: 0x06001B13 RID: 6931 RVA: 0x00188C1E File Offset: 0x00186E1E
	public bool method_15()
	{
		return this.Float_25 < Time.time;
	}

	// Token: 0x06001B14 RID: 6932 RVA: 0x00188C2D File Offset: 0x00186E2D
	public Vector3 method_16()
	{
		if (this.BotOwner_0.BotFollower.BossToFollow != null)
		{
			return this.BotOwner_0.BotFollower.BossToFollow.Position;
		}
		return this.BotOwner_0.Position;
	}

	// Token: 0x06001B15 RID: 6933 RVA: 0x002DCD2C File Offset: 0x002DAF2C
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (this.method_22())
		{
			return this.AICoreActionEndStruct_1;
		}
		bool flag;
		if (!this.BotOwner_0.LookSensor.EnoughDistToShoot(out flag))
		{
			return new AICoreActionEndStruct("EnoughDistToShoot", true);
		}
		if (!this.BotOwner_0.Memory.CurCustomCoverPoint.CanShootToTargetCast(this.BotOwner_0, this.BotOwner_0.Settings.FileSettings.Cover.DELTA_SEEN_FROM_COVE_LAST_POS))
		{
			return new AICoreActionEndStruct("CanShootToTargetCast", true);
		}
		if (this.BotOwner_0.WeaponManager.Stationary.ShallEndShootFromCurrent())
		{
			return new AICoreActionEndStruct("ShallEndShootFromCurrent", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B16 RID: 6934 RVA: 0x002DCDF4 File Offset: 0x002DAFF4
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (base.method_3())
		{
			return new AICoreActionEndStruct("dfStart", true);
		}
		bool isInCover = this.BotOwner_0.Memory.IsInCover;
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
		{
			this.method_32(false);
		}
		if (isInCover)
		{
			this.BotOwner_0.BotRun.EndMove();
			this.Float_29 = Time.time;
			return new AICoreActionEndStruct("shallEnd", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B17 RID: 6935 RVA: 0x00188C62 File Offset: 0x00186E62
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (!this.method_21(this.Float_32 + 1f))
		{
			return new AICoreActionEndStruct("!WannaKill", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x06001B18 RID: 6936 RVA: 0x002DCE88 File Offset: 0x002DB088
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHoldTime", true);
		}
		if (!this.Bool_2 && this.method_21(this.Float_32))
		{
			return new AICoreActionEndStruct("WannaKill", true);
		}
		bool flag;
		bool flag2;
		if (this.method_28(out flag, out flag2))
		{
			this.Bool_7 = true;
			return new AICoreActionEndStruct("WannaHeal", true);
		}
		if (this.method_24())
		{
			this.Bool_6 = true;
			return new AICoreActionEndStruct("WantUseStim", true);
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

	// Token: 0x06001B19 RID: 6937 RVA: 0x00188C8A File Offset: 0x00186E8A
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("IsCome", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B1A RID: 6938 RVA: 0x002DCF84 File Offset: 0x002DB184
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		if (Time.time - this.BotOwner_0.HealingBySomebody.StartWaitHeal < 2f)
		{
			return this.AICoreActionEndStruct_1;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		this.method_32(false);
		if (Time.time - this.Float_30 > this.Float_26)
		{
			bool flag = goalEnemy != null && Time.time - goalEnemy.PersonalLastSeenTime > 3f;
			bool flag2;
			bool flag3;
			if (this.method_28(out flag2, out flag3))
			{
				this.Bool_7 = true;
				return new AICoreActionEndStruct("WannaHeal", true);
			}
			if ((this.method_34(this.CustomNavigationPoint_0) || flag) && this.Ginterface7_0.EnoughtHaveGoodCovers)
			{
				return new AICoreActionEndStruct("enemyNoMatt", true);
			}
			if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace() || goalEnemy == null || !goalEnemy.CanShoot || goalEnemy.Distance < 1f || this.BotOwner_0.WeaponManager.Stationary.ShallEndShootFromCurrent())
			{
				return new AICoreActionEndStruct("DogFight", true);
			}
		}
		if (this.Boolean_0 && this.Ginterface7_0.EnoughtHaveGoodCovers && this.method_34(this.CustomNavigationPoint_0))
		{
			return new AICoreActionEndStruct("use2covers", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001B1B RID: 6939 RVA: 0x002DD0C8 File Offset: 0x002DB2C8
	public bool method_17()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || Time.time - goalEnemy.TimeLastSeen > 8f;
	}

	// Token: 0x06001B1C RID: 6940 RVA: 0x00188CB0 File Offset: 0x00186EB0
	public void method_18(DamageInfoStruct arg1, EBodyPart arg2, float arg3)
	{
		if (this.Bool_11)
		{
			this.Float_40 = Time.time;
		}
	}

	// Token: 0x06001B1D RID: 6941 RVA: 0x00188CC5 File Offset: 0x00186EC5
	public void method_19(BotOwner obj)
	{
		this.Bool_11 = false;
	}

	// Token: 0x06001B1E RID: 6942 RVA: 0x00188CCE File Offset: 0x00186ECE
	public bool method_20()
	{
		return this.method_35(this.CustomNavigationPoint_0);
	}

	// Token: 0x06001B1F RID: 6943 RVA: 0x002DD100 File Offset: 0x002DB300
	public bool method_21(float period)
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && Time.time - goalEnemy.TimeLastSeenReal < period;
	}

	// Token: 0x06001B20 RID: 6944 RVA: 0x002DD134 File Offset: 0x002DB334
	public bool method_22()
	{
		if (this.Float_38 < Time.time)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null && !this.Bool_4 && goalEnemy.VisibleType != EEnemyPartVisibleType.Visible && Time.time - this.BotOwner_0.Memory.BotCurrentCoverInfo.ComeToCoverTime > 1f)
			{
				this.method_23();
				this.Bool_10 = false;
				return this.Bool_10;
			}
			this.Float_38 = Time.time + 0.5f;
			if (!this.method_34(this.BotOwner_0.Memory.CurCustomCoverPoint))
			{
				this.Int_14++;
				if (this.Int_14 >= this.Int_13)
				{
					this.method_23();
					this.Bool_10 = false;
				}
			}
			else
			{
				this.method_23();
				this.Bool_10 = true;
			}
		}
		return this.Bool_10;
	}

	// Token: 0x06001B21 RID: 6945 RVA: 0x00188CDC File Offset: 0x00186EDC
	public void method_23()
	{
		this.Int_13 = (this.Bool_5 ? GClass856.RandomInclude(4, 7) : GClass856.RandomInclude(8, 30));
		this.Int_14 = 0;
	}

	// Token: 0x06001B22 RID: 6946 RVA: 0x002DD218 File Offset: 0x002DB418
	public bool method_24()
	{
		float num = Time.time - this.BotOwner_0.Medecine.Stimulators.LastEndUseTime;
		return this.Ginterface7_0.CanStartUseStimulator() && (num > 3f && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 10f && this.BotOwner_0.Medecine.Stimulators.HaveSmt);
	}

	// Token: 0x06001B23 RID: 6947 RVA: 0x002DD294 File Offset: 0x002DB494
	public bool method_25(out Vector3 posToGo)
	{
		if (!this.BotOwner_0.BotFollower.HaveBoss || this.Ginterface7_0.PointForBoss == null)
		{
			posToGo = Vector3.zero;
			return false;
		}
		Vector3 value = this.Ginterface7_0.PointForBoss.Value;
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

	// Token: 0x06001B24 RID: 6948 RVA: 0x002DD424 File Offset: 0x002DB624
	public bool method_26()
	{
		if (this.Ginterface7_0 == null)
		{
			return false;
		}
		Vector3? pointForBoss = this.Ginterface7_0.PointForBoss;
		return pointForBoss != null && (pointForBoss.Value - this.BotOwner_0.Position).sqrMagnitude < 4f;
	}

	// Token: 0x06001B25 RID: 6949 RVA: 0x00188D04 File Offset: 0x00186F04
	public bool method_27()
	{
		return this.BotOwner_0.Medecine.FirstAid.Damaged || this.Bool_7;
	}

	// Token: 0x06001B26 RID: 6950 RVA: 0x002DD47C File Offset: 0x002DB67C
	public bool method_28(out bool healByAnother, out bool isAmNearBoss)
	{
		if (this.Float_28 < Time.time)
		{
			this.Float_28 = Time.time + 5f;
			this.BotOwner_0.Medecine.FirstAid.CheckParts();
		}
		float num = Time.time - this.Float_27;
		isAmNearBoss = this.method_26();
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
			float num2 = Time.time - this.Float_35;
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

	// Token: 0x06001B27 RID: 6951 RVA: 0x002DD570 File Offset: 0x002DB770
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_29(bool wannaKill)
	{
		if (!wannaKill && this.Boolean_0 && !this.Ginterface7_0.EnoughtHaveGoodCovers && this.method_35(this.CustomNavigationPoint_0))
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.HoldFor(2f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hold3", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "run3", null);
		}
		else
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (this.method_34(this.CustomNavigationPoint_0))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "CheckGoodFo", null);
			}
			if (goalEnemy.CanShoot && goalEnemy.IsVisible)
			{
				this.Float_30 = Time.time;
				this.Float_26 = 3f;
				this.BotOwner_0.BotLay.DelayPosibleLayFor(5f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "DelayPosibl", null);
			}
			this.method_31();
			if (this.method_34(this.CustomNavigationPoint_0))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "CheckGoodFo", null);
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.HoldFor(2f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "HOLDBEFOREA", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "!IsInCover", null);
		}
	}

	// Token: 0x06001B28 RID: 6952 RVA: 0x002DD6C4 File Offset: 0x002DB8C4
	public void method_30()
	{
		CustomNavigationPoint customNavigationPoint_ = this.FindPointForStay();
		this.CustomNavigationPoint_0 = customNavigationPoint_;
	}

	// Token: 0x06001B29 RID: 6953 RVA: 0x00188D25 File Offset: 0x00186F25
	public void method_31()
	{
		if (this.Float_39 < Time.time)
		{
			this.Float_39 = Time.time + 0.5f;
			this.method_36();
		}
	}

	// Token: 0x06001B2A RID: 6954 RVA: 0x002DD6E0 File Offset: 0x002DB8E0
	public void method_32(bool anyway = false)
	{
		if (this.Float_33 < Time.time || anyway)
		{
			this.Float_33 = Time.time + 3f;
			if (this.CustomNavigationPoint_0 == null || this.CustomNavigationPoint_0.IsSpotted)
			{
				this.method_36();
				return;
			}
			bool flag;
			if (this.method_27())
			{
				flag = this.method_35(this.CustomNavigationPoint_0);
			}
			else if (this.Bool_5 && !this.BotOwner_0.Boss.IamBoss)
			{
				flag = this.method_33();
			}
			else if (this.Boolean_0 && !this.Ginterface7_0.EnoughtHaveGoodCovers)
			{
				flag = this.method_35(this.CustomNavigationPoint_0);
			}
			else
			{
				flag = this.method_34(this.CustomNavigationPoint_0);
			}
			if (!flag)
			{
				this.method_36();
			}
		}
	}

	// Token: 0x06001B2B RID: 6955 RVA: 0x002DD7A8 File Offset: 0x002DB9A8
	public bool method_33()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || Time.time - goalEnemy.TimeLastSeen > 8f)
		{
			Vector3 b = this.method_16();
			return (this.BotOwner_0.Position - b).sqrMagnitude < this.Float_24;
		}
		return this.method_34(this.CustomNavigationPoint_0);
	}

	// Token: 0x06001B2C RID: 6956 RVA: 0x002DD818 File Offset: 0x002DBA18
	public bool method_34(CustomNavigationPoint checkPoint)
	{
		if (checkPoint == null)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.Bool_4 = true;
			return true;
		}
		if (Time.time - goalEnemy.TimeLastSeen > this.Float_37)
		{
			return false;
		}
		bool flag = GClass369.CanShootToTarget(new ShootPointClass(goalEnemy.EnemyLastPositionReal + BotOwner.STAY_HEIGHT, 1f), checkPoint, this.BotOwner_0.LookSensor.Mask, false);
		if (flag)
		{
			this.Bool_4 = true;
		}
		return flag;
	}

	// Token: 0x06001B2D RID: 6957 RVA: 0x002DD89C File Offset: 0x002DBA9C
	public bool method_35(CustomNavigationPoint pointOfSearch)
	{
		HashSet<Vector3> positionsIMustCare = this.CarePositions();
		return pointOfSearch.CanIHide(positionsIMustCare, 0f, true, true);
	}

	// Token: 0x06001B2E RID: 6958 RVA: 0x002DD8C0 File Offset: 0x002DBAC0
	public void method_36()
	{
		CustomNavigationPoint customNavigationPoint_;
		if (this.method_27())
		{
			customNavigationPoint_ = this.FindPointForHeal();
		}
		else if (this.Bool_5 && !this.BotOwner_0.Boss.IamBoss)
		{
			if (this.method_17())
			{
				customNavigationPoint_ = this.FindPointNearBoss();
			}
			else
			{
				customNavigationPoint_ = this.method_37();
			}
		}
		else
		{
			customNavigationPoint_ = this.method_37();
		}
		this.CustomNavigationPoint_0 = customNavigationPoint_;
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
	}

	// Token: 0x06001B2F RID: 6959 RVA: 0x002DD93C File Offset: 0x002DBB3C
	public CustomNavigationPoint method_37()
	{
		if (!this.Boolean_0)
		{
			return this.FindPointForFight(false);
		}
		if (this.Ginterface7_0 != null)
		{
			CustomNavigationPoint customNavigationPoint = this.FindPointForFight(false);
			bool b = this.method_34(customNavigationPoint);
			this.Ginterface7_0.SetFightPosition(b, this.BotOwner_0);
			return customNavigationPoint;
		}
		return this.FindPointForHeal();
	}

	// Token: 0x06001B30 RID: 6960 RVA: 0x002DD98C File Offset: 0x002DBB8C
	public override void Dispose()
	{
		this.BotOwner_0.GetPlayer.BeingHitAction -= this.method_18;
		this.BotOwner_0.Medecine.FirstAid.OnStartApply -= this.method_13;
		this.BotOwner_0.Medecine.FirstAid.OnEndApply -= this.method_19;
		base.Dispose();
	}

	// Token: 0x04001278 RID: 4728
	[NonSerialized]
	public const float Float_3 = 8f;

	// Token: 0x04001279 RID: 4729
	[NonSerialized]
	public const int Int_1 = 14;

	// Token: 0x0400127A RID: 4730
	[NonSerialized]
	public const int Int_2 = 6;

	// Token: 0x0400127B RID: 4731
	[NonSerialized]
	public const int Int_3 = 15;

	// Token: 0x0400127C RID: 4732
	[NonSerialized]
	public const int Int_4 = 8;

	// Token: 0x0400127D RID: 4733
	[NonSerialized]
	public const float Float_4 = 900f;

	// Token: 0x0400127E RID: 4734
	[NonSerialized]
	public const float Float_5 = 256f;

	// Token: 0x0400127F RID: 4735
	[NonSerialized]
	public const float Float_6 = 1600f;

	// Token: 0x04001280 RID: 4736
	[NonSerialized]
	public const float Float_7 = 144f;

	// Token: 0x04001281 RID: 4737
	[NonSerialized]
	public const float Float_8 = 100f;

	// Token: 0x04001282 RID: 4738
	[NonSerialized]
	public const float Float_9 = 8f;

	// Token: 0x04001283 RID: 4739
	[NonSerialized]
	public const float Float_10 = 3f;

	// Token: 0x04001284 RID: 4740
	[NonSerialized]
	public const int Int_5 = 8;

	// Token: 0x04001285 RID: 4741
	[NonSerialized]
	public const int Int_6 = 3;

	// Token: 0x04001286 RID: 4742
	[NonSerialized]
	public const int Int_7 = 30;

	// Token: 0x04001287 RID: 4743
	[NonSerialized]
	public const int Int_8 = 7;

	// Token: 0x04001288 RID: 4744
	[NonSerialized]
	public const int Int_9 = 8;

	// Token: 0x04001289 RID: 4745
	[NonSerialized]
	public const int Int_10 = 4;

	// Token: 0x0400128A RID: 4746
	[NonSerialized]
	public const float Float_11 = 0.52f;

	// Token: 0x0400128B RID: 4747
	[NonSerialized]
	public const float Float_12 = 15f;

	// Token: 0x0400128C RID: 4748
	[NonSerialized]
	public const float Float_13 = 2f;

	// Token: 0x0400128D RID: 4749
	[NonSerialized]
	public const float Float_14 = 3f;

	// Token: 0x0400128E RID: 4750
	[NonSerialized]
	public const float Float_15 = 5f;

	// Token: 0x0400128F RID: 4751
	[NonSerialized]
	public const float Float_16 = 2f;

	// Token: 0x04001290 RID: 4752
	[NonSerialized]
	public const int Int_11 = 20;

	// Token: 0x04001291 RID: 4753
	[NonSerialized]
	public const float Float_17 = 0.5f;

	// Token: 0x04001292 RID: 4754
	[NonSerialized]
	public const float Float_18 = 5f;

	// Token: 0x04001293 RID: 4755
	[NonSerialized]
	public const float Float_19 = 3f;

	// Token: 0x04001294 RID: 4756
	[NonSerialized]
	public const float Float_20 = 22f;

	// Token: 0x04001295 RID: 4757
	[NonSerialized]
	public const float Float_21 = 3f;

	// Token: 0x04001296 RID: 4758
	[NonSerialized]
	public const float Float_22 = 10f;

	// Token: 0x04001297 RID: 4759
	[NonSerialized]
	public const float Float_23 = 4f;

	// Token: 0x04001298 RID: 4760
	[NonSerialized]
	public const int Int_12 = 2;

	// Token: 0x04001299 RID: 4761
	public bool DEBUG_ALWAYS_BAD_HEALTH;

	// Token: 0x0400129A RID: 4762
	public bool DEBUG_ALWAYS_NOASK_HEAL = true;

	// Token: 0x0400129B RID: 4763
	[NonSerialized]
	public float Float_24 = 100f;

	// Token: 0x0400129C RID: 4764
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400129D RID: 4765
	[NonSerialized]
	public GInterface7 Ginterface7_0;

	// Token: 0x0400129E RID: 4766
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400129F RID: 4767
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x040012A0 RID: 4768
	[NonSerialized]
	public float Float_25;

	// Token: 0x040012A1 RID: 4769
	[NonSerialized]
	public float Float_26;

	// Token: 0x040012A2 RID: 4770
	[NonSerialized]
	public int Int_13 = 10;

	// Token: 0x040012A3 RID: 4771
	[NonSerialized]
	public float Float_27;

	// Token: 0x040012A4 RID: 4772
	[NonSerialized]
	public float Float_28;

	// Token: 0x040012A5 RID: 4773
	[NonSerialized]
	public float Float_29;

	// Token: 0x040012A6 RID: 4774
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x040012A7 RID: 4775
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x040012A8 RID: 4776
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x040012A9 RID: 4777
	[NonSerialized]
	public bool Bool_9;

	// Token: 0x040012AA RID: 4778
	[NonSerialized]
	public float Float_30;

	// Token: 0x040012AB RID: 4779
	[NonSerialized]
	public float Float_31;

	// Token: 0x040012AC RID: 4780
	[NonSerialized]
	public float Float_32 = 1.5f;

	// Token: 0x040012AD RID: 4781
	[NonSerialized]
	public float Float_33;

	// Token: 0x040012AE RID: 4782
	[NonSerialized]
	public float Float_34;

	// Token: 0x040012AF RID: 4783
	[NonSerialized]
	public float Float_35;

	// Token: 0x040012B0 RID: 4784
	[NonSerialized]
	public float Float_36;

	// Token: 0x040012B1 RID: 4785
	[NonSerialized]
	public float Float_37;

	// Token: 0x040012B2 RID: 4786
	[NonSerialized]
	public bool Bool_10;

	// Token: 0x040012B3 RID: 4787
	[NonSerialized]
	public float Float_38;

	// Token: 0x040012B4 RID: 4788
	[NonSerialized]
	public int Int_14;

	// Token: 0x040012B5 RID: 4789
	[NonSerialized]
	public float Float_39;

	// Token: 0x040012B6 RID: 4790
	[NonSerialized]
	public int Int_15;

	// Token: 0x040012B7 RID: 4791
	[NonSerialized]
	public HashSet<string> HashSet_0 = new HashSet<string>
	{
		"ZoneSanatorium1",
		"ZoneSanatorium2"
	};

	// Token: 0x040012B8 RID: 4792
	[NonSerialized]
	public bool Bool_11;

	// Token: 0x040012B9 RID: 4793
	[NonSerialized]
	public float Float_40;
}
