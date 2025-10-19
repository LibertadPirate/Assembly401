using System;
using EFT.Quests;

// Token: 0x0200065F RID: 1631
public class GClass4034 : ConditionProgressChecker
{
	// Token: 0x060036DF RID: 14047 RVA: 0x0019B3F6 File Offset: 0x001995F6
	public GClass4034(ConditionHideoutArea condition) : base(condition)
	{
		this.ConditionHideoutArea_0 = condition;
	}

	// Token: 0x04002B77 RID: 11127
	[NonSerialized]
	public ConditionHideoutArea ConditionHideoutArea_0;
}
