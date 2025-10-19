using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200211B RID: 8475
public abstract class GClass3999<T> : GInterface518, IDisposable where T : AbstractQuestClass<T>
{
	// Token: 0x14000465 RID: 1125
	// (add) Token: 0x06010900 RID: 67840 RVA: 0x00631494 File Offset: 0x0062F694
	// (remove) Token: 0x06010901 RID: 67841 RVA: 0x006314CC File Offset: 0x0062F6CC
	public event Action OnConditionalStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000466 RID: 1126
	// (add) Token: 0x06010902 RID: 67842 RVA: 0x00631504 File Offset: 0x0062F704
	// (remove) Token: 0x06010903 RID: 67843 RVA: 0x0063153C File Offset: 0x0062F73C
	public event Action OnTraderAssortmentChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000467 RID: 1127
	// (add) Token: 0x06010904 RID: 67844 RVA: 0x00631574 File Offset: 0x0062F774
	// (remove) Token: 0x06010905 RID: 67845 RVA: 0x006315AC File Offset: 0x0062F7AC
	public event Action<string> AchievementUnlocked
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.Action_2;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.Action_2;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002BDE RID: 11230
	// (get) Token: 0x06010906 RID: 67846 RVA: 0x0022C567 File Offset: 0x0022A767
	// (set) Token: 0x06010907 RID: 67847 RVA: 0x0022C56F File Offset: 0x0022A76F
	public QuestControllerAbstractClass<T> GClass4023_0 { get; set; }

	// Token: 0x17002BDF RID: 11231
	// (get) Token: 0x06010908 RID: 67848 RVA: 0x0022C578 File Offset: 0x0022A778
	// (set) Token: 0x06010909 RID: 67849 RVA: 0x0022C580 File Offset: 0x0022A780
	public GClass1634<T> ConditionalBook { get; set; }

	// Token: 0x17002BE0 RID: 11232
	// (get) Token: 0x0601090A RID: 67850 RVA: 0x0022C589 File Offset: 0x0022A789
	public virtual bool FromServer
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0601090B RID: 67851 RVA: 0x0022C58C File Offset: 0x0022A78C
	public GClass3999(Profile profile, InventoryController inventoryController)
	{
		this.Profile = profile;
		this.InventoryController_0 = inventoryController;
	}

	// Token: 0x0601090C RID: 67852 RVA: 0x0022C5B4 File Offset: 0x0022A7B4
	public virtual void Init()
	{
		this.ConditionalBook = this.CreateConditionalList();
		this.ConditionalBook.LoadAll();
	}

