using System;

namespace EFT.Quests
{
	// Token: 0x02002185 RID: 8581
	public enum EQuestStatus
	{
		// Token: 0x0400CCB1 RID: 52401
		Locked,
		// Token: 0x0400CCB2 RID: 52402
		AvailableForStart,
		// Token: 0x0400CCB3 RID: 52403
		Started,
		// Token: 0x0400CCB4 RID: 52404
		AvailableForFinish,
		// Token: 0x0400CCB5 RID: 52405
		Success,
		// Token: 0x0400CCB6 RID: 52406
		Fail,
		// Token: 0x0400CCB7 RID: 52407
		FailRestartable,
		// Token: 0x0400CCB8 RID: 52408
		MarkedAsFailed,
		// Token: 0x0400CCB9 RID: 52409
		Expired,
		// Token: 0x0400CCBA RID: 52410
		AvailableAfter
	}
}
