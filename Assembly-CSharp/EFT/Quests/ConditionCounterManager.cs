using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

namespace EFT.Quests
{
	// Token: 0x0200213D RID: 8509
	[Serializable]
	public class ConditionCounterManager
	{
		// Token: 0x060109AD RID: 68013 RVA: 0x0022CC81 File Offset: 0x0022AE81
		public ConditionCounterManager(IConditional conditional, Dictionary<MongoID, TaskConditionCounterClass> profileCounters)
		{
			this.Conditional = conditional;
			this.ProfileCounters = profileCounters;
		}

		// Token: 0x060109AE RID: 68014 RVA: 0x0063379C File Offset: 0x0063199C
		public void LoadConditionCounters()
		{
			if (this.Conditional == null || (this.Conditional.QuestStatus != EQuestStatus.Started && this.Conditional.QuestStatus != EQuestStatus.AvailableForFinish) || this.Conditional.CurrentStatusTransitions.Length == 0)
			{
				return;
			}
			List<ConditionCounterCreator> list = new List<ConditionCounterCreator>();
			if (this.Conditional.Conditions == null)
			{
				return;
			}
			foreach (KeyValuePair<EQuestStatus, GClass1631> keyValuePair in this.Conditional.Conditions)
			{
				EQuestStatus equestStatus;
				GClass1631 gclass;
				keyValuePair.Deconstruct(out equestStatus, out gclass);
				foreach (Condition condition in gclass)
				{
					ConditionCounterCreator conditionCounterCreator = condition as ConditionCounterCreator;
					if (conditionCounterCreator != null)
					{
						list.Add(conditionCounterCreator);
					}
				}
			}
			this.method_0(list);
		}

		// Token: 0x060109AF RID: 68015 RVA: 0x0063389C File Offset: 0x00631A9C
		public void method_0(IEnumerable<ConditionCounterCreator> templates)
		{
			foreach (ConditionCounterCreator conditionCounterCreator in templates)
			{
				ConditionCounterManager.Class3557 @class = new ConditionCounterManager.Class3557();
				this.ProfileCounters.TryGetValue(conditionCounterCreator.id, out @class.counter);
				if (@class.counter == null)
				{
					@class.counter = new TaskConditionCounterClass(this.Conditional, conditionCounterCreator);
					this.ProfileCounters.Add(conditionCounterCreator.id, @class.counter);
				}
				if (this.Counters.All(new Func<TaskConditionCounterClass, bool>(@class.method_0)))
				{
					this.Counters.Add(@class.counter);
				}
				@class.counter.Template = conditionCounterCreator;
				@class.counter.Conditional = this.Conditional;
			}
		}

		// Token: 0x060109B0 RID: 68016 RVA: 0x0063397C File Offset: 0x00631B7C
		public void Clear()
		{
			foreach (TaskConditionCounterClass taskConditionCounterClass in this.Counters)
			{
				TaskConditionCounterClass taskConditionCounterClass2;
				if (this.ProfileCounters.TryGetValue(taskConditionCounterClass.Id, out taskConditionCounterClass2))
				{
					taskConditionCounterClass2.Reset();
				}
			}
			this.Counters.Clear();
		}

		// Token: 0x060109B1 RID: 68017 RVA: 0x006339F0 File Offset: 0x00631BF0
		[CanBeNull]
		public TaskConditionCounterClass GetCounter(MongoID id)
		{
			ConditionCounterManager.Class3558 @class = new ConditionCounterManager.Class3558();
			@class.id = id;
			return this.Counters.FirstOrDefault(new Func<TaskConditionCounterClass, bool>(@class.method_0));
		}

		// Token: 0x060109B2 RID: 68018 RVA: 0x0022CCA2 File Offset: 0x0022AEA2
		public IEnumerable<TaskConditionCounterClass> method_1(GStruct458[] checks)
		{
			ConditionCounterManager.Class3559 @class = new ConditionCounterManager.Class3559(-2);
			@class.conditionCounterManager_0 = this;
			@class.gstruct458_1 = checks;
			return @class;
		}

		// Token: 0x060109B3 RID: 68019 RVA: 0x00633A24 File Offset: 0x00631C24
		public void Test(int valueToAdd, params GStruct458[] checks)
		{
			if (valueToAdd == 0)
			{
				return;
			}
			foreach (TaskConditionCounterClass counter in this.method_1(checks).ToArray<TaskConditionCounterClass>())
			{
				ConditionCounterManager.smethod_0(valueToAdd, counter, checks);
			}
		}

		// Token: 0x060109B4 RID: 68020 RVA: 0x00633A5C File Offset: 0x00631C5C
		public static void smethod_0(int valueToAdd, TaskConditionCounterClass counter, GStruct458[] checks)
		{
			ConditionCounterCreator conditionCounterCreator = counter.Template as ConditionCounterCreator;
			if (conditionCounterCreator == null)
			{
				return;
			}
			bool flag;
			if (!conditionCounterCreator.Conditions.TestAll(counter.Conditional, out flag, checks))
			{
				if (conditionCounterCreator.doNotResetIfCounterCompleted && (float)counter.Value >= counter.Template.value)
				{
					return;
				}
				if (conditionCounterCreator.isResetOnConditionFailed && flag)
				{
					counter.Value = 0;
				}
				return;
			}
			else
			{
				if (!counter.Conditional.CheckVisibilityStatus(conditionCounterCreator))
				{
					return;
				}
				counter.Value += valueToAdd;
				return;
			}
		}

		// Token: 0x060109B5 RID: 68021 RVA: 0x00633ADC File Offset: 0x00631CDC
		public void ResetNullableConditions()
		{
			foreach (TaskConditionCounterClass taskConditionCounterClass in this.Counters)
			{
				ConditionCounterCreator conditionCounterCreator = taskConditionCounterClass.Template as ConditionCounterCreator;
				if (conditionCounterCreator != null)
				{
					foreach (Condition condition in conditionCounterCreator.Conditions)
					{
						ConditionHit conditionHit = condition as ConditionHit;
						if (conditionHit != null && (float)taskConditionCounterClass.Value < conditionCounterCreator.value && conditionHit.resetOnSessionEnd)
						{
							taskConditionCounterClass.Value = 0;
						}
					}
				}
			}
		}

		// Token: 0x0400CC12 RID: 52242
		[NonSerialized]
		public IConditional Conditional;

		// Token: 0x0400CC13 RID: 52243
		[NonSerialized]
		public Dictionary<MongoID, TaskConditionCounterClass> ProfileCounters;

		// Token: 0x0400CC14 RID: 52244
		[NonSerialized]
		public List<TaskConditionCounterClass> Counters = new List<TaskConditionCounterClass>();

		// Token: 0x02003894 RID: 14484
		[CompilerGenerated]
		public class Class3557
		{
			// Token: 0x06015869 RID: 88169 RVA: 0x0026234B File Offset: 0x0026054B
			public bool method_0(TaskConditionCounterClass x)
			{
				return x.Id != this.counter.Id;
			}

			// Token: 0x04012489 RID: 74889
			public TaskConditionCounterClass counter;
		}

		// Token: 0x02003895 RID: 14485
		[CompilerGenerated]
		public class Class3558
		{
			// Token: 0x0601586B RID: 88171 RVA: 0x0026236B File Offset: 0x0026056B
			public bool method_0(TaskConditionCounterClass counter)
			{
				return counter.Id == this.id;
			}

			// Token: 0x0401248A RID: 74890
			public MongoID id;
		}
	}
}
