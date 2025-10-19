using System;
using EFT;
using UnityEngine;

// Token: 0x02000330 RID: 816
public class GClass114 : GClass108
{
	// Token: 0x0600195F RID: 6495 RVA: 0x00186F83 File Offset: 0x00185183
	public GClass114(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass453_0 = new GClass453<GClass441>(bot);
		this.Gclass453_0.FindBoss(null);
	}

	// Token: 0x06001960 RID: 6496 RVA: 0x002D35E0 File Offset: 0x002D17E0
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (this.BotOwner_0.Memory.GoalEnemy.IsVisible)
		{
			return base.method_15("gtyr2");
		}
		if ((this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork) && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid", null);
		}
		return base.method_13();
	}

	// Token: 0x06001961 RID: 6497 RVA: 0x002D367C File Offset: 0x002D187C
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		if (Time.time - this.BotOwner_0.Brain.Agent.LastPeriod > 1f && (!this.BotOwner_0.Mover.HasPathAndNoComplete || this.BotOwner_0.Mover.DistDestination < 0.2f))
		{
			this.Float_5 = Time.time + 5f;
			return new AICoreActionEndStruct("shnp", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001962 RID: 6498 RVA: 0x00186FA5 File Offset: 0x001851A5
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001963 RID: 6499 RVA: 0x00186FAD File Offset: 0x001851AD
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001964 RID: 6500 RVA: 0x00186FB5 File Offset: 0x001851B5
	public override AICoreActionEndStruct EndOneMeleeAttack()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x002D3718 File Offset: 0x002D1918
	public override AICoreActionEndStruct EndShootFromPlace()
	{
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

	// Token: 0x06001966 RID: 6502 RVA: 0x00186FBD File Offset: 0x001851BD
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		data.PlaceInfo = this.Gclass453_0.BossLogic.AreaId;
		data.CheckShootHide = ECheckSHootHide.hide;
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001967 RID: 6503 RVA: 0x002D3760 File Offset: 0x002D1960
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		if (!this.Gclass453_0.HaveLogic())
		{
			return false;
		}
		if (this.Gclass453_0.BossLogic.AreaId == null)
		{
			return false;
		}
		IAIData aidata = this.BotOwner_0.Memory.GoalEnemy.Person.AIData;
		if (!(aidata.PlaceInfo == null))
		{
			if (aidata.PlaceInfo.AreaId == this.Gclass453_0.BossLogic.AreaId.Value)
			{
				return Time.time - aidata.LastResetPlaceInfo < 6f;
			}
		}
		return Time.time - aidata.LastResetPlaceInfo > 6f;
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x002D382C File Offset: 0x002D1A2C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (goalEnemy != null)
		{
			if (goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionEndStruct("CanShoot", true);
			}
			if (goalEnemy.IsVisible)
			{
				return new AICoreActionEndStruct("CLOSEANDVIS", true);
			}
			if ((this.BotOwner_0.Medecine.FirstAid.Have2Do || this.BotOwner_0.Medecine.SurgicalKit.HaveWork) && this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionEndStruct("ShallHeal", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x00186FE5 File Offset: 0x001851E5
	public override string Name()
	{
		return "Kln_NIMH";
	}

	// Token: 0x040011C4 RID: 4548
	[NonSerialized]
	public GClass453<GClass441> Gclass453_0;

	// Token: 0x040011C5 RID: 4549
	[NonSerialized]
	public const bool Bool_4 = true;

	// Token: 0x040011C6 RID: 4550
	[NonSerialized]
	public const float Float_6 = 6f;
}
