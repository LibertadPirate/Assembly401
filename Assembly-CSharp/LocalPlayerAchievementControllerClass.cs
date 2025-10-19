using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x02002190 RID: 8592
public class LocalPlayerAchievementControllerClass : GClass4010
{
	// Token: 0x06010B21 RID: 68385 RVA: 0x0022D96A File Offset: 0x0022BB6A
	public LocalPlayerAchievementControllerClass(Profile profile, InventoryController inventoryController, QuestBookClass questBook, IQuestActions session, bool updateAchievements = true) : base(profile, inventoryController, session, updateAchievements)
	{
		this.QuestBookClass = questBook;
		this.IQuestActions = session;
	}

	// Token: 0x06010B22 RID: 68386 RVA: 0x0022D987 File Offset: 0x0022BB87
	public override QuestControllerAbstractClass<AchievementTaskClass> InitConditionsConnectorsManager()
	{
		this.Gclass4024_0 = new GClass4027(this.Profile, this.InventoryController_0, this.QuestBookClass, this.IBackEndSession);
		return this.Gclass4024_0;
	}

	// Token: 0x06010B23 RID: 68387 RVA: 0x006389F0 File Offset: 0x00636BF0
	public override Task<GStruct154<GStruct426<AchievementTaskClass>>> FinishAchievement(AchievementTaskClass quest, bool runNetworkTransaction)
	{
		LocalPlayerAchievementControllerClass.Struct1290 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct154<GStruct426<AchievementTaskClass>>>.Create();
		@struct.LocalPlayerAchievementControllerClass = this;
		@struct.quest = quest;
		@struct.runNetworkTransaction = runNetworkTransaction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LocalPlayerAchievementControllerClass.Struct1290>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B24 RID: 68388 RVA: 0x0022D9B2 File Offset: 0x0022BBB2
	public override void SetConditionalStatus(AchievementTaskClass achievement, EQuestStatus status)
	{
		achievement.TransitionStatus(status, false);
		base.method_0(achievement.Rewards, status);
	}

	// Token: 0x0400CCF9 RID: 52473
	[NonSerialized]
	public QuestBookClass QuestBookClass;

	// Token: 0x0400CCFA RID: 52474
	[NonSerialized]
	public IQuestActions IQuestActions;

	// Token: 0x020038D7 RID: 14551
	[CompilerGenerated]
	public class Class3614
	{
		// Token: 0x0601595C RID: 88412 RVA: 0x002631A8 File Offset: 0x002613A8
		public bool method_0(Condition condition)
		{
			return this.testAchievement.IsConditionDone(condition);
		}

		// Token: 0x04012578 RID: 75128
		public AchievementTaskClass testAchievement;
	}
}
