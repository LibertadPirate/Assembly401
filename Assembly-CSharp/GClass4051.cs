using System;
using EFT.Quests;

// Token: 0x02002183 RID: 8579
public abstract class GClass4051
{
	// Token: 0x06010AD7 RID: 68311 RVA: 0x0022D69B File Offset: 0x0022B89B
	public static void Log(this ConditionProgressChecker conditionProgressChecker, string text)
	{
		GClass731.Instance.LogCondition(conditionProgressChecker.Condition, text);
	}
}
