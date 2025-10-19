using System;
using System.Linq;
using EFT.Quests;

// Token: 0x02002170 RID: 8560
public class GClass4040 : ConditionProgressChecker
{
	// Token: 0x06010A40 RID: 68160 RVA: 0x0022D16E File Offset: 0x0022B36E
	public GClass4040(ConditionHealthBuff condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A41 RID: 68161 RVA: 0x00636950 File Offset: 0x00634B50
	public override bool Test(object testValue)
	{
		string[] array = testValue as string[];
		if (array == null)
		{
			return base.Test(testValue);
		}
		foreach (string value in this.Condition.target)
		{
			if (!array.Contains(value))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0400CC5E RID: 52318
	public new ConditionHealthBuff Condition;
}
