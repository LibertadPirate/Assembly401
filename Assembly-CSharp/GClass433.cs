using System;
using EFT;
using JetBrains.Annotations;

// Token: 0x0200026E RID: 622
public class GClass433 : GClass432
{
	// Token: 0x06001087 RID: 4231 RVA: 0x00180992 File Offset: 0x0017EB92
	public GClass433([NotNull] BotOwner owner, [NotNull] BotBoss bossLogic) : base(owner, bossLogic)
	{
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x002A9ED0 File Offset: 0x002A80D0
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.bossRoundProtect, this.BotOwner_0.SpawnProfileData);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossRoundProtect, pointChooser);
	}
}
