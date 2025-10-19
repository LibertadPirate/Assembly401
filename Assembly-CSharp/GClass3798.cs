using System;
using System.Collections.Generic;
using EFT.UI;

// Token: 0x02001EC4 RID: 7876
public class GClass3798 : IComparer<QuestClass>
{
	// Token: 0x0600F2A6 RID: 62118 RVA: 0x0021B0D1 File Offset: 0x002192D1
	public GClass3798(EQuestsSortType sortType, bool checkNull = false)
	{
		this.EquestsSortType_0 = sortType;
		this.Bool_0 = checkNull;
	}

	// Token: 0x0600F2A7 RID: 62119 RVA: 0x005DC92C File Offset: 0x005DAB2C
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
		switch (this.EquestsSortType_0)
		{
		case EQuestsSortType.Trader:
			this.String_0 = x.Template.TraderId.Localized(null);
			this.String_1 = y.Template.TraderId.Localized(null);
			break;
		case EQuestsSortType.Type:
			this.String_0 = x.Template.QuestType.ToStringNoBox<RawQuestClass.EQuestType>();
			this.String_1 = y.Template.QuestType.ToStringNoBox<RawQuestClass.EQuestType>();
			break;
		case EQuestsSortType.Task:
			this.String_0 = x.Template.Name;
			this.String_1 = y.Template.Name;
			break;
		case EQuestsSortType.Location:
		case EQuestsSortType.Status:
		case EQuestsSortType.Progress:
			goto IL_EC;
		default:
			goto IL_EC;
		}
		if (!string.Equals(this.String_0, this.String_1))
		{
			return string.CompareOrdinal(this.String_0, this.String_1);
		}
		return x.StartTime.CompareTo(y.StartTime);
		IL_EC:
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x0400B965 RID: 47461
	[NonSerialized]
	public EQuestsSortType EquestsSortType_0;

	// Token: 0x0400B966 RID: 47462
	[NonSerialized]
	public string String_0;

	// Token: 0x0400B967 RID: 47463
	[NonSerialized]
	public string String_1;

	// Token: 0x0400B968 RID: 47464
	[NonSerialized]
	public bool Bool_0;
}
