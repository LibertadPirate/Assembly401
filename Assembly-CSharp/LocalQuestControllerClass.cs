using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x0200219B RID: 8603
public class LocalQuestControllerClass : GClass4005
{
	// Token: 0x06010B53 RID: 68435 RVA: 0x0022DBD6 File Offset: 0x0022BDD6
	public LocalQuestControllerClass(Profile profile, InventoryController inventoryController, IQuestActions session) : base(profile, inventoryController, session)
	{
		this.IQuestActions = session;
	}

	// Token: 0x06010B54 RID: 68436 RVA: 0x0022DBE8 File Offset: 0x0022BDE8
	public override void Run()
	{
		base.Run();
		this.method_7().HandleExceptions();
	}

	// Token: 0x06010B55 RID: 68437 RVA: 0x00639658 File Offset: 0x00637858
	public Task method_7()
	{
		LocalQuestControllerClass.Struct1296 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.LocalQuestControllerClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LocalQuestControllerClass.Struct1296>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B56 RID: 68438 RVA: 0x0022DBFB File Offset: 0x0022BDFB
	public override QuestControllerAbstractClass<QuestClass> InitConditionsConnectorsManager()
	{
		base.GClass4024_0 = new GClass4029(this.Profile, this.InventoryController_0, base.Quests, this.Achievements, base.IBackEndSession);
		return base.GClass4024_0;
	}

	// Token: 0x06010B57 RID: 68439 RVA: 0x0063969C File Offset: 0x0063789C
	public override Task<IResult> AcceptQuest(QuestClass quest, bool runNetworkTransaction)
	{
		LocalQuestControllerClass.Struct1293 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.LocalQuestControllerClass = this;
		@struct.quest = quest;
		@struct.runNetworkTransaction = runNetworkTransaction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LocalQuestControllerClass.Struct1293>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B58 RID: 68440 RVA: 0x006396F0 File Offset: 0x006378F0
	public override Task<GStruct154<GStruct426<QuestClass>>> FinishQuest(QuestClass quest, bool runNetworkTransaction)
	{
		LocalQuestControllerClass.Struct1294 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct154<GStruct426<QuestClass>>>.Create();
		@struct.LocalQuestControllerClass = this;
		@struct.quest = quest;
		@struct.runNetworkTransaction = runNetworkTransaction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LocalQuestControllerClass.Struct1294>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B59 RID: 68441 RVA: 0x00639744 File Offset: 0x00637944
	public override Task<IResult> HandoverItem(QuestClass quest, ConditionItem condition, Item[] items, bool runNetworkTransaction)
	{
		LocalQuestControllerClass.Struct1295 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.LocalQuestControllerClass = this;
		@struct.quest = quest;
		@struct.condition = condition;
		@struct.items = items;
		@struct.runNetworkTransaction = runNetworkTransaction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LocalQuestControllerClass.Struct1295>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010B5A RID: 68442 RVA: 0x0022DC2C File Offset: 0x0022BE2C
	public override void SetConditionalStatus(QuestClass quest, EQuestStatus status)
	{
		quest.TransitionStatus(status, false);
		base.method_0(quest.Rewards, status);
	}

	// Token: 0x0400CD02 RID: 52482
	[NonSerialized]
	public IQuestActions IQuestActions;

	// Token: 0x020038E4 RID: 14564
	[CompilerGenerated]
	[Serializable]
	public class Class3624
	{
		// Token: 0x06015984 RID: 88452 RVA: 0x002633A7 File Offset: 0x002615A7
		public int method_0(GClass1433 x)
		{
			return x.count;
		}

		// Token: 0x040125A9 RID: 75177
		public static readonly LocalQuestControllerClass.Class3624 class3624_0 = new LocalQuestControllerClass.Class3624();

		// Token: 0x040125AA RID: 75178
		public static Func<GClass1433, int> func_0;
	}

	// Token: 0x020038E5 RID: 14565
	[CompilerGenerated]
	public class Class3625
	{
		// Token: 0x06015986 RID: 88454 RVA: 0x002633B7 File Offset: 0x002615B7
		public bool method_0(Condition condition)
		{
			return this.testQuest.IsConditionDone(condition);
		}

		// Token: 0x040125AB RID: 75179
		public QuestClass testQuest;
	}
}
