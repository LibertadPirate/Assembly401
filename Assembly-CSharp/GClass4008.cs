using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x0200219C RID: 8604
public class GClass4008 : GClass4005
{
	// Token: 0x17002C62 RID: 11362
	// (get) Token: 0x06010B5B RID: 68443 RVA: 0x0022DC43 File Offset: 0x0022BE43
	public override bool FromServer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06010B5C RID: 68444 RVA: 0x0022DC46 File Offset: 0x0022BE46
	public GClass4008(Profile profile, InventoryController inventoryController, IBackEndSession session) : base(profile, inventoryController, session)
	{
	}

	// Token: 0x06010B5D RID: 68445 RVA: 0x0022DC51 File Offset: 0x0022BE51
	public override QuestControllerAbstractClass<QuestClass> InitConditionsConnectorsManager()
	{
		base.GClass4024_0 = new GClass4033(this.Profile, this.InventoryController_0, base.Quests, base.IBackEndSession);
		return base.GClass4024_0;
	}

	// Token: 0x06010B5E RID: 68446 RVA: 0x006397A8 File Offset: 0x006379A8
	public override Task<IResult> AcceptQuest(QuestClass quest, bool runNetworkTransaction)
	{
		GClass4008.Struct1297 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass4008_0 = this;
		@struct.quest = quest;
		@struct.runNetworkTransaction = runNetworkTransaction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4008.Struct1297>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B5F RID: 68447 RVA: 0x006397FC File Offset: 0x006379FC
	public override Task<GStruct154<GStruct426<QuestClass>>> FinishQuest(QuestClass quest, bool runNetworkTransaction)
	{
		GClass4008.Struct1298 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct154<GStruct426<QuestClass>>>.Create();
		@struct.gclass4008_0 = this;
		@struct.quest = quest;
		@struct.runNetworkTransaction = runNetworkTransaction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4008.Struct1298>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B60 RID: 68448 RVA: 0x00639850 File Offset: 0x00637A50
	public override Task<IResult> HandoverItem(QuestClass quest, ConditionItem condition, Item[] items, bool runNetworkTransaction)
	{
		GClass4008.Struct1299 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass4008_0 = this;
		@struct.quest = quest;
		@struct.condition = condition;
		@struct.items = items;
		@struct.runNetworkTransaction = runNetworkTransaction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass4008.Struct1299>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B61 RID: 68449 RVA: 0x006398B4 File Offset: 0x00637AB4
	public void QuestConditionValueChanged(int questId, EQuestStatus status, MongoID conditionId, double value, bool notify = true)
	{
		QuestClass conditional = base.ConditionalBook.GetConditional(questId);
		if (conditional == null)
		{
			Debug.LogError("Quest with id (" + questId.ToString() + ") is null!");
			return;
		}
		Condition condition = conditional.GetCondition(conditionId);
		if (condition == null)
		{
			condition = conditional.GetVisibilityCondition(conditionId);
			if (condition == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Condition with id (",
					conditionId,
					") for quest (",
					conditional.Id,
					") is null."
				}));
				return;
			}
		}
		if (!(condition is ConditionCompleteCondition) && !conditional.CheckVisibilityStatus(condition))
		{
			return;
		}
		base.GClass4024_0.SetConditionCurrentValue(conditional, status, condition, value, notify);
	}

	// Token: 0x06010B62 RID: 68450 RVA: 0x0022DC7C File Offset: 0x0022BE7C
	public override void SetConditionalStatus(QuestClass quest, EQuestStatus status)
	{
		quest.TransitionStatus(status, false);
	}

	// Token: 0x020038EA RID: 14570
	[CompilerGenerated]
	[Serializable]
	public class Class3626
	{
		// Token: 0x06015991 RID: 88465 RVA: 0x00263411 File Offset: 0x00261611
		public int method_0(Item item)
		{
			return item.StackObjectsCount;
		}

		// Token: 0x040125C8 RID: 75208
		public static readonly GClass4008.Class3626 class3626_0 = new GClass4008.Class3626();

		// Token: 0x040125C9 RID: 75209
		public static Func<Item, int> func_0;
	}
}