	// Token: 0x0601090D RID: 67853 RVA: 0x006315E4 File Offset: 0x0062F7E4
	public virtual void Run()
	{
		this.GClass4023_0 = this.InitConditionsConnectorsManager();
		QuestControllerAbstractClass<T> gclass4023_ = this.GClass4023_0;
		gclass4023_.OnConditionValueChanged = (Action<T, EQuestStatus, Condition, bool>)Delegate.Combine(gclass4023_.OnConditionValueChanged, new Action<T, EQuestStatus, Condition, bool>(this.OnConditionValueChanged));
		using (Dictionary<MongoID, Profile.TraderInfo>.ValueCollection.Enumerator enumerator = this.Profile.TradersInfo.Values.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass3999<T>.Class3546 @class = new GClass3999<T>.Class3546();
				@class.gclass3999_0 = this;
				@class.traderInfo = enumerator.Current;
				@class.traderInfo.OnSoldToTrader += @class.method_0;
				this.CompositeDisposableClass.AddDisposable(new Action(@class.method_1));
			}
		}
		foreach (T conditional in this.ConditionalBook)
		{
			this.ManageConditional(conditional);
		}
		this.ConditionalBook.ItemAdded += this.ManageConditional;
		this.ConditionalBook.ItemRemoved += this.method_3;
	}

	// Token: 0x0601090E RID: 67854
	public abstract QuestControllerAbstractClass<T> InitConditionsConnectorsManager();

	// Token: 0x0601090F RID: 67855
	public abstract void TryNotifyConditionalStatusChanged(T conditional);

	// Token: 0x06010910 RID: 67856
	public abstract void TryNotifyConditionChanged(T achievement);

	// Token: 0x06010911 RID: 67857
	public abstract void TryToInstantComplete(T conditional);

	// Token: 0x06010912 RID: 67858 RVA: 0x0022C5CD File Offset: 0x0022A7CD
	public virtual void OnConditionChangedHandler(T conditional)
	{
		this.TryNotifyConditionChanged(conditional);
	}

	// Token: 0x06010913 RID: 67859
	public abstract GClass1634<T> CreateConditionalList();

	// Token: 0x06010914 RID: 67860 RVA: 0x0022C5D6 File Offset: 0x0022A7D6
	public virtual void FailConditional(T conditional)
	{
	}

	// Token: 0x06010915 RID: 67861
	public abstract void SetConditionalStatus(T conditional, EQuestStatus status);

	// Token: 0x06010916 RID: 67862 RVA: 0x0022C5D8 File Offset: 0x0022A7D8
	public static Item[] GetItemsForCondition(Inventory inventory, ConditionItem condition)
	{
		return QuestControllerAbstractClass<QuestClass>.GetItemsForConditionIEnumerable(inventory, condition).ToArray<Item>();
	}

	// Token: 0x06010917 RID: 67863 RVA: 0x0022C5E6 File Offset: 0x0022A7E6
	public Item[] GetItemsForCondition(ConditionItem condition)
	{
		return GClass3999<T>.GetItemsForCondition(this.InventoryController_0.Inventory, condition);
	}

	// Token: 0x06010918 RID: 67864 RVA: 0x0063171C File Offset: 0x0062F91C
	public bool CanHandoverItems(string conditionalId, MongoID conditionId, bool partialHandover = false)
	{
		GClass3999<T>.Class3547 @class = new GClass3999<T>.Class3547();
		@class.conditionalId = conditionalId;
		@class.conditionId = conditionId;
		T t = this.ConditionalBook.FirstOrDefault(new Func<T, bool>(@class.method_0));
		if (t == null)
		{
			return false;
		}
		Condition condition;
		ConditionProgressChecker conditionProgressChecker;
		t.ProgressCheckers.FirstOrDefault(new Func<KeyValuePair<Condition, ConditionProgressChecker>, bool>(@class.method_1)).Deconstruct(out condition, out conditionProgressChecker);
		Condition condition2 = condition;
		ConditionProgressChecker conditionProgressChecker2 = conditionProgressChecker;
		ConditionItem conditionItem = condition2 as ConditionItem;
		if (conditionItem == null)
		{
			return false;
		}
		if (!(conditionItem is GInterface516))
		{
			return false;
		}
		if (t.IsConditionDone(condition2))
		{
			return false;
		}
		Item[] itemsForCondition = this.GetItemsForCondition(conditionItem);
		if (itemsForCondition.IsNullOrEmpty<Item>())
		{
			return false;
		}
		double currentValue = conditionProgressChecker2.CurrentValue;
		double num = (double)condition2.value - currentValue;
		int num2 = itemsForCondition.Sum(new Func<Item, int>(GClass3999<T>.Class3545.class3545_0.method_0));
		return partialHandover || (double)num2 >= num;
	}

	// Token: 0x06010919 RID: 67865 RVA: 0x00631818 File Offset: 0x0062FA18
	public virtual void OnConditionalStatusChangedEvent(T conditional, bool notify)
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.GClass4023_0.ManageConditionsConnections(conditional);
		if (notify)
		{
			this.TryNotifyConditionalStatusChanged(conditional);
		}
		if (conditional.ReadyToFail)
		{
			this.GClass4023_0.ClearConditions(conditional);
		}
		if (conditional.InstantComplete)
		{
			this.TryToInstantComplete(conditional);
		}
	}

	// Token: 0x0601091A RID: 67866 RVA: 0x0063187C File Offset: 0x0062FA7C
	public virtual void OnConditionValueChanged(T conditional, EQuestStatus status, Condition condition, bool notify = true)
	{
		if (conditional.PlayerSide.CheckSide(this.Profile.Side) && this.Bool_0)
		{
			EQuestStatus questStatus = conditional.QuestStatus;
			conditional.CheckForStatusChange(status, notify, this is GClass4008 || this is AchievementControllerClass || this is ClientPlayerPrestigeControllerClass, false, new Action<T>(this.FailConditional), false);
			EQuestStatus questStatus2 = conditional.QuestStatus;
			if (questStatus != questStatus2)
			{
				this.method_0(conditional.Rewards, questStatus2);
			}
			conditional.UpdateConditionsVisibility();
			return;
		}
	}

	// Token: 0x0601091B RID: 67867 RVA: 0x00631920 File Offset: 0x0062FB20
	public void method_0(Dictionary<EQuestStatus, IReadOnlyList<QuestRewardDataClass>> allRewards, EQuestStatus status)
	{
		IReadOnlyList<QuestRewardDataClass> source;
		if (!allRewards.TryGetValue(status, out source))
		{
			return;
		}
		if (source.Any(new Func<QuestRewardDataClass, bool>(GClass3999<T>.Class3545.class3545_0.method_1)))
		{
			Action action_ = this.Action_1;
			if (action_ != null)
			{
				action_();
			}
		}
		foreach (QuestRewardDataClass questRewardDataClass in source.Where(new Func<QuestRewardDataClass, bool>(GClass3999<T>.Class3545.class3545_0.method_2)))
		{
			Action<string> action_2 = this.Action_2;
			if (action_2 != null)
			{
				action_2(questRewardDataClass.target);
			}
		}
	}

	// Token: 0x0601091C RID: 67868 RVA: 0x006319E4 File Offset: 0x0062FBE4
	public void ResetCurrentNullableCounters()
	{
		foreach (T t in this.ConditionalBook)
		{
			foreach (EQuestStatus key in t.CurrentStatusTransitions)
			{
				GClass1631 gclass;
				if (t.Conditions.TryGetValue(key, out gclass))
				{
					foreach (Condition condition in gclass)
					{
						if (condition.resetOnSessionEnd)
						{
							GClass3999<T>.smethod_0(t, condition);
						}
					}
				}
			}
		}
	}

	// Token: 0x0601091D RID: 67869 RVA: 0x00631AAC File Offset: 0x0062FCAC
	public static void smethod_0(T conditional, Condition condition)
	{
		ConditionCounterCreator conditionCounterCreator = condition as ConditionCounterCreator;
		if (conditionCounterCreator == null)
		{
			conditional.ProgressCheckers[condition].Reset();
			return;
		}
		TaskConditionCounterClass counter = conditional.ConditionCountersManager.GetCounter(conditionCounterCreator.id);
		if (counter == null)
		{
			try
			{
				Debug.LogErrorFormat("Cant find counter for {0} {1}", new object[]
				{
					conditional,
					condition
				});
			}
			catch
			{
				Debug.LogError("Cant type exception on not found counter " + conditionCounterCreator.id);
			}
			return;
		}
		if (conditionCounterCreator.doNotResetIfCounterCompleted && (float)counter.Value >= counter.Template.value)
		{
			return;
		}
		counter.Value = 0;
	}

	// Token: 0x0601091E RID: 67870 RVA: 0x00631B68 File Offset: 0x0062FD68
	public void method_1(string traderId, string templateId, int count)
	{
		foreach (T t in this.ConditionalBook)
		{
			if (t.QuestStatus == EQuestStatus.Started)
			{
				IEnumerable<ConditionSellItemToTrader> conditions = t.GetConditions<ConditionSellItemToTrader>(EQuestStatus.Fail);
				IEnumerable<ConditionSellItemToTrader> conditions2 = t.GetConditions<ConditionSellItemToTrader>(EQuestStatus.AvailableForFinish);
				foreach (ConditionSellItemToTrader conditionSellItemToTrader in conditions.Concat(conditions2))
				{
					if (conditionSellItemToTrader.target.Contains(templateId) && !(conditionSellItemToTrader.trader != traderId))
					{
						this.Profile.GetTaskConditionCounter(t, conditionSellItemToTrader.id).Value += count;
					}
				}
			}
		}
	}

	// Token: 0x0601091F RID: 67871 RVA: 0x00631C5C File Offset: 0x0062FE5C
	public void CheckExitConditionCounters(ExitStatus exitStatus, float pastTime, string locationId, string exitName, HealthEffects effects, List<string> zoneIds)
	{
		this.ConditionalBook.TestConditions(1, new GStruct458[]
		{
			new GStruct458(new object[]
			{
				typeof(ConditionExitStatus)
			}).Test(exitStatus),
			new GStruct458(new object[]
			{
				typeof(ConditionLocation)
			}).Test(locationId),
			new GStruct458(new object[]
			{
				typeof(ConditionExitName)
			}).Test(exitName),
			new GStruct458(new object[]
			{
				typeof(ConditionTime)
			}).Test(pastTime),
			new GStruct458(new object[]
			{
				typeof(ConditionEquipment)
			}).Test(this.Profile.Inventory),
			new GStruct458(new object[]
			{
				typeof(ConditionHealthEffect)
			}).Test(effects),
			new GStruct458(new object[]
			{
				typeof(ConditionInZone)
			}).Test(zoneIds)
		});
		this.ConditionalBook.ResetNullableConditions();
	}

	// Token: 0x06010920 RID: 67872 RVA: 0x00631DB8 File Offset: 0x0062FFB8
	public void CheckMapTransitConditions(TransitControllerAbstractClass transitController)
	{
		TransitDataClass transitDataClass;
		if (transitController != null && transitController.TryGetMarathon(this.Profile.ProfileId, out transitDataClass))
		{
			foreach (string text in transitDataClass.maps)
			{
				this.ConditionalBook.TestConditions(1, new GStruct458[]
				{
					new GStruct458(new object[]
					{
						typeof(ConditionTransitionLocation),
						text
					}).Test(text)
				});
			}
			if (transitDataClass.count > 0)
			{
				this.ConditionalBook.TestConditions(1, new GStruct458[]
				{
					new GStruct458(new object[]
					{
						typeof(ConditionTransitionLocation),
						"any"
					}).Test("any")
				});
			}
			return;
		}
	}

	// Token: 0x06010921 RID: 67873 RVA: 0x00631E94 File Offset: 0x00630094
	public void CheckTriggerConditionCounter(string target, HealthEffects effects, string locationId)
	{
		this.ConditionalBook.TestConditions(1, new GStruct458[]
		{
			new GStruct458(new object[]
			{
				typeof(ConditionVisitPlace),
				target
			}).Test(1),
			new GStruct458(new object[]
			{
				typeof(ConditionLocation)
			}).Test(locationId),
			new GStruct458(new object[]
			{
				typeof(ConditionEquipment)
			}).Test(this.Profile.Inventory),
			new GStruct458(new object[]
			{
				typeof(ConditionHealthEffect)
			}).Test(effects)
		});
		new GStruct458(new object[]
		{
			typeof(ConditionInZone)
		}).Test(target);
	}

	// Token: 0x06010922 RID: 67874 RVA: 0x00631F88 File Offset: 0x00630188
	[CanBeNull]
	public GClass4015 method_2(string target, List<string> targetEquipment, [CanBeNull] Item weapon, EBodyPart bodyPart, float distance, string role, int hour, HealthEffects enemyEffects)
	{
		if (weapon == null)
		{
			return null;
		}
		GClass4015 gclass = new GClass4015();
		gclass.TargetSide = target;
		gclass.Weapon = weapon.TemplateId;
		GClass4015 gclass2 = gclass;
		Weapon weapon2 = weapon as Weapon;
		string[] weaponMods;
		if (weapon2 == null)
		{
			weaponMods = new string[0];
		}
		else
		{
			weaponMods = weapon2.Mods.Select(new Func<Mod, string>(GClass3999<T>.Class3545.class3545_0.method_3)).ToArray<string>();
		}
		gclass2.WeaponMods = weaponMods;
		gclass.TargetEquipment = targetEquipment;
		gclass.BodyPart = bodyPart;
		gclass.Value = 1;
		gclass.Distance = distance;
		gclass.ScavRole = role;
		gclass.CurrentHour = hour;
		gclass.EnemyHealthEffects = enemyEffects;
		return gclass;
	}

	// Token: 0x06010923 RID: 67875 RVA: 0x00632038 File Offset: 0x00630238
	public virtual void CheckKillConditionCounter(string target, string enemyProfileId, List<string> targetEquipment, Item weapon, EBodyPart bodyPart, string locationId, float distance, string role, int hour, HealthEffects enemyEffects, HealthEffects effects, List<string> zoneIds, string[] buffs)
	{
		GClass4015 gclass = this.method_2(target, targetEquipment, weapon, bodyPart, distance, role, hour, enemyEffects);
		if (gclass == null)
		{
			return;
		}
		this.ConditionalBook.TestConditions(1, new GStruct458[]
		{
			new GStruct458(new object[]
			{
				typeof(ConditionKills)
			}).Test(gclass),
			new GStruct458(new object[]
			{
				typeof(ConditionLocation)
			}).Test(locationId),
			new GStruct458(new object[]
			{
				typeof(ConditionEquipment)
			}).Test(this.Profile.Inventory),
			new GStruct458(new object[]
			{
				typeof(ConditionHealthEffect)
			}).Test(effects),
			new GStruct458(new object[]
			{
				typeof(ConditionInZone)
			}).Test(zoneIds),
			new GStruct458(new object[]
			{
				typeof(ConditionTime)
			}).Test(GClass1891.PastTime),
			new GStruct458(new object[]
			{
				typeof(ConditionHealthBuff)
			}).Test(buffs)
		});
	}

	// Token: 0x06010924 RID: 67876 RVA: 0x006321A0 File Offset: 0x006303A0
	public virtual void CheckShotConditionCounter(string target, string enemyProfileId, List<string> targetEquipment, Item weapon, EBodyPart bodyPart, string locationId, float distance, string role, int hour, HealthEffects enemyEffects, HealthEffects effects, List<string> zoneIds, string[] buffs)
	{
		GClass4015 gclass = this.method_2(target, targetEquipment, weapon, bodyPart, distance, role, hour, enemyEffects);
		if (gclass == null)
		{
			return;
		}
		this.ConditionalBook.TestConditions(1, new GStruct458[]
		{
			new GStruct458(new object[]
			{
				typeof(ConditionShots)
			}).Test(gclass),
			new GStruct458(new object[]
			{
				typeof(ConditionLocation)
			}).Test(locationId),
			new GStruct458(new object[]
			{
				typeof(ConditionEquipment)
			}).Test(this.Profile.Inventory),
			new GStruct458(new object[]
			{
				typeof(ConditionHealthEffect)
			}).Test(effects),
			new GStruct458(new object[]
			{
				typeof(ConditionInZone)
			}).Test(zoneIds),
			new GStruct458(new object[]
			{
				typeof(ConditionTime)
			}).Test(GClass1891.PastTime),
			new GStruct458(new object[]
			{
				typeof(ConditionHealthBuff)
			}).Test(buffs)
		});
	}

	// Token: 0x06010925 RID: 67877 RVA: 0x00632308 File Offset: 0x00630508
	public virtual void CheckHealthEffectsCounter(HealthEffects effects, string locationId, List<string> zoneIds)
	{
		this.ConditionalBook.TestConditions(1, new GStruct458[]
		{
			new GStruct458(new object[]
			{
				typeof(ConditionHealthEffect)
			}).Test(effects),
			new GStruct458(new object[]
			{
				typeof(ConditionLocation)
			}).Test(locationId),
			new GStruct458(new object[]
			{
				typeof(ConditionInZone)
			}).Test(zoneIds)
		});
	}

	// Token: 0x06010926 RID: 67878 RVA: 0x006323A0 File Offset: 0x006305A0
	public virtual void CheckUseItemCounter(string target, float count, string locationId, List<string> zoneIds)
	{
		this.ConditionalBook.TestConditions(Mathf.RoundToInt(count), new GStruct458[]
		{
			new GStruct458(new object[]
			{
				typeof(ConditionUseItem)
			}).Test(target),
			new GStruct458(new object[]
			{
				typeof(ConditionLocation)
			}).Test(locationId),
			new GStruct458(new object[]
			{
				typeof(ConditionInZone)
			}).Test(zoneIds)
		});
	}

	// Token: 0x06010927 RID: 67879 RVA: 0x00632440 File Offset: 0x00630640
	public void CheckShootFlareCounter(string zoneID)
	{
		this.ConditionalBook.TestConditions(1, new GStruct458[]
		{
			new GStruct458(new object[]
			{
				typeof(ConditionLaunchFlare)
			}).Test(zoneID)
		});
	}

	// Token: 0x06010928 RID: 67880 RVA: 0x00632488 File Offset: 0x00630688
	public void CheckUnderArtillery()
	{
		this.ConditionalBook.TestConditions(1, new GStruct458[]
		{
			new GStruct458(new object[]
			{
				typeof(ConditionUnderArtilleryFire)
			}).Test(1)
		});
	}

	// Token: 0x06010929 RID: 67881 RVA: 0x006324D4 File Offset: 0x006306D4
	public virtual void ManageConditional(T conditional)
	{
		this.GClass4023_0.ManageConditionsConnections(conditional);
		if (conditional.ReadyToFail)
		{
			this.GClass4023_0.ClearConditions(conditional);
		}
		conditional.CheckForStatusChange(true, false);
		conditional.OnConditionChanged -= this.OnConditionChangedHandler;
		conditional.OnConditionChanged += this.OnConditionChangedHandler;
		conditional.OnStatusChanged -= this.OnConditionalStatusChangedEvent;
		conditional.OnStatusChanged += this.OnConditionalStatusChangedEvent;
	}

	// Token: 0x0601092A RID: 67882 RVA: 0x0022C5F9 File Offset: 0x0022A7F9
	public void CallAchievementUnlockedEvent(string achId)
	{
		Action<string> action_ = this.Action_2;
		if (action_ == null)
		{
			return;
		}
		action_(achId);
	}

	// Token: 0x0601092B RID: 67883 RVA: 0x0022C60C File Offset: 0x0022A80C
	public void method_3(T conditional)
	{
		conditional.OnConditionChanged -= this.OnConditionChangedHandler;
		conditional.OnStatusChanged -= this.OnConditionalStatusChangedEvent;
		conditional.DisconnectConditions();
	}

	// Token: 0x0601092C RID: 67884 RVA: 0x00632574 File Offset: 0x00630774
	public virtual void Dispose()
	{
		QuestControllerAbstractClass<T> gclass4023_ = this.GClass4023_0;
		gclass4023_.OnConditionValueChanged = (Action<T, EQuestStatus, Condition, bool>)Delegate.Remove(gclass4023_.OnConditionValueChanged, new Action<T, EQuestStatus, Condition, bool>(this.OnConditionValueChanged));
		this.CompositeDisposableClass.Dispose();
		this.ConditionalBook.ItemAdded -= this.ManageConditional;
		this.ConditionalBook.ItemRemoved -= this.method_3;
		this.ConditionalBook.Dispose();
		foreach (T conditional in this.ConditionalBook)
		{
			this.method_3(conditional);
		}
	}

	// Token: 0x0400CBC6 RID: 52166
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_0;

	// Token: 0x0400CBC7 RID: 52167
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_1;

	// Token: 0x0400CBC8 RID: 52168
	[CompilerGenerated]
	[NonSerialized]
	public Action<string> Action_2;

	// Token: 0x0400CBC9 RID: 52169
	public readonly Profile Profile;

	// Token: 0x0400CBCA RID: 52170
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400CBCB RID: 52171
	[CompilerGenerated]
	[NonSerialized]
	public QuestControllerAbstractClass<T> Gclass4023_0;

	// Token: 0x0400CBCC RID: 52172
	[CompilerGenerated]
	[NonSerialized]
	public GClass1634<T> Gclass1634_0;

	// Token: 0x0400CBCD RID: 52173
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x0400CBCE RID: 52174
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x02003885 RID: 14469
	[CompilerGenerated]
	[Serializable]
	public class Class3545
	{
		// Token: 0x06015840 RID: 88128 RVA: 0x00262150 File Offset: 0x00260350
		public int method_0(Item item)
		{
			return item.StackObjectsCount;
		}

		// Token: 0x06015841 RID: 88129 RVA: 0x00262158 File Offset: 0x00260358
		public bool method_1(QuestRewardDataClass reward)
		{
			return reward.type == ERewardType.AssortmentUnlock;
		}

		// Token: 0x06015842 RID: 88130 RVA: 0x00262163 File Offset: 0x00260363
		public bool method_2(QuestRewardDataClass r)
		{
			return r.type == ERewardType.Achievement;
		}

		// Token: 0x06015843 RID: 88131 RVA: 0x0071ABA8 File Offset: 0x00718DA8
		public string method_3(Mod x)
		{
			return x.TemplateId.ToString();
		}

		// Token: 0x04012467 RID: 74855
		public static readonly GClass3999<TConditional>.Class3545 class3545_0 = new GClass3999<TConditional>.Class3545();

		// Token: 0x04012468 RID: 74856
		public static Func<Item, int> func_0;

		// Token: 0x04012469 RID: 74857
		public static Func<QuestRewardDataClass, bool> func_1;

		// Token: 0x0401246A RID: 74858
		public static Func<QuestRewardDataClass, bool> func_2;

		// Token: 0x0401246B RID: 74859
		public static Func<Mod, string> func_3;
	}

	// Token: 0x02003886 RID: 14470
	[CompilerGenerated]
	public class Class3546
	{
		// Token: 0x06015845 RID: 88133 RVA: 0x00262177 File Offset: 0x00260377
		public void method_0(string templateId, int count)
		{
			this.gclass3999_0.method_1(this.traderInfo.Id, templateId, count);
		}

		// Token: 0x06015846 RID: 88134 RVA: 0x00262191 File Offset: 0x00260391
		public void method_1()
		{
			this.traderInfo.OnSoldToTrader -= this.method_0;
		}

		// Token: 0x0401246C RID: 74860
		public Profile.TraderInfo traderInfo;

		// Token: 0x0401246D RID: 74861
		public GClass3999<T> gclass3999_0;
	}

	// Token: 0x02003887 RID: 14471
	[CompilerGenerated]
	public class Class3547
	{
		// Token: 0x06015848 RID: 88136 RVA: 0x002621B2 File Offset: 0x002603B2
		public bool method_0(T conditional)
		{
			return conditional.Id == this.conditionalId;
		}

		// Token: 0x06015849 RID: 88137 RVA: 0x002621CA File Offset: 0x002603CA
		public bool method_1(KeyValuePair<Condition, ConditionProgressChecker> checker)
		{
			return checker.Key.id == this.conditionId;
		}

		// Token: 0x0401246E RID: 74862
		public string conditionalId;

		// Token: 0x0401246F RID: 74863
		public MongoID conditionId;
	}
}
