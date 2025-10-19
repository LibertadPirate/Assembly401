using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;

// Token: 0x02002198 RID: 8600
public class GClass4029 : GClass4025<QuestClass>
{
	// Token: 0x06010B3D RID: 68413 RVA: 0x0022DA89 File Offset: 0x0022BC89
	public GClass4029(Profile profile, InventoryController inventoryController, QuestBookClass conditionalBook, GClass1638 achievementsBook, IBackEndSession session) : base(profile, inventoryController, conditionalBook, session)
	{
		this.Gclass1638_0 = achievementsBook;
	}

	// Token: 0x06010B3E RID: 68414 RVA: 0x006390B4 File Offset: 0x006372B4
	public override void InvokeConditionsConnector(QuestClass conditional, EQuestStatus status, Condition condition)
	{
		ConditionQuestTime conditionQuestTime = condition as ConditionQuestTime;
		if (conditionQuestTime != null)
		{
			base.method_22(conditional, status, conditionQuestTime);
			return;
		}
		ConditionAchievementUnlocked conditionAchievementUnlocked = condition as ConditionAchievementUnlocked;
		if (conditionAchievementUnlocked == null)
		{
			base.InvokeConditionsConnector(conditional, status, condition);
			return;
		}
		this.method_24(conditional, status, conditionAchievementUnlocked);
	}

	// Token: 0x06010B3F RID: 68415 RVA: 0x0022DA9E File Offset: 0x0022BC9E
	public override int GetItemsForConditionCount(Inventory inventory, ConditionFindItem condition)
	{
		if (!GClass3130.IsCurrencyId(condition.target.First<string>()))
		{
			return base.GetItemsForConditionCount(inventory, condition);
		}
		return GClass3373.GetMoneySums(inventory.GetPlayerItems(EPlayerItems.NonQuestItems))[ECurrencyType.RUB];
	}

	// Token: 0x06010B40 RID: 68416 RVA: 0x0022DAD3 File Offset: 0x0022BCD3
	public override int GetFindItemConditionCount(QuestClass quest, ConditionFindItem condition)
	{
		if (quest.PlayerSide.CheckSide(this.Profile_0.Side))
		{
			return base.GetFindItemConditionCount(quest, condition);
		}
		return 0;
	}

	// Token: 0x06010B41 RID: 68417 RVA: 0x006390F4 File Offset: 0x006372F4
	public void method_24(QuestClass conditional, EQuestStatus status, ConditionAchievementUnlocked condition)
	{
		GClass4029.Class3622 @class = new GClass4029.Class3622();
		@class.gclass4029_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.condition = condition;
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		@class.achievement = this.Gclass1638_0.GetConditional(@class.condition.target);
		if (@class.achievement == null)
		{
			Debug.LogWarning("<b>Quest.</b> Can't find condition for target " + @class.condition.target + " quest id: " + @class.conditional.Id);
			conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(GClass4029.Class3621.class3621_0.method_0));
			return;
		}
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_2));
		@class.achievement.OnStatusChanged += @class.method_1;
		conditionProgressChecker.OnDisconnect += @class.method_0;
	}

	// Token: 0x0400CCFF RID: 52479
	[NonSerialized]
	public GClass1638 Gclass1638_0;

	// Token: 0x020038E0 RID: 14560
	[CompilerGenerated]
	[Serializable]
	public class Class3621
	{
		// Token: 0x06015979 RID: 88441 RVA: 0x002632FB File Offset: 0x002614FB
		public double method_0(ConditionProgressChecker _)
		{
			return 0.0;
		}

		// Token: 0x0401259C RID: 75164
		public static readonly GClass4029.Class3621 class3621_0 = new GClass4029.Class3621();

		// Token: 0x0401259D RID: 75165
		public static Func<ConditionProgressChecker, double> func_0;
	}

	// Token: 0x020038E1 RID: 14561
	[CompilerGenerated]
	public class Class3622
	{
		// Token: 0x0601597B RID: 88443 RVA: 0x0026330E File Offset: 0x0026150E
		public void method_0(ConditionProgressChecker _)
		{
			this.achievement.OnStatusChanged -= this.method_1;
		}

		// Token: 0x0601597C RID: 88444 RVA: 0x00263327 File Offset: 0x00261527
		public void method_1(AchievementTaskClass _, bool __)
		{
			Action<QuestClass, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4029_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.conditional, this.status, this.condition, true);
		}

		// Token: 0x0601597D RID: 88445 RVA: 0x00263351 File Offset: 0x00261551
		public double method_2(ConditionProgressChecker _)
		{
			return (double)(this.achievement.IsDone() ? 1 : -1);
		}

		// Token: 0x0401259E RID: 75166
		public AchievementTaskClass achievement;

		// Token: 0x0401259F RID: 75167
		public GClass4029 gclass4029_0;

		// Token: 0x040125A0 RID: 75168
		public QuestClass conditional;

		// Token: 0x040125A1 RID: 75169
		public EQuestStatus status;

		// Token: 0x040125A2 RID: 75170
		public ConditionAchievementUnlocked condition;
	}
}
