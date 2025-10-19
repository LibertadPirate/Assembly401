using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using EFT.Quests;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02002118 RID: 8472
public abstract class AbstractQuestClass<T> : IConditional, IDisposable where T : AbstractQuestClass<T>
{
	// Token: 0x14000463 RID: 1123
	// (add) Token: 0x060108CB RID: 67787 RVA: 0x00630C38 File Offset: 0x0062EE38
	// (remove) Token: 0x060108CC RID: 67788 RVA: 0x00630C70 File Offset: 0x0062EE70
	public event Action<T, bool> OnStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<T, bool> action = this.Action_0;
			Action<T, bool> action2;
			do
			{
				action2 = action;
				Action<T, bool> value2 = (Action<T, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<T, bool>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<T, bool> action = this.Action_0;
			Action<T, bool> action2;
			do
			{
				action2 = action;
				Action<T, bool> value2 = (Action<T, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<T, bool>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000464 RID: 1124
	// (add) Token: 0x060108CD RID: 67789 RVA: 0x00630CA8 File Offset: 0x0062EEA8
	// (remove) Token: 0x060108CE RID: 67790 RVA: 0x00630CE0 File Offset: 0x0062EEE0
	public event Action<T> OnConditionChanged
	{
		[CompilerGenerated]
		add
		{
			Action<T> action = this.Action_1;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<T> action = this.Action_1;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002BCF RID: 11215
	// (get) Token: 0x060108CF RID: 67791 RVA: 0x0022C499 File Offset: 0x0022A699
	public string Id { get; }

	// Token: 0x17002BD0 RID: 11216
	// (get) Token: 0x060108D0 RID: 67792
	public abstract ConditionsDict Conditions { get; }

	// Token: 0x17002BD1 RID: 11217
	// (get) Token: 0x060108D1 RID: 67793 RVA: 0x0022C4A1 File Offset: 0x0022A6A1
	public ConditionCounterManager ConditionCountersManager { get; }

	// Token: 0x17002BD2 RID: 11218
	// (get) Token: 0x060108D2 RID: 67794 RVA: 0x0022C4A9 File Offset: 0x0022A6A9
	public Dictionary<Condition, ConditionProgressChecker> ProgressCheckers { get; } = new Dictionary<Condition, ConditionProgressChecker>();

	// Token: 0x17002BD3 RID: 11219
	// (get) Token: 0x060108D3 RID: 67795 RVA: 0x0022C4B1 File Offset: 0x0022A6B1
	// (set) Token: 0x060108D4 RID: 67796 RVA: 0x0022C4B9 File Offset: 0x0022A6B9
	public HashSet<MongoID> CompletedConditions { get; set; } = new HashSet<MongoID>();

	// Token: 0x17002BD4 RID: 11220
	// (get) Token: 0x060108D5 RID: 67797
	public abstract ETaskPlayerSide PlayerSide { get; }

	// Token: 0x17002BD5 RID: 11221
	// (get) Token: 0x060108D6 RID: 67798
	public abstract Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> Rewards { get; }

	// Token: 0x17002BD6 RID: 11222
	// (get) Token: 0x060108D7 RID: 67799
	public abstract bool ReadyToFail { get; }

	// Token: 0x17002BD7 RID: 11223
	// (get) Token: 0x060108D8 RID: 67800
	public abstract bool ServerOnly { get; }

	// Token: 0x17002BD8 RID: 11224
	// (get) Token: 0x060108D9 RID: 67801
	public abstract bool InstantComplete { get; }

	// Token: 0x17002BD9 RID: 11225
	// (get) Token: 0x060108DA RID: 67802 RVA: 0x0022C4C2 File Offset: 0x0022A6C2
	// (set) Token: 0x060108DB RID: 67803 RVA: 0x0022C4CA File Offset: 0x0022A6CA
	public EQuestStatus QuestStatus { get; set; }

	// Token: 0x17002BDA RID: 11226
	// (get) Token: 0x060108DC RID: 67804
	public abstract IReadOnlyDictionary<EQuestStatus, EQuestStatus[]> StatusTransition { get; }

	// Token: 0x17002BDB RID: 11227
	// (get) Token: 0x060108DD RID: 67805 RVA: 0x0022C4D3 File Offset: 0x0022A6D3
	public virtual EQuestStatus[] CurrentStatusTransitions
	{
		get
		{
			return this.StatusTransition[this.QuestStatus];
		}
	}

	// Token: 0x17002BDC RID: 11228
	// (get) Token: 0x060108DE RID: 67806
	public abstract string Description { get; }

	// Token: 0x17002BDD RID: 11229
	// (get) Token: 0x060108DF RID: 67807
	public abstract Sprite Sprite { get; }

	// Token: 0x060108E0 RID: 67808 RVA: 0x00630D18 File Offset: 0x0062EF18
	public AbstractQuestClass(string id, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters)
	{
		this.Id = id;
		this.ConditionCountersManager = new ConditionCounterManager(this, conditionCounters);
	}

	// Token: 0x060108E1 RID: 67809 RVA: 0x0022C4E6 File Offset: 0x0022A6E6
	public virtual bool IsDone()
	{
		return this.QuestStatus == EQuestStatus.Success;
	}

	// Token: 0x060108E2 RID: 67810
	public abstract void SetStatus(EQuestStatus status, bool notify, bool fromServer);

	// Token: 0x060108E3 RID: 67811
	public abstract void CheckForStatusChange(EQuestStatus status, bool notify, bool fromServer, bool canFail, Action<T> onFailed = null, bool recursive = false);

	// Token: 0x060108E4 RID: 67812
	public abstract Task LoadSprite(GInterface221 session);

	// Token: 0x060108E5 RID: 67813 RVA: 0x0022C4F1 File Offset: 0x0022A6F1
	public void method_0(T conditional, bool notify)
	{
		Action<T, bool> action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_(conditional, notify);
	}

	// Token: 0x060108E6 RID: 67814 RVA: 0x0022C505 File Offset: 0x0022A705
	public void method_1(T conditional)
	{
		Action<T> action_ = this.Action_1;
		if (action_ == null)
		{
			return;
		}
		action_(conditional);
	}

	// Token: 0x060108E7 RID: 67815 RVA: 0x00630D6C File Offset: 0x0062EF6C
	public void method_2(bool fromServer, bool canFail)
	{
		foreach (EQuestStatus equestStatus in this.CurrentStatusTransitions)
		{
			if (equestStatus > this.QuestStatus)
			{
				this.CheckForStatusChange(equestStatus, true, fromServer, canFail, null, true);
			}
		}
	}

	// Token: 0x060108E8 RID: 67816 RVA: 0x00630DA8 File Offset: 0x0062EFA8
	public IEnumerable<TCondition> GetConditions<TCondition>(EQuestStatus status) where TCondition : Condition
	{
		GClass1631 source;
		if (!this.Conditions.TryGetValue(status, out source))
		{
			return Array.Empty<TCondition>();
		}
		return source.OfType<TCondition>();
	}

	// Token: 0x060108E9 RID: 67817 RVA: 0x00630DD4 File Offset: 0x0062EFD4
	[CanBeNull]
	public Condition GetCondition(MongoID conditionId)
	{
		AbstractQuestClass<T>.Class3541 @class = new AbstractQuestClass<T>.Class3541();
		@class.conditionId = conditionId;
		return this.Conditions.SelectMany(new Func<KeyValuePair<EQuestStatus, GClass1631>, IEnumerable<Condition>>(AbstractQuestClass<T>.Class3540.class3540_0.method_0)).FirstOrDefault(new Func<Condition, bool>(@class.method_0));
	}

	// Token: 0x060108EA RID: 67818 RVA: 0x00630E2C File Offset: 0x0062F02C
	[CanBeNull]
	public U method_3<U>(EQuestStatus status) where U : Condition
	{
		GStruct458 check = new GStruct458(new object[]
		{
			typeof(T)
		});
		return this.Conditions[status].GetCondition(check) as U;
	}

	// Token: 0x060108EB RID: 67819 RVA: 0x00630E70 File Offset: 0x0062F070
	[CanBeNull]
	public Condition GetVisibilityCondition(MongoID conditionId)
	{
		AbstractQuestClass<T>.Class3542 @class = new AbstractQuestClass<T>.Class3542();
		@class.conditionId = conditionId;
		return this.Conditions.SelectMany(new Func<KeyValuePair<EQuestStatus, GClass1631>, IEnumerable<Condition>>(AbstractQuestClass<T>.Class3540.class3540_0.method_1)).SelectMany(new Func<Condition, IEnumerable<Condition>>(AbstractQuestClass<T>.Class3540.class3540_0.method_2)).FirstOrDefault(new Func<Condition, bool>(@class.method_0));
	}

	// Token: 0x060108EC RID: 67820 RVA: 0x00630EEC File Offset: 0x0062F0EC
	public void CheckForStatusChange(bool fromServer, bool canFail)
	{
		foreach (EQuestStatus status in this.CurrentStatusTransitions)
		{
			this.CheckForStatusChange(status, true, fromServer, canFail, null, false);
		}
	}

	// Token: 0x060108ED RID: 67821 RVA: 0x00630F20 File Offset: 0x0062F120
	public void UpdateConditionsVisibility()
	{
		this.List_0.Clear();
		foreach (KeyValuePair<Condition, ConditionProgressChecker> keyValuePair in this.ProgressCheckers)
		{
			Condition condition;
			ConditionProgressChecker conditionProgressChecker;
			keyValuePair.Deconstruct(out condition, out conditionProgressChecker);
			Condition condition2 = condition;
			if (conditionProgressChecker is GClass4035 && this.CheckVisibilityStatus(condition2))
			{
				this.List_0.Add(condition2);
			}
		}
		foreach (Condition condition3 in this.List_0)
		{
			GClass4048.CreateProgressChecker(condition3, this.ProgressCheckers);
		}
	}

	// Token: 0x060108EE RID: 67822 RVA: 0x0022C518 File Offset: 0x0022A718
	public void method_4()
	{
		GClass4048.CreateProgressCheckers(this.Conditions, this.ProgressCheckers);
	}

	// Token: 0x060108EF RID: 67823 RVA: 0x00630FEC File Offset: 0x0062F1EC
	public bool CheckVisibilityStatus(Condition condition)
	{
		bool result;
		try
		{
			foreach (Condition condition2 in condition.VisibilityConditions)
			{
				if (!(condition2 is ConditionCounterCreator) && !this.IsConditionDone(condition2))
				{
					ConditionOneTarget conditionOneTarget = condition2 as ConditionOneTarget;
					if (conditionOneTarget == null || !this.CompletedConditions.Contains(conditionOneTarget.target))
					{
						return false;
					}
				}
			}
			result = true;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			result = false;
		}
		return result;
	}

	// Token: 0x060108F0 RID: 67824 RVA: 0x0063106C File Offset: 0x0062F26C
	public bool IsConditionDone(Condition condition)
	{
		if (this.IsDone())
		{
			return true;
		}
		ConditionProgressChecker conditionProgressChecker = this.ProgressCheckers[condition];
		bool flag;
		if (!(flag = (conditionProgressChecker.HasGetter() && conditionProgressChecker.Test())))
		{
			return false;
		}
		foreach (Condition condition2 in condition.ChildConditions)
		{
			if (condition2.IsNecessary)
			{
				flag &= this.IsConditionDone(condition2);
			}
			if (!flag)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060108F1 RID: 67825 RVA: 0x00631100 File Offset: 0x0062F300
	public void TransitionStatus(EQuestStatus status, bool fromServer)
	{
		if (this.CurrentStatusTransitions.Contains(status))
		{
			this.SetStatus(status, true, fromServer);
			this.method_2(fromServer, true);
			return;
		}
		Debug.LogErrorFormat("cant change quest status from {0} to {1}", new object[]
		{
			this.QuestStatus,
			status
		});
	}

	// Token: 0x060108F2 RID: 67826 RVA: 0x00631154 File Offset: 0x0062F354
	public bool method_5(EQuestStatus status)
	{
		bool result = false;
		if (!this.Conditions.IsNullOrEmpty<KeyValuePair<EQuestStatus, GClass1631>>() && this.Conditions.ContainsKey(status))
		{
			foreach (Condition condition in this.Conditions[status].GetCompletedConditionTemplates(this).ToList<Condition>())
			{
				if (!this.CompletedConditions.Contains(condition.id))
				{
					this.CompletedConditions.Add(condition.id);
					result = true;
				}
			}
			return result;
		}
		return false;
	}

	// Token: 0x060108F3 RID: 67827 RVA: 0x006311FC File Offset: 0x0062F3FC
	public void DisconnectConditions()
	{
		if (this.Conditions.IsNullOrEmpty<KeyValuePair<EQuestStatus, GClass1631>>())
		{
			return;
		}
		foreach (KeyValuePair<EQuestStatus, GClass1631> keyValuePair in this.Conditions)
		{
			foreach (Condition key in keyValuePair.Value)
			{
				this.ProgressCheckers[key].Disconnect();
			}
		}
	}

	// Token: 0x060108F4 RID: 67828 RVA: 0x006312A0 File Offset: 0x0062F4A0
	public override bool Equals(object otherConditional)
	{
		AbstractQuestClass<T> abstractQuestClass = otherConditional as AbstractQuestClass<T>;
		return abstractQuestClass != null && this.Id == abstractQuestClass.Id;
	}

	// Token: 0x060108F5 RID: 67829 RVA: 0x0022C52B File Offset: 0x0022A72B
	public override int GetHashCode()
	{
		return this.Id.GetHashCode();
	}

	// Token: 0x060108F6 RID: 67830 RVA: 0x0022C538 File Offset: 0x0022A738
	public void Dispose()
	{
		CompositeDisposableClass compositeDisposableClass = this.CompositeDisposableClass;
		if (compositeDisposableClass == null)
		{
			return;
		}
		compositeDisposableClass.Dispose();
	}

	// Token: 0x0400CBBA RID: 52154
	[CompilerGenerated]
	[NonSerialized]
	public Action<T, bool> Action_0;

	// Token: 0x0400CBBB RID: 52155
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_1;

	// Token: 0x0400CBBC RID: 52156
	[NonSerialized]
	public List<Condition> List_0 = new List<Condition>();

	// Token: 0x0400CBBD RID: 52157
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x0400CBBE RID: 52158
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x0400CBBF RID: 52159
	[CompilerGenerated]
	[NonSerialized]
	public ConditionCounterManager ConditionCounterManager_0;

	// Token: 0x0400CBC0 RID: 52160
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<Condition, ConditionProgressChecker> Dictionary_0;

	// Token: 0x0400CBC1 RID: 52161
	[CompilerGenerated]
	[NonSerialized]
	public HashSet<MongoID> HashSet_0;

	// Token: 0x0400CBC2 RID: 52162
	[CompilerGenerated]
	[NonSerialized]
	public EQuestStatus EquestStatus_0;

	// Token: 0x02003880 RID: 14464
	[CompilerGenerated]
	[Serializable]
	public class Class3540
	{
		// Token: 0x06015833 RID: 88115 RVA: 0x002620A6 File Offset: 0x002602A6
		public IEnumerable<Condition> method_0(KeyValuePair<EQuestStatus, GClass1631> collection)
		{
			return collection.Value;
		}

		// Token: 0x06015834 RID: 88116 RVA: 0x002620AF File Offset: 0x002602AF
		public IEnumerable<Condition> method_1(KeyValuePair<EQuestStatus, GClass1631> collection)
		{
			return collection.Value;
		}

		// Token: 0x06015835 RID: 88117 RVA: 0x002620B8 File Offset: 0x002602B8
		public IEnumerable<Condition> method_2(Condition x)
		{
			return x.VisibilityConditions;
		}

		// Token: 0x0401245F RID: 74847
		public static readonly AbstractQuestClass<TConditional>.Class3540 class3540_0 = new AbstractQuestClass<TConditional>.Class3540();

		// Token: 0x04012460 RID: 74848
		public static Func<KeyValuePair<EQuestStatus, GClass1631>, IEnumerable<Condition>> func_0;

		// Token: 0x04012461 RID: 74849
		public static Func<KeyValuePair<EQuestStatus, GClass1631>, IEnumerable<Condition>> func_1;

		// Token: 0x04012462 RID: 74850
		public static Func<Condition, IEnumerable<Condition>> func_2;
	}

	// Token: 0x02003881 RID: 14465
	[CompilerGenerated]
	public class Class3541
	{
		// Token: 0x06015837 RID: 88119 RVA: 0x002620C8 File Offset: 0x002602C8
		public bool method_0(Condition cond)
		{
			return cond.id == this.conditionId;
		}

		// Token: 0x04012463 RID: 74851
		public MongoID conditionId;
	}

	// Token: 0x02003882 RID: 14466
	[CompilerGenerated]
	public class Class3542
	{
		// Token: 0x06015839 RID: 88121 RVA: 0x002620E3 File Offset: 0x002602E3
		public bool method_0(Condition cond)
		{
			return cond.id == this.conditionId;
		}

		// Token: 0x04012464 RID: 74852
		public MongoID conditionId;
	}
}
