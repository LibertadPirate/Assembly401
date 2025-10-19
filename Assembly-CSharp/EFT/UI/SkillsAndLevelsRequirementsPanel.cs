using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Customization;
using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DD6 RID: 7638
	public class SkillsAndLevelsRequirementsPanel : UIElement
	{
		// Token: 0x0600EA2A RID: 59946 RVA: 0x005B8954 File Offset: 0x005B6B54
		public void Show(Profile profile, Profile.TraderInfo trader, QuestBookClass quests, GClass1638 achievements, OfferRequirements offerRequirements, StashGridClass stashGrid, Action<bool> onAvailableChanged)
		{
			SkillsAndLevelsRequirementsPanel.Class2811 @class = new SkillsAndLevelsRequirementsPanel.Class2811();
			@class.profile = profile;
			@class.skillsAndLevelsRequirementsPanel_0 = this;
			base.ShowGameObject();
			this.bool_0 = true;
			this.action_0 = onAvailableChanged;
			int loyaltyLevel = offerRequirements.loyaltyLevel;
			Profile.TraderInfo traderInfo;
			if (!@class.profile.TradersInfo.TryGetValue(offerRequirements.requiredTid, out traderInfo))
			{
				Debug.LogError("Cant find trader with id " + offerRequirements.requiredTid);
				traderInfo = trader;
			}
			if (loyaltyLevel > 0)
			{
				this.method_2(this._loyalty, loyaltyLevel.ToString(), loyaltyLevel <= traderInfo.LoyaltyLevel, null, -1f);
				if (this._traderImage != null)
				{
					traderInfo.Settings.GetAndAssignAvatar(this._traderImage, base.CancellationToken);
				}
			}
			int profileLevel = offerRequirements.profileLevel;
			if (profileLevel > 0)
			{
				this.method_2(this._level, profileLevel.ToString(), profileLevel <= @class.profile.Info.Level, null, -1f);
			}
			int prestigeLevel = offerRequirements.prestigeLevel;
			if (prestigeLevel > 0)
			{
				this.method_2(this._prestigeLevel, prestigeLevel.ToString(), prestigeLevel <= @class.profile.Info.PrestigeLevel, null, -1f);
			}
			float standing = offerRequirements.standing;
			if (standing > 0f)
			{
				this.method_2(this._standing, standing.ToString("N2"), (double)standing <= traderInfo.Standing, null, -1f);
			}
			ItemRequirements[] itemRequirements = offerRequirements.itemRequirements;
			if (!itemRequirements.IsNullOrEmpty<ItemRequirements>())
			{
				this._itemsPanel.Show(stashGrid, itemRequirements, this._goodColor, this._badColor, onAvailableChanged);
			}
			SkillRequirements[] skillRequirements = offerRequirements.skillRequirements;
			if (!skillRequirements.IsNullOrEmpty<SkillRequirements>())
			{
				this.UI.AddViewList<SkillRequirements, RequiredSkillOrLevel>(skillRequirements, this._skillTemplate, base.transform, new Action<SkillRequirements, RequiredSkillOrLevel>(@class.method_0));
			}
			string[] questRequirements = offerRequirements.questRequirements;
			string[] achievementRequirements = offerRequirements.achievementRequirements;
			if (!questRequirements.IsNullOrEmpty<string>())
			{
				this.method_0(questRequirements, quests, GClass4014.Instance.GetAllProfileQuestTemplates(@class.profile.Id));
			}
			if (!achievementRequirements.IsNullOrEmpty<string>())
			{
				this.method_1(achievementRequirements, achievements, GClass4014.Instance.GetAllAchievementTemplates());
			}
		}

		// Token: 0x0600EA2B RID: 59947 RVA: 0x005B8B90 File Offset: 0x005B6D90
		public void method_0(IEnumerable<string> questsRequirementsIds, QuestBookClass quests, IReadOnlyCollection<RawQuestClass> templatesCollection)
		{
			SkillsAndLevelsRequirementsPanel.Class2813 @class = new SkillsAndLevelsRequirementsPanel.Class2813();
			@class.quests = quests;
			@class.skillsAndLevelsRequirementsPanel_0 = this;
			List<RawQuestClass> list = new List<RawQuestClass>();
			using (IEnumerator<string> enumerator = questsRequirementsIds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SkillsAndLevelsRequirementsPanel.Class2814 class2 = new SkillsAndLevelsRequirementsPanel.Class2814();
					class2.questId = enumerator.Current;
					RawQuestClass item = templatesCollection.FirstOrDefault(new Func<RawQuestClass, bool>(class2.method_0)) ?? new RawQuestClass(class2.questId);
					list.Add(item);
				}
			}
			this.UI.AddViewList<RawQuestClass, RequiredSkillOrLevel>(list, this._questTemplate, base.transform, new Action<RawQuestClass, RequiredSkillOrLevel>(@class.method_0));
		}

		// Token: 0x0600EA2C RID: 59948 RVA: 0x005B8C48 File Offset: 0x005B6E48
		public void method_1(IEnumerable<string> achRequirementsIds, GClass1638 achievements, IReadOnlyCollection<GClass4061> templatesCollection)
		{
			SkillsAndLevelsRequirementsPanel.Class2815 @class = new SkillsAndLevelsRequirementsPanel.Class2815();
			@class.achievements = achievements;
			@class.skillsAndLevelsRequirementsPanel_0 = this;
			List<GClass4061> list = new List<GClass4061>();
			using (IEnumerator<string> enumerator = achRequirementsIds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SkillsAndLevelsRequirementsPanel.Class2816 class2 = new SkillsAndLevelsRequirementsPanel.Class2816();
					class2.id = enumerator.Current;
					GClass4061 item = templatesCollection.FirstOrDefault(new Func<GClass4061, bool>(class2.method_0)) ?? new GClass4061();
					list.Add(item);
				}
			}
			this.UI.AddViewList<GClass4061, RequiredSkillOrLevel>(list, this._achievementTemplate, base.transform, new Action<GClass4061, RequiredSkillOrLevel>(@class.method_0));
		}

		// Token: 0x0600EA2D RID: 59949 RVA: 0x002146F8 File Offset: 0x002128F8
		public void method_2(RequiredSkillOrLevel requirement, string message, bool available, Sprite icon = null, float width = -1f)
		{
			requirement.Show(message, available, this._goodColor, this._badColor, icon, width);
			if (!available && this.bool_0)
			{
				this.bool_0 = false;
				this.action_0(false);
				return;
			}
		}

		// Token: 0x0600EA2E RID: 59950 RVA: 0x005B8CFC File Offset: 0x005B6EFC
		public override void Close()
		{
			this._loyalty.Close();
			this._level.Close();
			this._prestigeLevel.Close();
			this._standing.Close();
			this._itemsPanel.Close();
			this.action_0 = null;
			base.Close();
		}

		// Token: 0x0400B1A5 RID: 45477
		[SerializeField]
		private RequiredSkillOrLevel _loyalty;

		// Token: 0x0400B1A6 RID: 45478
		[SerializeField]
		private RequiredSkillOrLevel _level;

		// Token: 0x0400B1A7 RID: 45479
		[SerializeField]
		private RequiredSkillOrLevel _prestigeLevel;

		// Token: 0x0400B1A8 RID: 45480
		[SerializeField]
		private RequiredSkillOrLevel _standing;

		// Token: 0x0400B1A9 RID: 45481
		[SerializeField]
		private RequiredSkillOrLevel _skillTemplate;

		// Token: 0x0400B1AA RID: 45482
		[SerializeField]
		private RequiredSkillOrLevel _questTemplate;

		// Token: 0x0400B1AB RID: 45483
		[SerializeField]
		private RequiredSkillOrLevel _achievementTemplate;

		// Token: 0x0400B1AC RID: 45484
		[SerializeField]
		private ItemRequirementsPanel _itemsPanel;

		// Token: 0x0400B1AD RID: 45485
		[SerializeField]
		private Color _goodColor;

		// Token: 0x0400B1AE RID: 45486
		[SerializeField]
		private Color _badColor;

		// Token: 0x0400B1AF RID: 45487
		[SerializeField]
		private Image _traderImage;

		// Token: 0x0400B1B0 RID: 45488
		private bool bool_0;

		// Token: 0x0400B1B1 RID: 45489
		private Action<bool> action_0;

		// Token: 0x02003434 RID: 13364
		[CompilerGenerated]
		public class Class2811
		{
			// Token: 0x06014B02 RID: 84738 RVA: 0x006F9270 File Offset: 0x006F7470
			public void method_0(SkillRequirements skillRequirement, RequiredSkillOrLevel view)
			{
				SkillsAndLevelsRequirementsPanel.Class2812 @class = new SkillsAndLevelsRequirementsPanel.Class2812();
				@class.skillRequirement = skillRequirement;
				SkillClass skillClass = this.profile.Skills.Skills.FirstOrDefault(new Func<SkillClass, bool>(@class.method_0));
				if (skillClass != null)
				{
					this.skillsAndLevelsRequirementsPanel_0.method_2(view, string.Format("{0} {1}", @class.skillRequirement.skillName, @class.skillRequirement.skillLevel), @class.skillRequirement.skillLevel <= skillClass.Level, null, -1f);
					return;
				}
				view.HideGameObject();
			}

			// Token: 0x040115F9 RID: 71161
			public Profile profile;

			// Token: 0x040115FA RID: 71162
			public SkillsAndLevelsRequirementsPanel skillsAndLevelsRequirementsPanel_0;
		}

		// Token: 0x02003435 RID: 13365
		[CompilerGenerated]
		public class Class2812
		{
			// Token: 0x06014B04 RID: 84740 RVA: 0x00258876 File Offset: 0x00256A76
			public bool method_0(SkillClass skill)
			{
				return skill.Id.ToString() == this.skillRequirement.skillName;
			}

			// Token: 0x040115FB RID: 71163
			public SkillRequirements skillRequirement;
		}

		// Token: 0x02003436 RID: 13366
		[CompilerGenerated]
		public class Class2813
		{
			// Token: 0x06014B06 RID: 84742 RVA: 0x006F9304 File Offset: 0x006F7504
			public void method_0(RawQuestClass questTemplate, RequiredSkillOrLevel view)
			{
				QuestClass conditional = this.quests.GetConditional(questTemplate.Id);
				this.skillsAndLevelsRequirementsPanel_0.method_2(view, questTemplate.Name, conditional != null && conditional.QuestStatus == EQuestStatus.Success, null, -1f);
			}

			// Token: 0x040115FC RID: 71164
			public QuestBookClass quests;

			// Token: 0x040115FD RID: 71165
			public SkillsAndLevelsRequirementsPanel skillsAndLevelsRequirementsPanel_0;
		}

		// Token: 0x02003437 RID: 13367
		[CompilerGenerated]
		public class Class2814
		{
			// Token: 0x06014B08 RID: 84744 RVA: 0x002588A9 File Offset: 0x00256AA9
			public bool method_0(RawQuestClass template)
			{
				return template.Id == this.questId;
			}

			// Token: 0x040115FE RID: 71166
			public string questId;
		}

		// Token: 0x02003438 RID: 13368
		[CompilerGenerated]
		public class Class2815
		{
			// Token: 0x06014B0A RID: 84746 RVA: 0x006F934C File Offset: 0x006F754C
			public void method_0(GClass4061 achievementTemplate, RequiredSkillOrLevel view)
			{
				AchievementTaskClass conditional = this.achievements.GetConditional(achievementTemplate.Id);
				this.skillsAndLevelsRequirementsPanel_0.method_2(view, achievementTemplate.Title, conditional != null && conditional.QuestStatus == EQuestStatus.Success, null, -1f);
			}

			// Token: 0x040115FF RID: 71167
			public GClass1638 achievements;

			// Token: 0x04011600 RID: 71168
			public SkillsAndLevelsRequirementsPanel skillsAndLevelsRequirementsPanel_0;
		}

		// Token: 0x02003439 RID: 13369
		[CompilerGenerated]
		public class Class2816
		{
			// Token: 0x06014B0C RID: 84748 RVA: 0x002588CC File Offset: 0x00256ACC
			public bool method_0(GClass4061 template)
			{
				return template.Id == this.id;
			}

			// Token: 0x04011601 RID: 71169
			public string id;
		}
	}
}
