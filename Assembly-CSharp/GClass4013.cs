using System;
using EFT.Quests;

// Token: 0x0200211C RID: 8476
public abstract class GClass4013
{
	// Token: 0x0601092D RID: 67885 RVA: 0x00632630 File Offset: 0x00630830
	public static bool GetConditionCurrentValue(Condition condition, ConditionProgressChecker conditionProgressChecker, bool isConditionalDone, out double count)
	{
		count = 0.0;
		if (!GClass4013.ConditionIsCounter(condition))
		{
			return false;
		}
		if (isConditionalDone || (conditionProgressChecker.HasGetter() && conditionProgressChecker.Test()))
		{
			count = (double)condition.value;
		}
		else if (conditionProgressChecker.HasGetter())
		{
			count = conditionProgressChecker.CurrentValue;
		}
		count = Math.Min(count, (double)condition.value);
		return true;
	}

	// Token: 0x0601092E RID: 67886 RVA: 0x00632698 File Offset: 0x00630898
	public static bool ConditionIsCounter(Condition condition)
	{
		return condition is ConditionCounterCreator || condition is ConditionFindItem || condition is ConditionHandoverItem || condition is ConditionStatistic || condition is ConditionLevel || condition is ConditionPrestigeLevel || condition is ConditionGlobalVariableValue || condition is ConditionSkill || condition is ConditionExperience || condition is ConditionSellItemToTrader || condition is ConditionPlaceBeacon || condition is ConditionLeaveItemAtLocation || condition is ConditionHideoutArea;
	}
}
