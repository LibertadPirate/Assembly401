using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x0200219D RID: 8605
public class GClass4007 : LocalQuestControllerClass
{
	// Token: 0x06010B63 RID: 68451 RVA: 0x0022DC86 File Offset: 0x0022BE86
	public GClass4007(Profile profile, InventoryController inventoryController, IPlayerSearchController searchController, IQuestActions session) : base(profile, inventoryController, session)
	{
		this.IplayerSearchController_0 = searchController;
	}

	// Token: 0x06010B64 RID: 68452 RVA: 0x0022DC99 File Offset: 0x0022BE99
	public override Task<IResult> AcceptQuest(QuestClass quest, bool runNetworkTransaction)
	{
		this.SetConditionalStatus(quest, EQuestStatus.Started);
		return SuccessfulResult.Task;
	}

	// Token: 0x06010B65 RID: 68453 RVA: 0x00639964 File Offset: 0x00637B64
	public override Task<GStruct154<GStruct426<QuestClass>>> FinishQuest(QuestClass quest, bool runNetworkTransaction)
	{
		GClass4007.Struct1300 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct154<GStruct426<QuestClass>>>.Create();
		@struct.gclass4007_0 = this;
		@struct.quest = quest;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4007.Struct1300>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B66 RID: 68454 RVA: 0x006399B0 File Offset: 0x00637BB0
	public override Task<IResult> HandoverItem(QuestClass quest, ConditionItem condition, Item[] items, bool runNetworkTransaction)
	{
		GStruct154<GClass3434> gstruct = InteractionsHandlerClass.HandoverQuest(quest, items, condition, this.InventoryController_0, this, false);
		if (gstruct.Failed)
		{
			NotificationManagerClass.DisplayWarningNotification(gstruct.Error.Localized<Error>(), ENotificationDurationType.Default);
			return new FailedResult("Failed to handover item", 0).Task;
		}
		GClass1433[] source = ConditionHandoverItem.ConvertToHandoverItems(items);
		TaskConditionCounterClass taskConditionCounter = this.Profile.GetTaskConditionCounter(quest, condition.id);
		taskConditionCounter.Value += source.Sum(new Func<GClass1433, int>(GClass4007.Class3627.class3627_0.method_0));
		quest.CheckForStatusChange(false, true);
		quest.ProgressCheckers[condition].CallConditionChanged();
		return SuccessfulResult.Task;
	}

	// Token: 0x06010B67 RID: 68455 RVA: 0x00639A64 File Offset: 0x00637C64
	public void ManageQuestStatusesForPveOfflineGameEnd()
	{
		using (List<QuestDataClass>.Enumerator enumerator = this.Profile.QuestsData.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass4007.Class3629 @class = new GClass4007.Class3629();
				@class.questStatus = enumerator.Current;
				if (@class.questStatus.Template != null)
				{
					QuestClass questClass = base.Quests.FirstOrDefault(new Func<QuestClass, bool>(@class.method_0));
					if (questClass != null)
					{
						if (questClass.StatusHasBeenChangedInPveOffline && (questClass.QuestStatus == EQuestStatus.Fail || questClass.QuestStatus == EQuestStatus.FailRestartable))
						{
							@class.questStatus.Status = EQuestStatus.MarkedAsFailed;
						}
					}
					else
					{
						Debug.LogError("Quest with id " + @class.questStatus.Template.Id + " wasn't found!");
					}
				}
			}
		}
	}

	// Token: 0x0400CD03 RID: 52483
	[NonSerialized]
	public IPlayerSearchController IplayerSearchController_0;

	// Token: 0x020038EE RID: 14574
	[CompilerGenerated]
	[Serializable]
	public class Class3627
	{
		// Token: 0x0601599A RID: 88474 RVA: 0x00263457 File Offset: 0x00261657
		public int method_0(GClass1433 x)
		{
			return x.count;
		}

		// Token: 0x040125E1 RID: 75233
		public static readonly GClass4007.Class3627 class3627_0 = new GClass4007.Class3627();

		// Token: 0x040125E2 RID: 75234
		public static Func<GClass1433, int> func_0;
	}

	// Token: 0x020038EF RID: 14575
	[CompilerGenerated]
	public class Class3628
	{
		// Token: 0x0601599C RID: 88476 RVA: 0x00263467 File Offset: 0x00261667
		public bool method_0(Condition condition)
		{
			return this.testQuest.IsConditionDone(condition);
		}

		// Token: 0x040125E3 RID: 75235
		public QuestClass testQuest;
	}

	// Token: 0x020038F0 RID: 14576
	[CompilerGenerated]
	public class Class3629
	{
		// Token: 0x0601599E RID: 88478 RVA: 0x0026347D File Offset: 0x0026167D
		public bool method_0(QuestClass q)
		{
			return q.Template.Id == this.questStatus.Template.Id;
		}

		// Token: 0x040125E4 RID: 75236
		public QuestDataClass questStatus;
	}
}
