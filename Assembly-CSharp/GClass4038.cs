using System;
using EFT.Quests;

// Token: 0x0200216E RID: 8558
public class GClass4038 : ConditionProgressChecker
{
	// Token: 0x06010A3C RID: 68156 RVA: 0x0022D14E File Offset: 0x0022B34E
	public GClass4038(ConditionExitName condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A3D RID: 68157 RVA: 0x006368E8 File Offset: 0x00634AE8
	public override bool Test(object testValue)
	{
		string text = testValue as string;
		if (text == null)
		{
			return base.Test(testValue);
		}
		return this.Condition.exitName == text;
	}

	// Token: 0x0400CC5C RID: 52316
	public new ConditionExitName Condition;
}
