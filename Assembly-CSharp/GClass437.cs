using System;
using EFT;

// Token: 0x02000261 RID: 609
public class GClass437 : GClass436
{
	// Token: 0x06000FDC RID: 4060 RVA: 0x0018039B File Offset: 0x0017E59B
	public GClass437(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
	}

	// Token: 0x06000FDD RID: 4061 RVA: 0x002A7F54 File Offset: 0x002A6154
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = new PatrolPointChooserBasic(this.BotOwner_0);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossRoundProtect, pointChooser);
	}

	// Token: 0x06000FDE RID: 4062 RVA: 0x001803A5 File Offset: 0x0017E5A5
	public override void BossLogicUpdate()
	{
	}

	// Token: 0x06000FDF RID: 4063 RVA: 0x001803A7 File Offset: 0x0017E5A7
	public override void Dispose()
	{
	}
}
