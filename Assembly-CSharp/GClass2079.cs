using System;
using EFT;

// Token: 0x020010DB RID: 4315
public abstract class GClass2079
{
	// Token: 0x060086A1 RID: 34465 RVA: 0x001D170E File Offset: 0x001CF90E
	public static bool Finished(this EOperationStatus status)
	{
		return status == EOperationStatus.Succeeded || status == EOperationStatus.Failed;
	}

	// Token: 0x060086A2 RID: 34466 RVA: 0x001D171A File Offset: 0x001CF91A
	public static bool InProgress(this EOperationStatus status)
	{
		return status == EOperationStatus.Started;
	}
}
