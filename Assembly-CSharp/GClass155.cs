using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000359 RID: 857
public class GClass155 : GClass150
{
	// Token: 0x170004C8 RID: 1224
	// (get) Token: 0x06001B8E RID: 7054 RVA: 0x001891CE File Offset: 0x001873CE
	// (set) Token: 0x06001B8F RID: 7055 RVA: 0x001891D6 File Offset: 0x001873D6
	public CustomNavigationPoint PointToShoot { get; set; }

	// Token: 0x170004C9 RID: 1225
	// (get) Token: 0x06001B90 RID: 7056 RVA: 0x001891DF File Offset: 0x001873DF
	// (set) Token: 0x06001B91 RID: 7057 RVA: 0x001891E7 File Offset: 0x001873E7
	public bool HaveCoverToShoot { get; set; }

	// Token: 0x06001B92 RID: 7058 RVA: 0x001891F0 File Offset: 0x001873F0
	public GClass155(BotOwner bot, int priority, GClass360 strategy) : base(bot, priority)
	{
		this.Gclass360_0 = strategy;
	}

	// Token: 0x06001B93 RID: 7059 RVA: 0x00189213 File Offset: 0x00187413
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && this.method_14();
	}

	// Token: 0x06001B94 RID: 7060 RVA: 0x00189234 File Offset: 0x00187434
	public override string Name()
	{
		return this.String_2;
	}

	// Token: 0x06001B95 RID: 7061 RVA: 0x0018923C File Offset: 0x0018743C
	public override void OnActivate()
	{
		base.OnActivate();
	}

	// Token: 0x06001B96 RID: 7062 RVA: 0x00189244 File Offset: 0x00187444
	public void SetInside(bool isInside)
	{
		this.Bool_5 = isInside;
		this.String_2 = (this.Bool_5 ? "SupShootSect_IN" : "SupShootSect_OUT");
	}

	// Token: 0x06001B97 RID: 7063 RVA: 0x00189267 File Offset: 0x00187467
	public void SetDelay(float delay)
	{
		this.Bool_4 = true;
		this.Float_5 = Time.time + delay;
	}

	// Token: 0x06001B98 RID: 7064 RVA: 0x002DF618 File Offset: 0x002DD818
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		this.method_13();
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "enemynull", null);
		}
		if (goalEnemy.Distance < 5f && this.Gclass448_0.CanChangeToMeleeFromSupport() && this.Gclass360_0.CanRunToEnemyWithShortPath())
		{
			this.Gclass448_0.ChangeToMeleeFromSUpport();
			if (this.Gclass360_0.TryChangeToMelee())
			{
				this.Gclass360_0.ReturnToSupportShoot(20f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.oneMeleeAttack, "ReturnSuppo", null);
			}
		}
		if (this.method_14())
		{
			if (this.HaveCoverToShoot)
			{
				if (goalEnemy.Distance > 30f)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "DistEnemyCa", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "DistEnemyCa", null);
			}
			else if (this.Bool_5)
			{
				if (goalEnemy.CanShoot)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "canshootnow", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "can'tshoot", null);
			}
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "last", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "last", null);
	}

	// Token: 0x06001B99 RID: 7065 RVA: 0x002DF758 File Offset: 0x002DD958
	public CustomNavigationPoint FollowerCheckData()
	{
		Vector3 position = this.BotOwner_0.Position;
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		CoverShootType shootType = CoverShootType.shoot;
		if (shootPointClass == null)
		{
			shootType = CoverShootType.hide;
		}
		CoverSearchData data = new CoverSearchData(position, this.BotOwner_0.CoverSearchInfo, shootType, 4f, 0f, CoverSearchType.distToBot, shootPointClass, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, false, null, new int?(15), "Default");
		return this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
	}

	// Token: 0x06001B9A RID: 7066 RVA: 0x0018927D File Offset: 0x0018747D
	public void SetBoss(GClass448 sectantPriest)
	{
		this.Gclass448_0 = sectantPriest;
	}

	// Token: 0x06001B9B RID: 7067 RVA: 0x00189286 File Offset: 0x00187486
	public void SetCorePosition(Vector3 corePoint)
	{
		this.Vector3_0 = corePoint;
	}

	// Token: 0x06001B9C RID: 7068 RVA: 0x002DF7F0 File Offset: 0x002DD9F0
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (!this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.CanSprintPlayer && (this.BotOwner_0.Memory.CurCustomCoverPoint == null || !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted))
		{
			return this.AICoreActionEndStruct_1;
		}
		this.BotOwner_0.BotRun.EndMove();
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001B9D RID: 7069 RVA: 0x0018928F File Offset: 0x0018748F
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001B9E RID: 7070 RVA: 0x002DF864 File Offset: 0x002DDA64
	public void method_13()
	{
		if (this.Float_4 < Time.time)
		{
			this.Float_4 = 1f + Time.time;
			this.PointToShoot = this.FollowerCheckData();
			bool flag;
			if (flag = (this.PointToShoot != null && this.PointToShoot.CanIShootToEnemy))
			{
				if (this.Bool_6)
				{
					float sqrMagnitude = (this.PointToShoot.Position - this.BotOwner_0.Position).sqrMagnitude;
					this.HaveCoverToShoot = (sqrMagnitude < 900f);
				}
				else
				{
					this.HaveCoverToShoot = true;
				}
			}
			else
			{
				this.HaveCoverToShoot = false;
			}
			if (this.HaveCoverToShoot && flag)
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.PointToShoot, true);
			}
		}
	}

	// Token: 0x06001B9F RID: 7071 RVA: 0x002DF92C File Offset: 0x002DDB2C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.method_14())
		{
			this.method_13();
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (this.HaveCoverToShoot)
			{
				if (goalEnemy != null && Time.time - goalEnemy.TimeLastSeen < 4f)
				{
					return new AICoreActionEndStruct("HaveCoverSh", true);
				}
			}
			else if (this.Bool_5)
			{
				return new AICoreActionEndStruct("isInsidenoc", true);
			}
		}
		return base.EndHoldPosition();
	}

	// Token: 0x06001BA0 RID: 7072 RVA: 0x00189297 File Offset: 0x00187497
	public bool method_14()
	{
		return this.Bool_4 && Time.time > this.Float_5;
	}

	// Token: 0x06001BA1 RID: 7073 RVA: 0x001892B0 File Offset: 0x001874B0
	public override void Dispose()
	{
		base.Dispose();
	}

	// Token: 0x04001301 RID: 4865
	public const float DIST_CHANGE_TO_MEELE_FROM_FIRE = 5f;

	// Token: 0x04001302 RID: 4866
	public const float PERIOD_SEEN_TOATTACK = 4f;

	// Token: 0x04001303 RID: 4867
	[NonSerialized]
	public const string String_0 = "SupShootSect_IN";

	// Token: 0x04001304 RID: 4868
	[NonSerialized]
	public const string String_1 = "SupShootSect_OUT";

	// Token: 0x04001305 RID: 4869
	[NonSerialized]
	public const float Float_3 = 30f;

	// Token: 0x04001306 RID: 4870
	[NonSerialized]
	public GClass448 Gclass448_0;

	// Token: 0x04001307 RID: 4871
	[NonSerialized]
	public float Float_4;

	// Token: 0x04001308 RID: 4872
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001309 RID: 4873
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400130A RID: 4874
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400130B RID: 4875
	[NonSerialized]
	public string String_2 = "SupShootSect_IN";

	// Token: 0x0400130C RID: 4876
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400130D RID: 4877
	[NonSerialized]
	public GClass360 Gclass360_0;

	// Token: 0x0400130E RID: 4878
	[NonSerialized]
	public bool Bool_6 = true;

	// Token: 0x0400130F RID: 4879
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001310 RID: 4880
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_7;
}
