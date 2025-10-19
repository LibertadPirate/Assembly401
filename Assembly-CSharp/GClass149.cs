using System;
using EFT;
using UnityEngine;

// Token: 0x02000353 RID: 851
public class GClass149 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001B3F RID: 6975 RVA: 0x00188E0B File Offset: 0x0018700B
	public GClass149(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001B40 RID: 6976 RVA: 0x00188E20 File Offset: 0x00187020
	public void SetBossData(GInterface7 bossData)
	{
		this.Ginterface7_0 = bossData;
	}

	// Token: 0x06001B41 RID: 6977 RVA: 0x00188E29 File Offset: 0x00187029
	public override void OnActivate()
	{
		if (this.BotOwner_0.Boss.IamBoss)
		{
			this.SetBossData(this.BotOwner_0.Boss.BossLogic as GInterface7);
		}
		base.OnActivate();
	}

	// Token: 0x06001B42 RID: 6978 RVA: 0x002DDD48 File Offset: 0x002DBF48
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "FirstAid", null);
			}
			if (this.BotOwner_0.Medecine.Stimulators.Using)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.healStimulators, "FirstAid", null);
			}
			if (this.Float_3 < Time.time)
			{
				this.Float_3 = Time.time + GClass856.GreateRandom(this.Float_4);
				if (this.BotOwner_0.Medecine.Stimulators.HaveSmt && this.Ginterface7_0 != null && this.Ginterface7_0.CanStartUseStimulator())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.healStimulators, "nextPOsible", null);
				}
			}
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "HoldOrCover", null);
	}

	// Token: 0x06001B43 RID: 6979 RVA: 0x00188E5E File Offset: 0x0018705E
	public override bool ShallUseNow()
	{
		return this.Ginterface7_0 != null && this.BotOwner_0.Memory.HaveGoal;
	}

	// Token: 0x06001B44 RID: 6980 RVA: 0x00188E7A File Offset: 0x0018707A
	public override string Name()
	{
		return "SanitarGoal";
	}

	// Token: 0x06001B45 RID: 6981 RVA: 0x002DDE28 File Offset: 0x002DC028
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHoldTime", true);
		}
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
			if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE)
			{
				return new AICoreActionEndStruct("ENEMYCLOSE", true);
			}
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x040012BC RID: 4796
	[NonSerialized]
	public GInterface7 Ginterface7_0;

	// Token: 0x040012BD RID: 4797
	[NonSerialized]
	public float Float_3;

	// Token: 0x040012BE RID: 4798
	[NonSerialized]
	public float Float_4 = 60f;
}
