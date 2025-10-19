using System;
using EFT;
using EFT.Quests;

// Token: 0x020011CF RID: 4559
public struct GStruct274
{
	// Token: 0x06008F14 RID: 36628 RVA: 0x004A6A24 File Offset: 0x004A4C24
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}, {6}: {7}", new object[]
		{
			"ConditionId",
			this.ConditionId,
			"Status",
			this.Status,
			"Value",
			this.Value,
			"Notify",
			this.Notify
		});
	}

	// Token: 0x040076C2 RID: 30402
	public MongoID ConditionId;

	// Token: 0x040076C3 RID: 30403
	public EQuestStatus Status;

	// Token: 0x040076C4 RID: 30404
	public double Value;

	// Token: 0x040076C5 RID: 30405
	public bool Notify;
}
