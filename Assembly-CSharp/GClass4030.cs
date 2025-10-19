using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x02002196 RID: 8598
public abstract class GClass4030<T> : GClass4024<T> where T : IConditional
{
	// Token: 0x06010B37 RID: 68407 RVA: 0x0022DA64 File Offset: 0x0022BC64
	public GClass4030(Profile profile, InventoryController inventoryController, QuestBookClass questBook, IBackEndSession session) : base(profile, inventoryController, questBook, session)
	{
	}

	// Token: 0x06010B38 RID: 68408 RVA: 0x00638EA8 File Offset: 0x006370A8
	public override void InvokeConditionsConnector(T conditional, EQuestStatus status, Condition condition)
	{
		if (!(condition is ConditionCounterCreator) && !(condition is ConditionSkill) && !(condition is ConditionLevel) && !(condition is ConditionPrestigeLevel) && !(condition is ConditionGlobalVariableValue) && !(condition is ConditionQuest) && !(condition is ConditionAchievementUnlocked) && !(condition is ConditionHandoverItem) && !(condition is ConditionWeaponAssembly) && !(condition is ConditionVisitPlace) && !(condition is ConditionStatistic) && !(condition is ConditionExamineItem) && !(condition is ConditionFindItem))
		{
			base.InvokeConditionsConnector(conditional, status, condition);
			return;
		}
		this.method_23(conditional, status, condition);
	}

	// Token: 0x06010B39 RID: 68409 RVA: 0x00638F30 File Offset: 0x00637130
	public void method_23(T conditional, EQuestStatus status, Condition condition)
	{
		GClass4030<T>.Class3620 @class = new GClass4030<T>.Class3620();
		@class.gclass4030_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		@class.conditional.ProgressCheckers[@class.condition].SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
	}

	// Token: 0x06010B3A RID: 68410 RVA: 0x00638F8C File Offset: 0x0063718C
	public double GetConditionCurrentValue(T conditional, EQuestStatus status, Condition condition)
	{
		bool flag = condition is ConditionQuest || condition is ConditionAchievementUnlocked;
		if (!this.Dictionary_1.ContainsKey(conditional))
		{
			return (double)(flag ? -1 : 0);
		}
		Dictionary<EQuestStatus, Dictionary<Condition, double>> dictionary = this.Dictionary_1[conditional];
		if (!dictionary.ContainsKey(status))
		{
			return (double)(flag ? -1 : 0);
		}
		double result;
		if (dictionary[status].TryGetValue(condition, out result))
		{
			return result;
		}
		return (double)(flag ? -1 : 0);
	}

	// Token: 0x06010B3B RID: 68411 RVA: 0x00639000 File Offset: 0x00637200
	public override void SetConditionCurrentValue(T conditional, EQuestStatus status, Condition condition, double value, bool notify = true)
	{
		if (!(condition is ConditionCompleteCondition) && !conditional.CheckVisibilityStatus(condition))
		{
			return;
		}
		if (!this.Dictionary_1.ContainsKey(conditional))
		{
			this.Dictionary_1[conditional] = new Dictionary<EQuestStatus, Dictionary<Condition, double>>();
		}
		Dictionary<EQuestStatus, Dictionary<Condition, double>> dictionary = this.Dictionary_1[conditional];
		if (!dictionary.ContainsKey(status))
		{
			dictionary[status] = new Dictionary<Condition, double>();
		}
		Dictionary<Condition, double> dictionary2 = dictionary[status];
		if (dictionary2.ContainsKey(condition))
		{
			if (dictionary2[condition].ApproxEquals(value))
			{
				return;
			}
			dictionary2[condition] = value;
		}
		else
		{
			dictionary2.Add(condition, value);
		}
		Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.OnConditionValueChanged;
		if (onConditionValueChanged == null)
		{
			return;
		}
		onConditionValueChanged(conditional, status, condition, notify);
	}

	// Token: 0x0400CCFE RID: 52478
	[NonSerialized]
	public Dictionary<T, Dictionary<EQuestStatus, Dictionary<Condition, double>>> Dictionary_1 = new Dictionary<T, Dictionary<EQuestStatus, Dictionary<Condition, double>>>();

	// Token: 0x020038DF RID: 14559
	[CompilerGenerated]
	public class Class3620
	{
		// Token: 0x06015976 RID: 88438 RVA: 0x002632C8 File Offset: 0x002614C8
		public double method_0(ConditionProgressChecker _)
		{
			return this.gclass4030_0.GetConditionCurrentValue(this.conditional, this.status, this.condition);
		}

		// Token: 0x04012598 RID: 75160
		public GClass4030<T> gclass4030_0;

		// Token: 0x04012599 RID: 75161
		public T conditional;

		// Token: 0x0401259A RID: 75162
		public EQuestStatus status;

		// Token: 0x0401259B RID: 75163
		public Condition condition;
	}
}
