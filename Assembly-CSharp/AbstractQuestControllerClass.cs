using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x0200217F RID: 8575
public abstract class AbstractQuestControllerClass : GClass3999<QuestClass>
{
	// Token: 0x1400046E RID: 1134
	// (add) Token: 0x06010ABF RID: 68287 RVA: 0x006383C8 File Offset: 0x006365C8
	// (remove) Token: 0x06010AC0 RID: 68288 RVA: 0x00638400 File Offset: 0x00636600
	public event Action<QuestClass> OnNewQuestsAdded
	{
		[CompilerGenerated]
		add
		{
			Action<QuestClass> action = this.action_3;
			Action<QuestClass> action2;
			do
			{
				action2 = action;
				Action<QuestClass> value2 = (Action<QuestClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<QuestClass>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<QuestClass> action = this.action_3;
			Action<QuestClass> action2;
			do
			{
				action2 = action;
				Action<QuestClass> value2 = (Action<QuestClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<QuestClass>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002C42 RID: 11330
	// (get) Token: 0x06010AC1 RID: 68289 RVA: 0x0022D5B6 File Offset: 0x0022B7B6
	// (set) Token: 0x06010AC2 RID: 68290 RVA: 0x0022D5BE File Offset: 0x0022B7BE
	public QuestBookClass Quests { get; set; }

	// Token: 0x06010AC3 RID: 68291 RVA: 0x0022D5C7 File Offset: 0x0022B7C7
	public AbstractQuestControllerClass(Profile profile, InventoryController inventoryController) : base(profile, inventoryController)
	{
	}

	// Token: 0x06010AC4 RID: 68292 RVA: 0x00638438 File Offset: 0x00636638
	public override GClass1634<QuestClass> CreateConditionalList()
	{
		this.Quests = new QuestBookClass(this.Profile.Id, this.Profile.Side, this.Profile.QuestsData, this.Profile.TaskConditionCounters, this.Profile.Info.Type, this.FromServer);
		return this.Quests;
	}

	// Token: 0x06010AC5 RID: 68293
	public abstract Task<IResult> AcceptQuest(QuestClass quest, bool runNetworkTransaction);

	// Token: 0x06010AC6 RID: 68294
	public abstract Task<GStruct154<GStruct426<QuestClass>>> FinishQuest(QuestClass quest, bool runNetworkTransaction);

	// Token: 0x06010AC7 RID: 68295
	public abstract Task<IResult> HandoverItem(QuestClass quest, ConditionItem condition, Item[] items, bool runNetworkTransaction);

	// Token: 0x06010AC8 RID: 68296 RVA: 0x0022D5D1 File Offset: 0x0022B7D1
	public virtual bool TryExecuteTransition(QuestClass quest, EQuestStatus nextStatus)
	{
		return false;
	}

	// Token: 0x06010AC9 RID: 68297 RVA: 0x0022D5D4 File Offset: 0x0022B7D4
	public bool IsQuestForCurrentProfile(QuestClass quest)
	{
		return quest.Template.PlayerGroup == this.Profile.Side.ToPlayerGroup();
	}

	// Token: 0x06010ACA RID: 68298 RVA: 0x0022D5F3 File Offset: 0x0022B7F3
	public IEnumerable<QuestClass> NewQuests(string traderId = null)
	{
		AbstractQuestControllerClass.Class3608 @class = new AbstractQuestControllerClass.Class3608(-2);
		@class.AbstractQuestControllerClass = this;
		@class.string_1 = traderId;
		return @class;
	}

	// Token: 0x06010ACB RID: 68299 RVA: 0x0022D60A File Offset: 0x0022B80A
	public override void ManageConditional(QuestClass conditional)
	{
		base.ManageConditional(conditional);
		Action<QuestClass> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(conditional);
	}

	// Token: 0x06010ACC RID: 68300 RVA: 0x0022D624 File Offset: 0x0022B824
	public override void OnConditionalStatusChangedEvent(QuestClass conditional, bool notify)
	{
		base.OnConditionalStatusChangedEvent(conditional, notify);
	}

	// Token: 0x0400CC80 RID: 52352
	[CompilerGenerated]
	private Action<QuestClass> action_3;

	// Token: 0x0400CC81 RID: 52353
	[CompilerGenerated]
	[NonSerialized]
	public QuestBookClass QuestBookClass;

	// Token: 0x0400CC82 RID: 52354
	public GClass1638 Achievements;
}
