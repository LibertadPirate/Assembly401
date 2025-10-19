using System;
using EFT.Quests;

// Token: 0x020021A4 RID: 8612
public class AchievementDataClass
{
	// Token: 0x06010B90 RID: 68496 RVA: 0x0022DE0C File Offset: 0x0022C00C
	public AchievementDataClass()
	{
	}

	// Token: 0x06010B91 RID: 68497 RVA: 0x0022DE14 File Offset: 0x0022C014
	public AchievementDataClass(string tid, int unlockDate, float globalProgressPercent, EQuestStatus status = EQuestStatus.Started)
	{
		this.TemplateId = tid;
		this.UnlockDate = unlockDate;
		this.GlobalProgressPercent = globalProgressPercent;
		this.Status = status;
	}

	// Token: 0x0400CD12 RID: 52498
	public string TemplateId;

	// Token: 0x0400CD13 RID: 52499
	public int UnlockDate;

	// Token: 0x0400CD14 RID: 52500
	public float GlobalProgressPercent;

	// Token: 0x0400CD15 RID: 52501
	public EQuestStatus Status;
}
