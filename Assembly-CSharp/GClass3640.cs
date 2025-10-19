using System;

// Token: 0x02001C4A RID: 7242
public class GClass3640 : GClass3632
{
	// Token: 0x0600DB7D RID: 56189 RVA: 0x00209300 File Offset: 0x00207500
	public GClass3640()
	{
	}

	// Token: 0x0600DB7E RID: 56190 RVA: 0x00209308 File Offset: 0x00207508
	public GClass3640(string questId)
	{
		base.Notify = false;
		base.QuestId = questId;
	}

	// Token: 0x170025F8 RID: 9720
	// (get) Token: 0x0600DB7F RID: 56191 RVA: 0x0020931E File Offset: 0x0020751E
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.SelectQuest;
		}
	}

	// Token: 0x0600DB80 RID: 56192 RVA: 0x00209321 File Offset: 0x00207521
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}", new object[]
		{
			"QuestId",
			base.QuestId,
			"Notify",
			base.Notify
		});
	}
}
