using System;
using EFT;
using UnityEngine;

// Token: 0x02000331 RID: 817
public class GClass115 : GClass108
{
	// Token: 0x0600196A RID: 6506 RVA: 0x00186FEC File Offset: 0x001851EC
	public GClass115(BotOwner bot, int priority, float distToAttack) : base(bot, priority)
	{
		this.Gclass453_0 = new GClass453<GClass441>(bot);
		this.Gclass453_0.FindBoss(null);
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x002D38F0 File Offset: 0x002D1AF0
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && Time.time - this.BotOwner_0.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal <= 5f && (!this.Bool_4 || (this.Gclass453_0.BossLogic != null && this.Gclass453_0.BossLogic.AssaultCanKill));
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x002D3968 File Offset: 0x002D1B68
	public void method_16()
	{
		if (this.Float_7 > Time.time)
		{
			return;
		}
		float num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
		if (this.BotOwner_0.Memory.IsInCover && num < 2f)
		{
			return;
		}
		CoverSearchData coverSearchData = this.method_17();
		coverSearchData.UseSelfFindPoint = false;
		this.Float_7 = 3f + Time.time;
		this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(coverSearchData, false);
		if (this.CustomNavigationPoint_0 != null && (!this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id) || this.CustomNavigationPoint_0.IsSpotted))
		{
			this.CustomNavigationPoint_0 = null;
		}
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x0018700E File Offset: 0x0018520E
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.CustomNavigationPoint_0 != null && this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id) && !this.CustomNavigationPoint_0.IsSpotted)
		{
			return this.CustomNavigationPoint_0;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x002D3A28 File Offset: 0x002D1C28
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (goalEnemy.IsVisible && goalEnemy.VisibleType == EEnemyPartVisibleType.Visible)
		{
			return base.method_15("jklu1");
		}
		if (goalEnemy.Distance < 18f && this.Float_6 < Time.time)
		{
			this.Float_6 = Time.time + 40f;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "atk", null);
		}
		this.method_16();
		if (this.CustomNavigationPoint_0 == null || !this.CustomNavigationPoint_0.CanIShootToEnemy)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.goToEnemy), "slowAtck", null);
		}
		this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
		if (GClass856.IsTrue100(50f))
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMovingWithSuppress, "atwsMTE1", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "atMTE2", null);
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x0018704D File Offset: 0x0018524D
	public override AICoreActionEndStruct EndAttackMovingWithSuppress()
	{
		return base.EndAttackMovingWithSuppress();
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x002D3B28 File Offset: 0x002D1D28
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemyIsNull", true);
		}
		if (goalEnemy.Distance < 1f && goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("toClose", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x002D3B84 File Offset: 0x002D1D84
	public CoverSearchData method_17()
	{
		int num = 75;
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		Vector3 centerPos = (shootPointClass != null) ? ((shootPointClass.Point + this.BotOwner_0.Position) * 0.5f) : this.BotOwner_0.Position;
		int num2 = num * num;
		return new CoverSearchData(centerPos, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, (float)num2, 0f, CoverSearchType.distToBot, shootPointClass, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default")
		{
			PlaceInfo = this.Gclass453_0.BossLogic.AreaId
		};
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x00187055 File Offset: 0x00185255
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x0018707B File Offset: 0x0018527B
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x00187083 File Offset: 0x00185283
	public override AICoreActionEndStruct EndSuppressFire()
	{
		return base.EndSuppressFire();
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x002D3C40 File Offset: 0x002D1E40
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("shootNow", true);
		}
		if (this.BotOwner_0.Memory.IsInCover && Time.time - this.BotOwner_0.Memory.ComeToCoverTime < 1.5f)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("LN!", true);
	}

	// Token: 0x06001976 RID: 6518 RVA: 0x002D3CB8 File Offset: 0x002D1EB8
	public override AICoreActionEndStruct EndAttackMoving()
	{
		this.BotOwner_0.BotLight.Stroboscope.EnableFor(1f);
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("inCvr", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("atCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001977 RID: 6519 RVA: 0x0018708B File Offset: 0x0018528B
	public override AICoreActionEndStruct EndDogFight()
	{
		return base.EndDogFight();
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x002D3D24 File Offset: 0x002D1F24
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		this.BotOwner_0.BotLight.Stroboscope.EnableFor(1f);
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!enemy.CanS", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x00187093 File Offset: 0x00185293
	public void SetProtect(bool protectBoss)
	{
		this.Bool_4 = protectBoss;
	}

	// Token: 0x0600197A RID: 6522 RVA: 0x0018709C File Offset: 0x0018529C
	public override void Dispose()
	{
		this.Gclass453_0.Dispose();
		base.Dispose();
	}

	// Token: 0x0600197B RID: 6523 RVA: 0x001870AF File Offset: 0x001852AF
	public override string Name()
	{
		return "KlnForceAtk";
	}

	// Token: 0x040011C7 RID: 4551
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040011C8 RID: 4552
	[NonSerialized]
	public const bool Bool_5 = true;

	// Token: 0x040011C9 RID: 4553
	[NonSerialized]
	public GClass453<GClass441> Gclass453_0;

	// Token: 0x040011CA RID: 4554
	[NonSerialized]
	public float Float_6;

	// Token: 0x040011CB RID: 4555
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040011CC RID: 4556
	[NonSerialized]
	public float Float_7;
}
