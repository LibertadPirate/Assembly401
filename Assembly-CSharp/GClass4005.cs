using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI;

// Token: 0x0200219A RID: 8602
public abstract class GClass4005 : AbstractQuestControllerClass
{
	// Token: 0x17002C60 RID: 11360
	// (get) Token: 0x06010B46 RID: 68422 RVA: 0x0022DB5D File Offset: 0x0022BD5D
	public IBackEndSession IBackEndSession { get; }

	// Token: 0x17002C61 RID: 11361
	// (get) Token: 0x06010B47 RID: 68423 RVA: 0x0022DB65 File Offset: 0x0022BD65
	// (set) Token: 0x06010B48 RID: 68424 RVA: 0x00639218 File Offset: 0x00637418
	public GClass4024<QuestClass> GClass4024_0
	{
		get
		{
			return this.Gclass4024_0;
		}
		set
		{
			if (this.Gclass4024_0 != null)
			{
				this.Gclass4024_0.OnConditionQuestTimeExpired -= this.TryNotifyConditionalStatusChanged;
			}
			this.Gclass4024_0 = value;
			this.Gclass4024_0.OnConditionQuestTimeExpired += this.TryNotifyConditionalStatusChanged;
		}
	}

	// Token: 0x06010B49 RID: 68425 RVA: 0x0022DB6D File Offset: 0x0022BD6D
	public GClass4005(Profile profile, InventoryController inventoryController, IBackEndSession session) : base(profile, inventoryController)
	{
		this.IBackEndSession = session;
	}

	// Token: 0x06010B4A RID: 68426 RVA: 0x0022DB7E File Offset: 0x0022BD7E
	public override void Run()
	{
		base.Run();
		base.Quests.OnQuestExpired += this.method_4;
	}

	// Token: 0x06010B4B RID: 68427 RVA: 0x00639264 File Offset: 0x00637464
	public override void TryNotifyConditionalStatusChanged(QuestClass quest)
	{
		if (!quest.Template.CanShowNotificationsInGame)
		{
			return;
		}
		string text = string.Empty;
		EUISoundType? soundType = null;
		bool showImmediately = false;
		switch (quest.QuestStatus)
		{
		case EQuestStatus.Locked:
		case EQuestStatus.Started:
			soundType = new EUISoundType?(EUISoundType.QuestStarted);
			showImmediately = true;
			break;
		case EQuestStatus.AvailableForStart:
			text = string.Format("NotifierQuestAvailableForStart".Localized(null), quest.Template.Name);
			showImmediately = true;
			break;
		case EQuestStatus.AvailableForFinish:
			soundType = new EUISoundType?(EUISoundType.QuestCompleted);
			text = string.Format("NotifierQuestAvailableForFinish".Localized(null), quest.Template.Name);
			showImmediately = true;
			break;
		case EQuestStatus.Success:
			soundType = new EUISoundType?(EUISoundType.QuestFinished);
			break;
		case EQuestStatus.Fail:
		case EQuestStatus.FailRestartable:
		case EQuestStatus.MarkedAsFailed:
			soundType = new EUISoundType?(EUISoundType.QuestFailed);
			text = string.Format("NotifierQuestFail".Localized(null), quest.Template.Name);
			break;
		case EQuestStatus.Expired:
			soundType = new EUISoundType?(EUISoundType.QuestFailed);
			break;
		default:
			text = null;
			break;
		}
		if (text != null && Singleton<NotificationManagerClass>.Instantiated)
		{
			NotificationManagerClass.DisplayNotification(new GClass2555
			{
				Text = text,
				SoundType = soundType,
				ShowImmediately = showImmediately
			});
		}
	}

