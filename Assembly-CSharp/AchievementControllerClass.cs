using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x02002191 RID: 8593
public class AchievementControllerClass : GClass4010
{
	// Token: 0x17002C5F RID: 11359
	// (get) Token: 0x06010B25 RID: 68389 RVA: 0x0022D9C9 File Offset: 0x0022BBC9
	public override bool FromServer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06010B26 RID: 68390 RVA: 0x0022D9CC File Offset: 0x0022BBCC
	public AchievementControllerClass(Profile profile, InventoryController inventoryController, QuestBookClass questBook, IBackEndSession session, bool updateAchievements) : base(profile, inventoryController, session, updateAchievements)
	{
		this.QuestBookClass = questBook;
	}

	// Token: 0x06010B27 RID: 68391 RVA: 0x0022D9E1 File Offset: 0x0022BBE1
	public override QuestControllerAbstractClass<AchievementTaskClass> InitConditionsConnectorsManager()
	{
		this.Gclass4024_0 = new GClass4032(this.Profile, this.InventoryController_0, this.QuestBookClass, this.IBackEndSession);
		return this.Gclass4024_0;
	}

	// Token: 0x06010B28 RID: 68392 RVA: 0x00638A44 File Offset: 0x00636C44
	public override Task<GStruct154<GStruct426<AchievementTaskClass>>> FinishAchievement(AchievementTaskClass achievement, bool runNetworkTransaction)
	{
		AchievementControllerClass.Struct1291 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct154<GStruct426<AchievementTaskClass>>>.Create();
		@struct.AchievementControllerClass = this;
		@struct.achievement = achievement;
		@struct.runNetworkTransaction = runNetworkTransaction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AchievementControllerClass.Struct1291>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B29 RID: 68393 RVA: 0x00638A98 File Offset: 0x00636C98
	public void AchievementConditionValueChanged(int questId, EQuestStatus status, MongoID conditionId, double value, bool notify = true)
	{
		AchievementTaskClass conditional = base.ConditionalBook.GetConditional(questId);
		if (conditional == null)
		{
			Debug.LogError("Achievement with id (" + questId.ToString() + ") is null!");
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
		this.Gclass4024_0.SetConditionCurrentValue(conditional, status, condition, value, notify);
	}

	// Token: 0x06010B2A RID: 68394 RVA: 0x0022DA0C File Offset: 0x0022BC0C
	public override void SetConditionalStatus(AchievementTaskClass achievement, EQuestStatus status)
	{
		achievement.TransitionStatus(status, false);
	}

	// Token: 0x0400CCFB RID: 52475
	[NonSerialized]
	public QuestBookClass QuestBookClass;

	// Token: 0x020038D9 RID: 14553
	[CompilerGenerated]
	[Serializable]
	public class Class3615
	{
		// Token: 0x06015961 RID: 88417 RVA: 0x002631D8 File Offset: 0x002613D8
		public IEnumerable<Item> method_0(GClass3411 reward)
		{
			return reward.Item.GetAllItems();
		}

		// Token: 0x06015962 RID: 88418 RVA: 0x002631E5 File Offset: 0x002613E5
		public IEnumerable<ResourceKey> method_1(Item x)
		{
			return x.Template.AllResources;
		}

		// Token: 0x0401257F RID: 75135
		public static readonly AchievementControllerClass.Class3615 class3615_0 = new AchievementControllerClass.Class3615();

		// Token: 0x04012580 RID: 75136
		public static Func<GClass3411, IEnumerable<Item>> func_0;

		// Token: 0x04012581 RID: 75137
		public static Func<Item, IEnumerable<ResourceKey>> func_1;
	}
}
