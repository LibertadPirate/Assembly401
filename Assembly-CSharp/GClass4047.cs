using System;
using System.Linq;
using EFT.Quests;

// Token: 0x02002179 RID: 8569
public class GClass4047 : ConditionProgressChecker
{
	// Token: 0x06010A64 RID: 68196 RVA: 0x0022D2BE File Offset: 0x0022B4BE
	public GClass4047(ConditionUseItem condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A65 RID: 68197 RVA: 0x00637578 File Offset: 0x00635778
	public override bool Test(object testValue)
	{
		string text = testValue as string;
		if (text == null)
		{
			return base.Test(testValue);
		}
		return this.Condition.target.Contains(text);
	}

	// Token: 0x0400CC6B RID: 52331
	public new ConditionUseItem Condition;
}
