using System;
using System.Collections.Generic;
using EFT.Quests;

namespace EFT.UI
{
	// Token: 0x02001EDA RID: 7898
	public class TaskConditionsTooltip : LabelsTooltip
	{
		// Token: 0x0600F2F7 RID: 62199 RVA: 0x005DDC04 File Offset: 0x005DBE04
		public void Show(string title, Dictionary<Condition, ConditionProgressChecker> conditionHandlers, GClass1631 conditionsList, bool isConditionalDone)
		{
			base.Show(title, conditionsList.IsNullOrEmpty<Condition>() ? 0 : conditionsList.Count);
			if (conditionsList.IsNullOrEmpty<Condition>())
			{
				return;
			}
			for (int i = 0; i < conditionsList.Count; i++)
			{
				Condition condition = conditionsList[i];
				double num = 1.0;
				double num2;
				if (GClass4013.GetConditionCurrentValue(condition, conditionHandlers[condition], isConditionalDone, out num2))
				{
					num = (double)condition.value;
				}
				string str = (!condition.IsHiddenValue) ? string.Format("{0}/{1}", num2, num) : string.Format("({0} {1})", "QuestCount/Transferred".Localized(EStringCase.Lower), num2);
				this._labelsPool[i].Show(condition.FormattedDescription + ": " + str, null, null);
			}
		}
	}
}
