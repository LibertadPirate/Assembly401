using System;
using System.Linq;
using EFT;
using EFT.Quests;

// Token: 0x0200216F RID: 8559
public class GClass4039 : ConditionProgressChecker
{
	// Token: 0x06010A3E RID: 68158 RVA: 0x0022D15E File Offset: 0x0022B35E
	public GClass4039(ConditionExitStatus condition) : base(condition)
	{
		this.Condition = condition;
	}

	// Token: 0x06010A3F RID: 68159 RVA: 0x00636918 File Offset: 0x00634B18
	public override bool Test(object testValue)
	{
		if (testValue is ExitStatus)
		{
			ExitStatus value = (ExitStatus)testValue;
			return this.Condition.status.Contains(value);
		}
		return base.Test(testValue);
	}

	// Token: 0x0400CC5D RID: 52317
	public new ConditionExitStatus Condition;
}
