using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x02000311 RID: 785
public class GClass68 : GClass65
{
	// Token: 0x06001833 RID: 6195 RVA: 0x001862B6 File Offset: 0x001844B6
	public GClass68([NotNull] BotOwner owner, int priority) : base(owner, priority)
	{
	}

	// Token: 0x06001834 RID: 6196 RVA: 0x001862C0 File Offset: 0x001844C0
	public void ShallAttack(bool val)
	{
		this.Bool_4 = val;
	}

	// Token: 0x06001835 RID: 6197 RVA: 0x001862C9 File Offset: 0x001844C9
	public override string Name()
	{
		return "FlGlScout";
	}

	// Token: 0x06001836 RID: 6198 RVA: 0x002CE25C File Offset: 0x002CC45C
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (!this.Bool_4 && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("InCover", true);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && (!goalEnemy.IsVisible || !goalEnemy.CanShoot) && !this.BotOwner_0.Memory.IsInCover)
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("enemy", true);
	}

	// Token: 0x04001150 RID: 4432
	[NonSerialized]
	public bool Bool_4;
}
