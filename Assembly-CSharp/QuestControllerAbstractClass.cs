using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Counters;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x0200216B RID: 8555
public abstract class QuestControllerAbstractClass<T> where T : IConditional
{
	// Token: 0x06010A15 RID: 68117 RVA: 0x0022D092 File Offset: 0x0022B292
	public QuestControllerAbstractClass(Profile profile, InventoryController inventoryController, QuestBookClass questBook)
	{
		this.Profile_0 = profile;
		this.InventoryController_0 = inventoryController;
		this.QuestBookClass = questBook;
	}

	// Token: 0x06010A16 RID: 68118 RVA: 0x00634D30 File Offset: 0x00632F30
	public virtual void InvokeConditionsConnector(T conditional, EQuestStatus status, Condition condition)
	{
		ConditionTraderStanding conditionTraderStanding = condition as ConditionTraderStanding;
		if (conditionTraderStanding != null)
		{
			this.method_8(conditional, status, conditionTraderStanding);
			return;
		}
		ConditionTraderLoyalty conditionTraderLoyalty = condition as ConditionTraderLoyalty;
		if (conditionTraderLoyalty != null)
		{
			this.method_9(conditional, status, conditionTraderLoyalty);
			return;
		}
		ConditionSellItemToTrader conditionSellItemToTrader = condition as ConditionSellItemToTrader;
		if (conditionSellItemToTrader != null)
		{
			this.method_10(conditional, status, conditionSellItemToTrader);
			return;
		}
		ConditionCounterCreator conditionCounterCreator = condition as ConditionCounterCreator;
		if (conditionCounterCreator != null)
		{
			this.method_11(conditional, status, conditionCounterCreator);
			return;
		}
		ConditionSkill conditionSkill = condition as ConditionSkill;
		if (conditionSkill != null)
		{
			this.method_12(conditional, status, conditionSkill);
			return;
		}
		ConditionLevel conditionLevel = condition as ConditionLevel;
		if (conditionLevel != null)
		{
			this.method_13(conditional, status, conditionLevel);
			return;
		}
		ConditionPrestigeLevel conditionPrestigeLevel = condition as ConditionPrestigeLevel;
		if (conditionPrestigeLevel != null)
		{
			this.method_14(conditional, status, conditionPrestigeLevel);
			return;
		}
		ConditionGlobalVariableValue conditionGlobalVariableValue = condition as ConditionGlobalVariableValue;
		if (conditionGlobalVariableValue != null)
		{
			this.method_15(conditional, status, conditionGlobalVariableValue);
			return;
		}
		ConditionQuest conditionQuest = condition as ConditionQuest;
		if (conditionQuest != null)
		{
			this.method_1(conditional, status, conditionQuest);
			return;
		}
		ConditionHandoverItem conditionHandoverItem = condition as ConditionHandoverItem;
		if (conditionHandoverItem != null)
		{
			this.method_16(conditional, status, conditionHandoverItem);
			return;
		}
		ConditionFindItem conditionFindItem = condition as ConditionFindItem;
		if (conditionFindItem != null)
		{
			this.method_17(conditional, status, conditionFindItem);
			return;
		}
		ConditionWeaponAssembly conditionWeaponAssembly = condition as ConditionWeaponAssembly;
		if (conditionWeaponAssembly != null)
		{
			this.method_18(conditional, status, conditionWeaponAssembly);
			return;
		}
		ConditionVisitPlace conditionVisitPlace = condition as ConditionVisitPlace;
		if (conditionVisitPlace != null)
		{
			this.method_2(conditional, status, conditionVisitPlace);
			return;
		}
		ConditionStatistic conditionStatistic = condition as ConditionStatistic;
		if (conditionStatistic != null)
		{
			this.method_3(conditional, status, conditionStatistic);
			return;
		}
		ConditionCompleteCondition conditionCompleteCondition = condition as ConditionCompleteCondition;
		if (conditionCompleteCondition != null)
		{
			this.method_4(conditional, conditionCompleteCondition);
			return;
		}
		ConditionExamineItem conditionExamineItem = condition as ConditionExamineItem;
		if (conditionExamineItem != null)
		{
			this.method_5(conditional, conditionExamineItem);
			return;
		}
		ConditionLeaveItemAtLocation conditionLeaveItemAtLocation = condition as ConditionLeaveItemAtLocation;
		if (conditionLeaveItemAtLocation != null)
		{
			this.method_7<ConditionLeaveItemAtLocation>(conditional, status, conditionLeaveItemAtLocation);
			return;
		}
		ConditionPlaceBeacon conditionPlaceBeacon = condition as ConditionPlaceBeacon;
		if (conditionPlaceBeacon != null)
		{
			this.method_7<ConditionPlaceBeacon>(conditional, status, conditionPlaceBeacon);
			return;
		}
		ConditionLaunchFlare conditionLaunchFlare = condition as ConditionLaunchFlare;
		if (conditionLaunchFlare != null)
		{
			this.method_6(conditional, conditionLaunchFlare);
			return;
		}
		if (!(condition is ConditionBlock) && !(condition is ConditionHideoutArea))
		{
			string str = "Condition with type [";
			Type type = condition.GetType();
			Debug.LogError(str + ((type != null) ? type.ToString() : null) + "] has not been found in dictionary.");
			return;
		}
	}

	// Token: 0x06010A17 RID: 68119 RVA: 0x00634F48 File Offset: 0x00633148
	public void method_0(T conditional, EQuestStatus status, Condition condition)
	{
		try
		{
			this.InvokeConditionsConnector(conditional, status, condition);
		}
		catch (KeyNotFoundException)
		{
			string str = "Condition with type [";
			Type type = condition.GetType();
			Debug.LogError(str + ((type != null) ? type.ToString() : null) + "] has not been found in dictionary.");
		}
	}

