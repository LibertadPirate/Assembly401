using System;
using EFT;
using UnityEngine;

// Token: 0x0200033A RID: 826
public class GClass121 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060019CB RID: 6603 RVA: 0x00187684 File Offset: 0x00185884
	public GClass121(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass453_0 = new GClass453<GClass442>(bot);
		this.Gclass25_0 = new GClass25(5f, new Action(this.method_13), false);
	}

	// Token: 0x060019CC RID: 6604 RVA: 0x002D5310 File Offset: 0x002D3510
	public void method_13()
	{
		if (this.method_14())
		{
			return;
		}
		AIMinePoint aiminePoint = this.BotOwner_0.MinesData.FindClosestsUnplanted(this.BotOwner_0.Position);
		if (aiminePoint == null)
		{
			return;
		}
		if ((aiminePoint.Position - this.BotOwner_0.Position).sqrMagnitude > 100f)
		{
			return;
		}
		this.AiminePoint_0 = aiminePoint;
	}

	// Token: 0x060019CD RID: 6605 RVA: 0x002D537C File Offset: 0x002D357C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.BotOwner_0.Medecine.FirstAid.Have2Do)
		{
			if (this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "first aid", null);
			}
			if (base.method_12(20f))
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goforheal", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "heal now", null);
		}
		else
		{
			if (!this.method_14())
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "toEnemy", null);
			}
			float num = this.BotOwner_0.SDistTo(this.AiminePoint_0.Position);
			this.BotOwner_0.MinesData.SetActive(this.AiminePoint_0);
			if (num < 2.25f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.plantMine, "putMine2", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "to2mn", new GClass30(this.AiminePoint_0.Position));
		}
	}

	// Token: 0x060019CE RID: 6606 RVA: 0x001876B7 File Offset: 0x001858B7
	public override AICoreActionEndStruct EndGoToPoint()
	{
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060019CF RID: 6607 RVA: 0x001876DD File Offset: 0x001858DD
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		this.Gclass25_0.Update();
		if (this.method_14())
		{
			return new AICoreActionEndStruct("mnCls", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x060019D0 RID: 6608 RVA: 0x00187704 File Offset: 0x00185904
	public bool method_14()
	{
		return this.AiminePoint_0 != null && !this.BotOwner_0.MinesData.IsPlanted(this.AiminePoint_0);
	}

	// Token: 0x060019D1 RID: 6609 RVA: 0x0018772F File Offset: 0x0018592F
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060019D2 RID: 6610 RVA: 0x00187737 File Offset: 0x00185937
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060019D3 RID: 6611 RVA: 0x0018773F File Offset: 0x0018593F
	public override AICoreActionEndStruct EndShootFromCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060019D4 RID: 6612 RVA: 0x00187747 File Offset: 0x00185947
	public override AICoreActionEndStruct EndRunToCover()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x060019D5 RID: 6613 RVA: 0x002D545C File Offset: 0x002D365C
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return !goalEnemy.IsVisible && Time.time - goalEnemy.TimeLastSeenReal >= 30f && (this.Gclass453_0 != null && this.Gclass453_0.HaveLogic()) && this.Gclass453_0.BossLogic.PartisanEnemyType == EBossPartisanEnemyType.BadSavage;
	}

	// Token: 0x060019D6 RID: 6614 RVA: 0x0018774F File Offset: 0x0018594F
	public override string Name()
	{
		return "PrtBadTrg";
	}

	// Token: 0x040011E6 RID: 4582
	[NonSerialized]
	public GClass453<GClass442> Gclass453_0;

	// Token: 0x040011E7 RID: 4583
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x040011E8 RID: 4584
	[NonSerialized]
	public AIMinePoint AiminePoint_0;
}
