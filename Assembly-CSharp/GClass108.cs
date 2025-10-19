using System;
using EFT;
using UnityEngine;

// Token: 0x0200032E RID: 814
public abstract class GClass108 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001955 RID: 6485 RVA: 0x00186EB4 File Offset: 0x001850B4
	public GClass108(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001956 RID: 6486 RVA: 0x002D34CC File Offset: 0x002D16CC
	public override AICoreActionEndStruct EndDogFight()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.IsVisible)
		{
			return new AICoreActionEndStruct("!visible", true);
		}
		if (goalEnemy.VisibleType == EEnemyPartVisibleType.Visible)
		{
			return this.AICoreActionEndStruct_1;
		}
		if (Time.time - goalEnemy.LastChangeVisionTypeTime < 1f)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("!enemy.V", true);
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x002D3544 File Offset: 0x002D1744
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_13()
	{
		if (Time.time < this.Float_4 + this.Float_3)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null && goalEnemy.IsVisible && goalEnemy.CanShoot)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "noCoverSht", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "noCoverHld", null);
		}
		else
		{
			if (this.Float_5 > Time.time)
			{
				this.HoldFor(5f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "blU", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCoverRun(this.BotOwner_0), "horr5", null);
		}
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x00186EC9 File Offset: 0x001850C9
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.method_14())
		{
			this.Float_4 = Time.time;
			return new AICoreActionEndStruct("CvrNtFnd", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x00186EF0 File Offset: 0x001850F0
	public bool method_14()
	{
		return this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint == null || this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.IsSpotted;
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x00186F25 File Offset: 0x00185125
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_15(string info)
	{
		if (this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, info, null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, info, null);
	}

	// Token: 0x040011C0 RID: 4544
	[NonSerialized]
	public float Float_3 = 5f;

	// Token: 0x040011C1 RID: 4545
	[NonSerialized]
	public float Float_4;

	// Token: 0x040011C2 RID: 4546
	[NonSerialized]
	public float Float_5;
}
