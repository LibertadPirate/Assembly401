using System;
using EFT;

// Token: 0x0200026D RID: 621
public class GClass439 : GClass437
{
	// Token: 0x06001085 RID: 4229 RVA: 0x00180988 File Offset: 0x0017EB88
	public GClass439(BotOwner owner, BotBoss bossLogic) : base(owner, bossLogic)
	{
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x002A9E98 File Offset: 0x002A8098
	public override void SetPatrolMode()
	{
		PatrolPointChooserBasic pointChooser = PatrollingData.GetPointChooser(this.BotOwner_0, PatrolMode.bossRoundProtect, this.BotOwner_0.SpawnProfileData);
		this.BotOwner_0.PatrollingData.SetMode(PatrolMode.bossRoundProtect, pointChooser);
	}
}