	// Token: 0x06010A18 RID: 68120 RVA: 0x00634F9C File Offset: 0x0063319C
	public void ManageConditionsConnections(T conditional)
	{
		QuestControllerAbstractClass<T>.Class3587 @class = new QuestControllerAbstractClass<T>.Class3587();
		@class.conditional = conditional;
		if (@class.conditional.Conditions.IsNullOrEmpty<KeyValuePair<EQuestStatus, GClass1631>>())
		{
			return;
		}
		@class.conditional.DisconnectConditions();
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, List<T>> keyValuePair in this.Dictionary_0)
		{
			string text;
			List<T> list2;
			keyValuePair.Deconstruct(out text, out list2);
			string text2 = text;
			List<T> list3 = list2;
			if (text2 == @class.conditional.Id)
			{
				list.Add(text2);
				using (List<T>.Enumerator enumerator2 = list3.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						T conditional2 = enumerator2.Current;
						foreach (KeyValuePair<EQuestStatus, GClass1631> keyValuePair2 in conditional2.Conditions)
						{
							EQuestStatus equestStatus;
							GClass1631 gclass;
							keyValuePair2.Deconstruct(out equestStatus, out gclass);
							EQuestStatus status = equestStatus;
							foreach (Condition condition in gclass)
							{
								ConditionQuest conditionQuest = condition as ConditionQuest;
								if (conditionQuest != null && !(conditionQuest.target != text2))
								{
									this.method_0(conditional2, status, condition);
								}
							}
						}
					}
					continue;
				}
			}
			List<T> list4 = list3;
			Predicate<T> match;
			if ((match = @class.predicate_0) == null)
			{
				match = (@class.predicate_0 = new Predicate<T>(@class.method_0));
			}
			list4.RemoveAll(match);
			if (list3.Count == 0)
			{
				list.Add(text2);
			}
		}
		foreach (string key in list)
		{
			this.Dictionary_0.Remove(key);
		}
		foreach (EQuestStatus equestStatus2 in new List<EQuestStatus>(@class.conditional.CurrentStatusTransitions)
		{
			@class.conditional.QuestStatus
		})
		{
			if (@class.conditional.Conditions.ContainsKey(equestStatus2))
			{
				foreach (Condition condition2 in @class.conditional.Conditions[equestStatus2])
				{
					this.method_0(@class.conditional, equestStatus2, condition2);
					foreach (Condition condition3 in condition2.VisibilityConditions)
					{
						this.method_0(@class.conditional, equestStatus2, condition3);
					}
				}
			}
		}
	}

	// Token: 0x06010A19 RID: 68121 RVA: 0x00635344 File Offset: 0x00633544
	public void method_1(T quest, EQuestStatus status, ConditionQuest condition)
	{
		QuestControllerAbstractClass<T>.Class3588 @class = new QuestControllerAbstractClass<T>.Class3588();
		@class.gclass4023_0 = this;
		@class.quest = quest;
		@class.status = status;
		@class.condition = condition;
		@class.conditionHandler = @class.quest.ProgressCheckers[@class.condition];
		@class.conditionQuest = this.QuestBookClass.GetConditional(@class.condition.target);
		if (@class.conditionQuest == null)
		{
			Debug.LogWarning("<b>Quest.</b> Can't find condition for target " + @class.condition.target + " quest id: " + @class.quest.Id);
			List<T> list;
			if (!this.Dictionary_0.TryGetValue(@class.condition.target, out list))
			{
				list = new List<T>();
				this.Dictionary_0.Add(@class.condition.target, list);
			}
			list.Add(@class.quest);
			@class.conditionHandler.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(QuestControllerAbstractClass<T>.Class3567.class3567_0.method_0));
			return;
		}
		@class.conditionHandler.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		@class.conditionQuest.OnStatusChanged += @class.method_5;
		@class.conditionHandler.OnDisconnect += @class.method_1;
		@class.conditionHandler.OnReset += @class.method_2;
	}

	// Token: 0x06010A1A RID: 68122 RVA: 0x006354B8 File Offset: 0x006336B8
	public void method_2(T conditional, EQuestStatus status, ConditionVisitPlace condition)
	{
		QuestControllerAbstractClass<T>.Class3568 @class = new QuestControllerAbstractClass<T>.Class3568();
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		this.Profile_0.EftStats.OverallCounters.OnCounterChanged += @class.method_4;
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A1B RID: 68123 RVA: 0x0063555C File Offset: 0x0063375C
	public void method_3(T conditional, EQuestStatus status, ConditionStatistic condition)
	{
		QuestControllerAbstractClass<T>.Class3569 @class = new QuestControllerAbstractClass<T>.Class3569();
		@class.condition = condition;
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		@class.countersCollection = (@class.condition.resetOnSessionEnd ? this.Profile_0.EftStats.SessionCounters : this.Profile_0.EftStats.OverallCounters);
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		@class.countersCollection.OnCounterChanged += @class.method_2;
		conditionProgressChecker.OnDisconnect += @class.method_1;
	}

	// Token: 0x06010A1C RID: 68124 RVA: 0x00635618 File Offset: 0x00633818
	public void method_4(T conditional, ConditionCompleteCondition condition)
	{
		QuestControllerAbstractClass<T>.Class3570 @class = new QuestControllerAbstractClass<T>.Class3570();
		@class.conditional = conditional;
		@class.condition = condition;
		@class.conditional.ProgressCheckers[@class.condition].SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
	}

	// Token: 0x06010A1D RID: 68125 RVA: 0x00635668 File Offset: 0x00633868
	public void method_5(T conditional, ConditionExamineItem condition)
	{
		QuestControllerAbstractClass<T>.Class3571 @class = new QuestControllerAbstractClass<T>.Class3571();
		@class.gclass4023_0 = this;
		@class.condition = condition;
		conditional.ProgressCheckers[@class.condition].SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
	}

	// Token: 0x06010A1E RID: 68126 RVA: 0x006356B4 File Offset: 0x006338B4
	public void method_6(T conditional, ConditionLaunchFlare condition)
	{
		QuestControllerAbstractClass<T>.Class3572 @class = new QuestControllerAbstractClass<T>.Class3572();
		@class.gclass4023_0 = this;
		@class.condition = condition;
		conditional.ProgressCheckers[@class.condition].SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
	}

	// Token: 0x06010A1F RID: 68127 RVA: 0x00635700 File Offset: 0x00633900
	public void method_7<U>(T conditional, EQuestStatus status, U condition) where U : ConditionZone
	{
		QuestControllerAbstractClass<T>.Class3573<U> @class = new QuestControllerAbstractClass<T>.Class3573<U>();
		@class.gclass4023_0 = this;
		@class.condition = condition;
		@class.conditional = conditional;
		@class.status = status;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		this.Profile_0.OnItemZoneDropped += @class.method_5;
		conditionProgressChecker.OnDisconnect += @class.method_2;
		conditionProgressChecker.OnReset += @class.method_3;
	}

	// Token: 0x06010A20 RID: 68128 RVA: 0x0063579C File Offset: 0x0063399C
	public void method_8(T conditional, EQuestStatus status, ConditionTraderStanding condition)
	{
		QuestControllerAbstractClass<T>.Class3574 @class = new QuestControllerAbstractClass<T>.Class3574();
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		this.Profile_0.OnTraderStandingChanged += @class.method_4;
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A21 RID: 68129 RVA: 0x00635834 File Offset: 0x00633A34
	public void method_9(T conditional, EQuestStatus status, ConditionTraderLoyalty condition)
	{
		QuestControllerAbstractClass<T>.Class3575 @class = new QuestControllerAbstractClass<T>.Class3575();
		@class.gclass4023_0 = this;
		@class.condition = condition;
		@class.conditional = conditional;
		@class.status = status;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		this.Profile_0.OnTraderLoyaltyChanged += @class.method_4;
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A22 RID: 68130 RVA: 0x006358CC File Offset: 0x00633ACC
	public void method_10(T conditional, EQuestStatus status, ConditionSellItemToTrader condition)
	{
		QuestControllerAbstractClass<T>.Class3576 @class = new QuestControllerAbstractClass<T>.Class3576();
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		@class.counter = this.Profile_0.GetTaskConditionCounter(@class.conditional, @class.condition.id);
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		@class.counter.OnValueChanged += @class.method_4;
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A23 RID: 68131 RVA: 0x0063598C File Offset: 0x00633B8C
	public void method_11(T conditional, EQuestStatus status, ConditionCounterCreator condition)
	{
		QuestControllerAbstractClass<T>.Class3577 @class = new QuestControllerAbstractClass<T>.Class3577();
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		@class.counter = @class.conditional.ConditionCountersManager.GetCounter(@class.condition.id);
		if (@class.counter == null)
		{
			@class.conditional.ConditionCountersManager.LoadConditionCounters();
			@class.counter = @class.conditional.ConditionCountersManager.GetCounter(@class.condition.id);
		}
		if (@class.counter == null)
		{
			Debug.LogWarning(string.Format("Counter with id {0} can't be found for quest {1}", @class.condition.id, @class.conditional.Id));
			return;
		}
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		@class.counter.OnValueChanged += @class.method_4;
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A24 RID: 68132 RVA: 0x00635ACC File Offset: 0x00633CCC
	public void method_12(T conditional, EQuestStatus status, ConditionSkill condition)
	{
		QuestControllerAbstractClass<T>.Class3578 @class = new QuestControllerAbstractClass<T>.Class3578();
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		@class.skill = this.Profile_0.Skills.GetSkill((ESkillId)Enum.Parse(typeof(ESkillId), @class.condition.target));
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		this.Profile_0.Skills.OnSkillLevelChanged += @class.method_4;
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A25 RID: 68133 RVA: 0x00635BA0 File Offset: 0x00633DA0
	public void method_13(T conditional, EQuestStatus status, ConditionLevel condition)
	{
		QuestControllerAbstractClass<T>.Class3579 @class = new QuestControllerAbstractClass<T>.Class3579();
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		this.Profile_0.Info.OnLevelChanged += @class.method_4;
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A26 RID: 68134 RVA: 0x0022D0BA File Offset: 0x0022B2BA
	public void method_14(T conditional, EQuestStatus status, ConditionPrestigeLevel condition)
	{
		conditional.ProgressCheckers[condition].SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(this.method_21));
	}

	// Token: 0x06010A27 RID: 68135 RVA: 0x00635C3C File Offset: 0x00633E3C
	public void method_15(T conditional, EQuestStatus status, ConditionGlobalVariableValue condition)
	{
		QuestControllerAbstractClass<T>.Class3580 @class = new QuestControllerAbstractClass<T>.Class3580();
		@class.gclass4023_0 = this;
		@class.condition = condition;
		@class.conditional = conditional;
		@class.status = status;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		this.Profile_0.ProfileVariables.OnVariableChanged += @class.method_3;
		conditionProgressChecker.OnDisconnect += @class.method_1;
	}

	// Token: 0x06010A28 RID: 68136 RVA: 0x00635CC8 File Offset: 0x00633EC8
	public void method_16(T conditional, EQuestStatus status, ConditionHandoverItem condition)
	{
		QuestControllerAbstractClass<T>.Class3581 @class = new QuestControllerAbstractClass<T>.Class3581();
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		@class.counter = this.Profile_0.GetTaskConditionCounter(@class.conditional, @class.condition.id);
		@class.counter.OnValueChanged += @class.method_4;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A29 RID: 68137 RVA: 0x00635D88 File Offset: 0x00633F88
	public void method_17(T conditional, EQuestStatus status, ConditionFindItem condition)
	{
		QuestControllerAbstractClass<T>.Class3582 @class = new QuestControllerAbstractClass<T>.Class3582();
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		this.InventoryController_0.AddItemEvent += @class.method_4;
		this.InventoryController_0.RemoveItemEvent += @class.method_5;
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A2A RID: 68138 RVA: 0x00635E38 File Offset: 0x00634038
	public void method_18(T conditional, EQuestStatus status, ConditionWeaponAssembly condition)
	{
		QuestControllerAbstractClass<T>.Class3583 @class = new QuestControllerAbstractClass<T>.Class3583();
		@class.gclass4023_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		@class.counter = this.Profile_0.GetTaskConditionCounter(@class.conditional, @class.condition.id);
		@class.counter.OnValueChanged += @class.method_4;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_0));
		conditionProgressChecker.OnDisconnect += @class.method_1;
		conditionProgressChecker.OnReset += @class.method_2;
	}

	// Token: 0x06010A2B RID: 68139 RVA: 0x00635EF8 File Offset: 0x006340F8
	public virtual int GetFindItemConditionCount(T conditional, ConditionFindItem condition)
	{
		QuestControllerAbstractClass<T>.Class3584 @class = new QuestControllerAbstractClass<T>.Class3584();
		@class.gclass4023_0 = this;
		@class.condition = condition;
		Inventory inventory = this.InventoryController_0.Inventory;
		foreach (KeyValuePair<EQuestStatus, GClass1631> keyValuePair in conditional.Conditions)
		{
			if (conditional.CurrentStatusTransitions.Contains(keyValuePair.Key))
			{
				foreach (ConditionMultipleTargets conditionMultipleTargets in keyValuePair.Value.OfType<ConditionMultipleTargets>())
				{
					if (!(conditionMultipleTargets.GetType() == @class.condition.GetType()))
					{
						ConditionItem conditionItem = conditionMultipleTargets as ConditionItem;
						if ((conditionItem == null || (conditionItem.minDurability == @class.condition.minDurability && conditionItem.maxDurability == @class.condition.maxDurability)) && conditionMultipleTargets != @class.condition)
						{
							if (conditionMultipleTargets.target.OrderBy(new Func<string, string>(QuestControllerAbstractClass<T>.Class3567.class3567_0.method_1)).SequenceEqual(@class.condition.target.OrderBy(new Func<string, string>(QuestControllerAbstractClass<T>.Class3567.class3567_0.method_2))))
							{
								ConditionProgressChecker conditionProgressChecker = conditional.ProgressCheckers[conditionMultipleTargets];
								if (conditionMultipleTargets.value.ApproxEquals(@class.condition.value) && (conditionProgressChecker.Test() || conditional.CompletedConditions.Contains(conditionMultipleTargets.id)))
								{
									return (int)Math.Round((double)conditionMultipleTargets.value);
								}
								double itemsForConditionCount = (double)this.GetItemsForConditionCount(inventory, @class.condition);
								double currentValue = conditionProgressChecker.CurrentValue;
								return (int)Math.Round(itemsForConditionCount + currentValue);
							}
						}
					}
				}
				IEnumerable<ConditionQuest> source = keyValuePair.Value.OfType<ConditionQuest>();
				Func<ConditionQuest, QuestClass> selector;
				if ((selector = @class.func_0) == null)
				{
					selector = (@class.func_0 = new Func<ConditionQuest, QuestClass>(@class.method_0));
				}
				IEnumerable<KeyValuePair<EQuestStatus, GClass1631>> source2 = source.Select(selector).Where(new Func<QuestClass, bool>(QuestControllerAbstractClass<T>.Class3567.class3567_0.method_3)).SelectMany(new Func<QuestClass, IEnumerable<KeyValuePair<EQuestStatus, GClass1631>>>(QuestControllerAbstractClass<T>.Class3567.class3567_0.method_4));
				Func<KeyValuePair<EQuestStatus, GClass1631>, IEnumerable<ConditionMultipleTargets>> selector2;
				if ((selector2 = @class.func_2) == null)
				{
					selector2 = (@class.func_2 = new Func<KeyValuePair<EQuestStatus, GClass1631>, IEnumerable<ConditionMultipleTargets>>(@class.method_1));
				}
				using (IEnumerator<ConditionMultipleTargets> enumerator2 = source2.SelectMany(selector2).GetEnumerator())
				{
					if (enumerator2.MoveNext())
					{
						return (int)Math.Round((double)enumerator2.Current.value);
					}
				}
			}
		}
		return this.GetItemsForConditionCount(inventory, @class.condition);
	}

	// Token: 0x06010A2C RID: 68140 RVA: 0x0063623C File Offset: 0x0063443C
	public virtual int GetItemsForConditionCount(Inventory inventory, ConditionFindItem condition)
	{
		int num = 0;
		foreach (Item item in QuestControllerAbstractClass<T>.GetItemsForConditionIEnumerable(inventory, condition))
		{
			num += item.StackObjectsCount;
		}
		return num;
	}

	// Token: 0x06010A2D RID: 68141 RVA: 0x0022D0E0 File Offset: 0x0022B2E0
	public static IEnumerable<Item> GetItemsForConditionIEnumerable(Inventory inventory, ConditionItem condition)
	{
		QuestControllerAbstractClass<T>.Class3590 @class = new QuestControllerAbstractClass<T>.Class3590(-2);
		@class.inventory_1 = inventory;
		@class.conditionItem_1 = condition;
		return @class;
	}

	// Token: 0x06010A2E RID: 68142 RVA: 0x0022D0F7 File Offset: 0x0022B2F7
	public static bool smethod_0(Item item)
	{
		ItemAddress currentAddress = item.CurrentAddress;
		return !(((currentAddress != null) ? currentAddress.Container : null) is StackSlot);
	}

	// Token: 0x06010A2F RID: 68143 RVA: 0x00636290 File Offset: 0x00634490
	public static bool smethod_1(Item item, ConditionItem condition, GInterface447 handbook)
	{
		QuestControllerAbstractClass<T>.Class3585 @class = new QuestControllerAbstractClass<T>.Class3585();
		@class.handbook = handbook;
		@class.item = item;
		ConditionFindItem conditionFindItem = condition as ConditionFindItem;
		if (conditionFindItem != null)
		{
			return condition.target.Contains(@class.item.StringTemplateId) || (conditionFindItem.TargetIsCategory && condition.target.Any(new Func<string, bool>(@class.method_0)));
		}
		return condition.target.Contains(@class.item.StringTemplateId) || condition.target.Any(new Func<string, bool>(@class.method_1));
	}

	// Token: 0x06010A30 RID: 68144 RVA: 0x00636328 File Offset: 0x00634528
	public static bool smethod_2(Inventory inventory, ConditionItem condition, Item currentItem)
	{
		float num = (float)condition.minDurability;
		float num2 = (float)condition.maxDurability;
		if (num > 0f || num2 > 0f)
		{
			RepairableComponent repairableComponent;
			if (currentItem.TryGetItemComponent<RepairableComponent>(out repairableComponent) && (repairableComponent.Durability < num * (float)repairableComponent.TemplateDurability / 100f || repairableComponent.Durability > num2 * (float)repairableComponent.TemplateDurability / 100f))
			{
				return false;
			}
			FoodDrinkComponent foodDrinkComponent;
			if (currentItem.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent) && (foodDrinkComponent.HpPercent < num * foodDrinkComponent.MaxResource / 100f || foodDrinkComponent.HpPercent > num2 * foodDrinkComponent.MaxResource / 100f))
			{
				return false;
			}
			MedKitComponent medKitComponent;
			if (currentItem.TryGetItemComponent<MedKitComponent>(out medKitComponent) && (medKitComponent.HpResource < num * (float)medKitComponent.MaxHpResource / 100f || medKitComponent.HpResource > num2 * (float)medKitComponent.MaxHpResource / 100f))
			{
				return false;
			}
			ResourceComponent resourceComponent;
			if (currentItem.TryGetItemComponent<ResourceComponent>(out resourceComponent) && (resourceComponent.Value < num * resourceComponent.MaxResource / 100f || resourceComponent.Value > num2 * resourceComponent.MaxResource / 100f))
			{
				return false;
			}
			ArmorHolderComponent armorHolderComponent;
			if (currentItem.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent))
			{
				float num3 = 0f;
				float num4 = 0f;
				int num5 = 0;
				RepairableComponent repairableComponent2;
				if (currentItem.TryGetItemComponent<RepairableComponent>(out repairableComponent2))
				{
					num3 += repairableComponent2.Durability;
					num4 += repairableComponent2.MaxDurability;
					num5++;
				}
				if (armorHolderComponent.LockedArmorPlates.IsNullOrEmpty<ArmorPlateItemClass>())
				{
					return true;
				}
				using (IEnumerator<ArmorPlateItemClass> enumerator = armorHolderComponent.LockedArmorPlates.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						RepairableComponent repairableComponent3;
						if (enumerator.Current.TryGetItemComponent<RepairableComponent>(out repairableComponent3))
						{
							num3 += repairableComponent3.Durability;
							num4 += repairableComponent3.MaxDurability;
							num5++;
						}
					}
				}
				if (num5 == 0)
				{
					return false;
				}
				float num6 = num3 / num4 * 100f;
				if (num6 < num || num6 > num2)
				{
					return false;
				}
			}
		}
		DogtagComponent dogtagComponent;
		return !currentItem.TryGetItemComponent<DogtagComponent>(out dogtagComponent) || (dogtagComponent != null && dogtagComponent.Level >= condition.dogtagLevel && inventory.Equipment.GetSlot(EquipmentSlot.Dogtag).ContainedItem != currentItem);
	}

	// Token: 0x06010A31 RID: 68145 RVA: 0x0022D116 File Offset: 0x0022B316
	public static bool smethod_3(Item item, ConditionItem condition)
	{
		return !condition.onlyFoundInRaid || item.MarkedAsSpawnedInSession;
	}

	// Token: 0x06010A32 RID: 68146 RVA: 0x00636558 File Offset: 0x00634758
	public static bool smethod_4(Item item)
	{
		CompoundItem compoundItem = item as CompoundItem;
		return compoundItem == null || item is Mod || !compoundItem.MissingVitalParts.Any<Slot>();
	}

	// Token: 0x06010A33 RID: 68147 RVA: 0x00636588 File Offset: 0x00634788
	public static bool smethod_5(Item item, ConditionItem conditionItem)
	{
		GInterface412 ginterface = item as GInterface412;
		return ginterface == null || ginterface.IsEncoded() == conditionItem.isEncoded;
	}

	// Token: 0x06010A34 RID: 68148 RVA: 0x006365B0 File Offset: 0x006347B0
	public bool method_19(T conditional, Condition exceptCondition)
	{
		QuestControllerAbstractClass<T>.Class3586 @class = new QuestControllerAbstractClass<T>.Class3586();
		@class.exceptCondition = exceptCondition;
		@class.conditional = conditional;
		return @class.conditional.Conditions.SelectMany(new Func<KeyValuePair<EQuestStatus, GClass1631>, IEnumerable<Condition>>(QuestControllerAbstractClass<T>.Class3567.class3567_0.method_5)).Where(new Func<Condition, bool>(@class.method_0)).All(new Func<Condition, bool>(@class.method_1));
	}

	// Token: 0x06010A35 RID: 68149 RVA: 0x00636628 File Offset: 0x00634828
	public void method_20(T conditional, EQuestStatus status, Condition condition)
	{
		conditional.CompletedConditions.Remove(condition.id);
		TaskConditionCounterClass taskConditionCounterClass;
		if (this.Profile_0.TaskConditionCounters.TryGetValue(condition.id, out taskConditionCounterClass))
		{
			taskConditionCounterClass.Value = 0;
			return;
		}
		Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.OnConditionValueChanged;
		if (onConditionValueChanged == null)
		{
			return;
		}
		onConditionValueChanged(conditional, status, condition, true);
	}

	// Token: 0x06010A36 RID: 68150 RVA: 0x00636684 File Offset: 0x00634884
	public void ClearConditions(T conditional)
	{
		conditional.ConditionCountersManager.Clear();
		for (int i = this.Profile_0.EftStats.DroppedItems.Count - 1; i >= 0; i--)
		{
			GClass2185 gclass = this.Profile_0.EftStats.DroppedItems[i];
			if (!(gclass.QuestId != conditional.Id) && this.Profile_0.EftStats.DroppedItems.Contains(gclass))
			{
				this.Profile_0.EftStats.DroppedItems.Remove(gclass);
			}
		}
		for (int j = this.Profile_0.EftStats.FoundInRaidItems.Count - 1; j >= 0; j--)
		{
			GClass2186 gclass2 = this.Profile_0.EftStats.FoundInRaidItems[j];
			if (!(gclass2.QuestId != conditional.Id) && this.Profile_0.EftStats.FoundInRaidItems.Contains(gclass2))
			{
				this.Profile_0.EftStats.FoundInRaidItems.Remove(gclass2);
			}
		}
	}

	// Token: 0x06010A37 RID: 68151 RVA: 0x0022D128 File Offset: 0x0022B328
	[CompilerGenerated]
	public double method_21(ConditionProgressChecker _)
	{
		return (double)this.Profile_0.Info.PrestigeLevel;
	}

	// Token: 0x0400CC56 RID: 52310
	public Action<T, EQuestStatus, Condition, bool> OnConditionValueChanged;

	// Token: 0x0400CC57 RID: 52311
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x0400CC58 RID: 52312
	[NonSerialized]
	public QuestBookClass QuestBookClass;

	// Token: 0x0400CC59 RID: 52313
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400CC5A RID: 52314
	[NonSerialized]
	public Dictionary<string, List<T>> Dictionary_0 = new Dictionary<string, List<T>>();

	// Token: 0x020038A0 RID: 14496
	[CompilerGenerated]
	[Serializable]
	public class Class3567
	{
		// Token: 0x0601588F RID: 88207 RVA: 0x002624F1 File Offset: 0x002606F1
		public double method_0(ConditionProgressChecker _)
		{
			return 0.0;
		}

		// Token: 0x06015890 RID: 88208 RVA: 0x002624FC File Offset: 0x002606FC
		public string method_1(string x)
		{
			return x;
		}

		// Token: 0x06015891 RID: 88209 RVA: 0x002624FF File Offset: 0x002606FF
		public string method_2(string x)
		{
			return x;
		}

		// Token: 0x06015892 RID: 88210 RVA: 0x00262502 File Offset: 0x00260702
		public bool method_3(QuestClass x)
		{
			return x != null && x.QuestStatus == EQuestStatus.Success;
		}

		// Token: 0x06015893 RID: 88211 RVA: 0x00262512 File Offset: 0x00260712
		public IEnumerable<KeyValuePair<EQuestStatus, GClass1631>> method_4(QuestClass x)
		{
			return x.Conditions;
		}

		// Token: 0x06015894 RID: 88212 RVA: 0x0026251A File Offset: 0x0026071A
		public IEnumerable<Condition> method_5(KeyValuePair<EQuestStatus, GClass1631> x)
		{
			return x.Value;
		}

		// Token: 0x040124B1 RID: 74929
		public static readonly QuestControllerAbstractClass<TConditional>.Class3567 class3567_0 = new QuestControllerAbstractClass<TConditional>.Class3567();

		// Token: 0x040124B2 RID: 74930
		public static Func<ConditionProgressChecker, double> func_0;

		// Token: 0x040124B3 RID: 74931
		public static Func<string, string> func_1;

		// Token: 0x040124B4 RID: 74932
		public static Func<string, string> func_2;

		// Token: 0x040124B5 RID: 74933
		public static Func<QuestClass, bool> func_3;

		// Token: 0x040124B6 RID: 74934
		public static Func<QuestClass, IEnumerable<KeyValuePair<EQuestStatus, GClass1631>>> func_4;

		// Token: 0x040124B7 RID: 74935
		public static Func<KeyValuePair<EQuestStatus, GClass1631>, IEnumerable<Condition>> func_5;
	}

	// Token: 0x020038A1 RID: 14497
	[CompilerGenerated]
	public class Class3568
	{
		// Token: 0x06015896 RID: 88214 RVA: 0x0026252B File Offset: 0x0026072B
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x06015897 RID: 88215 RVA: 0x00262534 File Offset: 0x00260734
		public void method_1(ConditionProgressChecker _)
		{
			this.gclass4023_0.Profile_0.EftStats.OverallCounters.OnCounterChanged -= this.method_4;
		}

		// Token: 0x06015898 RID: 88216 RVA: 0x0026255C File Offset: 0x0026075C
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x06015899 RID: 88217 RVA: 0x0026257B File Offset: 0x0026077B
		public float method_3()
		{
			return (float)this.gclass4023_0.Profile_0.EftStats.OverallCounters.GetInt(new object[]
			{
				CounterTag.TriggerVisited,
				this.condition.target
			});
		}

		// Token: 0x0601589A RID: 88218 RVA: 0x0071AD68 File Offset: 0x00718F68
		public void method_4(SessionCountersClass.SessionCounterIdentifierValueClass counter)
		{
			SessionCountersClass.SessionCounterIdentifierValueClass set = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
			{
				CounterTag.TriggerVisited,
				this.condition.target
			});
			if (counter == set)
			{
				Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
				if (onConditionValueChanged == null)
				{
					return;
				}
				onConditionValueChanged(this.conditional, this.status, this.condition, true);
			}
		}

		// Token: 0x040124B8 RID: 74936
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124B9 RID: 74937
		public T conditional;

		// Token: 0x040124BA RID: 74938
		public EQuestStatus status;

		// Token: 0x040124BB RID: 74939
		public ConditionVisitPlace condition;
	}

	// Token: 0x020038A2 RID: 14498
	[CompilerGenerated]
	public class Class3569
	{
		// Token: 0x0601589C RID: 88220 RVA: 0x0071ADCC File Offset: 0x00718FCC
		public double method_0(ConditionProgressChecker _)
		{
			return (double)((float)(this.condition.byTag ? ((double)this.countersCollection.GetAllLong(new object[]
			{
				this.condition.CounterTag
			})) : this.countersCollection.Get(this.condition.Counter)));
		}

		// Token: 0x0601589D RID: 88221 RVA: 0x002625BE File Offset: 0x002607BE
		public void method_1(ConditionProgressChecker _)
		{
			this.countersCollection.OnCounterChanged -= this.method_2;
		}

		// Token: 0x0601589E RID: 88222 RVA: 0x0071AE28 File Offset: 0x00719028
		public void method_2(SessionCountersClass.SessionCounterIdentifierValueClass counter)
		{
			if (this.condition.byTag ? counter.Contains(this.condition.CounterTag.ToString()) : (counter == this.condition.Counter))
			{
				Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
				if (onConditionValueChanged == null)
				{
					return;
				}
				onConditionValueChanged(this.conditional, this.status, this.condition, true);
			}
		}

		// Token: 0x040124BC RID: 74940
		public ConditionStatistic condition;

		// Token: 0x040124BD RID: 74941
		public SessionCountersClass countersCollection;

		// Token: 0x040124BE RID: 74942
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124BF RID: 74943
		public T conditional;

		// Token: 0x040124C0 RID: 74944
		public EQuestStatus status;
	}

	// Token: 0x020038A3 RID: 14499
	[CompilerGenerated]
	public class Class3570
	{
		// Token: 0x060158A0 RID: 88224 RVA: 0x002625DF File Offset: 0x002607DF
		public double method_0(ConditionProgressChecker _)
		{
			return (double)(this.conditional.CompletedConditions.Contains(this.condition.target) ? 1 : 0);
		}

		// Token: 0x040124C1 RID: 74945
		public T conditional;

		// Token: 0x040124C2 RID: 74946
		public ConditionCompleteCondition condition;
	}

	// Token: 0x020038A4 RID: 14500
	[CompilerGenerated]
	public class Class3571
	{
		// Token: 0x060158A2 RID: 88226 RVA: 0x00262616 File Offset: 0x00260816
		public double method_0(ConditionProgressChecker _)
		{
			return (double)(this.gclass4023_0.InventoryController_0.Examined(this.condition.target) ? 1 : 0);
		}

		// Token: 0x040124C3 RID: 74947
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124C4 RID: 74948
		public ConditionExamineItem condition;
	}

	// Token: 0x020038A5 RID: 14501
	[CompilerGenerated]
	public class Class3572
	{
		// Token: 0x060158A4 RID: 88228 RVA: 0x00262642 File Offset: 0x00260842
		public double method_0(ConditionProgressChecker _)
		{
			return (double)(this.gclass4023_0.InventoryController_0.Examined(this.condition.zoneID) ? 1 : 0);
		}

		// Token: 0x040124C5 RID: 74949
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124C6 RID: 74950
		public ConditionLaunchFlare condition;
	}

	// Token: 0x020038A6 RID: 14502
	[CompilerGenerated]
	public class Class3573<U> where U : ConditionZone
	{
		// Token: 0x060158A6 RID: 88230 RVA: 0x0071AEA0 File Offset: 0x007190A0
		public double method_0(ConditionProgressChecker _)
		{
			IEnumerable<GClass2185> droppedItems = this.gclass4023_0.Profile_0.EftStats.DroppedItems;
			Func<GClass2185, bool> predicate;
			if ((predicate = this.func_0) == null)
			{
				predicate = (this.func_0 = new Func<GClass2185, bool>(this.method_1));
			}
			return (double)droppedItems.Count(predicate);
		}

		// Token: 0x060158A7 RID: 88231 RVA: 0x0026266E File Offset: 0x0026086E
		public bool method_1(GClass2185 x)
		{
			return x.Equals(this.condition.target, this.condition.zoneId);
		}

		// Token: 0x060158A8 RID: 88232 RVA: 0x00262696 File Offset: 0x00260896
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.Profile_0.OnItemZoneDropped -= this.method_5;
		}

		// Token: 0x060158A9 RID: 88233 RVA: 0x0071AEE8 File Offset: 0x007190E8
		public void method_3(ConditionProgressChecker _)
		{
			List<GClass2185> droppedItems = this.gclass4023_0.Profile_0.EftStats.DroppedItems;
			Predicate<GClass2185> match;
			if ((match = this.predicate_0) == null)
			{
				match = (this.predicate_0 = new Predicate<GClass2185>(this.method_4));
			}
			droppedItems.RemoveAll(match);
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158AA RID: 88234 RVA: 0x002626B4 File Offset: 0x002608B4
		public bool method_4(GClass2185 x)
		{
			return x.Equals(this.condition.target, this.condition.zoneId);
		}

		// Token: 0x060158AB RID: 88235 RVA: 0x0071AF54 File Offset: 0x00719154
		public void method_5(string item, string zone)
		{
			if (this.condition.target.Contains(item) && !(zone != this.condition.zoneId))
			{
				this.gclass4023_0.Profile_0.EftStats.DroppedItems.Add(new GClass2185(this.conditional.Id, item, zone));
				this.gclass4023_0.OnConditionValueChanged(this.conditional, this.status, this.condition, true);
				return;
			}
		}

		// Token: 0x040124C7 RID: 74951
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124C8 RID: 74952
		public U condition;

		// Token: 0x040124C9 RID: 74953
		public T conditional;

		// Token: 0x040124CA RID: 74954
		public EQuestStatus status;

		// Token: 0x040124CB RID: 74955
		public Func<GClass2185, bool> func_0;

		// Token: 0x040124CC RID: 74956
		public Predicate<GClass2185> predicate_0;
	}

	// Token: 0x020038A7 RID: 14503
	[CompilerGenerated]
	public class Class3574
	{
		// Token: 0x060158AD RID: 88237 RVA: 0x002626E4 File Offset: 0x002608E4
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x060158AE RID: 88238 RVA: 0x002626ED File Offset: 0x002608ED
		public void method_1(ConditionProgressChecker _)
		{
			this.gclass4023_0.Profile_0.OnTraderStandingChanged -= this.method_4;
		}

		// Token: 0x060158AF RID: 88239 RVA: 0x0026270B File Offset: 0x0026090B
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158B0 RID: 88240 RVA: 0x0026272A File Offset: 0x0026092A
		public float method_3()
		{
			return (float)this.gclass4023_0.Profile_0.GetTraderStanding(this.condition.target);
		}

		// Token: 0x060158B1 RID: 88241 RVA: 0x0071AFEC File Offset: 0x007191EC
		public void method_4(Profile.TraderInfo traderInfo)
		{
			if (traderInfo.Id == this.condition.target)
			{
				Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
				if (onConditionValueChanged == null)
				{
					return;
				}
				onConditionValueChanged(this.conditional, this.status, this.condition, true);
			}
		}

		// Token: 0x040124CD RID: 74957
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124CE RID: 74958
		public T conditional;

		// Token: 0x040124CF RID: 74959
		public EQuestStatus status;

		// Token: 0x040124D0 RID: 74960
		public ConditionTraderStanding condition;
	}

	// Token: 0x020038A8 RID: 14504
	[CompilerGenerated]
	public class Class3575
	{
		// Token: 0x060158B3 RID: 88243 RVA: 0x00262750 File Offset: 0x00260950
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.gclass4023_0.Profile_0.GetTraderLoyalty(this.condition.target);
		}

		// Token: 0x060158B4 RID: 88244 RVA: 0x0026276E File Offset: 0x0026096E
		public void method_1(ConditionProgressChecker _)
		{
			this.gclass4023_0.Profile_0.OnTraderLoyaltyChanged -= this.method_4;
		}

		// Token: 0x060158B5 RID: 88245 RVA: 0x0026278C File Offset: 0x0026098C
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158B6 RID: 88246 RVA: 0x002627AB File Offset: 0x002609AB
		public float method_3()
		{
			return (float)this.gclass4023_0.Profile_0.GetTraderLoyalty(this.condition.target);
		}

		// Token: 0x060158B7 RID: 88247 RVA: 0x0071B03C File Offset: 0x0071923C
		public void method_4(Profile.TraderInfo traderInfo)
		{
			if (traderInfo.Id == this.condition.target)
			{
				Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
				if (onConditionValueChanged == null)
				{
					return;
				}
				onConditionValueChanged(this.conditional, this.status, this.condition, true);
			}
		}

		// Token: 0x040124D1 RID: 74961
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124D2 RID: 74962
		public ConditionTraderLoyalty condition;

		// Token: 0x040124D3 RID: 74963
		public T conditional;

		// Token: 0x040124D4 RID: 74964
		public EQuestStatus status;
	}

	// Token: 0x020038A9 RID: 14505
	[CompilerGenerated]
	public class Class3576
	{
		// Token: 0x060158B9 RID: 88249 RVA: 0x002627D1 File Offset: 0x002609D1
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x060158BA RID: 88250 RVA: 0x002627DA File Offset: 0x002609DA
		public void method_1(ConditionProgressChecker _)
		{
			this.counter.OnValueChanged -= this.method_4;
		}

		// Token: 0x060158BB RID: 88251 RVA: 0x002627F3 File Offset: 0x002609F3
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158BC RID: 88252 RVA: 0x00262812 File Offset: 0x00260A12
		public float method_3()
		{
			return (float)this.counter.Value;
		}

		// Token: 0x060158BD RID: 88253 RVA: 0x00262820 File Offset: 0x00260A20
		public void method_4(TaskConditionCounterClass taskConditionCounter)
		{
			Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.conditional, this.status, this.condition, true);
		}

		// Token: 0x040124D5 RID: 74965
		public TaskConditionCounterClass counter;

		// Token: 0x040124D6 RID: 74966
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124D7 RID: 74967
		public T conditional;

		// Token: 0x040124D8 RID: 74968
		public EQuestStatus status;

		// Token: 0x040124D9 RID: 74969
		public ConditionSellItemToTrader condition;
	}

	// Token: 0x020038AA RID: 14506
	[CompilerGenerated]
	public class Class3577
	{
		// Token: 0x060158BF RID: 88255 RVA: 0x00262852 File Offset: 0x00260A52
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x060158C0 RID: 88256 RVA: 0x0026285B File Offset: 0x00260A5B
		public void method_1(ConditionProgressChecker _)
		{
			this.counter.OnValueChanged -= this.method_4;
		}

		// Token: 0x060158C1 RID: 88257 RVA: 0x00262874 File Offset: 0x00260A74
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158C2 RID: 88258 RVA: 0x00262893 File Offset: 0x00260A93
		public float method_3()
		{
			return (float)this.counter.Value;
		}

		// Token: 0x060158C3 RID: 88259 RVA: 0x002628A1 File Offset: 0x00260AA1
		public void method_4(TaskConditionCounterClass _)
		{
			Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.conditional, this.status, this.condition, true);
		}

		// Token: 0x040124DA RID: 74970
		public TaskConditionCounterClass counter;

		// Token: 0x040124DB RID: 74971
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124DC RID: 74972
		public T conditional;

		// Token: 0x040124DD RID: 74973
		public EQuestStatus status;

		// Token: 0x040124DE RID: 74974
		public ConditionCounterCreator condition;
	}

	// Token: 0x020038AB RID: 14507
	[CompilerGenerated]
	public class Class3578
	{
		// Token: 0x060158C5 RID: 88261 RVA: 0x002628D3 File Offset: 0x00260AD3
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x060158C6 RID: 88262 RVA: 0x002628DC File Offset: 0x00260ADC
		public void method_1(ConditionProgressChecker _)
		{
			this.gclass4023_0.Profile_0.Skills.OnSkillLevelChanged -= this.method_4;
		}

		// Token: 0x060158C7 RID: 88263 RVA: 0x002628FF File Offset: 0x00260AFF
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158C8 RID: 88264 RVA: 0x0026291E File Offset: 0x00260B1E
		public float method_3()
		{
			return (float)this.skill.Level;
		}

		// Token: 0x060158C9 RID: 88265 RVA: 0x0026292C File Offset: 0x00260B2C
		public void method_4(AbstractSkillClass baseSkill)
		{
			if (this.skill.Id == baseSkill.Id)
			{
				Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
				if (onConditionValueChanged == null)
				{
					return;
				}
				onConditionValueChanged(this.conditional, this.status, this.condition, true);
			}
		}

		// Token: 0x040124DF RID: 74975
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124E0 RID: 74976
		public T conditional;

		// Token: 0x040124E1 RID: 74977
		public EQuestStatus status;

		// Token: 0x040124E2 RID: 74978
		public ConditionSkill condition;

		// Token: 0x040124E3 RID: 74979
		public SkillClass skill;
	}

	// Token: 0x020038AC RID: 14508
	[CompilerGenerated]
	public class Class3579
	{
		// Token: 0x060158CB RID: 88267 RVA: 0x00262971 File Offset: 0x00260B71
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x060158CC RID: 88268 RVA: 0x0026297A File Offset: 0x00260B7A
		public void method_1(ConditionProgressChecker _)
		{
			this.gclass4023_0.Profile_0.Info.OnLevelChanged -= this.method_4;
		}

		// Token: 0x060158CD RID: 88269 RVA: 0x0026299D File Offset: 0x00260B9D
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158CE RID: 88270 RVA: 0x002629BC File Offset: 0x00260BBC
		public float method_3()
		{
			return (float)this.gclass4023_0.Profile_0.Info.Level;
		}

		// Token: 0x060158CF RID: 88271 RVA: 0x002629D4 File Offset: 0x00260BD4
		public void method_4(int level, int diff)
		{
			Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.conditional, this.status, this.condition, true);
		}

		// Token: 0x040124E4 RID: 74980
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124E5 RID: 74981
		public T conditional;

		// Token: 0x040124E6 RID: 74982
		public EQuestStatus status;

		// Token: 0x040124E7 RID: 74983
		public ConditionLevel condition;
	}

	// Token: 0x020038AD RID: 14509
	[CompilerGenerated]
	public class Class3580
	{
		// Token: 0x060158D1 RID: 88273 RVA: 0x00262A06 File Offset: 0x00260C06
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_2();
		}

		// Token: 0x060158D2 RID: 88274 RVA: 0x00262A0F File Offset: 0x00260C0F
		public void method_1(ConditionProgressChecker _)
		{
			this.gclass4023_0.Profile_0.ProfileVariables.OnVariableChanged -= this.method_3;
		}

		// Token: 0x060158D3 RID: 88275 RVA: 0x00262A32 File Offset: 0x00260C32
		public float method_2()
		{
			return (float)this.gclass4023_0.Profile_0.ProfileVariables.GetVariableValue(this.condition.target);
		}

		// Token: 0x060158D4 RID: 88276 RVA: 0x0071B08C File Offset: 0x0071928C
		public void method_3(MongoID variableId, int variableValue)
		{
			if (variableId != this.condition.target)
			{
				return;
			}
			Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.conditional, this.status, this.condition, true);
		}

		// Token: 0x060158D5 RID: 88277 RVA: 0x00262A5A File Offset: 0x00260C5A
		public void method_4(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x040124E8 RID: 74984
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124E9 RID: 74985
		public ConditionGlobalVariableValue condition;

		// Token: 0x040124EA RID: 74986
		public T conditional;

		// Token: 0x040124EB RID: 74987
		public EQuestStatus status;
	}

	// Token: 0x020038AE RID: 14510
	[CompilerGenerated]
	public class Class3581
	{
		// Token: 0x060158D7 RID: 88279 RVA: 0x00262A81 File Offset: 0x00260C81
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x060158D8 RID: 88280 RVA: 0x00262A8A File Offset: 0x00260C8A
		public void method_1(ConditionProgressChecker _)
		{
			this.counter.OnValueChanged -= this.method_4;
		}

		// Token: 0x060158D9 RID: 88281 RVA: 0x00262AA3 File Offset: 0x00260CA3
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158DA RID: 88282 RVA: 0x00262AC2 File Offset: 0x00260CC2
		public float method_3()
		{
			return (float)this.counter.Value;
		}

		// Token: 0x060158DB RID: 88283 RVA: 0x00262AD0 File Offset: 0x00260CD0
		public void method_4(TaskConditionCounterClass taskConditionCounter)
		{
			Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.conditional, this.status, this.condition, true);
		}

		// Token: 0x040124EC RID: 74988
		public TaskConditionCounterClass counter;

		// Token: 0x040124ED RID: 74989
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124EE RID: 74990
		public T conditional;

		// Token: 0x040124EF RID: 74991
		public EQuestStatus status;

		// Token: 0x040124F0 RID: 74992
		public ConditionHandoverItem condition;
	}

	// Token: 0x020038AF RID: 14511
	[CompilerGenerated]
	public class Class3582
	{
		// Token: 0x060158DD RID: 88285 RVA: 0x00262B02 File Offset: 0x00260D02
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x060158DE RID: 88286 RVA: 0x00262B0B File Offset: 0x00260D0B
		public void method_1(ConditionProgressChecker _)
		{
			this.gclass4023_0.InventoryController_0.AddItemEvent -= this.method_4;
			this.gclass4023_0.InventoryController_0.RemoveItemEvent -= this.method_5;
		}

		// Token: 0x060158DF RID: 88287 RVA: 0x00262B45 File Offset: 0x00260D45
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158E0 RID: 88288 RVA: 0x00262B64 File Offset: 0x00260D64
		public float method_3()
		{
			return (float)this.gclass4023_0.GetFindItemConditionCount(this.conditional, this.condition);
		}

		// Token: 0x060158E1 RID: 88289 RVA: 0x0071B0DC File Offset: 0x007192DC
		public void method_4(GEventArgs2 eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (QuestControllerAbstractClass<T>.smethod_1(eventArgs.Item, this.condition, Singleton<GInterface447>.Instance))
			{
				Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
				if (onConditionValueChanged == null)
				{
					return;
				}
				onConditionValueChanged(this.conditional, this.status, this.condition, true);
			}
		}

		// Token: 0x060158E2 RID: 88290 RVA: 0x0071B134 File Offset: 0x00719334
		public void method_5(GEventArgs3 eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (this.condition.target.Contains(eventArgs.Item.StringTemplateId))
			{
				Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
				if (onConditionValueChanged == null)
				{
					return;
				}
				onConditionValueChanged(this.conditional, this.status, this.condition, true);
			}
		}

		// Token: 0x040124F1 RID: 74993
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124F2 RID: 74994
		public T conditional;

		// Token: 0x040124F3 RID: 74995
		public EQuestStatus status;

		// Token: 0x040124F4 RID: 74996
		public ConditionFindItem condition;
	}

	// Token: 0x020038B0 RID: 14512
	[CompilerGenerated]
	public class Class3583
	{
		// Token: 0x060158E4 RID: 88292 RVA: 0x00262B86 File Offset: 0x00260D86
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x060158E5 RID: 88293 RVA: 0x00262B8F File Offset: 0x00260D8F
		public void method_1(ConditionProgressChecker _)
		{
			this.counter.OnValueChanged -= this.method_4;
		}

		// Token: 0x060158E6 RID: 88294 RVA: 0x00262BA8 File Offset: 0x00260DA8
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.conditional, this.status, this.condition);
		}

		// Token: 0x060158E7 RID: 88295 RVA: 0x00262BC7 File Offset: 0x00260DC7
		public float method_3()
		{
			return (float)this.counter.Value;
		}

		// Token: 0x060158E8 RID: 88296 RVA: 0x00262BD5 File Offset: 0x00260DD5
		public void method_4(TaskConditionCounterClass taskConditionCounter)
		{
			Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.conditional, this.status, this.condition, true);
		}

		// Token: 0x040124F5 RID: 74997
		public TaskConditionCounterClass counter;

		// Token: 0x040124F6 RID: 74998
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124F7 RID: 74999
		public T conditional;

		// Token: 0x040124F8 RID: 75000
		public EQuestStatus status;

		// Token: 0x040124F9 RID: 75001
		public ConditionWeaponAssembly condition;
	}

	// Token: 0x020038B1 RID: 14513
	[CompilerGenerated]
	public class Class3584
	{
		// Token: 0x060158EA RID: 88298 RVA: 0x00262C07 File Offset: 0x00260E07
		public QuestClass method_0(ConditionQuest x)
		{
			return this.gclass4023_0.QuestBookClass.GetConditional(x.target);
		}

		// Token: 0x060158EB RID: 88299 RVA: 0x0071B190 File Offset: 0x00719390
		public IEnumerable<ConditionMultipleTargets> method_1(KeyValuePair<EQuestStatus, GClass1631> x)
		{
			IEnumerable<ConditionMultipleTargets> source = x.Value.OfType<ConditionMultipleTargets>();
			Func<ConditionMultipleTargets, bool> predicate;
			if ((predicate = this.func_1) == null)
			{
				predicate = (this.func_1 = new Func<ConditionMultipleTargets, bool>(this.method_2));
			}
			return source.Where(predicate);
		}

		// Token: 0x060158EC RID: 88300 RVA: 0x00262C1F File Offset: 0x00260E1F
		public bool method_2(ConditionMultipleTargets questCondition)
		{
			return this.condition.target.SequenceEqual(questCondition.target);
		}

		// Token: 0x040124FA RID: 75002
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x040124FB RID: 75003
		public ConditionFindItem condition;

		// Token: 0x040124FC RID: 75004
		public Func<ConditionQuest, QuestClass> func_0;

		// Token: 0x040124FD RID: 75005
		public Func<ConditionMultipleTargets, bool> func_1;

		// Token: 0x040124FE RID: 75006
		public Func<KeyValuePair<EQuestStatus, GClass1631>, IEnumerable<ConditionMultipleTargets>> func_2;
	}

	// Token: 0x020038B2 RID: 14514
	[CompilerGenerated]
	public class Class3585
	{
		// Token: 0x060158EE RID: 88302 RVA: 0x00262C3F File Offset: 0x00260E3F
		public bool method_0(string t)
		{
			return this.handbook.IsChildOf(this.item.TemplateId, t);
		}

		// Token: 0x060158EF RID: 88303 RVA: 0x00262C5D File Offset: 0x00260E5D
		public bool method_1(string t)
		{
			return this.handbook.IsChildOf(this.item.TemplateId, t);
		}

		// Token: 0x040124FF RID: 75007
		public GInterface447 handbook;

		// Token: 0x04012500 RID: 75008
		public Item item;
	}

	// Token: 0x020038B3 RID: 14515
	[CompilerGenerated]
	public class Class3586
	{
		// Token: 0x060158F1 RID: 88305 RVA: 0x00262C83 File Offset: 0x00260E83
		public bool method_0(Condition x)
		{
			return x != this.exceptCondition;
		}

		// Token: 0x060158F2 RID: 88306 RVA: 0x0071B1D0 File Offset: 0x007193D0
		public bool method_1(Condition condition)
		{
			return this.conditional.ProgressCheckers[condition].Test() || (condition is ConditionCounterCreator && !this.conditional.CompletedConditions.Contains(condition.id));
		}

		// Token: 0x04012501 RID: 75009
		public Condition exceptCondition;

		// Token: 0x04012502 RID: 75010
		public T conditional;
	}

	// Token: 0x020038B4 RID: 14516
	[CompilerGenerated]
	public class Class3587
	{
		// Token: 0x060158F4 RID: 88308 RVA: 0x00262C99 File Offset: 0x00260E99
		public bool method_0(T data)
		{
			return data.Id == this.conditional.Id;
		}

		// Token: 0x04012503 RID: 75011
		public T conditional;

		// Token: 0x04012504 RID: 75012
		public Predicate<T> predicate_0;
	}

	// Token: 0x020038B5 RID: 14517
	[CompilerGenerated]
	public class Class3588
	{
		// Token: 0x060158F6 RID: 88310 RVA: 0x00262CC6 File Offset: 0x00260EC6
		public double method_0(ConditionProgressChecker _)
		{
			return (double)this.method_3();
		}

		// Token: 0x060158F7 RID: 88311 RVA: 0x00262CCF File Offset: 0x00260ECF
		public void method_1(ConditionProgressChecker _)
		{
			this.conditionQuest.OnStatusChanged -= this.method_5;
		}

		// Token: 0x060158F8 RID: 88312 RVA: 0x00262CE8 File Offset: 0x00260EE8
		public void method_2(ConditionProgressChecker _)
		{
			this.gclass4023_0.method_20(this.quest, this.status, this.condition);
		}

		// Token: 0x060158F9 RID: 88313 RVA: 0x0071B228 File Offset: 0x00719428
		public float method_3()
		{
			QuestControllerAbstractClass<T>.Class3589 @class = new QuestControllerAbstractClass<T>.Class3589();
			if (!this.condition.statuses.Contains(this.conditionQuest.QuestStatus))
			{
				return 0f;
			}
			int availableAfter = this.condition.availableAfter;
			if (availableAfter <= 0)
			{
				return 1f;
			}
			double seconds;
			if (!this.conditionQuest.StatusStartTimestamps.TryGetValue(this.conditionQuest.QuestStatus, out seconds))
			{
				return 0f;
			}
			DateTime dateTime = EFTDateTimeClass.UniversalDateTimeFromUnixTime(seconds).Add(TimeSpan.FromSeconds((double)availableAfter));
			if (EFTDateTimeClass.UtcNow >= dateTime)
			{
				return 1f;
			}
			double totalSeconds = (dateTime - EFTDateTimeClass.UtcNow).TotalSeconds;
			@class.timer = StaticManager.Instance.StartBehaviourTimer((float)totalSeconds, new Action(this.method_4));
			this.conditionHandler.OnDisconnect += @class.method_0;
			return 0f;
		}

		// Token: 0x060158FA RID: 88314 RVA: 0x00262D07 File Offset: 0x00260F07
		public void method_4()
		{
			Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.quest, this.status, this.condition, true);
		}

		// Token: 0x060158FB RID: 88315 RVA: 0x00262D31 File Offset: 0x00260F31
		public void method_5(QuestClass _, bool __)
		{
			Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4023_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.quest, this.status, this.condition, true);
		}

		// Token: 0x04012505 RID: 75013
		public QuestClass conditionQuest;

		// Token: 0x04012506 RID: 75014
		public QuestControllerAbstractClass<T> gclass4023_0;

		// Token: 0x04012507 RID: 75015
		public T quest;

		// Token: 0x04012508 RID: 75016
		public EQuestStatus status;

		// Token: 0x04012509 RID: 75017
		public ConditionQuest condition;

		// Token: 0x0401250A RID: 75018
		public ConditionProgressChecker conditionHandler;
	}

	// Token: 0x020038B6 RID: 14518
	[CompilerGenerated]
	public class Class3589
	{
		// Token: 0x060158FD RID: 88317 RVA: 0x00262D63 File Offset: 0x00260F63
		public void method_0(ConditionProgressChecker _)
		{
			StaticManager.Instance.StopBehaviourTimer(ref this.timer);
		}

		// Token: 0x0401250B RID: 75019
		public IEnumerator timer;
	}
}
