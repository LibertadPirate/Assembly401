using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x02002194 RID: 8596
public abstract class GClass4024<T> : QuestControllerAbstractClass<T> where T : IConditional
{
	// Token: 0x1400046F RID: 1135
	// (add) Token: 0x06010B2D RID: 68397 RVA: 0x00638B48 File Offset: 0x00636D48
	// (remove) Token: 0x06010B2E RID: 68398 RVA: 0x00638B80 File Offset: 0x00636D80
	public event Action<QuestClass> OnConditionQuestTimeExpired
	{
		[CompilerGenerated]
		add
		{
			Action<QuestClass> action = this.Action_0;
			Action<QuestClass> action2;
			do
			{
				action2 = action;
				Action<QuestClass> value2 = (Action<QuestClass>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<QuestClass>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<QuestClass> action = this.Action_0;
			Action<QuestClass> action2;
			do
			{
				action2 = action;
				Action<QuestClass> value2 = (Action<QuestClass>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<QuestClass>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06010B2F RID: 68399 RVA: 0x0022DA30 File Offset: 0x0022BC30
	public GClass4024(Profile profile, InventoryController inventoryController, QuestBookClass questBook, IBackEndSession session) : base(profile, inventoryController, questBook)
	{
		this.IBackEndSession = session;
	}

	// Token: 0x06010B30 RID: 68400
	public abstract void SetConditionCurrentValue(T conditional, EQuestStatus status, Condition condition, double value, bool notify = true);

	// Token: 0x06010B31 RID: 68401 RVA: 0x00638BB8 File Offset: 0x00636DB8
	public void method_22(T quest, EQuestStatus status, ConditionQuestTime condition)
	{
		GClass4024<T>.Class3617 @class = new GClass4024<T>.Class3617();
		@class.gclass4024_0 = this;
		@class.quest = quest;
		ConditionProgressChecker conditionProgressChecker = @class.quest.ProgressCheckers[condition];
		@class.questCast = (@class.quest as QuestClass);
		if (base.method_19(@class.quest, condition))
		{
			conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(GClass4024<T>.Class3616.class3616_0.method_0));
			return;
		}
		if (@class.quest.QuestStatus != EQuestStatus.AvailableForFinish)
		{
			if (@class.quest.QuestStatus != EQuestStatus.Success)
			{
				conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
				double num = (double)((float)@class.questCast.StartTime + condition.value) - EFTDateTimeClass.UtcNowUnix;
				if (num > 0.0)
				{
					GClass4024<T>.Class3618 class2 = new GClass4024<T>.Class3618();
					class2.timer = StaticManager.Instance.StartBehaviourTimer((float)num, new Action(@class.method_1));
					conditionProgressChecker.OnDisconnect += class2.method_0;
					return;
				}
				base.ClearConditions(@class.quest);
				this.OnConditionValueChanged(@class.quest, status, condition, true);
				Action<QuestClass> action_ = this.Action_0;
				if (action_ != null)
				{
					action_(@class.questCast);
				}
				@class.quest.SetStatus(EQuestStatus.Fail, true, false);
				return;
			}
		}
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(GClass4024<T>.Class3616.class3616_0.method_1));
	}

	// Token: 0x0400CCFC RID: 52476
	[CompilerGenerated]
	[NonSerialized]
	public Action<QuestClass> Action_0;

	// Token: 0x0400CCFD RID: 52477
	[NonSerialized]
	public IBackEndSession IBackEndSession;

	// Token: 0x020038DB RID: 14555
	[CompilerGenerated]
	[Serializable]
	public class Class3616
	{
		// Token: 0x06015967 RID: 88423 RVA: 0x00263214 File Offset: 0x00261414
		public double method_0(ConditionProgressChecker _)
		{
			return 0.10000000149011612;
		}

		// Token: 0x06015968 RID: 88424 RVA: 0x0026321F File Offset: 0x0026141F
		public double method_1(ConditionProgressChecker _)
		{
			return 0.10000000149011612;
		}

		// Token: 0x0401258A RID: 75146
		public static readonly GClass4024<TConditional>.Class3616 class3616_0 = new GClass4024<TConditional>.Class3616();

		// Token: 0x0401258B RID: 75147
		public static Func<ConditionProgressChecker, double> func_0;

		// Token: 0x0401258C RID: 75148
		public static Func<ConditionProgressChecker, double> func_1;
	}

	// Token: 0x020038DC RID: 14556
	[CompilerGenerated]
	public class Class3617
	{
		// Token: 0x0601596A RID: 88426 RVA: 0x00263232 File Offset: 0x00261432
		public double method_0(ConditionProgressChecker _)
		{
			return (double)((float)(EFTDateTimeClass.UtcNowUnix - (double)this.questCast.StartTime));
		}

		// Token: 0x0601596B RID: 88427 RVA: 0x0071C324 File Offset: 0x0071A524
		public void method_1()
		{
			if (this.gclass4024_0.IBackEndSession != null && this.questCast.Template != null && (this.quest.QuestStatus == EQuestStatus.Started || this.quest.QuestStatus == EQuestStatus.AvailableForFinish))
			{
				IBackEndSession ibackEndSession = this.gclass4024_0.IBackEndSession;
				string id = this.quest.Id;
				Callback callback;
				if ((callback = this.callback_0) == null)
				{
					callback = (this.callback_0 = new Callback(this.method_2));
				}
				ibackEndSession.QuestFail(id, callback);
				this.quest.SetStatus(EQuestStatus.Fail, true, false);
				return;
			}
			Debug.LogError("Can't fail quest: " + this.quest.Id);
		}

		// Token: 0x0601596C RID: 88428 RVA: 0x00263248 File Offset: 0x00261448
		public void method_2(IResult _)
		{
			this.gclass4024_0.ClearConditions(this.quest);
		}

		// Token: 0x0401258D RID: 75149
		public QuestClass questCast;

		// Token: 0x0401258E RID: 75150
		public GClass4024<T> gclass4024_0;

		// Token: 0x0401258F RID: 75151
		public T quest;

		// Token: 0x04012590 RID: 75152
		public Callback callback_0;
	}

	// Token: 0x020038DD RID: 14557
	[CompilerGenerated]
	public class Class3618
	{
		// Token: 0x0601596E RID: 88430 RVA: 0x00263263 File Offset: 0x00261463
		public void method_0(ConditionProgressChecker _)
		{
			StaticManager.Instance.StopBehaviourTimer(ref this.timer);
		}

		// Token: 0x04012591 RID: 75153
		public IEnumerator timer;
	}
}
