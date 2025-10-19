using System;
using System.Collections.Generic;
using EFT.Quests;

// Token: 0x02001EC2 RID: 7874
public class GClass3796 : IComparer<QuestClass>
{
	// Token: 0x0600F2A2 RID: 62114 RVA: 0x0021B0A8 File Offset: 0x002192A8
	public GClass3796(bool checkNull = false)
	{
		this.Bool_0 = checkNull;
	}

	// Token: 0x0600F2A3 RID: 62115 RVA: 0x005DC7E0 File Offset: 0x005DA9E0
	public int Compare(QuestClass x, QuestClass y)
	{
		if (this.Bool_0)
		{
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
		}
		if (x.Equals(y))
		{
			return 0;
		}
		EQuestStatus questStatus = x.QuestStatus;
		EQuestStatus questStatus2 = y.QuestStatus;
		if (questStatus == questStatus2)
		{
			return x.StartTime.CompareTo(y.StartTime);
		}
		if (questStatus2 != EQuestStatus.MarkedAsFailed)
		{
			if (questStatus != EQuestStatus.AvailableForFinish)
			{
				if (questStatus2 != EQuestStatus.AvailableForFinish)
				{
					if (questStatus != EQuestStatus.MarkedAsFailed)
					{
						return x.StartTime.CompareTo(y.StartTime);
					}
				}
				return -1;
			}
		}
		return 1;
	}

	// Token: 0x0400B962 RID: 47458
	[NonSerialized]
	public bool Bool_0;
}