	// Token: 0x06010B4C RID: 68428 RVA: 0x00639384 File Offset: 0x00637584
	public override void TryNotifyConditionChanged(QuestClass quest)
	{
		if (!quest.Template.CanShowNotificationsInGame)
		{
			return;
		}
		Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.QuestSubTrackComplete);
		NotificationManagerClass.DisplayNotification(new GClass2555
		{
			Text = "Subtask completed:".Localized(null) + " " + quest.Template.Name
		});
	}

	// Token: 0x06010B4D RID: 68429 RVA: 0x0022DB9D File Offset: 0x0022BD9D
	public override void TryToInstantComplete(QuestClass conditional)
	{
	}

	// Token: 0x06010B4E RID: 68430 RVA: 0x006393DC File Offset: 0x006375DC
	public override void FailConditional(QuestClass quest)
	{
		GClass4005.Class3623 @class = new GClass4005.Class3623();
		@class.gclass4005_0 = this;
		@class.quest = quest;
		this.IBackEndSession.QuestFail(@class.quest.Id, new Callback(@class.method_0));
	}

	// Token: 0x06010B4F RID: 68431 RVA: 0x00639420 File Offset: 0x00637620
	public void method_4(GClass3996 quest)
	{
		if (quest.QuestStatus == EQuestStatus.Started || quest.QuestStatus == EQuestStatus.AvailableForFinish)
		{
			quest.SetStatus(EQuestStatus.Fail, true, false);
		}
		if (quest.QuestStatus == EQuestStatus.Locked || quest.QuestStatus == EQuestStatus.AvailableForStart || quest.QuestStatus == EQuestStatus.Expired)
		{
			base.Quests.Remove(quest);
		}
		if (quest.QuestStatus == EQuestStatus.Expired)
		{
			base.Quests.RemoveQuestTemplate(quest.Template);
		}
	}

	// Token: 0x06010B50 RID: 68432 RVA: 0x0022DB9F File Offset: 0x0022BD9F
	public override void Dispose()
	{
		base.Quests.OnQuestExpired -= this.method_4;
		this.GClass4024_0.OnConditionQuestTimeExpired -= this.TryNotifyConditionalStatusChanged;
		base.Dispose();
	}

	// Token: 0x06010B51 RID: 68433 RVA: 0x0063948C File Offset: 0x0063768C
	public Task method_5(IEnumerable<GClass3411> rewards)
	{
		GClass4005.Struct1292 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.rewards = rewards;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4005.Struct1292>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B52 RID: 68434 RVA: 0x006394D0 File Offset: 0x006376D0
	public void method_6(QuestClass quest)
	{
		IReadOnlyList<QuestRewardDataClass> readOnlyList;
		if (quest.Rewards.TryGetValue(EQuestStatus.Success, out readOnlyList) && !readOnlyList.IsNullOrEmpty<QuestRewardDataClass>())
		{
			HashSet<MongoID> hashSet = new HashSet<MongoID>();
			foreach (QuestRewardDataClass questRewardDataClass in readOnlyList)
			{
				if (((questRewardDataClass != null) ? questRewardDataClass.items : null) != null)
				{
					foreach (FlatItemsDataClass flatItemsDataClass in questRewardDataClass.items)
					{
						hashSet.Add(flatItemsDataClass._id.ToString());
					}
				}
			}
			foreach (QuestRewardDataClass questRewardDataClass2 in readOnlyList)
			{
				if (((questRewardDataClass2 != null) ? questRewardDataClass2.items : null) != null)
				{
					foreach (FlatItemsDataClass flatItemsDataClass2 in questRewardDataClass2.items)
					{
						if (flatItemsDataClass2.parentId == null)
						{
							flatItemsDataClass2.slotId = null;
						}
						else if (flatItemsDataClass2.parentId == null || !hashSet.Contains(flatItemsDataClass2.parentId.Value.ToString()))
						{
							flatItemsDataClass2.parentId = null;
							flatItemsDataClass2.slotId = null;
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x0400CD00 RID: 52480
	[CompilerGenerated]
	[NonSerialized]
	public IBackEndSession IBackEndSession_1;

	// Token: 0x0400CD01 RID: 52481
	[NonSerialized]
	public GClass4024<QuestClass> Gclass4024_0;

	// Token: 0x020038E2 RID: 14562
	[CompilerGenerated]
	public class Class3623
	{
		// Token: 0x0601597F RID: 88447 RVA: 0x0026336D File Offset: 0x0026156D
		public void method_0(IResult _)
		{
			this.gclass4005_0.GClass4023_0.ClearConditions(this.quest);
		}

		// Token: 0x040125A3 RID: 75171
		public GClass4005 gclass4005_0;

		// Token: 0x040125A4 RID: 75172
		public QuestClass quest;
	}
}
