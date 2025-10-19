using System;
using System.Linq;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x02001EEB RID: 7915
public abstract class GClass3811
{
	// Token: 0x0600F37B RID: 62331 RVA: 0x005DFB7C File Offset: 0x005DDD7C
	public static void GetConditionLocalization(Condition condition, out string title, out string target, out string value)
	{
		title = ("Conditional/" + condition.GetType().Name + "/Type").Localized(null);
		value = condition.value.ToString("0.##");
		string text = condition.id.ToString();
		string text2 = text.Localized(null);
		ConditionHasItem conditionHasItem = condition as ConditionHasItem;
		if (conditionHasItem == null)
		{
			ConditionSkill conditionSkill = condition as ConditionSkill;
			if (conditionSkill == null)
			{
				ConditionQuest conditionQuest = condition as ConditionQuest;
				if (conditionQuest == null)
				{
					if (!(condition is ConditionLevel))
					{
						ConditionHideoutArea conditionHideoutArea = condition as ConditionHideoutArea;
						if (conditionHideoutArea == null)
						{
							target = text2;
						}
						else
						{
							target = conditionHideoutArea.Area.LocalizeAreaName();
						}
					}
					else
					{
						target = title;
						title = string.Empty;
					}
				}
				else
				{
					target = (conditionQuest.target + " name").Localized(null);
					value = string.Empty;
				}
			}
			else
			{
				target = conditionSkill.target.Localized(null);
			}
		}
		else
		{
			ItemTemplate itemTemplate = Singleton<ItemFactoryClass>.Instance.ItemTemplates[conditionHasItem.target.First<string>()];
			target = itemTemplate.NameLocalizationKey.Localized(null);
		}
		if (string.IsNullOrEmpty(text2))
		{
			Debug.LogError("Empty localization detected: " + text);
			return;
		}
		if (text2 != text)
		{
			target = text2;
		}
	}
}
