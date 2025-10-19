using System;

// Token: 0x02001C3D RID: 7229
public class GClass3633 : GClass3632
{
	// Token: 0x170025E1 RID: 9697
	// (get) Token: 0x0600DB48 RID: 56136 RVA: 0x002090EE File Offset: 0x002072EE
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.AcceptQuest;
		}
	}

	// Token: 0x0600DB49 RID: 56137 RVA: 0x002090F1 File Offset: 0x002072F1
	public GClass3633()
	{
	}

	// Token: 0x0600DB4A RID: 56138 RVA: 0x002090F9 File Offset: 0x002072F9
	public GClass3633(string questId)
	{
		base.Notify = false;
		base.QuestId = questId;
	}

	// Token: 0x0600DB4B RID: 56139 RVA: 0x0020910F File Offset: 0x0020730F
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
