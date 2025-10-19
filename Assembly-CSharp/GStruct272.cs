using System;
using EFT;
using EFT.Quests;

// Token: 0x020011CD RID: 4557
public struct GStruct272
{
	// Token: 0x06008F12 RID: 36626 RVA: 0x001D7D56 File Offset: 0x001D5F56
	public GStruct272(int questId, EQuestStatus status, MongoID conditionId, double value, bool notify)
	{
		this.QuestId = questId;
		this.Status = status;
		this.ConditionId = conditionId;
		this.Value = value;
		this.Notify = notify;
	}

	// Token: 0x040076BA RID: 30394
	public int QuestId;

	// Token: 0x040076BB RID: 30395
	public EQuestStatus Status;

	// Token: 0x040076BC RID: 30396
	public MongoID ConditionId;

	// Token: 0x040076BD RID: 30397
	public double Value;

	// Token: 0x040076BE RID: 30398
	public bool Notify;
}
