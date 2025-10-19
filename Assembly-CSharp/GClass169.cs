using System;
using EFT;

// Token: 0x0200036A RID: 874
public class GClass169 : GClass168
{
	// Token: 0x06001C9C RID: 7324 RVA: 0x00189DE4 File Offset: 0x00187FE4
	public GClass169(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001C9D RID: 7325 RVA: 0x00189DEE File Offset: 0x00187FEE
	public override void Dispose()
	{
		base.Dispose();
	}

	// Token: 0x06001C9E RID: 7326 RVA: 0x002E744C File Offset: 0x002E564C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (goalEnemy.CanShoot)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "canshootnow", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToEnemy, "can'tshoot", null);
	}

	// Token: 0x06001C9F RID: 7327 RVA: 0x00189DF6 File Offset: 0x00187FF6
	public override AICoreActionEndStruct EndShootFromCover()
	{
		return base.EndShootFromCover();
	}

	// Token: 0x06001CA0 RID: 7328 RVA: 0x002E74A4 File Offset: 0x002E56A4
	public override bool ShallUseNow()
	{
		if (!this.BotOwner_0.Memory.HaveEnemy)
		{
			return false;
		}
		GClass541 gclass = this.BotOwner_0.Memory.GoalEnemy as GClass541;
		return (gclass != null && gclass.CloseZone) || this.BotOwner_0.Memory.GoalEnemy.Distance < 15f;
	}

	// Token: 0x06001CA1 RID: 7329 RVA: 0x00189DFE File Offset: 0x00187FFE
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		return base.EndShootFromPlace();
	}

	// Token: 0x06001CA2 RID: 7330 RVA: 0x00189E06 File Offset: 0x00188006
	public override AICoreActionEndStruct EndCrawlNode()
	{
		return this.AICoreActionEndStruct;
	}

	// Token: 0x06001CA3 RID: 7331 RVA: 0x00189E0E File Offset: 0x0018800E
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		return base.EndRunToEnemy();
	}

	// Token: 0x06001CA4 RID: 7332 RVA: 0x00189E16 File Offset: 0x00188016
	public override string Name()
	{
		return "CloseZrFight";
	}

	// Token: 0x06001CA5 RID: 7333 RVA: 0x00189E1D File Offset: 0x0018801D
	public override AICoreActionEndStruct EndLayNode()
	{
		return new AICoreActionEndStruct("fightCL", true);
	}

	// Token: 0x040013A5 RID: 5029
	public const float FIGHT_DIST = 15f;
}
