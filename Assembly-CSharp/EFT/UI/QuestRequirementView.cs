using System;
using Comfort.Common;
using EFT.Quests;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EF6 RID: 7926
	public class QuestRequirementView : MonoBehaviour
	{
		// Token: 0x0600F3B8 RID: 62392 RVA: 0x005E1280 File Offset: 0x005DF480
		public void Init(QuestBookClass questBook, QuestClass quest, Condition condition)
		{
			bool flag = quest.ProgressCheckers[condition].Test();
			this._text.color = (flag ? this._colors["positive"] : this._colors["negative"]);
			this._checkMark.gameObject.SetActive(flag);
			if (condition != null)
			{
				if (condition.DynamicLocale)
				{
					this._text.text = condition.FormattedDescription;
					goto IL_282;
				}
				ConditionSkill conditionSkill = condition as ConditionSkill;
				if (conditionSkill != null)
				{
					string arg = conditionSkill.target.Localized(null);
					this._text.text = string.Format("UI/Quests/Conditions/SkillLevel{0}{1}".Localized(null), arg, condition.value);
					goto IL_282;
				}
				ConditionQuest conditionQuest = condition as ConditionQuest;
				if (conditionQuest == null)
				{
					ConditionLevel conditionLevel = condition as ConditionLevel;
					if (conditionLevel != null)
					{
						this._text.text = string.Format("UI/Quests/Conditions/ProfileLevel{0}".Localized(null), conditionLevel.value);
						goto IL_282;
					}
					ConditionPrestigeLevel conditionPrestigeLevel = condition as ConditionPrestigeLevel;
					if (conditionPrestigeLevel != null)
					{
						this._text.text = string.Format("UI/Quests/Conditions/PrestigeLevel{0}".Localized(null), conditionPrestigeLevel.value);
						goto IL_282;
					}
					ConditionTraderStanding conditionTraderStanding = condition as ConditionTraderStanding;
					if (conditionTraderStanding != null)
					{
						string arg2 = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[conditionTraderStanding.target].Nickname.Localized(null);
						this._text.text = string.Format("UI/Quests/Conditions/TraderStanding{0}{1}".Localized(null), arg2, conditionTraderStanding.value);
						goto IL_282;
					}
					ConditionTraderLoyalty conditionTraderLoyalty = condition as ConditionTraderLoyalty;
					if (conditionTraderLoyalty != null)
					{
						string arg3 = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[conditionTraderLoyalty.target].Nickname.Localized(null);
						this._text.text = string.Format("UI/Quests/Conditions/TraderLoyalty{0}{1}".Localized(null), arg3, conditionTraderLoyalty.value);
						goto IL_282;
					}
				}
				else
				{
					if (conditionQuest.availableAfter > 0)
					{
						this._text.text = "Quest will be available later".Localized(null);
						goto IL_282;
					}
					QuestClass conditional = questBook.GetConditional(conditionQuest.target);
					TMP_Text text = this._text;
					string text2;
					if (conditional != null)
					{
						if ((text2 = conditional.Template.Name) != null)
						{
							goto IL_246;
						}
					}
					text2 = (conditionQuest.target + " name").Localized(null);
					IL_246:
					text.text = text2;
					goto IL_282;
				}
			}
			this._text.text = condition.FormattedDescription;
			IL_282:
			this._icon.sprite = this._icons[condition.GetType().Name];
			if (this._icon.sprite == null)
			{
				string str = "Can't find requirement sprite for ";
				Type type = condition.GetType();
				Debug.LogWarning(str + ((type != null) ? type.ToString() : null));
			}
		}

		// Token: 0x0400BAA3 RID: 47779
		private const string string_0 = "Quest will be available later";

		// Token: 0x0400BAA4 RID: 47780
		private const string string_1 = "UI/Quests/Conditions/TraderStanding{0}{1}";

		// Token: 0x0400BAA5 RID: 47781
		private const string string_2 = "UI/Quests/Conditions/TraderLoyalty{0}{1}";

		// Token: 0x0400BAA6 RID: 47782
		private const string string_3 = "UI/Quests/Conditions/SkillLevel{0}{1}";

		// Token: 0x0400BAA7 RID: 47783
		private const string string_4 = "UI/Quests/Conditions/ProfileLevel{0}";

		// Token: 0x0400BAA8 RID: 47784
		private const string string_5 = "UI/Quests/Conditions/PrestigeLevel{0}";

		// Token: 0x0400BAA9 RID: 47785
		[SerializeField]
		private Image _icon;

		// Token: 0x0400BAAA RID: 47786
		[SerializeField]
		private CustomTextMeshProUGUI _text;

		// Token: 0x0400BAAB RID: 47787
		[SerializeField]
		private Image _checkMark;

		// Token: 0x0400BAAC RID: 47788
		[SerializeField]
		private SpriteMap _icons;

		// Token: 0x0400BAAD RID: 47789
		[SerializeField]
		private ColorMap _colors;
	}
}
