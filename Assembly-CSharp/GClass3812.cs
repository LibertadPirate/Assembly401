using System;
using System.ComponentModel;
using Comfort.Common;
using EFT;
using EFT.Customization;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x02001EFF RID: 7935
public abstract class GClass3812
{
	// Token: 0x0600F3FC RID: 62460 RVA: 0x0021C2AD File Offset: 0x0021A4AD
	public static void GetRewardValuesText(QuestRewardDataClass reward, out string typeText, out string nameText, out string valueText, out string descriptionText)
	{
		GClass3812.smethod_1(reward, out typeText, out nameText, out valueText, out descriptionText);
		if (nameText.IsNullOrEmpty() && valueText.IsNullOrEmpty())
		{
			Debug.LogError(string.Format("Empty reward name and value of type {0}", reward.type));
		}
	}

	// Token: 0x0600F3FD RID: 62461 RVA: 0x0021C2E6 File Offset: 0x0021A4E6
	public static string smethod_0(QuestRewardDataClass reward)
	{
		return (reward.type.LocalizationKey<ERewardType>() + "/Description").Localized(null);
	}

	// Token: 0x0600F3FE RID: 62462 RVA: 0x005E2824 File Offset: 0x005E0A24
	public static void smethod_1(QuestRewardDataClass reward, out string typeText, out string nameText, out string valueText, out string descriptionText)
	{
		string target = reward.target;
		float num = reward.value;
		string arg = num.ToString("0.##");
		ERewardType type = reward.type;
		switch (type)
		{
		case ERewardType.Experience:
		{
			typeText = "Rewards/Type/Stats".Localized(null);
			nameText = "QuestTypeExperience".Localized(null);
			descriptionText = GClass3812.smethod_0(reward);
			string format = (num > 0f) ? "+{0}" : "{0}";
			valueText = string.Format(format, arg);
			descriptionText = string.Format(descriptionText, valueText);
			return;
		}
		case ERewardType.Skill:
		{
			typeText = "Rewards/Type/Stats".Localized(null);
			nameText = target.Localized(null);
			descriptionText = GClass3812.smethod_0(reward);
			string format2 = "+{0} level(s)".Localized(null);
			num /= 100f;
			valueText = string.Format(format2, num);
			descriptionText = string.Format(descriptionText, nameText, valueText);
			return;
		}
		case ERewardType.Item:
		case ERewardType.AssortmentUnlock:
		case ERewardType.ProductionScheme:
		{
			typeText = string.Format("UI/Quest/Reward/{0}Caption", reward.type).Localized(null);
			Item item = reward.GetItem();
			if (item == null)
			{
				Debug.LogError("Item is null. Type: " + reward.type.ToString());
				nameText = string.Empty;
				valueText = string.Empty;
				descriptionText = string.Empty;
				return;
			}
			nameText = Singleton<ItemFactoryClass>.Instance.BriefItemName(item, item.Name.Localized(null));
			descriptionText = item.Description.Localized(null);
			if (item is MoneyItemClass)
			{
				item.StackObjectsCount = (int)Singleton<BonusController>.Instance.Calculate(EBonusType.QuestMoneyReward, (double)item.StackObjectsCount);
			}
			if (item.StackObjectsCount > 1)
			{
				nameText += string.Format(" ({0})", item.StackObjectsCount);
				valueText = item.StackObjectsCount.ToString();
				return;
			}
			valueText = string.Empty;
			return;
		}
		case ERewardType.TraderStanding:
		case ERewardType.TraderStandingReset:
		case ERewardType.TraderStandingRestore:
		{
			typeText = "Rewards/Type/Stats".Localized(null);
			descriptionText = GClass3812.smethod_0(reward);
			BackendConfigSettingsClass.TraderSettings traderSettings;
			if (Singleton<BackendConfigSettingsClass>.Instance.TradersSettings.TryGetValue(target, out traderSettings))
			{
				nameText = traderSettings.Nickname.Localized(null);
			}
			else
			{
				nameText = string.Empty;
				Debug.LogError("cant find trader in traders list: " + target);
			}
			string format3 = (num > 0f) ? "+{0}" : "{0}";
			valueText = string.Format(format3, arg);
			descriptionText = string.Format(descriptionText, nameText, valueText);
			return;
		}
		case ERewardType.TraderUnlock:
		{
			typeText = reward.type.Localized(EStringCase.None);
			valueText = string.Empty;
			string target2 = reward.target;
			BackendConfigSettingsClass.TraderSettings traderSettings2 = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[target2];
			nameText = traderSettings2.Nickname.Localized(null);
			descriptionText = traderSettings2.Description.Localized(null);
			return;
		}
		case ERewardType.Location:
		case ERewardType.Counter:
		case ERewardType.Achievement:
			typeText = string.Empty;
			nameText = string.Empty;
			valueText = string.Empty;
			descriptionText = string.Empty;
			return;
		case ERewardType.StashRows:
		{
			typeText = reward.type.Localized(EStringCase.None);
			descriptionText = GClass3812.smethod_0(reward);
			nameText = "UI/Quest/Reward/AdditionalStashRowsCaption".Localized(null);
			int num2 = Mathf.FloorToInt(reward.value);
			string text = num2.ToString();
			valueText = ((num2 < 0) ? text : ("+" + text));
			descriptionText = string.Format(descriptionText, valueText);
			return;
		}
		case ERewardType.Pockets:
			typeText = reward.type.Localized(EStringCase.None);
			nameText = "UI/Quest/Reward/AdditionalPocketsCaption".Localized(null);
			valueText = string.Empty;
			descriptionText = GClass3812.smethod_0(reward);
			return;
		case ERewardType.Quest:
			typeText = string.Format("UI/Quest/Reward/{0}Caption", reward.type).Localized(null);
			nameText = (reward.target + " Name").Localized(null);
			valueText = string.Empty;
			descriptionText = GClass3812.smethod_0(reward);
			descriptionText = string.Format(descriptionText, nameText);
			return;
		case ERewardType.CustomizationOffer:
			typeText = string.Format("UI/Quest/Reward/{0}Caption", reward.type).Localized(null);
			nameText = (reward.target + " Name").Localized(null);
			valueText = string.Empty;
			descriptionText = (reward.target + " Description").Localized(null);
			return;
		case ERewardType.ExtraDailyQuest:
			typeText = reward.type.Localized(EStringCase.None);
			nameText = (reward.target + " Name").Localized(null);
			valueText = string.Empty;
			descriptionText = (reward.target + " Description").Localized(null);
			return;
		case ERewardType.CustomizationDirect:
		{
			GClass3672 anyCustomizationItem = Singleton<CustomizationSolverClass>.Instance.GetAnyCustomizationItem(reward.target);
			typeText = ((anyCustomizationItem != null) ? anyCustomizationItem.Category.Localized(EStringCase.None) : reward.type.Localized(EStringCase.None));
			nameText = (reward.target + " Name").Localized(null);
			valueText = string.Empty;
			descriptionText = (reward.target + " Description").Localized(null);
			return;
		}
		case ERewardType.Stub:
			typeText = reward.type.Localized(EStringCase.None);
			nameText = string.Format("UI/Quest/Reward/{0}Caption", reward.type).Localized(null);
			valueText = string.Empty;
			descriptionText = string.Format("UI/Quest/Reward/{0}Description", reward.type).Localized(null);
			return;
		case ERewardType.WebPromoCode:
			typeText = string.Format("UI/Quest/Reward/{0}Caption", reward.type).Localized(null);
			nameText = string.Format("UI/Quest/Reward/{0} Name", reward.type).Localized(null);
			valueText = string.Empty;
			descriptionText = string.Empty;
			return;
		default:
			if (type == ERewardType.BattlePassExperience)
			{
				typeText = reward.type.Localized(EStringCase.None);
				nameText = string.Format("UI/Quest/Reward/{0}", reward.type).Localized(null);
				descriptionText = GClass3812.smethod_0(reward);
				valueText = ((int)reward.value).ToString();
				return;
			}
			if (type != ERewardType.BattlePassCurrency)
			{
				throw new InvalidEnumArgumentException("reward.type", (int)reward.type, reward.type.GetType());
			}
			typeText = reward.type.Localized(EStringCase.None);
			nameText = string.Format("UI/Quest/Reward/{0}", reward.type).Localized(null);
			descriptionText = GClass3812.smethod_0(reward);
			valueText = ((int)reward.value).ToString();
			return;
		}
	}

	// Token: 0x0400BAF1 RID: 47857
	[NonSerialized]
	public const string String_0 = "Rewards/Type/Stats";
}
