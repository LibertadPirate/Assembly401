using System;

// Token: 0x02001C41 RID: 7233
public class GClass3635 : GClass3632
{
	// Token: 0x170025E8 RID: 9704
	// (get) Token: 0x0600DB59 RID: 56153 RVA: 0x002091B6 File Offset: 0x002073B6
	public override GClass3629.EActionType Type
	{
		get
		{
			return GClass3629.EActionType.FinishQuest;
		}
	}

	// Token: 0x170025E9 RID: 9705
	// (get) Token: 0x0600DB5A RID: 56154 RVA: 0x002091BA File Offset: 0x002073BA
	public virtual bool Generated
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600DB5B RID: 56155 RVA: 0x002091BD File Offset: 0x002073BD
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}", new object[]
		{
			"QuestId",
			base.QuestId,
			"Generated",
			this.Generated
		});
	}
}
