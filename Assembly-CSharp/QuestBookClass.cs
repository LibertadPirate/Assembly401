using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Quests;

// Token: 0x0200217E RID: 8574
public class QuestBookClass : GClass1634<QuestClass>, IDisposable
{
	// Token: 0x1400046D RID: 1133
	// (add) Token: 0x06010AA7 RID: 68263 RVA: 0x00637CB8 File Offset: 0x00635EB8
	// (remove) Token: 0x06010AA8 RID: 68264 RVA: 0x00637CF0 File Offset: 0x00635EF0
	public event Action<GClass3996> OnQuestExpired
	{
		[CompilerGenerated]
		add
		{
			Action<GClass3996> action = this.action_6;
			Action<GClass3996> action2;
			do
			{
				action2 = action;
				Action<GClass3996> value2 = (Action<GClass3996>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3996>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass3996> action = this.action_6;
			Action<GClass3996> action2;
			do
			{
				action2 = action;
				Action<GClass3996> value2 = (Action<GClass3996>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3996>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06010AA9 RID: 68265 RVA: 0x0022D4AD File Offset: 0x0022B6AD
	public QuestBookClass(string profileId, EPlayerSide profileSide, List<QuestDataClass> questsData, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters, EProfileType profileType, bool fromServer) : base(profileId, profileSide, conditionCounters)
	{
		this.List_1 = questsData;
		this.Bool_2 = fromServer;
		this.EprofileType_0 = profileType;
	}

	// Token: 0x06010AAA RID: 68266 RVA: 0x0022D4DB File Offset: 0x0022B6DB
	public void AddTemplates(IEnumerable<RawQuestClass> templates)
	{
		GClass4014.Instance.AddGlobalQuestTemplates(templates);
		this.Load();
	}

	// Token: 0x06010AAB RID: 68267 RVA: 0x00637D28 File Offset: 0x00635F28
	public Task InitRepeatableQuests(IQuestActions session)
	{
		QuestBookClass.Struct1288 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.QuestBookClass = this;
		@struct.session = session;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<QuestBookClass.Struct1288>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010AAC RID: 68268 RVA: 0x0022D4EE File Offset: 0x0022B6EE
	public void RemoveQuestTemplate(RawQuestClass template)
	{
		GClass4014.Instance.RemoveProfileQuestTemplate(this.String_0, template);
	}

	// Token: 0x06010AAD RID: 68269 RVA: 0x00637D74 File Offset: 0x00635F74
	public void UpdateDailyQuests(IEnumerable<DailyQuestClass> questsRanges, bool notify = false)
	{
		foreach (GClass4054 gclass in questsRanges.SelectMany(new Func<DailyQuestClass, IEnumerable<GClass4054>>(QuestBookClass.Class3599.class3599_0.method_0)))
		{
			if (GClass4014.Instance.AddProfileQuestTemplate(this.String_0, gclass) && notify)
			{
				this.method_8(gclass);
			}
		}
		GClass4014 instance = GClass4014.Instance;
		foreach (DailyQuestClass dailyQuestClass in questsRanges)
		{
			instance.SetChangeRequirements(dailyQuestClass.QuestChangeRequirement);
			foreach (string templateId in dailyQuestClass.QuestChangeRequirement.Keys)
			{
				instance.SetFreeChanges(templateId, dailyQuestClass.CurrentFreeChanges, dailyQuestClass.MaxFreeChanges);
			}
		}
		this.Load();
		this.RemoveConditionalsWithoutTemplate();
	}

	// Token: 0x06010AAE RID: 68270 RVA: 0x00637EA4 File Offset: 0x006360A4
	public void method_8(GClass4054 newQuest)
	{
		if (newQuest == null)
		{
			return;
		}
		NotificationManagerClass.DisplayMessageNotification(string.Format("{0} \"{1}\". {2}: {3}", new object[]
		{
			"Notifications/NewQuestAvailable".Localized(null),
			newQuest.Name,
			"Merchant".Localized(null),
			Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[newQuest.TraderId].Nickname.Localized(null)
		}), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x06010AAF RID: 68271 RVA: 0x00637F24 File Offset: 0x00636124
	public void SetQuestStatusData(QuestDataClass[] questStatusData)
	{
		for (int i = 0; i < questStatusData.Length; i++)
		{
			QuestBookClass.Class3601 @class = new QuestBookClass.Class3601();
			@class.statusData = questStatusData[i];
			this.Any(new Func<QuestClass, bool>(@class.method_0));
			if (!this.List_1.Any(new Func<QuestDataClass, bool>(@class.method_1)))
			{
				this.List_1.Add(@class.statusData);
			}
		}
	}

	// Token: 0x06010AB0 RID: 68272 RVA: 0x00637F90 File Offset: 0x00636190
	public void Load()
	{
		foreach (RawQuestClass template in GClass4014.Instance.GetAllProfileQuestTemplates(this.String_0))
		{
			this.method_9(template);
		}
	}

	// Token: 0x06010AB1 RID: 68273 RVA: 0x00637FE8 File Offset: 0x006361E8
	public override void LoadAll()
	{
		foreach (RawQuestClass template in GClass4014.Instance.GetAllQuestTemplates())
		{
			this.method_9(template);
		}
	}

	// Token: 0x06010AB2 RID: 68274 RVA: 0x0063803C File Offset: 0x0063623C
	public override void RemoveConditionalsWithoutTemplate()
	{
		QuestBookClass.Class3602 @class = new QuestBookClass.Class3602();
		@class.QuestBookClass = this;
		IReadOnlyCollection<RawQuestClass> allProfileQuestTemplates = GClass4014.Instance.GetAllProfileQuestTemplates(this.String_0);
		@class.i = base.Count - 1;
		while (@class.i >= 0)
		{
			IEnumerable<RawQuestClass> source = allProfileQuestTemplates;
			Func<RawQuestClass, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<RawQuestClass, bool>(@class.method_0));
			}
			if (!source.Any(predicate))
			{
				base.RemoveAt(@class.i);
			}
			int i = @class.i;
			@class.i = i - 1;
		}
	}

	// Token: 0x06010AB3 RID: 68275 RVA: 0x006380C4 File Offset: 0x006362C4
	public void method_9(RawQuestClass template)
	{
		QuestBookClass.Class3603 @class = new QuestBookClass.Class3603();
		@class.template = template;
		@class.QuestBookClass = this;
		if (!this.method_13(@class.template) && (this.Bool_2 || !this.method_12(@class.template)))
		{
			return;
		}
		bool flag = false;
		if (this.Any(new Func<QuestClass, bool>(@class.method_0)))
		{
			return;
		}
		QuestDataClass questDataClass = this.List_1.FirstOrDefault(new Func<QuestDataClass, bool>(@class.method_1));
		if (questDataClass == null)
		{
			BackendConfigSettingsClass.TraderSettings traderSettings;
			bool flag2 = Singleton<BackendConfigSettingsClass>.Instance.TradersSettings.TryGetValue(@class.template.TraderId, out traderSettings) && traderSettings.AvailableInRaid;
			if (this.Bool_2 && !flag2)
			{
				return;
			}
			flag = this.Bool_2;
			questDataClass = new QuestDataClass
			{
				Id = @class.template.Id,
				Status = @class.template.AppearStatus
			};
			if (questDataClass.Status == EQuestStatus.Started)
			{
				questDataClass.StartTime = EFTDateTimeClass.UtcNowUnixInt;
				questDataClass.StatusStartTimestamps[EQuestStatus.Started] = (double)EFTDateTimeClass.UtcNowUnixInt;
			}
			this.List_1.Add(questDataClass);
		}
		QuestClass questClass = @class.template.CreateNewQuest(questDataClass, this.Dictionary_0, this.Bool_2);
		@class.dailyQuest = (questClass as GClass3996);
		if (@class.dailyQuest != null)
		{
			@class.dailyQuest.OnExpired += @class.method_2;
		}
		this.Add(questClass);
		this.method_10(questClass).HandleExceptions();
		if (flag && questClass.QuestStatus != EQuestStatus.AvailableForStart)
		{
			if (questClass.QuestStatus != EQuestStatus.AvailableAfter)
			{
				this.List_1.Remove(questDataClass);
				this.Remove(questClass);
				questClass.Dispose();
				return;
			}
		}
	}

	// Token: 0x06010AB4 RID: 68276 RVA: 0x00638268 File Offset: 0x00636468
	public Task method_10(QuestClass quest)
	{
		QuestBookClass.Struct1287 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.QuestBookClass = this;
		@struct.quest = quest;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<QuestBookClass.Struct1287>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010AB5 RID: 68277 RVA: 0x006382B4 File Offset: 0x006364B4
	public IEnumerable<ConditionProgressChecker> GetConditionHandlersByZone<T>(string zoneId) where T : ConditionZone
	{
		QuestBookClass.Class3604<T> @class = new QuestBookClass.Class3604<T>();
		@class.zoneId = zoneId;
		return this.Where(new Func<QuestClass, bool>(QuestBookClass.Class3600<T>.class3600_0.method_0)).SelectMany(new Func<QuestClass, IEnumerable<ConditionProgressChecker>>(@class.method_0)).ToList<ConditionProgressChecker>();
	}

	// Token: 0x06010AB6 RID: 68278 RVA: 0x0063830C File Offset: 0x0063650C
	public int GetQuestsCount(string traderId, EQuestStatus status)
	{
		QuestBookClass.Class3606 @class = new QuestBookClass.Class3606();
		@class.status = status;
		return this.method_11(traderId).Count(new Func<QuestClass, bool>(@class.method_0));
	}

	// Token: 0x06010AB7 RID: 68279 RVA: 0x0022D501 File Offset: 0x0022B701
	public int GetQuestsSuccessCount(string traderId)
	{
		return this.GetQuestsCount(traderId, EQuestStatus.Success);
	}

	// Token: 0x06010AB8 RID: 68280 RVA: 0x0022D50B File Offset: 0x0022B70B
	public int GetQuestsCount(string traderId)
	{
		return this.method_11(traderId).Count<QuestClass>();
	}

	// Token: 0x06010AB9 RID: 68281 RVA: 0x00638340 File Offset: 0x00636540
	public IEnumerable<QuestClass> method_11(string traderId)
	{
		QuestBookClass.Class3607 @class = new QuestBookClass.Class3607();
		@class.traderId = traderId;
		@class.QuestBookClass = this;
		return this.Where(new Func<QuestClass, bool>(@class.method_0));
	}

	// Token: 0x06010ABA RID: 68282 RVA: 0x0022D519 File Offset: 0x0022B719
	public bool CanView(QuestClass quest)
	{
		return (!this.Bool_2 && this.method_12(quest.Template)) || (quest.QuestStatus != EQuestStatus.Locked && quest.QuestStatus != EQuestStatus.AvailableForStart && this.method_13(quest.Template));
	}

	// Token: 0x06010ABB RID: 68283 RVA: 0x0022D555 File Offset: 0x0022B755
	public bool method_12(RawQuestClass questTemplate)
	{
		return questTemplate.acceptanceAndFinishingSource == EProfileType.All || questTemplate.acceptanceAndFinishingSource == this.EprofileType_0;
	}

	// Token: 0x06010ABC RID: 68284 RVA: 0x0022D570 File Offset: 0x0022B770
	public bool method_13(RawQuestClass questTemplate)
	{
		return questTemplate.progressSource == EProfileType.All || questTemplate.progressSource == this.EprofileType_0;
	}

	// Token: 0x06010ABD RID: 68285 RVA: 0x00638374 File Offset: 0x00636574
	public override void Dispose()
	{
		this.CompositeDisposableClass.Dispose();
		foreach (QuestClass questClass in this)
		{
			questClass.Dispose();
		}
	}

	// Token: 0x06010ABE RID: 68286 RVA: 0x0022D58B File Offset: 0x0022B78B
	[CompilerGenerated]
	public void method_14()
	{
		this.Gclass4059_0.OnDailyQuestsUpdated -= this.UpdateDailyQuests;
		this.Gclass4059_0.StopUpdating();
		this.Gclass4059_0 = null;
	}

	// Token: 0x0400CC7A RID: 52346
	[CompilerGenerated]
	private Action<GClass3996> action_6;

	// Token: 0x0400CC7B RID: 52347
	[NonSerialized]
	public List<QuestDataClass> List_1;

	// Token: 0x0400CC7C RID: 52348
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400CC7D RID: 52349
	[NonSerialized]
	public EProfileType EprofileType_0;

	// Token: 0x0400CC7E RID: 52350
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x0400CC7F RID: 52351
	[NonSerialized]
	public GClass4059 Gclass4059_0;

	// Token: 0x020038C3 RID: 14531
	[CompilerGenerated]
	[Serializable]
	public class Class3599
	{
		// Token: 0x0601592C RID: 88364 RVA: 0x00262F1A File Offset: 0x0026111A
		public IEnumerable<GClass4054> method_0(DailyQuestClass questRange)
		{
			return questRange.Quests;
		}

		// Token: 0x04012536 RID: 75062
		public static readonly QuestBookClass.Class3599 class3599_0 = new QuestBookClass.Class3599();

		// Token: 0x04012537 RID: 75063
		public static Func<DailyQuestClass, IEnumerable<GClass4054>> func_0;
	}

	// Token: 0x020038C4 RID: 14532
	[CompilerGenerated]
	[Serializable]
	public class Class3600<T> where T : ConditionZone
	{
		// Token: 0x0601592F RID: 88367 RVA: 0x00262F36 File Offset: 0x00261136
		public bool method_0(QuestClass quest)
		{
			return quest.Template != null && (quest.QuestStatus == EQuestStatus.AvailableForFinish || quest.QuestStatus == EQuestStatus.Started);
		}

		// Token: 0x04012538 RID: 75064
		public static readonly QuestBookClass.Class3600<T> class3600_0 = new QuestBookClass.Class3600<T>();

		// Token: 0x04012539 RID: 75065
		public static Func<QuestClass, bool> func_0;
	}

	// Token: 0x020038C5 RID: 14533
	[CompilerGenerated]
	public class Class3601
	{
		// Token: 0x06015931 RID: 88369 RVA: 0x00262F5E File Offset: 0x0026115E
		public bool method_0(QuestClass quest)
		{
			return quest.Id.Equals(this.statusData.Id, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06015932 RID: 88370 RVA: 0x00262F77 File Offset: 0x00261177
		public bool method_1(QuestDataClass quest)
		{
			return quest.Id == this.statusData.Id;
		}

		// Token: 0x0401253A RID: 75066
		public QuestDataClass statusData;
	}

	// Token: 0x020038C6 RID: 14534
	[CompilerGenerated]
	public class Class3602
	{
		// Token: 0x06015934 RID: 88372 RVA: 0x00262F97 File Offset: 0x00261197
		public bool method_0(RawQuestClass x)
		{
			return x.Id == this.QuestBookClass[this.i].Template.Id;
		}

		// Token: 0x0401253B RID: 75067
		public QuestBookClass QuestBookClass;

		// Token: 0x0401253C RID: 75068
		public int i;

		// Token: 0x0401253D RID: 75069
		public Func<RawQuestClass, bool> func_0;
	}

	// Token: 0x020038C7 RID: 14535
	[CompilerGenerated]
	public class Class3603
	{
		// Token: 0x06015936 RID: 88374 RVA: 0x00262FC7 File Offset: 0x002611C7
		public bool method_0(QuestClass existingQuest)
		{
			return existingQuest.Template.Id == this.template.Id;
		}

		// Token: 0x06015937 RID: 88375 RVA: 0x00262FE4 File Offset: 0x002611E4
		public bool method_1(QuestDataClass existingQuestData)
		{
			return existingQuestData.Id == this.template.Id;
		}

		// Token: 0x06015938 RID: 88376 RVA: 0x00262FFC File Offset: 0x002611FC
		public void method_2()
		{
			Action<GClass3996> action_ = this.QuestBookClass.action_6;
			if (action_ == null)
			{
				return;
			}
			action_(this.dailyQuest);
		}

		// Token: 0x0401253E RID: 75070
		public RawQuestClass template;

		// Token: 0x0401253F RID: 75071
		public QuestBookClass QuestBookClass;

		// Token: 0x04012540 RID: 75072
		public GClass3996 dailyQuest;
	}

	// Token: 0x020038C8 RID: 14536
	[CompilerGenerated]
	public class Class3604<T> where T : ConditionZone
	{
		// Token: 0x0601593A RID: 88378 RVA: 0x0071B960 File Offset: 0x00719B60
		public IEnumerable<ConditionProgressChecker> method_0(QuestClass quest)
		{
			QuestBookClass.Class3605<T> @class = new QuestBookClass.Class3605<T>();
			@class.class3604_0 = this;
			@class.quest = quest;
			return @class.quest.GetConditions<T>(EQuestStatus.AvailableForFinish).Where(new Func<T, bool>(@class.method_0)).Select(new Func<T, ConditionProgressChecker>(@class.method_1));
		}

		// Token: 0x04012541 RID: 75073
		public string zoneId;
	}

	// Token: 0x020038C9 RID: 14537
	[CompilerGenerated]
	public class Class3605<T> where T : ConditionZone
	{
		// Token: 0x0601593C RID: 88380 RVA: 0x0071B9B0 File Offset: 0x00719BB0
		public bool method_0(T conditionZone)
		{
			return !this.quest.CompletedConditions.Contains(conditionZone.id) && conditionZone.zoneId == this.class3604_0.zoneId && this.quest.CheckVisibilityStatus(conditionZone);
		}

		// Token: 0x0601593D RID: 88381 RVA: 0x00263029 File Offset: 0x00261229
		public ConditionProgressChecker method_1(T x)
		{
			return this.quest.ProgressCheckers[x];
		}

		// Token: 0x04012542 RID: 75074
		public QuestClass quest;

		// Token: 0x04012543 RID: 75075
		public QuestBookClass.Class3604<T> class3604_0;
	}

	// Token: 0x020038CA RID: 14538
	[CompilerGenerated]
	public class Class3606
	{
		// Token: 0x0601593F RID: 88383 RVA: 0x00263049 File Offset: 0x00261249
		public bool method_0(QuestClass quest)
		{
			return quest.QuestStatus == this.status;
		}

		// Token: 0x04012544 RID: 75076
		public EQuestStatus status;
	}

	// Token: 0x020038CB RID: 14539
	[CompilerGenerated]
	public class Class3607
	{
		// Token: 0x06015941 RID: 88385 RVA: 0x00263061 File Offset: 0x00261261
		public bool method_0(QuestClass quest)
		{
			return quest.Template != null && quest.Template.TraderId == this.traderId && quest.IsVisible && this.QuestBookClass.CanView(quest);
		}

		// Token: 0x04012545 RID: 75077
		public string traderId;

		// Token: 0x04012546 RID: 75078
		public QuestBookClass QuestBookClass;
	}
}
