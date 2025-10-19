using System;
using EFT;
using EFT.Quests;
using Newtonsoft.Json;

// Token: 0x0200065E RID: 1630
public class ConditionHideoutArea : Condition
{
	// Token: 0x17000916 RID: 2326
	// (set) Token: 0x060036DC RID: 14044 RVA: 0x0019B3BC File Offset: 0x001995BC
	[JsonProperty("areaType")]
	public int _area
	{
		set
		{
			this.Area = (EAreaType)value;
		}
	}

	// Token: 0x17000917 RID: 2327
	// (get) Token: 0x060036DD RID: 14045 RVA: 0x0019B3C5 File Offset: 0x001995C5
	public override string FormattedDescription
	{
		get
		{
			return string.Format("QuestCondition/HideoutArea".Localized(null), this.Area.LocalizeAreaName(), (int)base.value);
		}
	}

	// Token: 0x04002B76 RID: 11126
	[JsonProperty("area")]
	public EAreaType Area;
}
