using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200035B RID: 859
public class GClass156 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004CA RID: 1226
	// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x0018930C File Offset: 0x0018750C
	public float Single_0
	{
		get
		{
			return 15f;
		}
	}

	// Token: 0x170004CB RID: 1227
	// (get) Token: 0x06001BA8 RID: 7080 RVA: 0x00189313 File Offset: 0x00187513
	public float Single_1
	{
		get
		{
			return 30f;
		}
	}

	// Token: 0x170004CC RID: 1228
	// (get) Token: 0x06001BA9 RID: 7081 RVA: 0x0018931A File Offset: 0x0018751A
	public BotGlobalsBossSettings BotGlobalsBossSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Boss;
		}
	}

	// Token: 0x06001BAA RID: 7082 RVA: 0x00189331 File Offset: 0x00187531
	public GClass156(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001BAB RID: 7083 RVA: 0x00189346 File Offset: 0x00187546
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy;
	}

	// Token: 0x06001BAC RID: 7084 RVA: 0x00189358 File Offset: 0x00187558
	public override string Name()
	{
		return "KillaAgro";
	}

	// Token: 0x06001BAD RID: 7085 RVA: 0x002DF99C File Offset: 0x002DDB9C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "df1", null);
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
			this.method_15();
			if (base.method_12(1f))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "getHit1", null);
			}
			if (goalEnemy.Distance > this.Single_1)
			{
				if (goalEnemy.IsVisible && goalEnemy.CanShoot)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "vbhj67", null);
				}
				if (this.method_13())
				{
					this.HoldFor(5f);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "waitEne", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "GoTGC", null);
			}
			else if (goalEnemy.Distance < this.Single_1)
			{
				if (goalEnemy.Distance < this.Single_0)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "matk", null);
				}
				if (this.CustomNavigationPoint_0 == null)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "m7atk", null);
				}
				if (this.BotOwner_0.Memory.IsInCover)
				{
					if (Time.time - this.BotOwner_0.Memory.ComeToCoverTime <= 5f)
					{
						this.HoldFor(5f);
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "hf65", null);
					}
					this.BotOwner_0.Memory.Spotted(false, null, null);
				}
				this.BotOwner_0.Memory.SetCoverPoints(this.CustomNavigationPoint_0, "");
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCoverZigZag, "getCls", null);
			}
			else
			{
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
		}
	}

	// Token: 0x06001BAE RID: 7086 RVA: 0x002DFBF0 File Offset: 0x002DDDF0
	public bool method_13()
	{
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || Vector3.Dot(this.BotOwner_0.Memory.CurCustomCoverPoint.ToWallVector, goalEnemy.Direction) > 0f;
	}

	// Token: 0x06001BAF RID: 7087 RVA: 0x002DFC50 File Offset: 0x002DDE50
	public CoverSearchData method_14()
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

	// Token: 0x06001BB0 RID: 7088 RVA: 0x002DFD24 File Offset: 0x002DDF24
	public void method_15()
	{
		if (this.Float_9 < Time.time)
		{
			CoverSearchData coverSearchData = this.method_14();
			ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
			this.Float_9 = 1f + Time.time;
			this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, false);
			if (this.CustomNavigationPoint_0 != null)
			{
				float magnitude = (this.CustomNavigationPoint_0.Position - shootPointClass.Point).magnitude;
				if ((this.BotOwner_0.Position - shootPointClass.Point).magnitude - 1f < magnitude)
				{
					coverSearchData.shootType = CoverShootType.hide;
					this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, false);
					if (this.CustomNavigationPoint_0 != null)
					{
						magnitude = (this.CustomNavigationPoint_0.Position - shootPointClass.Point).magnitude;
						if ((this.BotOwner_0.Position - shootPointClass.Point).magnitude < magnitude)
						{
							this.CustomNavigationPoint_0 = null;
						}
					}
				}
			}
		}
	}

	// Token: 0x06001BB1 RID: 7089 RVA: 0x002DFE48 File Offset: 0x002DE048
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			data = new CoverSearchData(data.CenterPos, data.Bot, CoverShootType.hide, data.MaxDistSqr, 0f, CoverSearchType.distToBot, data.Shoot2Point, null, null, data.CheckShootHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
			return base.FindPoint(data, p, checkCurrent);
		}
		if (!this.Bool_4)
		{
			if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.IsSpotted && this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id))
			{
				return this.CustomNavigationPoint_0;
			}
		}
		else
		{
			this.Bool_4 = false;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001BB2 RID: 7090 RVA: 0x002DFF40 File Offset: 0x002DE140
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("eexts", true);
		}
		if (base.method_12(1f))
		{
			return new AICoreActionEndStruct("get hit", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001BB3 RID: 7091 RVA: 0x002DFFB8 File Offset: 0x002DE1B8
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionEndStruct("5h54", true);
		}
		if (this.method_19())
		{
			return new AICoreActionEndStruct("WantFinishP", true);
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return new AICoreActionEndStruct("isCome", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x06001BB4 RID: 7092 RVA: 0x0018935F File Offset: 0x0018755F
	public override AICoreActionEndStruct EndDogFight()
	{
		return base.EndDogFight();
	}

	// Token: 0x06001BB5 RID: 7093 RVA: 0x002E0038 File Offset: 0x002DE238
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionEndStruct("87oldfs", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001BB6 RID: 7094 RVA: 0x00189367 File Offset: 0x00187567
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionEndStruct("df54", true);
		}
		if (this.method_19())
		{
			return new AICoreActionEndStruct("WantFinishP", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x06001BB7 RID: 7095 RVA: 0x002E0088 File Offset: 0x002DE288
	public override AICoreActionEndStruct EndAttackMoving()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = false;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemyisnull", true);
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

	// Token: 0x06001BB8 RID: 7096 RVA: 0x002E0120 File Offset: 0x002DE320
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("enemyNull", true);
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
		}
		else if (this.BotOwner_0.Memory.IsInCover && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 5f)
		{
			return new AICoreActionEndStruct("holdLong", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001BB9 RID: 7097 RVA: 0x001893A1 File Offset: 0x001875A1
	public override AICoreActionEndStruct EndSuppressGrenade()
	{
		return base.EndSuppressGrenade();
	}

	// Token: 0x06001BBA RID: 7098 RVA: 0x001893A9 File Offset: 0x001875A9
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		return base.EndShootFromPlace();
	}

	// Token: 0x06001BBB RID: 7099 RVA: 0x001893B1 File Offset: 0x001875B1
	public override AICoreActionEndStruct EndShootFromCover()
	{
		return base.EndShootFromCover();
	}

	// Token: 0x06001BBC RID: 7100 RVA: 0x001893B9 File Offset: 0x001875B9
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001BBD RID: 7101 RVA: 0x002E0200 File Offset: 0x002DE400
	public bool method_16()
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

	// Token: 0x06001BBE RID: 7102 RVA: 0x001893C1 File Offset: 0x001875C1
	public bool method_17(EnemyInfo enemy)
	{
		return enemy != null && (enemy.IsSuppressed() || this.Float_5 + 7f > Time.time);
	}

	// Token: 0x06001BBF RID: 7103 RVA: 0x002E027C File Offset: 0x002DE47C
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

	// Token: 0x06001BC0 RID: 7104 RVA: 0x002E02D0 File Offset: 0x002DE4D0
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_18()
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

	// Token: 0x06001BC1 RID: 7105 RVA: 0x001893E5 File Offset: 0x001875E5
	public bool method_19()
	{
		if (Time.time - this.BotOwner_0.Memory.LastEnemyTimeSeen > 20f)
		{
			this.BotOwner_0.Memory.GoalEnemy = null;
			return true;
		}
		return false;
	}

	// Token: 0x06001BC2 RID: 7106 RVA: 0x002E03E8 File Offset: 0x002DE5E8
	public bool method_20()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && !goalEnemy.IsVisible && !goalEnemy.CanShoot && goalEnemy.Distance >= this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST && (!this.method_16() && goalEnemy.ShallISuppress());
	}

	// Token: 0x04001311 RID: 4881
	[NonSerialized]
	public const float Float_3 = 20f;

	// Token: 0x04001312 RID: 4882
	[NonSerialized]
	public const float Float_4 = 7f;

	// Token: 0x04001313 RID: 4883
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001314 RID: 4884
	[NonSerialized]
	public List<EnemyInfo> List_0 = new List<EnemyInfo>();

	// Token: 0x04001315 RID: 4885
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001316 RID: 4886
	[NonSerialized]
	public GClass412 Gclass412_0;

	// Token: 0x04001317 RID: 4887
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001318 RID: 4888
	[NonSerialized]
	public int Int_1;

	// Token: 0x04001319 RID: 4889
	[NonSerialized]
	public float Float_6;

	// Token: 0x0400131A RID: 4890
	[NonSerialized]
	public float Float_7;

	// Token: 0x0400131B RID: 4891
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400131C RID: 4892
	[NonSerialized]
	public float Float_8;

	// Token: 0x0400131D RID: 4893
	[NonSerialized]
	public float Float_9;
}
