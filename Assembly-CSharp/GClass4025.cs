using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;

// Token: 0x02002195 RID: 8597
public abstract class GClass4025<T> : GClass4024<T> where T : IConditional
{
	// Token: 0x06010B32 RID: 68402 RVA: 0x0022DA43 File Offset: 0x0022BC43
	public GClass4025(Profile profile, InventoryController inventoryController, QuestBookClass questBook, IBackEndSession session) : base(profile, inventoryController, questBook, session)
	{
	}

	// Token: 0x06010B33 RID: 68403 RVA: 0x00638D50 File Offset: 0x00636F50
	public override void InvokeConditionsConnector(T conditional, EQuestStatus status, Condition condition)
	{
		ConditionHideoutArea conditionHideoutArea = condition as ConditionHideoutArea;
		if (conditionHideoutArea != null)
		{
			this.method_23(conditional, status, conditionHideoutArea);
			return;
		}
		base.InvokeConditionsConnector(conditional, status, condition);
	}

	// Token: 0x06010B34 RID: 68404 RVA: 0x00638D7C File Offset: 0x00636F7C
	public void method_23(T conditional, EQuestStatus status, ConditionHideoutArea condition)
	{
		GClass4025<T>.Class3619 @class = new GClass4025<T>.Class3619();
		@class.condition = condition;
		@class.gclass4025_0 = this;
		@class.conditional = conditional;
		@class.status = status;
		@class.hideout = Singleton<HideoutClass>.Instance;
		if (@class.hideout == null)
		{
			return;
		}
		if (!this.Profile_0.Hideout.Areas.Any(new Func<GClass2204, bool>(@class.method_0)))
		{
			return;
		}
		ConditionProgressChecker conditionProgressChecker = @class.conditional.ProgressCheckers[@class.condition];
		conditionProgressChecker.SetCurrentValueGetter(new Func<ConditionProgressChecker, double>(@class.method_1));
		@class.hideout.OnAreaUpdated += @class.method_4;
		conditionProgressChecker.OnDisconnect += @class.method_3;
	}

	// Token: 0x06010B35 RID: 68405 RVA: 0x00638E3C File Offset: 0x0063703C
	public override void SetConditionCurrentValue(T conditional, EQuestStatus status, Condition condition, double value, bool notify = true)
	{
		TaskConditionCounterClass taskConditionCounter = this.IBackEndSession.Profile.GetTaskConditionCounter(conditional, condition.id);
		if ((int)value == taskConditionCounter.Value)
		{
			return;
		}
		taskConditionCounter.Value = (int)value;
		conditional.CheckForStatusChange(true, false);
		if (notify)
		{
			conditional.ProgressCheckers[condition].CallConditionChanged();
		}
	}

	// Token: 0x06010B36 RID: 68406 RVA: 0x0022DA50 File Offset: 0x0022BC50
	public override int GetFindItemConditionCount(T quest, ConditionFindItem condition)
	{
		if (condition.countInRaid)
		{
			return 0;
		}
		return base.GetFindItemConditionCount(quest, condition);
	}

	// Token: 0x020038DE RID: 14558
	[CompilerGenerated]
	public class Class3619
	{
		// Token: 0x06015970 RID: 88432 RVA: 0x0071C3EC File Offset: 0x0071A5EC
		public bool method_0(GClass2204 area)
		{
			return area.AreaType.Equals(this.condition.Area);
		}

		// Token: 0x06015971 RID: 88433 RVA: 0x0071C420 File Offset: 0x0071A620
		public double method_1(ConditionProgressChecker _)
		{
			IEnumerable<GClass2204> areas = this.gclass4025_0.Profile_0.Hideout.Areas;
			Func<GClass2204, bool> predicate;
			if ((predicate = this.func_0) == null)
			{
				predicate = (this.func_0 = new Func<GClass2204, bool>(this.method_2));
			}
			return (double)areas.First(predicate).Level;
		}

		// Token: 0x06015972 RID: 88434 RVA: 0x0071C46C File Offset: 0x0071A66C
		public bool method_2(GClass2204 area)
		{
			return area.AreaType.Equals(this.condition.Area);
		}

		// Token: 0x06015973 RID: 88435 RVA: 0x0026327D File Offset: 0x0026147D
		public void method_3(ConditionProgressChecker _)
		{
			this.hideout.OnAreaUpdated -= this.method_4;
		}

		// Token: 0x06015974 RID: 88436 RVA: 0x00263296 File Offset: 0x00261496
		public void method_4()
		{
			Action<T, EQuestStatus, Condition, bool> onConditionValueChanged = this.gclass4025_0.OnConditionValueChanged;
			if (onConditionValueChanged == null)
			{
				return;
			}
			onConditionValueChanged(this.conditional, this.status, this.condition, true);
		}

		// Token: 0x04012592 RID: 75154
		public ConditionHideoutArea condition;

		// Token: 0x04012593 RID: 75155
		public GClass4025<T> gclass4025_0;

		// Token: 0x04012594 RID: 75156
		public HideoutClass hideout;

		// Token: 0x04012595 RID: 75157
		public T conditional;

		// Token: 0x04012596 RID: 75158
		public EQuestStatus status;

		// Token: 0x04012597 RID: 75159
		public Func<GClass2204, bool> func_0;
	}
}
