using System;

// Token: 0x02001C51 RID: 7249
public class GClass3636 : GClass3635
{
	// Token: 0x1700260A RID: 9738
	// (get) Token: 0x0600DBA7 RID: 56231 RVA: 0x0020951A File Offset: 0x0020771A
	public override bool Generated
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600DBA8 RID: 56232 RVA: 0x0020951D File Offset: 0x0020771D
	public GClass3636()
	{
	}

	// Token: 0x0600DBA9 RID: 56233 RVA: 0x00209525 File Offset: 0x00207725
	public GClass3636(string questId)
	{
		base.Notify = false;
		base.QuestId = questId;
	}
}
