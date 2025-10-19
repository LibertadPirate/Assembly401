using System;
using System.Collections.Generic;

// Token: 0x020012E8 RID: 4840
public struct GStruct286
{
	// Token: 0x06009C28 RID: 39976 RVA: 0x001DF91C File Offset: 0x001DDB1C
	public GStruct286(int allQuestionsCount, List<GClass2372> sortedQuestionsToShow, bool isLastPage)
	{
		this.allQuestionsCount = allQuestionsCount;
		this.sortedQuestionsToShow = sortedQuestionsToShow;
		this.isLastPage = isLastPage;
	}

	// Token: 0x04007EAF RID: 32431
	public readonly List<GClass2372> sortedQuestionsToShow;

	// Token: 0x04007EB0 RID: 32432
	public readonly int allQuestionsCount;

	// Token: 0x04007EB1 RID: 32433
	public readonly bool isLastPage;
}
