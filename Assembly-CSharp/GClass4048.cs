using System;
using System.Collections.Generic;
using EFT.Quests;

// Token: 0x02002177 RID: 8567
public abstract class GClass4048
{
	// Token: 0x06010A5E RID: 68190 RVA: 0x00637268 File Offset: 0x00635468
	public static ConditionProgressChecker Create(Condition condition)
	{
		ConditionEquipment conditionEquipment = condition as ConditionEquipment;
		if (conditionEquipment != null)
		{
			return new GClass4037(conditionEquipment);
		}
		ConditionExitStatus conditionExitStatus = condition as ConditionExitStatus;
		if (conditionExitStatus != null)
		{
			return new GClass4039(conditionExitStatus);
		}
		ConditionTransitionLocation conditionTransitionLocation = condition as ConditionTransitionLocation;
		if (conditionTransitionLocation != null)
		{
			return new GClass4046(conditionTransitionLocation);
		}
		ConditionHealthBuff conditionHealthBuff = condition as ConditionHealthBuff;
		if (conditionHealthBuff != null)
		{
			return new GClass4040(conditionHealthBuff);
		}
		ConditionHealthEffect conditionHealthEffect = condition as ConditionHealthEffect;
		if (conditionHealthEffect != null)
		{
			return new GClass4041(conditionHealthEffect);
		}
		ConditionHit conditionHit = condition as ConditionHit;
		if (conditionHit != null)
		{
			return new GClass4042(conditionHit);
		}
		ConditionInZone conditionInZone = condition as ConditionInZone;
		if (conditionInZone != null)
		{
			return new GClass4043(conditionInZone);
		}
		ConditionLocation conditionLocation = condition as ConditionLocation;
		if (conditionLocation != null)
		{
			return new GClass4045(conditionLocation);
		}
		ConditionExitName conditionExitName = condition as ConditionExitName;
		if (conditionExitName != null)
		{
			return new GClass4038(conditionExitName);
		}
		ConditionUseItem conditionUseItem = condition as ConditionUseItem;
		if (conditionUseItem != null)
		{
			return new GClass4047(conditionUseItem);
		}
		ConditionHideoutArea conditionHideoutArea = condition as ConditionHideoutArea;
		if (conditionHideoutArea != null)
		{
			return new GClass4034(conditionHideoutArea);
		}
		ConditionLaunchFlare conditionLaunchFlare = condition as ConditionLaunchFlare;
		if (conditionLaunchFlare != null)
		{
			return new GClass4044(conditionLaunchFlare);
		}
		ConditionBlock conditionBlock = condition as ConditionBlock;
		if (conditionBlock == null)
		{
			return new ConditionProgressChecker(condition);
		}
		return new GClass4035(conditionBlock);
	}

	// Token: 0x06010A5F RID: 68191 RVA: 0x00637388 File Offset: 0x00635588
	public static void CreateProgressCheckers(ConditionsDict conditions, Dictionary<Condition, ConditionProgressChecker> progressCheckers)
	{
		foreach (KeyValuePair<Condition, ConditionProgressChecker> keyValuePair in progressCheckers)
		{
			Condition condition;
			ConditionProgressChecker conditionProgressChecker;
			keyValuePair.Deconstruct(out condition, out conditionProgressChecker);
			conditionProgressChecker.Dispose();
		}
		progressCheckers.Clear();
		if (conditions == null)
		{
			return;
		}
		foreach (GClass1631 gclass in conditions.Values)
		{
			foreach (Condition condition2 in gclass)
			{
				GClass4048.CreateProgressChecker(condition2, progressCheckers);
			}
		}
	}

	// Token: 0x06010A60 RID: 68192 RVA: 0x00637464 File Offset: 0x00635664
	public static void CreateProgressChecker(Condition condition, Dictionary<Condition, ConditionProgressChecker> progressCheckers)
	{
		GClass4048.smethod_0(condition, progressCheckers, GClass4048.Create(condition));
		ConditionCounterCreator conditionCounterCreator = condition as ConditionCounterCreator;
		if (conditionCounterCreator != null)
		{
			foreach (Condition condition2 in conditionCounterCreator.Conditions)
			{
				GClass4048.smethod_0(condition2, progressCheckers, GClass4048.Create(condition2));
			}
		}
		foreach (Condition condition3 in condition.VisibilityConditions)
		{
			GClass4048.smethod_0(condition3, progressCheckers, GClass4048.Create(condition3));
		}
	}

	// Token: 0x06010A61 RID: 68193 RVA: 0x00637500 File Offset: 0x00635700
	public static void smethod_0(Condition condition, Dictionary<Condition, ConditionProgressChecker> progressCheckers, ConditionProgressChecker progressChecker)
	{
		ConditionProgressChecker conditionProgressChecker;
		if (progressCheckers.TryGetValue(condition, out conditionProgressChecker) && conditionProgressChecker != null)
		{
			conditionProgressChecker.Dispose();
		}
		progressCheckers[condition] = progressChecker;
	}
}
