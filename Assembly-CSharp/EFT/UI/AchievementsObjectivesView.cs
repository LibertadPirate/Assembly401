using System;
using System.Runtime.CompilerServices;
using EFT.Quests;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EE8 RID: 7912
	public class AchievementsObjectivesView : ConditionalObjectivesView<AchievementObjectiveView>
	{
		// Token: 0x0600F36D RID: 62317 RVA: 0x0021BB34 File Offset: 0x00219D34
		public override void Show<TConditional>(GClass3999<TConditional> controller, TraderControllerClass itemController, GClass1631 conditions, IConditional conditional)
		{
			this.achievementTaskClass = (conditional as AchievementTaskClass);
			this.abstractAchievementControllerClass = (controller as AbstractAchievementControllerClass);
			base.Show<TConditional>(controller, itemController, conditions, conditional);
		}

		// Token: 0x0600F36E RID: 62318 RVA: 0x005DF8A4 File Offset: 0x005DDAA4
		public override void CreateViewList(GClass1631 conditions)
		{
			AchievementsObjectivesView.Class3082 @class = new AchievementsObjectivesView.Class3082();
			@class.conditions = conditions;
			@class.achievementsObjectivesView_0 = this;
			GClass3822<Condition, AchievementObjectiveView> viewList = this.ViewList;
			if (viewList != null)
			{
				viewList.Dispose();
			}
			this.ViewList = this.UI.AddDisposable<GClass3823<Condition, AchievementObjectiveView>>(new GClass3823<Condition, AchievementObjectiveView>(@class.conditions.BindWhere(new Predicate<Condition>(@class.method_0)), this._objectivePrefab, this._container, new Action<Condition, AchievementObjectiveView>(@class.method_1)));
		}

		// Token: 0x0400BA4C RID: 47692
		[SerializeField]
		private AchievementObjectiveView _objectivePrefab;

		// Token: 0x0400BA4D RID: 47693
		private AbstractAchievementControllerClass abstractAchievementControllerClass;

		// Token: 0x0400BA4E RID: 47694
		private AchievementTaskClass achievementTaskClass;

		// Token: 0x020035DA RID: 13786
		[CompilerGenerated]
		public class Class3082
		{
			// Token: 0x06014FC5 RID: 85957 RVA: 0x0025BF69 File Offset: 0x0025A169
			public bool method_0(Condition x)
			{
				return !ConditionalObjectivesView<AchievementObjectiveView>.GetChildConditions(this.conditions).Contains(x) && this.achievementsObjectivesView_0.achievementTaskClass.CheckVisibilityStatus(x);
			}

			// Token: 0x06014FC6 RID: 85958 RVA: 0x0025BF91 File Offset: 0x0025A191
			public void method_1(Condition condition, AchievementObjectiveView view)
			{
				view.Show(this.achievementsObjectivesView_0.achievementTaskClass, condition, this.achievementsObjectivesView_0.abstractAchievementControllerClass, this.achievementsObjectivesView_0.ItemController, EFTHardSettings.Instance.StaticIcons.GetQuestIcon(condition), false);
			}

			// Token: 0x04011B3B RID: 72507
			public GClass1631 conditions;

			// Token: 0x04011B3C RID: 72508
			public AchievementsObjectivesView achievementsObjectivesView_0;
		}
	}
}
