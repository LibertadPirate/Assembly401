using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x020015CE RID: 5582
public abstract class AbstractPrestigeControllerClass : GClass3999<GClass3994>
{
	// Token: 0x17001B05 RID: 6917
	// (get) Token: 0x0600B092 RID: 45202
	public abstract bool CanUpgrade { get; }

	// Token: 0x17001B06 RID: 6918
	// (get) Token: 0x0600B093 RID: 45203 RVA: 0x00515184 File Offset: 0x00513384
	public GClass3994 NextPrestigeLevel
	{
		get
		{
			GClass1634<GClass3994> conditionalBook = base.ConditionalBook;
			GClass2661 nextLevelPrestigeTemplate = this.NextLevelPrestigeTemplate;
			MongoID? mongoID = (nextLevelPrestigeTemplate != null) ? new MongoID?(nextLevelPrestigeTemplate.Id) : null;
			return conditionalBook.GetConditional((mongoID != null) ? mongoID.GetValueOrDefault() : null);
		}
	}

	// Token: 0x17001B07 RID: 6919
	// (get) Token: 0x0600B094 RID: 45204 RVA: 0x005151D4 File Offset: 0x005133D4
	public GClass2661 NextLevelPrestigeTemplate
	{
		get
		{
			GClass1791 prestigeSettings = Singleton<BackendConfigSettingsClass>.Instance.PrestigeSettings;
			using (IEnumerator<GClass2661> enumerator = prestigeSettings.Templates.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AbstractPrestigeControllerClass.Class2139 @class = new AbstractPrestigeControllerClass.Class2139();
					@class.template = enumerator.Current;
					if (!this.Profile.PrestigeData.Any(new Func<GClass2660, bool>(@class.method_0)))
					{
						return @class.template;
					}
				}
			}
			return prestigeSettings.Templates.LastOrDefault<GClass2661>();
		}
	}

	// Token: 0x0600B095 RID: 45205 RVA: 0x001ED819 File Offset: 0x001EBA19
	public AbstractPrestigeControllerClass(Profile profile, InventoryController inventoryController) : base(profile, inventoryController)
	{
	}

	// Token: 0x0600B096 RID: 45206 RVA: 0x001ED823 File Offset: 0x001EBA23
	public override void OnConditionValueChanged(GClass3994 prestige, EQuestStatus status, Condition condition, bool notify = true)
	{
		if (status == EQuestStatus.AvailableForFinish && prestige.QuestStatus == EQuestStatus.AvailableForFinish && condition.Reversible && !prestige.IsConditionDone(condition))
		{
			prestige.SetStatus(EQuestStatus.Started, notify, false);
			prestige.IsCompletionViewed = false;
		}
		base.OnConditionValueChanged(prestige, status, condition, notify);
	}

	// Token: 0x0600B097 RID: 45207 RVA: 0x001ED85F File Offset: 0x001EBA5F
	public override GClass1634<GClass3994> CreateConditionalList()
	{
		return new AchievementsBookClass(this.Profile.Id, this.Profile.Side, this.Profile.PrestigeData, this.Profile.TaskConditionCounters);
	}

	// Token: 0x0600B098 RID: 45208 RVA: 0x001ED892 File Offset: 0x001EBA92
	public override void TryNotifyConditionalStatusChanged(GClass3994 conditional)
	{
	}

	// Token: 0x0600B099 RID: 45209 RVA: 0x001ED894 File Offset: 0x001EBA94
	public override void TryNotifyConditionChanged(GClass3994 achievement)
	{
	}

	// Token: 0x0600B09A RID: 45210 RVA: 0x001ED896 File Offset: 0x001EBA96
	public override void TryToInstantComplete(GClass3994 conditional)
	{
	}

	// Token: 0x0600B09B RID: 45211 RVA: 0x001ED898 File Offset: 0x001EBA98
	public override void SetConditionalStatus(GClass3994 conditional, EQuestStatus status)
	{
		conditional.TransitionStatus(status, false);
	}

	// Token: 0x02002F27 RID: 12071
	[CompilerGenerated]
	public class Class2139
	{
		// Token: 0x0601383E RID: 79934 RVA: 0x0024BE16 File Offset: 0x0024A016
		public bool method_0(GClass2660 data)
		{
			return data.TemplateId == this.template.Id;
		}

		// Token: 0x04010479 RID: 66681
		public GClass2661 template;
	}
}
